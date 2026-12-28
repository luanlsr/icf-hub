import { useCallback, useEffect, useState, type FormEvent } from 'react';
import { AccessApiError, workIntelligenceRequest, workOperationsRequest } from '@/lib/access-api';

type Row = { id: string; [key: string]: unknown };
type Config = { baseUrl: string };
type Options = { diagnostics: Row[]; dimensions: Row[]; goals: Row[]; plans: Row[]; metrics: Row[] };
type Blueprint = { id: string; name: string; version: number; definition: { title: string; tasks: { title: string; priority?: string }[] } };
type Automation = { blueprints: Blueprint[]; schedules: Row[]; rules: Row[]; runs: Row[]; occurrences: Row[] };
type Imports = { batches: (Row & { source: string; entityType: string; status: string })[]; transitions: Row[] };
type ImportDetail = { batch: Row; rows: { number: number; externalId: string; status: string; error?: string }[];
  reconciliation: Record<string,number> };
type Results = { tasks: { id:string; title:string; status:string }[]; evidence:number;
  metrics: { id:string; value:number; periodStart:string; periodEnd:string; version:number; sourceLabel?:string }[];
  limitation:string };
const text = (r: Row) => String(r.title ?? r.name ?? r.id);
const val = (f: FormData, k: string) => String(f.get(k) ?? '').trim();
const optional = (f: FormData, k: string) => val(f,k) || null;
function Select({ name, label, rows, optional: opt = false }: { name: string; label: string; rows: Row[]; optional?: boolean }) {
  return <label>{label}<select name={name} required={!opt} defaultValue=""><option value="">Selecione</option>
    {rows.map(r => <option key={r.id} value={r.id}>{text(r)}</option>)}</select></label>;
}
function failure(e: unknown) {
  return e instanceof AccessApiError && e.status === 403 ? 'Permissão insuficiente.' :
    e instanceof AccessApiError && e.status === 409 ? 'Conflito. Revise os registros e suas dependências.' : 'Operação recusada. Revise os dados.';
}

export function WorkIntelligence({ config, tenant, project, tasks }: { config: Config; tenant: string; project: string; tasks: Row[] }) {
  const { baseUrl } = config;
  const call = useCallback(<T,>(path: string, body?: unknown) => workIntelligenceRequest<T>({ baseUrl },tenant,path,body),[baseUrl,tenant]);
  const [options,setOptions] = useState<Options | null>(null);
  const [links,setLinks] = useState<Row[]>([]);
  const [diagnostic,setDiagnostic] = useState('');
  const [result,setResult] = useState<Results | null>(null);
  const [message,setMessage] = useState('');
  const [revision,setRevision] = useState(0);
  useEffect(() => {
    let live=true;
    Promise.all([call<Options>('options'),call<Row[]>('links')]).then(([o,l]) => { if(live) { setOptions(o); setLinks(l); } })
      .catch((e: unknown) => { if(live) setMessage(failure(e)); });
    return () => { live=false; };
  },[call,revision]);
  async function run(fn: () => Promise<unknown>) {
    try { await fn(); setMessage('Registro atualizado.'); setRevision(n=>n+1); }
    catch(e) { setMessage(failure(e)); }
  }
  function link(e: FormEvent<HTMLFormElement>) {
    e.preventDefault(); const f=new FormData(e.currentTarget);
    void run(() => call('links',{ projectId:project, taskId:optional(f,'task'), diagnosticId:diagnostic,
      dimensionId:optional(f,'dimension'),goalId:optional(f,'goal'),planId:optional(f,'plan'),metricId:optional(f,'metric') }));
  }
  function results(e: FormEvent<HTMLFormElement>) {
    e.preventDefault(); const f=new FormData(e.currentTarget);
    void run(async () => setResult(await call<Results>('results?'+new URLSearchParams({
      linkId:val(f,'link'), start:val(f,'start'), end:val(f,'end')
    }))));
  }
  const diag=options?.diagnostics.find(d=>d.id===diagnostic);
  const template=diag?.template as { methodologyVersionId?: string } | undefined;
  const active=links.filter(l=>l.projectId===project && !l.revokedAt);
  return <details><summary>Inteligência ICF da execução</summary>
    {message && <p role="status">{message}</p>}
    {options && <form className="data-form" onSubmit={link}>
      <Select name="task" label="Tarefa do projeto" rows={tasks.filter(t=>t.projectId===project)} optional />
      <label>Diagnóstico concluído<select value={diagnostic} onChange={e=>setDiagnostic(e.target.value)} required>
        <option value="">Selecione</option>{options.diagnostics.map(d=><option key={d.id} value={d.id}>{String(d.periodStart)} · {d.id}</option>)}
      </select></label>
      <Select name="dimension" label="Dimensão" optional rows={options.dimensions.filter(d=>d.methodologyVersionId===template?.methodologyVersionId)} />
      <Select name="goal" label="Meta" optional rows={options.goals.filter(d=>d.diagnosticId===diagnostic)} />
      <Select name="plan" label="Plano" optional rows={options.plans.filter(d=>d.diagnosticId===diagnostic)} />
      <Select name="metric" label="Indicador" optional rows={options.metrics} />
      <button>Vincular ao projeto</button><p>O vínculo permanece interno.</p>
    </form>}
    {links.filter(l=>l.projectId===project).map(l=><p key={l.id}>Diagnóstico {String(l.diagnosticId)} · versão {String(l.templateVersion)} · {l.revokedAt ? 'Revogado' :
      <button type="button" onClick={()=>void run(()=>call('links/'+l.id+'/revoke',{}))}>Revogar vínculo</button>}</p>)}
    <form className="data-form" onSubmit={results}><Select name="link" label="Vínculo ativo" rows={active} />
      <label>De<input name="start" type="date" required /></label><label>Até<input name="end" type="date" required /></label>
      <button>Consultar execução e indicadores</button></form>
    {result && <section><h4>Execução</h4><p>{result.evidence} evidências anexadas.</p>
      {result.tasks.length ? result.tasks.map(t=><p key={t.id}>{t.title} · {t.status}</p>) : <p>Sem tarefas no vínculo.</p>}
      <h4>Indicadores no período</h4>
      {result.metrics.length ? result.metrics.map(m=><p key={m.id}>{m.periodStart} a {m.periodEnd} · {m.value} ·
        {m.sourceLabel ?? 'Origem não informada'} · versão {m.version}</p>) : <p>Sem observações no período selecionado.</p>}
      <p>{result.limitation}</p></section>}
  </details>;
}

export function WorkOperations({ config, org, accounts }: { config: Config; org: string; accounts: Row[] }) {
  const { baseUrl }=config;
  const auto=useCallback(<T,>(path='',body?:unknown)=>workOperationsRequest<T>({baseUrl},org,'work-automation',path,body),[baseUrl,org]);
  const imp=useCallback(<T,>(path='',body?:unknown)=>workOperationsRequest<T>({baseUrl},org,'work-imports',path,body),[baseUrl,org]);
  const [automation,setAutomation]=useState<Automation | null>(null);
  const [imports,setImports]=useState<Imports | null>(null);
  const [detail,setDetail]=useState<ImportDetail | null>(null);
  const [blueprint,setBlueprint]=useState('');
  const [message,setMessage]=useState('');
  const [rev,setRev]=useState(0);
  useEffect(()=>{
    let live=true;
    auto<Automation>().then(a=>{if(live)setAutomation(a);}).catch((e:unknown)=>{if(live)setMessage(failure(e));});
    imp<Imports>().then(a=>{if(live)setImports(a);}).catch(()=>{});
    return ()=>{live=false;};
  },[auto,imp,rev]);
  async function run(fn:()=>Promise<unknown>) {
    try { await fn(); setMessage('Operação registrada.'); setRev(n=>n+1); }
    catch(e) { setMessage(failure(e)); }
  }
  function form(e:FormEvent<HTMLFormElement>, fn:(f:FormData)=>Promise<unknown>) {
    e.preventDefault(); const f=new FormData(e.currentTarget); void run(()=>fn(f));
  }
  const selected=automation?.blueprints.find(b=>b.id===blueprint);
  return <details><summary>Modelos, automações e migração</summary>
    {message && <p role="status">{message}</p>}
    <h3>Modelos e recorrências</h3>
    <form className="data-form" onSubmit={e=>form(e,async f=>{
      const tasks=val(f,'tasks').split('\n').map(title=>({title:title.trim()})).filter(t=>t.title);
      await auto('blueprints',{name:val(f,'name'),definition:{title:val(f,'title'),tasks}});
    })}>
      <label>Nome do modelo<input name="name" required /></label><label>Título do projeto<input name="title" required /></label>
      <label>Tarefas, uma por linha<textarea name="tasks" required /></label><button>Publicar versão</button>
    </form>
    <label>Prévia do modelo<select value={blueprint} onChange={e=>setBlueprint(e.target.value)}><option value="">Selecione</option>
      {automation?.blueprints.map(b=><option key={b.id} value={b.id}>{b.name} v{b.version}</option>)}</select></label>
    {selected && <><p>{selected.definition.title} · responsável inicial de cada tarefa será o executor.</p>
      <ul>{selected.definition.tasks.map((t,i)=><li key={i}>{t.title} · {t.priority ?? 'Sem prioridade'}</li>)}</ul>
      <form className="data-form" onSubmit={e=>form(e,f=>auto('instantiate',{blueprintId:blueprint,accountId:val(f,'account'),confirmed:f.has('confirmed')}))}>
        <Select name="account" label="Cliente" rows={accounts} /><label><input name="confirmed" type="checkbox" required />Confirmo a prévia</label>
        <button>Criar projeto</button></form>
      <form className="data-form" onSubmit={e=>form(e,f=>auto('schedules',{blueprintId:blueprint,accountId:val(f,'account'),
        timezone:val(f,'zone'),localTime:val(f,'time')+':00',startDate:val(f,'start'),endDate:optional(f,'end')}))}>
        <Select name="account" label="Cliente da recorrência diária" rows={accounts} />
        <label>Fuso IANA<input name="zone" defaultValue="America/Sao_Paulo" required /></label>
        <label>Horário<input name="time" type="time" required /></label><label>Início<input name="start" type="date" required /></label>
        <label>Fim opcional<input name="end" type="date" /></label><button>Agendar prévia</button></form></>}
    {automation?.schedules.map(s=><p key={s.id}>Recorrência · {String(s.timezone)} · {String(s.nextDate)} · {String(s.status)} ·
      {s.status!=='finished' && <button onClick={()=>void run(()=>auto('schedules/'+s.id+'/status',{status:s.status==='active'?'paused':'active'}))}>
        {s.status==='active'?'Pausar':'Retomar'}</button>}</p>)}
    <h3>Regras de conclusão</h3>
    <form className="data-form" onSubmit={e=>form(e,f=>auto('rules',{name:val(f,'name'),priority:optional(f,'priority'),title:val(f,'title')}))}>
      <label>Nome<input name="name" required /></label><label>Prioridade<select name="priority"><option value="">Todas</option>
        {['low','normal','high'].map(p=><option key={p}>{p}</option>)}</select></label>
      <label>Título da tarefa interna criada<input name="title" required /></label><button>Criar rascunho</button></form>
    {automation?.rules.map(r=><p key={r.id}>{text(r)} v{String(r.version)} · {String(r.status)} ·
      <button onClick={()=>{ if(window.confirm('Confirmar alteração desta regra?')) void run(()=>auto('rules/'+r.id+'/status',
        {status:r.status==='active'?'disabled':'active',confirmed:true})); }}>{r.status==='active'?'Desativar':'Aprovar'}</button></p>)}
    <details><summary>Execuções e ocorrências</summary><pre>{JSON.stringify({runs:automation?.runs,occurrences:automation?.occurrences},null,2)}</pre></details>
    <h3>Importação controlada</h3>
    <form className="data-form" onSubmit={e=>form(e,async f=>{
      const file=f.get('file'); if(!(file instanceof File) || file.size>1000000) throw new Error();
      const mapping=JSON.parse(val(f,'mapping')) as Record<string,string>;
      const d=await imp<{id:string}>('preview',{source:val(f,'source'),entityType:val(f,'kind'),mapping,csv:await file.text()});
      setDetail(await imp<ImportDetail>(d.id));
    })}>
      <label>Origem<select name="source"><option>kommo</option><option>clickup</option></select></label>
      <label>Entidade<select name="kind">{['client','contact','opportunity','task','document','history'].map(k=><option key={k}>{k}</option>)}</select></label>
      <label>CSV com cabeçalho<input name="file" type="file" accept=".csv,text/csv" required /></label>
      <label>Mapeamento JSON de campo para coluna<input name="mapping" defaultValue={'{"externalId":"id","name":"nome"}'} required /></label>
      <p>Campos adicionais conforme entidade: clientId, companyId, pipelineId, stageId, title, projectId, status, priority, ownerId, taskId, fileId, body.</p>
      <button>Gerar prévia</button></form>
    {imports?.batches.map(b=><p key={b.id}>{b.source} · {b.entityType} · {b.status} ·
      <button onClick={()=>void run(async()=>setDetail(await imp<ImportDetail>(b.id)))}>Consultar lote</button></p>)}
    {detail && <div><h4>Lote {detail.batch.id}</h4>
      <p>Origem {detail.reconciliation.source} · válidos {detail.reconciliation.valid} · inválidos {detail.reconciliation.invalid} ·
        duplicados {detail.reconciliation.duplicates} · aplicados {detail.reconciliation.applied} ·
        referências ativas {detail.reconciliation.activeReferences}</p>
      {detail.rows.map(r=><p key={r.number}>{r.number} · {r.externalId} · {r.status} · {r.error}</p>)}
      {detail.batch.status==='preview' && <button onClick={()=>{if(window.confirm('Aplicar somente as linhas válidas?')) void run(async()=>{
        await imp(detail.batch.id+'/apply',{confirmed:true}); setDetail(await imp<ImportDetail>(detail.batch.id)); });}}>Aplicar válidos</button>}
      {detail.batch.status==='applied' && <><button onClick={()=>{if(window.confirm('Reverter este lote?')) void run(async()=>{
        await imp(detail.batch.id+'/reverse',{confirmed:true}); setDetail(await imp<ImportDetail>(detail.batch.id)); });}}>Reverter lote</button>
        <form className="data-form" onSubmit={e=>form(e,f=>imp(detail.batch.id+'/transition',{sourceOfTruth:val(f,'truth'),
          acceptance:val(f,'acceptance'),confirmed:f.has('confirmed'),batchIds:f.getAll('batches').map(String)}))}>
          <label>Fonte de verdade<select name="truth"><option value="source">Origem</option><option value="hub">Hub</option></select></label>
          <label>Lotes adicionais para testar a transição<select name="batches" multiple>
            {imports?.batches.filter(b=>b.status==='applied' && b.id!==detail.batch.id).map(b=>
              <option key={b.id} value={b.id}>{b.source} · {b.entityType} · {b.id}</option>)}
          </select></label>
          <p>Para assumir o Hub, selecione lotes que cubram as seis entidades e tenham retorno testável.</p>
          <label>Aceite da equipe<textarea name="acceptance" required /></label>
          <label><input type="checkbox" name="confirmed" required />Confirmo o aceite registrado</label><button>Testar retorno e registrar decisão</button>
        </form></>}
    </div>}
    <details><summary>Decisões de transição</summary><pre>{JSON.stringify(imports?.transitions,null,2)}</pre></details>
  </details>;
}
