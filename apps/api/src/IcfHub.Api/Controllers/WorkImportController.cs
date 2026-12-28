using System.Text.Json;
using IcfHub.Application;
using IcfHub.Domain;
using IcfHub.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic.FileIO;
using Npgsql;

namespace IcfHub.Api.Controllers;

[ApiController, Authorize]
[Route("api/v1/management/organizations/{org:guid}/work-imports")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class WorkImportController(AppDbContext db, ICurrentUserContext user, WorkAutomationService work) : ControllerBase
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    private static readonly Dictionary<string,string> Tables = new() {
        ["client"]="client_accounts", ["contact"]="contacts", ["opportunity"]="opportunities",
        ["task"]="work_tasks", ["document"]="work_task_attachments", ["history"]="work_task_comments"
    };
    private async Task<bool> Allowed(Guid org, CancellationToken ct) =>
        await work.Can(org,"work.migrate",ct) && await work.Can(org,"work.all",ct) && await work.Can(org,"work.write",ct);
    private Task<int> Lock(Guid org, CancellationToken ct)
    {
        var key = $"work-import:{org}";
        return db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(hashtextextended({key},0))",ct);
    }
    private Task<bool> Exists(Guid org, string source, string kind, string external, CancellationToken ct) =>
        db.Database.SqlQuery<bool>($"""
          SELECT EXISTS(SELECT 1 FROM hub_management.work_external_refs WHERE organization_id={org}
            AND source={source} AND entity_type={kind} AND external_id={external} AND reverted_at IS NULL) AS "Value"
          """).SingleAsync(ct);
    private async Task<string?> Validate(Guid org, string kind, Dictionary<string,string> d, CancellationToken ct)
    {
        string? V(string k) => d.GetValueOrDefault(k);
        bool Has(string k) => !string.IsNullOrWhiteSpace(V(k)) && V(k)!.Length <= 4000;
        bool Id(string k, out Guid id) => Guid.TryParse(V(k),out id);
        if (!Has("externalId") || V("externalId")!.Length > 200) return "Referência externa obrigatória ou muito longa.";
        if (kind is "client" or "contact" && (!Has("name") || V("name")!.Length > 160)) return "Nome inválido.";
        if (kind == "contact" && (!Id("clientId",out var client) || !await db.Set<ClientAccount>().AnyAsync(x => x.OrganizationId==org && x.Id==client && x.Status=="active",ct))) return "Cliente interno inválido.";
        if (kind == "opportunity")
        {
            if (!Has("title") || V("title")!.Length>160 || !Id("companyId",out var company) || !Id("pipelineId",out var pipeline) || !Id("stageId",out var stage)) return "Título, empresa, pipeline e etapa são obrigatórios.";
            if (!await db.Set<ProspectCompany>().AnyAsync(x=>x.OrganizationId==org && x.Id==company,ct) ||
                !await db.Set<PipelineStage>().AnyAsync(x=>x.OrganizationId==org && x.Id==stage && x.PipelineId==pipeline,ct)) return "Empresa ou etapa inválida.";
        }
        if (kind == "task")
        {
            if (!Has("title") || V("title")!.Length>160 || !Id("projectId",out var project) ||
                !await db.Set<Project>().AnyAsync(x=>x.OrganizationId==org && x.Id==project,ct)) return "Projeto ou título inválido.";
            if (Has("status") && V("status") is not ("todo" or "in-progress" or "done")) return "Mapeie o status para todo, in-progress ou done.";
            if (Has("priority") && V("priority") is not ("low" or "normal" or "high")) return "Prioridade inválida.";
        }
        if (kind is "document" or "history")
        {
            if (!Id("taskId",out var task) || !await db.Set<WorkTask>().AnyAsync(x=>x.OrganizationId==org && x.Id==task,ct)) return "Tarefa inválida.";
            if (kind=="document" && (!Id("fileId",out var file) || !await db.Set<InternalFile>().AnyAsync(x=>x.OrganizationId==org && x.Id==file,ct))) return "Arquivo interno inválido.";
            if (kind=="history" && !Has("body")) return "Histórico vazio ou muito longo.";
        }
        if (kind is "task" or "opportunity" && Has("ownerId") &&
            (!Id("ownerId",out var owner) || !await db.Database.SqlQuery<bool>($"SELECT hub_management.work_staff({org},{owner}) AS \"Value\"").SingleAsync(ct))) return "Responsável interno inválido.";
        if (kind is "contact" or "opportunity" && !await work.Can(org,"crm.write",ct)) return "Permissão CRM necessária.";
        return null;
    }
    private void Add(Guid org, string kind, Guid id, Dictionary<string,string> d)
    {
        string? V(string k) => string.IsNullOrWhiteSpace(d.GetValueOrDefault(k)) ? null : d[k];
        Guid G(string k) => Guid.Parse(d[k]);
        Guid? Owner() => V("ownerId") is string s ? Guid.Parse(s) : null;
        switch(kind)
        {
            case "client": db.Add(new ClientAccount { Id=id,OrganizationId=org,Name=d["name"],Status="active" }); break;
            case "contact": db.Add(new Contact { Id=id,OrganizationId=org,ClientAccountId=G("clientId"),Name=d["name"],Email=V("email"),Phone=V("phone") }); break;
            case "opportunity": db.Add(new Opportunity { Id=id,OrganizationId=org,ProspectCompanyId=G("companyId"),PipelineId=G("pipelineId"),PipelineStageId=G("stageId"),Title=d["title"],OwnerUserId=Owner() }); break;
            case "task": db.Add(new WorkTask { Id=id,OrganizationId=org,ProjectId=G("projectId"),Title=d["title"],Status=V("status")??"todo",Priority=V("priority"),AssigneeUserId=Owner() }); break;
            case "document": db.Add(new WorkTaskAttachment { Id=id,OrganizationId=org,WorkTaskId=G("taskId"),InternalFileId=G("fileId"),Description=V("description") }); break;
            case "history": db.Add(new WorkTaskComment { Id=id,OrganizationId=org,WorkTaskId=G("taskId"),AuthorUserId=user.UserId,Body=d["body"] }); break;
        }
    }
    private Task<string?> Fingerprint(Guid org, string kind, Guid id, CancellationToken ct) =>
        db.Database.SqlQueryRaw<string>($"SELECT md5(to_jsonb(t)::text) AS \"Value\" FROM hub_management.{Tables[kind]} t WHERE t.\"OrganizationId\"=@org AND t.\"Id\"=@id",
            new NpgsqlParameter("org",org),new NpgsqlParameter("id",id)).SingleOrDefaultAsync(ct)!;

    [HttpPost("preview")]
    public async Task<IActionResult> Preview(Guid org, WorkImportPreview input, CancellationToken ct)
    {
        if (!await Allowed(org,ct)) return StatusCode(403);
        if (input.Source is not ("kommo" or "clickup") || !Tables.ContainsKey(input.EntityType) ||
            input.Mapping is null || !input.Mapping.ContainsKey("externalId") || input.Csv is null || input.Csv.Length>1_000_000) return BadRequest();
        var rows = new List<Dictionary<string,string>>();
        try
        {
            using var parser = new TextFieldParser(new StringReader(input.Csv.TrimStart('\uFEFF')));
            parser.SetDelimiters(","); parser.HasFieldsEnclosedInQuotes=true;
            var headers = parser.ReadFields();
            if (headers is null || headers.Distinct().Count()!=headers.Length || input.Mapping.Values.Any(v=>!headers.Contains(v))) return BadRequest();
            while (!parser.EndOfData)
            {
                var fields=parser.ReadFields();
                if (fields is null) continue;
                if (rows.Count>=1000 || fields.Length!=headers.Length) return BadRequest();
                rows.Add(input.Mapping.ToDictionary(p=>p.Key,p=>fields[Array.IndexOf(headers,p.Value)].Trim()));
            }
        }
        catch (MalformedLineException) { return BadRequest(); }
        if (rows.Count==0) return BadRequest();
        var batch=Guid.NewGuid();
        var mapping=JsonSerializer.Serialize(input.Mapping,Json);
        await db.Database.ExecuteSqlInterpolatedAsync($"""
          INSERT INTO hub_management.work_import_batches(id,organization_id,source,entity_type,mapping,status,actor_id)
          VALUES ({batch},{org},{input.Source},{input.EntityType},CAST({mapping} AS jsonb),'preview',{user.UserId})
          """,ct);
        var seen=new HashSet<string>(StringComparer.Ordinal);
        var result=new List<ImportRow>();
        for (var i=0;i<rows.Count;i++)
        {
            var d=rows[i]; var external=d.GetValueOrDefault("externalId");
            var duplicate=!string.IsNullOrWhiteSpace(external) && (!seen.Add(external) || await Exists(org,input.Source,input.EntityType,external,ct));
            var error=duplicate ? "Referência externa duplicada." : await Validate(org,input.EntityType,d,ct);
            var status=duplicate ? "duplicate" : error is null ? "valid" : "invalid";
            var json=JsonSerializer.Serialize(d,Json);
            await db.Database.ExecuteSqlInterpolatedAsync($"""
              INSERT INTO hub_management.work_import_rows(id,organization_id,batch_id,row_number,external_id,data,status,error)
              VALUES ({Guid.NewGuid()},{org},{batch},{i+2},CAST({external} AS text),CAST({json} AS jsonb),{status},CAST({error} AS text))
              """,ct);
            result.Add(new ImportRow(i+2,external,json,status,error,null));
        }
        return Ok(new { id=batch, rows=result, valid=result.Count(r=>r.Status=="valid"),
            invalid=result.Count(r=>r.Status=="invalid"), duplicates=result.Count(r=>r.Status=="duplicate") });
    }
    private Task<List<ImportRow>> Rows(Guid org, Guid batch, CancellationToken ct) =>
        db.Database.SqlQuery<ImportRow>($"""
          SELECT row_number AS "Number",external_id AS "ExternalId",data::text AS "Data",status AS "Status",
            error AS "Error",local_id AS "LocalId" FROM hub_management.work_import_rows
          WHERE organization_id={org} AND batch_id={batch} ORDER BY row_number
          """).ToListAsync(ct);
    private async Task<ImportBatch?> Batch(Guid org, Guid id, CancellationToken ct) =>
        (await db.Database.SqlQuery<ImportBatch>($"""
          SELECT id AS "Id",source AS "Source",entity_type AS "EntityType",status AS "Status"
          FROM hub_management.work_import_batches WHERE organization_id={org} AND id={id}
          """).ToListAsync(ct)).SingleOrDefault();

    [HttpGet]
    public async Task<IActionResult> List(Guid org, CancellationToken ct)
    {
        if (!await Allowed(org,ct)) return StatusCode(403);
        var batches=await db.Database.SqlQuery<ImportBatch>($"""
          SELECT id AS "Id",source AS "Source",entity_type AS "EntityType",status AS "Status"
          FROM hub_management.work_import_batches WHERE organization_id={org} ORDER BY created_at DESC LIMIT 100
          """).ToListAsync(ct);
        var transitions=await db.Database.SqlQuery<TransitionView>($"""
          SELECT id AS "Id",source AS "Source",entity_type AS "EntityType",source_of_truth AS "SourceOfTruth",
            acceptance AS "Acceptance",rollback_evidence AS "RollbackEvidence",batch_id AS "BatchId"
          FROM hub_management.work_transition WHERE organization_id={org} ORDER BY created_at DESC
          """).ToListAsync(ct);
        return Ok(new { batches, transitions });
    }
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Detail(Guid org, Guid id, CancellationToken ct)
    {
        if (!await Allowed(org,ct)) return StatusCode(403);
        var batch=await Batch(org,id,ct);
        if(batch is null) return NotFound();
        var rows=await Rows(org,id,ct);
        var references=await db.Database.SqlQuery<int>($"""
          SELECT count(*)::int AS "Value" FROM hub_management.work_external_refs
          WHERE organization_id={org} AND batch_id={id} AND reverted_at IS NULL
          """).SingleAsync(ct);
        return Ok(new { batch, rows, reconciliation=new { source=rows.Count,
          valid=rows.Count(r=>r.Status=="valid"), invalid=rows.Count(r=>r.Status=="invalid"),
          duplicates=rows.Count(r=>r.Status=="duplicate"), applied=rows.Count(r=>r.Status=="applied"),
          reverted=rows.Count(r=>r.Status=="reverted"), activeReferences=references } });
    }
    [HttpPost("{id:guid}/apply")]
    public async Task<IActionResult> Apply(Guid org, Guid id, ConfirmWork confirmed, CancellationToken ct)
    {
        if (!await Allowed(org,ct)) return StatusCode(403);
        if (!confirmed.Confirmed) return BadRequest();
        await Lock(org,ct);
        var batch=await Batch(org,id,ct);
        if (batch is null) return NotFound();
        if (batch.Status!="preview") return Conflict();
        var rows=(await Rows(org,id,ct)).Where(r=>r.Status=="valid").ToList();
        if (rows.Count==0) return Conflict();
        foreach(var row in rows)
        {
            var d=JsonSerializer.Deserialize<Dictionary<string,string>>(row.Data,Json)!;
            if (await Exists(org,batch.Source,batch.EntityType,row.ExternalId!,ct) ||
                await Validate(org,batch.EntityType,d,ct) is not null) return Conflict("Dados mudaram. Gere uma nova prévia.");
        }
        foreach(var row in rows)
        {
            var local=Guid.NewGuid();
            Add(org,batch.EntityType,local,JsonSerializer.Deserialize<Dictionary<string,string>>(row.Data,Json)!);
            await db.SaveChangesAsync(ct);
            var fingerprint=await Fingerprint(org,batch.EntityType,local,ct) ?? throw new InvalidOperationException("Registro não encontrado.");
            await db.Database.ExecuteSqlInterpolatedAsync($"""
              INSERT INTO hub_management.work_external_refs(id,organization_id,batch_id,source,entity_type,external_id,local_id,fingerprint)
              VALUES ({Guid.NewGuid()},{org},{id},{batch.Source},{batch.EntityType},{row.ExternalId},{local},{fingerprint})
              """,ct);
            await db.Database.ExecuteSqlInterpolatedAsync($"""
              UPDATE hub_management.work_import_rows SET status='applied',local_id={local}
              WHERE organization_id={org} AND batch_id={id} AND row_number={row.Number}
              """,ct);
        }
        await db.Database.ExecuteSqlInterpolatedAsync($"""
          UPDATE hub_management.work_import_batches SET status='applied',approved_by={user.UserId},applied_at=now()
          WHERE organization_id={org} AND id={id}
          """,ct);
        await work.Event(org,user.UserId,id,"import.applied",ct);
        return Ok(new { applied=rows.Count });
    }
    private async Task<string?> Reverse(Guid org, ImportBatch batch, bool dryRun, CancellationToken ct, bool keepDeletes = false)
    {
        var refs=await db.Database.SqlQuery<ImportReference>($"""
          SELECT local_id AS "LocalId",fingerprint AS "Fingerprint" FROM hub_management.work_external_refs
          WHERE organization_id={org} AND batch_id={batch.Id} AND reverted_at IS NULL
          """).ToListAsync(ct);
        if (refs.Count==0) return "Nenhuma referência ativa.";
        foreach(var r in refs)
            if (await Fingerprint(org,batch.EntityType,r.LocalId,ct)!=r.Fingerprint)
                return "Há registros alterados após a importação. Revise-os manualmente.";
        var tx=db.Database.CurrentTransaction!;
        await tx.CreateSavepointAsync("reverse_work",ct);
        try
        {
            foreach(var r in refs)
            {
                var count=await db.Database.ExecuteSqlRawAsync($"DELETE FROM hub_management.{Tables[batch.EntityType]} t WHERE t.\"OrganizationId\"=@org AND t.\"Id\"=@id AND md5(to_jsonb(t)::text)=@fingerprint",
                    new object[]{new NpgsqlParameter("org",org),new NpgsqlParameter("id",r.LocalId),new NpgsqlParameter("fingerprint",r.Fingerprint)},ct);
                if(count!=1) { await tx.RollbackToSavepointAsync("reverse_work",ct); return "Registro protegido ou indisponível."; }
            }
        }
        catch(PostgresException e) when(e.SqlState=="23503")
        {
            await tx.RollbackToSavepointAsync("reverse_work",ct);
            return "Existem registros dependentes. Preserve a origem e revise os vínculos.";
        }
        if(dryRun && !keepDeletes) await tx.RollbackToSavepointAsync("reverse_work",ct);
        if(!dryRun)
        {
            await db.Database.ExecuteSqlInterpolatedAsync($"UPDATE hub_management.work_external_refs SET reverted_at=now() WHERE organization_id={org} AND batch_id={batch.Id}",ct);
            await db.Database.ExecuteSqlInterpolatedAsync($"UPDATE hub_management.work_import_rows SET status='reverted' WHERE organization_id={org} AND batch_id={batch.Id} AND status='applied'",ct);
            await db.Database.ExecuteSqlInterpolatedAsync($"UPDATE hub_management.work_import_batches SET status='reverted',reverted_at=now() WHERE organization_id={org} AND id={batch.Id}",ct);
            await work.Event(org,user.UserId,batch.Id,"import.reverted",ct);
        }
        await tx.ReleaseSavepointAsync("reverse_work",ct);
        return null;
    }
    [HttpPost("{id:guid}/reverse")]
    public async Task<IActionResult> ReverseBatch(Guid org, Guid id, ConfirmWork confirmed, CancellationToken ct)
    {
        if (!await Allowed(org,ct)) return StatusCode(403);
        if (!confirmed.Confirmed) return BadRequest();
        await Lock(org,ct);
        var batch=await Batch(org,id,ct);
        if(batch is null) return NotFound();
        if(batch.Status!="applied") return Conflict();
        var error=await Reverse(org,batch,false,ct);
        return error is null ? NoContent() : Conflict(error);
    }
    [HttpPost("{id:guid}/transition")]
    public async Task<IActionResult> Transition(Guid org, Guid id, TransitionInput input, CancellationToken ct)
    {
        if (!await Allowed(org,ct)) return StatusCode(403);
        if(!input.Confirmed || input.SourceOfTruth is not ("source" or "hub") || string.IsNullOrWhiteSpace(input.Acceptance) || input.Acceptance.Length>4000) return BadRequest();
        await Lock(org,ct);
        var batch=await Batch(org,id,ct);
        if(batch is null) return NotFound();
        if(batch.Status!="applied") return Conflict();
        var ids=(input.BatchIds ?? []).Append(id).Distinct().ToArray();
        if(ids.Length>100) return BadRequest();
        var tested=new List<object>();
        var batches=new List<ImportBatch>();
        foreach(var batchId in ids)
        {
            var candidate=await Batch(org,batchId,ct);
            if(candidate is null || candidate.Status!="applied") return Conflict("Lote indisponível.");
            batches.Add(candidate);
        }
        if(input.SourceOfTruth=="hub" && Tables.Keys.Any(k=>!batches.Any(b=>b.EntityType==k)))
            return Conflict("Selecione lotes aplicados para clientes, contatos, oportunidades, tarefas, documentos e histórico.");
        var order=new[] { "history","document","task","opportunity","contact","client" };
        var tx=db.Database.CurrentTransaction!;
        await tx.CreateSavepointAsync("transition_test",ct);
        string? failure=null;
        try
        {
            foreach(var candidate in batches.OrderBy(b=>Array.IndexOf(order,b.EntityType)))
            {
                failure=await Reverse(org,candidate,true,ct,true);
                tested.Add(new { batchId=candidate.Id, candidate.Source, candidate.EntityType,
                    result=failure ?? "Reversão transacional testada e desfeita." });
                if(failure is not null) break;
            }
        }
        finally
        {
            await tx.RollbackToSavepointAsync("transition_test",ct);
            await tx.ReleaseSavepointAsync("transition_test",ct);
        }
        if(failure is not null && input.SourceOfTruth=="hub") return Conflict(failure);
        var evidence=JsonSerializer.Serialize(tested,Json);
        await db.Database.ExecuteSqlInterpolatedAsync($"""
          INSERT INTO hub_management.work_transition(id,organization_id,source,entity_type,source_of_truth,acceptance,rollback_evidence,batch_id,actor_id,tested_batches)
          VALUES ({Guid.NewGuid()},{org},{batch.Source},{batch.EntityType},{input.SourceOfTruth},{input.Acceptance},{evidence},{id},{user.UserId},CAST({evidence} AS jsonb))
          """,ct);
        await work.Event(org,user.UserId,id,"transition.recorded",ct);
        return Ok(new { evidence });
    }
}

public sealed record WorkImportPreview(string Source,string EntityType,Dictionary<string,string> Mapping,string Csv);
public sealed record ImportRow(int Number,string? ExternalId,string Data,string Status,string? Error,Guid? LocalId);
public sealed record ImportBatch(Guid Id,string Source,string EntityType,string Status);
public sealed record ImportReference(Guid LocalId,string Fingerprint);
public sealed record ConfirmWork(bool Confirmed);
public sealed record TransitionInput(string SourceOfTruth,string Acceptance,bool Confirmed,Guid[]? BatchIds);
public sealed record TransitionView(Guid Id,string Source,string EntityType,string SourceOfTruth,string Acceptance,string RollbackEvidence,Guid BatchId);
