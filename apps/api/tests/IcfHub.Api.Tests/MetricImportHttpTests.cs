using System.Net;
using System.Net.Http.Json;
using IcfHub.Api.Controllers;
using Microsoft.EntityFrameworkCore;

namespace IcfHub.Api.Tests;

public sealed partial class IdentityHttpTests
{
    [PostgresFact]
    public async Task Excel_staging_preserves_file_origin_and_uses_the_existing_queue()
    {
        using var factory = Factory();
        using var owner = Client(factory);
        await SignInWorkspaceAccount(factory, owner);
        var (_, path) = await BootstrapWorkspace(owner);
        static string Row(int number, params string[] values) => $"<row r=\"{number}\">" +
            string.Concat(values.Select((value, index) => $"<c r=\"{(char)('A' + index)}{number}\" t=\"inlineStr\"><is><t>{System.Security.SecurityElement.Escape(value)}</t></is></c>")) + "</row>";
        var workbook = MetricWorkbookTests.Workbook(Row(1, "name", "dimension", "measureUnit", "unitId", "value", "periodStart", "periodEnd", "source")
            + Row(2, "Pedidos", "Comercial", "pedidos", "", "12", "2026-01-01", "2026-01-31", "Planilha fictícia"));
        var request = new StageMetricWorkbook("dados.xlsx", Convert.ToBase64String(workbook), null);
        using var staged = await Post(owner, path + "/metric-imports/excel", request);
        staged.EnsureSuccessStatusCode();
        var queued = (await staged.Content.ReadFromJsonAsync<ImportPreview>())!;
        Assert.Contains(queued.Status, new[] { "queued", "running" });
        var preview = await WaitForValidation(owner, path, queued.Id);
        Assert.Equal("dados.xlsx", preview.FileName);
        Assert.Equal("valid", Assert.Single(preview.Rows).Status);
        using var repeat = await Post(owner, path + "/metric-imports/excel", request);
        repeat.EnsureSuccessStatusCode();
        Assert.Equal(preview.Id, (await repeat.Content.ReadFromJsonAsync<ImportPreview>())!.Id);
        using var confirm = await Post(owner, path + "/metric-imports/" + preview.Id + "/confirm", new { });
        confirm.EnsureSuccessStatusCode();
        Assert.Equal("confirmed", (await WaitForImport(owner, path, preview.Id)).Status);
        var metric = Assert.Single((await owner.GetFromJsonAsync<List<MetricResponse>>(path + "/metrics"))!);
        Assert.Equal(12, metric.Value);
        var provenance = (await owner.GetFromJsonAsync<MetricProvenance>(path + "/metrics/" + metric.Id + "/provenance"))!;
        Assert.Equal(preview.Id, provenance.ImportBatchId);
        Assert.Equal(2, provenance.RowNumber);
        Assert.Equal("dados.xlsx", provenance.FileName);
        Assert.Equal(Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(workbook)), provenance.FileSha256);
    }

    [PostgresFact]
    public async Task Csv_preview_preserves_rejected_rows_versions_and_tenant_boundaries()
    {
        using var factory = Factory();
        using var owner = Client(factory);
        using var other = Client(factory);
        await SignInWorkspaceAccount(factory, owner);
        await SignInWorkspaceAccount(factory, other);
        var (_, path) = await BootstrapWorkspace(owner);
        var (_, otherPath) = await BootstrapWorkspace(other);
        const string header = "name,dimension,measureUnit,unitId,value,periodStart,periodEnd,source\n";
        const string good = "Pedidos,Comercial,pedidos,,10,2026-01-01,2026-01-31,Relatório fictício\n";
        const string bad = "Pedidos,Comercial,pedidos,,inválido,2026-01-01,2026-01-31,Relatório fictício\n";
        using var staged = await Post(owner, path + "/metric-imports", new StageMetricImport("teste.csv", header + good + bad, null));
        staged.EnsureSuccessStatusCode();
        var queued = (await staged.Content.ReadFromJsonAsync<ImportPreview>())!;
        var preview = await WaitForValidation(owner, path, queued.Id);
        Assert.Equal("partial", preview.Status);
        Assert.Equal("valid", preview.Rows[0].Status);
        Assert.Equal("rejected", preview.Rows[1].Status);
        Assert.Equal(3, preview.Rows[1].RowNumber);
        using var repeat = await Post(owner, path + "/metric-imports", new StageMetricImport("teste.csv", header + good + bad, null));
        repeat.EnsureSuccessStatusCode();
        Assert.Equal(preview.Id, (await repeat.Content.ReadFromJsonAsync<ImportPreview>())!.Id);
        using var corrected = await Post(owner, path + "/metric-imports", new StageMetricImport("corrigido.csv", header + good, preview.Id));
        corrected.EnsureSuccessStatusCode();
        var second = await WaitForValidation(owner, path, (await corrected.Content.ReadFromJsonAsync<ImportPreview>())!.Id);
        Assert.Equal(2, second.Version);
        Assert.Equal(preview.Id, second.PreviousBatchId);
        using var denied = await other.GetAsync(path + "/metric-imports/" + preview.Id);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        using var foreign = await other.GetAsync(otherPath + "/metric-imports/" + preview.Id);
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
        using var invalid = await Post(owner, path + "/metric-imports", new StageMetricImport("teste.csv", "x,y\n1,2", null));
        invalid.EnsureSuccessStatusCode();
        var invalidResult = await WaitForValidation(owner, path, (await invalid.Content.ReadFromJsonAsync<ImportPreview>())!.Id);
        Assert.Equal("failed", invalidResult.Status);
        Assert.Equal("invalid_file", invalidResult.Failure);
        using var invalidRetry = await Post(owner, path + "/metric-imports/" + invalidResult.Id + "/retry-validation", new { });
        Assert.Equal(HttpStatusCode.Conflict, invalidRetry.StatusCode);
        await using (var admin = DatabaseFixture.Admin())
        {
            var cleared = await admin.Database.SqlQuery<bool>($"""
                SELECT content IS NULL AS "Value" FROM hub_client.metric_import_payloads
                WHERE batch_id IN ({preview.Id}, {invalidResult.Id})
                """).ToListAsync();
            Assert.Equal(2, cleared.Count);
            Assert.All(cleared, value => Assert.True(value));
            await admin.Database.ExecuteSqlInterpolatedAsync($"""
                UPDATE hub_client.metric_import_payloads SET content = {System.Text.Encoding.UTF8.GetBytes(header + good)}
                WHERE batch_id = {invalidResult.Id}
                """);
            await admin.Database.ExecuteSqlInterpolatedAsync($"""
                UPDATE hub_client.metric_import_jobs SET failure = 'processing_error' WHERE batch_id = {invalidResult.Id}
                """);
        }
        using var retry = await Post(owner, path + "/metric-imports/" + invalidResult.Id + "/retry-validation", new { });
        retry.EnsureSuccessStatusCode();
        Assert.Equal("ready", (await WaitForValidation(owner, path, invalidResult.Id)).Status);
        Assert.Empty((await owner.GetFromJsonAsync<List<MetricResponse>>(path + "/metrics"))!);
        using var confirm = await Post(owner, path + "/metric-imports/" + preview.Id + "/confirm", new { });
        confirm.EnsureSuccessStatusCode();
        Assert.Equal("confirmed", (await WaitForImport(owner, path, preview.Id)).Status);
        using var repeatConfirm = await Post(owner, path + "/metric-imports/" + preview.Id + "/confirm", new { });
        repeatConfirm.EnsureSuccessStatusCode();
        using var correctedConfirm = await Post(owner, path + "/metric-imports/" + second.Id + "/confirm", new { });
        correctedConfirm.EnsureSuccessStatusCode();
        Assert.Equal("confirmed", (await WaitForImport(owner, path, second.Id)).Status);
        var summaries = (await owner.GetFromJsonAsync<List<ImportSummary>>(path + "/metric-imports"))!;
        Assert.Contains(summaries, item => item.Id == second.Id && item.Status == "confirmed");
        var metrics = (await owner.GetFromJsonAsync<List<MetricResponse>>(path + "/metrics"))!;
        Assert.Equal(10, Assert.Single(metrics).Value);
        using var conflictBatch = await Post(owner, path + "/metric-imports", new StageMetricImport("conflito.csv", header + good.Replace(",10,", ",20,"), null));
        conflictBatch.EnsureSuccessStatusCode();
        var conflictPreview = await WaitForValidation(owner, path, (await conflictBatch.Content.ReadFromJsonAsync<ImportPreview>())!.Id);
        using var conflict = await Post(owner, path + "/metric-imports/" + conflictPreview.Id + "/confirm", new { });
        conflict.EnsureSuccessStatusCode();
        var failed = await WaitForImport(owner, path, conflictPreview.Id);
        Assert.Equal("failed", failed.Status);
        Assert.StartsWith("value_conflict:", failed.Failure);
        Assert.Single((await owner.GetFromJsonAsync<List<MetricResponse>>(path + "/metrics"))!);
    }

    private static async Task<ImportPreview> WaitForValidation(HttpClient client, string path, Guid batchId)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(40));
        while (true)
        {
            var preview = (await client.GetFromJsonAsync<ImportPreview>(path + "/metric-imports/" + batchId, timeout.Token))!;
            if (preview.Status is "ready" or "partial" or "failed") return preview;
            await Task.Delay(200, timeout.Token);
        }
    }

    private static async Task<ImportPreview> WaitForImport(HttpClient client, string path, Guid batchId)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(40));
        while (true)
        {
            var preview = (await client.GetFromJsonAsync<ImportPreview>(path + "/metric-imports/" + batchId, timeout.Token))!;
            if (preview.Status is "confirmed" or "failed") return preview;
            await Task.Delay(200, timeout.Token);
        }
    }
}
