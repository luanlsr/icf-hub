import { useCallback, useEffect, useState, type FormEvent } from 'react';
import { AccessApiError, crmRequest, type AccessApiConfig } from '@/lib/access-api';

type Lead = { id: string; prospectCompanyId: string; company: string; source: string };
type Pipeline = { id: string; name: string };
type Stage = { id: string; pipelineId: string; name: string; closingState: string; position: number };
type Opportunity = { id: string; title: string; pipelineId: string; pipelineStageId: string; closedAt: string | null };
type Workspace = { pipelines: Pipeline[]; stages: Stage[]; retired: string[]; opportunities: Opportunity[];
  activities: { id: string; subject: string; dueAt: string | null; completedAt: string | null }[];
  proposals: { id: string; title: string; opportunityId: string }[];
  versions: { id: string; proposalId: string; version: number; amount: number; currency: string; documentId: string | null }[] };
type Capabilities = { roles: { id: string; name: string }[]; caps: { id: string; code: string }[];
  grants: { staffRoleId: string; staffCapabilityId: string }[] };
type Preview = { candidates: { id: string; name: string }[]; contracts: { id: string; clientAccountId: string; number: string }[];
  onboardings: { id: string; clientAccountId: string; contractId: string | null }[]; existing: unknown };
type Report = { leads: number | null; opportunities: number; won: number; leadToSale: { converted: number; total: number; rate: number | null } | null;
  groups: { currency: string; pipelineId: string; pipelineStageId: string; count: number; amount: number }[]; basis: string };

export function CommercialCrm({ config, org, canGovern, onSessionExpired }: {
  config: Pick<AccessApiConfig, 'baseUrl'>; org: string; canGovern: boolean; onSessionExpired: () => void;
}) {
  const { baseUrl } = config;
  const call = useCallback(<T,>(path: string, body?: unknown) => crmRequest<T>({ baseUrl }, org, path, body), [baseUrl, org]);
  const [workspace, setWorkspace] = useState<Workspace | null>(null);
  const [leads, setLeads] = useState<Lead[]>([]);
  const [caps, setCaps] = useState<Capabilities | null>(null);
  const [allowed, setAllowed] = useState<boolean | null>(null);
  const [message, setMessage] = useState('');
  const [revision, setRevision] = useState(0);
  const [search, setSearch] = useState('');
  const [page, setPage] = useState(1);
  const [report, setReport] = useState<Report | null>(null);
  const [preview, setPreview] = useState<{ id: string; data: Preview } | null>(null);
  const [fileId, setFileId] = useState('');
  const [linkToken, setLinkToken] = useState<{ id: string; token: string } | null>(null);
  useEffect(() => {
    let active = true;
    if (canGovern) void call<Capabilities>('capabilities').then(x => { if (active) setCaps(x); }).catch(() => {});
    void Promise.all([call<Workspace>('workspace'), call<Lead[]>(`leads?search=${encodeURIComponent(search)}&page=${page}`)])
      .then(([w, l]) => { if (active) { setWorkspace(w); setLeads(l); setAllowed(true); } })
      .catch((e: unknown) => { if (active) { if (e instanceof AccessApiError && e.status === 401) onSessionExpired(); else setAllowed(false); } });
    return () => { active = false; };
  }, [call, canGovern, onSessionExpired, revision, search, page]);
  async function act(operation: () => Promise<unknown>) {
    try { const result = await operation(); setMessage(result && typeof result === 'object' && 'possibleDuplicates' in result
      ? `Registro salvo. Possíveis duplicidades: ${JSON.stringify(result.possibleDuplicates)}` : 'Operação registrada.');
      setRevision(n => n + 1); }
    catch (e) { if (e instanceof AccessApiError && e.status === 401) onSessionExpired(); else setMessage('Operação recusada. Confira a capacidade e os dados informados.'); }
  }
  function submit(e: FormEvent<HTMLFormElement>, operation: (f: FormData) => Promise<unknown>) {
    e.preventDefault(); const fields = new FormData(e.currentTarget); void act(() => operation(fields));
  }
  const value = (f: FormData, key: string) => String(f.get(key) || '');
  const options = (items: { id: string; name: string }[]) => <><option value="">Selecione</option>{items.map(i => <option key={i.id} value={i.id}>{i.name}</option>)}</>;
  const opportunityOptions = () => <><option value="">Selecione</option>{workspace?.opportunities.map(o => <option key={o.id} value={o.id}>{o.title}</option>)}</>;
  const activeStages = workspace?.stages.filter(s => !workspace.retired.includes(s.id)) ?? [];
  async function upload(file: File) {
    if (file.size > 2097152 || !file.name.toLowerCase().endsWith('.pdf')) throw new Error('Arquivo inválido');
    const data = await new Promise<string>((resolve, reject) => {
      const reader = new FileReader(); reader.onload = () => resolve(String(reader.result).split(',')[1]);
      reader.onerror = reject; reader.readAsDataURL(file);
    });
    const result = await call<{ id: string }>('files', { fileName: file.name, content: data });
    setFileId(result.id);
  }
  return <section className="insight-panel account-card"><h2>CRM comercial interno</h2>
    {message && <p role="status">{message}</p>}
    {caps && <details><summary>Governança de capacidades</summary>{caps.roles.map(role => <div key={role.id}><h3>{role.name}</h3>
      {caps.caps.map(cap => { const enabled = caps.grants.some(g => g.staffRoleId === role.id && g.staffCapabilityId === cap.id);
        return <button key={cap.id} type="button" onClick={() => void act(() => call('capabilities', { roleId: role.id, capabilityId: cap.id, enabled: !enabled }))}>
          {cap.code} · {enabled ? 'Revogar' : 'Conceder'}</button>; })}</div>)}</details>}
    {allowed === false && <p>CRM exige capacidade comercial explícita no vínculo interno.</p>}
    {allowed && workspace && <>
      <h3>Leads e prospectos</h3>
      <label>Buscar empresa<input value={search} onChange={e => { setSearch(e.target.value); setPage(1); }} /></label>
      <ul>{leads.map(l => <li key={l.id}>{l.company} · {l.source}</li>)}</ul>
      <button disabled={page <= 1} onClick={() => setPage(p => p - 1)}>Anterior</button>
      <button disabled={leads.length < 25} onClick={() => setPage(p => p + 1)}>Próxima</button>
      <form className="data-form" onSubmit={e => submit(e, f => call('leads', { company: value(f,'company'), source: value(f,'source'), prospectId: value(f,'prospect') || null,
        contactName: value(f,'contact') || null, email: value(f,'email') || null }))}>
        <label>Empresa<input name="company" required maxLength={160}/></label><label>Origem<input name="source" required maxLength={160}/></label>
        <label>Reutilizar prospecto<select name="prospect"><option value="">Criar</option>{[...new Map(leads.map(l => [l.prospectCompanyId, l])).values()].map(l => <option key={l.prospectCompanyId} value={l.prospectCompanyId}>{l.company}</option>)}</select></label>
        <label>Contato<input name="contact" maxLength={160}/></label><label>E-mail<input name="email" type="email" maxLength={320}/></label><button>Cadastrar lead</button>
      </form>
      <h3>Funis</h3>
      <form className="data-form" onSubmit={e => submit(e, f => call('pipelines', { name: value(f,'name'),
        stages: value(f,'stages').split('\n').filter(Boolean).map(line => { const [name, closingState] = line.split('|'); return { name: name.trim(), closingState: closingState?.trim() }; }) }))}>
        <label>Nome<input name="name" required maxLength={160}/></label>
        <label>Etapas, uma por linha no formato Nome|open, won ou lost<textarea name="stages" required /></label><button>Criar funil</button>
      </form>
      {workspace.pipelines.map(p => <details key={p.id}><summary>{p.name}</summary>
        <form onSubmit={e => submit(e, f => call(`pipelines/${p.id}/order`, { stageIds: value(f,'order').split(',').map(s => s.trim()) }))}>
          <label>IDs na ordem desejada, separados por vírgula<input name="order" required defaultValue={activeStages.filter(s => s.pipelineId === p.id).map(s => s.id).join(', ')} /></label>
          <ul>{activeStages.filter(s => s.pipelineId === p.id).map(s => <li key={s.id}>{s.name} · {s.closingState} · {s.id}</li>)}</ul><button>Reordenar</button>
        </form>
        <form className="data-form" onSubmit={e => submit(e, f => call('pipelines/'+p.id+'/stages/'+value(f,'stage')+'/retire', {
          replacementId: value(f,'replacement') || null, confirmed: f.get('confirm') === 'on', reason: value(f,'reason') }))}>
          <label>Etapa a retirar<select name="stage" required>{options(activeStages.filter(s => s.pipelineId === p.id))}</select></label>
          <label>Substituta para negócios abertos<select name="replacement">{<option value="">Sem substituta</option>}{activeStages.filter(s => s.pipelineId === p.id && s.closingState === 'open').map(s => <option key={s.id} value={s.id}>{s.name}</option>)}</select></label>
          <label>Justificativa<input name="reason"/></label><label><input name="confirm" type="checkbox"/> Confirmo o mapeamento</label><button>Retirar etapa</button>
        </form></details>)}
      <h3>Oportunidade</h3>
      <form className="data-form" onSubmit={e => submit(e, f => call('opportunities', { title: value(f,'title'), leadId: value(f,'lead'),
        pipelineId: value(f,'pipeline'), stageId: value(f,'stage'), amount: Number(value(f,'amount')), currency: value(f,'currency'), expectedCloseOn: value(f,'date') }))}>
        <label>Título<input name="title" required/></label><label>Lead<select name="lead" required>{options(leads.map(l => ({ id: l.id, name: l.company })))}</select></label>
        <label>Funil<select name="pipeline" required>{options(workspace.pipelines)}</select></label>
        <label>Etapa aberta<select name="stage" required>{options(activeStages.filter(s => s.closingState === 'open'))}</select></label>
        <label>Valor<input name="amount" type="number" min="0" step="any" required/></label><label>Moeda<input name="currency" minLength={3} maxLength={3} required placeholder="BRL"/></label>
        <label>Previsão<input name="date" type="date" required/></label><button>Criar oportunidade</button>
      </form>
      {workspace.opportunities.map(o => <details key={o.id}><summary>{o.title} · {workspace.stages.find(s => s.id === o.pipelineStageId)?.name}</summary>
        {!o.closedAt && <form className="data-form" onSubmit={e => submit(e, f => call('opportunities/'+o.id+'/details', {
          amount: Number(value(f,'amount')), currency: value(f,'currency'), expectedCloseOn: value(f,'date'), expectedStageId: o.pipelineStageId }))}>
          <label>Valor atualizado<input type="number" min="0" step="any" name="amount" required/></label>
          <label>Moeda<input name="currency" minLength={3} maxLength={3} required/></label>
          <label>Previsão<input type="date" name="date" required/></label><button>Atualizar dados</button></form>}
        {!o.closedAt && <form className="data-form" onSubmit={e => submit(e, f => call(`opportunities/${o.id}/stage`, { stageId: value(f,'stage'), expectedStageId: o.pipelineStageId, reason: value(f,'reason') }))}>
          <label>Nova etapa<select name="stage" required>{options(activeStages.filter(s => s.pipelineId === o.pipelineId && s.id !== o.pipelineStageId))}</select></label>
          <label>Motivo<input name="reason"/></label><button>Mover</button></form>}
        <form className="data-form" onSubmit={e => submit(e, f => call(`opportunities/${o.id}/proposals`, { title: value(f,'title'), amount: Number(value(f,'amount')), currency: value(f,'currency'), terms: value(f,'terms'), documentId: fileId || null }))}>
          <label>Proposta<input name="title" required/></label><label>Valor<input name="amount" type="number" min="0" step="any" required/></label>
          <label>Moeda<input name="currency" minLength={3} maxLength={3} required/></label><label>Termos<textarea name="terms" maxLength={4000}/></label><button>Salvar proposta</button></form>
        <form className="data-form" onSubmit={e => submit(e, f => {
          const file = f.get('file'); return file instanceof File ? upload(file) : Promise.reject(new Error('Arquivo ausente'));
        })}><label>PDF da proposta, até 2 MB<input type="file" name="file" accept="application/pdf,.pdf" required/></label><button>Anexar PDF</button>
          {fileId && <><span>Arquivo {fileId}</span><button type="button" onClick={() => setFileId('')}>Remover seleção</button></>}</form>
        {workspace.proposals.filter(p => p.opportunityId === o.id).map(p => <div key={p.id}>{p.title}
          {workspace.versions.filter(v => v.proposalId === p.id).map(v => <p key={v.id}>v{v.version} · {v.amount} {v.currency}
            {v.documentId && <> · <a href={config.baseUrl+'/api/v1/management/organizations/'+org+'/crm/files/'+v.documentId}>Baixar PDF</a></>}</p>)}
          <form onSubmit={e => submit(e, f => call(`opportunities/${o.id}/proposals`, { proposalId: p.id, title: p.title, amount: Number(value(f,'amount')), currency: value(f,'currency'), terms: value(f,'terms'), documentId: fileId || null }))}>
            <input name="amount" type="number" min="0" step="any" required placeholder="Valor"/><input name="currency" minLength={3} maxLength={3} required placeholder="Moeda"/>
            <input name="terms" placeholder="Termos"/><button>Nova versão</button></form></div>)}
        {o.closedAt && workspace.stages.find(s => s.id === o.pipelineStageId)?.closingState === 'won' && <>
          <form className="data-form" onSubmit={e => submit(e, async f => {
            const result = await call<{ token: string }>('opportunities/'+o.id+'/link-invitation', { expiresAt: new Date(value(f,'expires')).toISOString(), tenantId: value(f,'tenantId') });
            setLinkToken({ id: o.id, token: result.token });
          })}>
            <label>ID do ambiente do cliente<input name="tenantId" required placeholder="UUID do ambiente"/></label>
            <label>Expiração do convite<input name="expires" type="datetime-local" required/></label><button>Gerar convite de vínculo</button>
          </form>
          {linkToken?.id === o.id && <p>Compartilhe o código com o administrador do cliente <input readOnly value={linkToken.token} />
            <button type="button" onClick={() => setLinkToken(null)}>Ocultar</button></p>}
          <button onClick={() => void act(async () => { const data = await call<Preview>('opportunities/'+o.id+'/conversion-preview'); setPreview({ id: o.id, data }); })}>Prévia da conversão</button>
          {preview?.id === o.id && <><pre>{JSON.stringify(preview.data, null, 2)}</pre>
          <form onSubmit={e => submit(e, f => call('opportunities/'+o.id+'/convert', { contractNumber: value(f,'number'),
            clientAccountId: value(f,'account') || null, contractId: value(f,'contract') || null, onboardingId: value(f,'onboarding') || null, confirmed: f.get('confirm') === 'on' }))}>
            <label>Cadastro interno<select name="account"><option value="">Criar</option>{preview.data.candidates.map(a => <option key={a.id} value={a.id}>{a.name}</option>)}</select></label>
            <label>Contrato<select name="contract"><option value="">Criar</option>{preview.data.contracts.map(c => <option key={c.id} value={c.id}>{c.number} · {c.clientAccountId}</option>)}</select></label>
            <label>Onboarding<select name="onboarding"><option value="">Criar</option>{preview.data.onboardings.map(b => <option key={b.id} value={b.id}>{b.id}</option>)}</select></label>
            <label>Número do novo contrato<input name="number"/></label><label><input name="confirm" type="checkbox" required/> Confirmo a conversão</label><button>Converter</button></form></>}</>}
      </details>)}
      <h3>Agenda comercial</h3>
      <form className="data-form" onSubmit={e => submit(e, f => call('activities', { opportunityId: value(f,'opportunity'), kind: value(f,'kind'),
        subject: value(f,'subject'), notes: value(f,'notes'), dueAt: new Date(value(f,'due')).toISOString() }))}>
        <label>Oportunidade<select name="opportunity" required>{opportunityOptions()}</select></label><label>Tipo<input name="kind" required/></label>
        <label>Assunto<input name="subject" required/></label><label>Contexto<input name="notes"/></label><label>Prazo<input name="due" type="datetime-local" required/></label><button>Agendar</button></form>
      <ul>{workspace.activities.map(a => <li key={a.id}>{a.subject} · {a.dueAt} {!a.completedAt &&
        <button onClick={() => void act(() => call(`activities/${a.id}/complete`, {}))}>Concluir</button>}</li>)}</ul>
      <form className="data-form" onSubmit={e => submit(e, async f => {
        const query = new URLSearchParams({ start: new Date(value(f,'start')).toISOString(), end: new Date(value(f,'end')).toISOString() });
        if (value(f,'pipeline')) query.set('pipeline', value(f,'pipeline'));
        if (value(f,'owner')) query.set('owner', value(f,'owner'));
        setReport(await call<Report>('report?'+query.toString()));
      })}>
        <label>Início<input type="date" name="start" required/></label><label>Fim exclusivo<input type="date" name="end" required/></label>
        <label>Funil<select name="pipeline"><option value="">Todos</option>{workspace.pipelines.map(p => <option key={p.id} value={p.id}>{p.name}</option>)}</select></label>
        <label>ID do responsável<input name="owner" placeholder="Todos"/></label><button>Consultar relatório</button></form>
      {report && <section><h3>Resultados comerciais</h3><p>{report.opportunities} oportunidades · {report.won} ganhas</p>
        {report.leadToSale && <p>Leads com venda · {report.leadToSale.converted} de {report.leadToSale.total} ·
          {report.leadToSale.rate === null ? ' Sem base' : ' '+(report.leadToSale.rate * 100).toLocaleString('pt-BR', { maximumFractionDigits: 2 })+'%'}</p>}
        <ul>{report.groups.map(g => <li key={g.pipelineId+g.pipelineStageId+g.currency}>
          {workspace.pipelines.find(p => p.id === g.pipelineId)?.name} · {workspace.stages.find(s => s.id === g.pipelineStageId)?.name} · {g.count} · {g.amount} {g.currency}</li>)}</ul>
        <p>{report.basis}</p></section>}
    </>}
  </section>;
}
