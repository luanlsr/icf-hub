import { useEffect, useState, type FormEvent } from 'react';
import { AccessApiError, portfolioGet, portfolioList, portfolioPost, type AssignmentHistory, type ConsultantCapacity,
  type ConsultativeNote, type ConsultativeContext, type ManagedSupport, type PortfolioConsultant, type PortfolioEntry, type PortfolioOverview,
  type SubscriptionRequest } from '@/lib/access-api';

type Config = { baseUrl: string };
export function PortfolioWorkspace({ config, canManage, canGovern, onSessionExpired }: { config: Config; canManage: boolean; canGovern: boolean; onSessionExpired: () => void }) {
  const [entries, setEntries] = useState<PortfolioEntry[] | null>(null);
  const [overviews, setOverviews] = useState<Record<string, PortfolioOverview>>({});
  const [selected, setSelected] = useState('');
  const [state, setState] = useState('all');
  const [evolution, setEvolution] = useState('all');
  const [pending, setPending] = useState('all');
  const [revision, setRevision] = useState(0);
  const [error, setError] = useState('');
  const { baseUrl } = config;
  useEffect(() => {
    let active = true;
    void portfolioList({ baseUrl }).then(async data => {
      if (!active) return;
      setEntries(data);
      const results = await Promise.allSettled(data.map(x => portfolioGet<PortfolioOverview>({ baseUrl }, x.tenantId, 'overview')));
      if (active) setOverviews(Object.fromEntries(results.flatMap(result =>
        result.status === 'fulfilled' ? [[result.value.tenantId, result.value]] : [])));
    }).catch((cause: unknown) => {
      if (!active) return;
      if (cause instanceof AccessApiError && cause.status === 401) onSessionExpired();
      else setError('Não foi possível consultar a carteira.');
    });
    return () => { active = false; };
  }, [baseUrl, onSessionExpired, revision]);
  const visible = entries?.filter(x => (state === 'all' || x.status === state) &&
    (evolution === 'all' || x.evolution === evolution) &&
    (pending === 'all' || (overviews[x.tenantId] && (pending === 'yes' ? overviews[x.tenantId].pendingSupport > 0 : overviews[x.tenantId].pendingSupport === 0))));
  return <section className="account-card"><h2>Carteira iLimit</h2>
    {error && <p role="alert">{error}</p>}
    {!entries && !error && <p>Consultando carteira…</p>}
    {entries && !entries.length && <p>Nenhuma empresa autorizada na carteira.</p>}
    {!!entries?.some(x => x.consultantId) && <section><h3>Carga por consultor</h3>
      {[...new Set(entries.map(x => x.consultantId).filter((id): id is string => !!id))].map(id => {
        const clients = entries.filter(x => x.consultantId === id);
        const summaries = clients.map(x => overviews[x.tenantId]);
        return <p key={id}>{clients[0].consultant ?? id} · {clients.length} empresas · {summaries.every(Boolean)
          ? `${summaries.reduce((n, s) => n + s.pendingSupport, 0)} apoios pendentes · ${summaries.reduce((n, s) => n + s.consultativeDeliveries, 0)} entregas registradas`
          : 'Resumo operacional incompleto'}</p>;
      })}
    </section>}
    <div className="data-form">
      <label>Estado<select value={state} onChange={e => setState(e.target.value)}><option value="all">Todos</option>
        {[...new Set(entries?.map(x => x.status))].map(x => <option key={x}>{x}</option>)}</select></label>
      <label>Evolução<select value={evolution} onChange={e => setEvolution(e.target.value)}><option value="all">Todas</option>
        <option value="changed">Avaliação alterada</option><option value="unchanged">Avaliação mantida</option>
        <option value="insufficient">Histórico insuficiente</option></select></label>
      <label>Pendências de apoio<select value={pending} onChange={e => setPending(e.target.value)}><option value="all">Todas</option>
        <option value="yes">Com pendências</option><option value="no">Sem pendências</option></select></label>
    </div>
    <ul>{visible?.map(x => <li key={x.tenantId}><strong>{x.name}</strong> · {x.status} · {x.consultant ?? 'Sem consultor'}
      <p>Saúde informada {x.assessment ?? 'Sem avaliação'} {x.assessedOn && '· ' + x.assessedOn} · {
        x.evolution === 'insufficient' ? 'Histórico insuficiente' : x.evolution === 'changed' ? 'Avaliação alterada' : 'Avaliação mantida'}</p>
      <p>{overviews[x.tenantId] ? `Apoios pendentes ${overviews[x.tenantId].pendingSupport} · Ações atrasadas ${overviews[x.tenantId].overdue}` : 'Resumo indisponível'}</p>
      {overviews[x.tenantId] && <p>{overviews[x.tenantId].connections.length
        ? overviews[x.tenantId].connections.map(c => `${c.provider} · ${c.status}`).join(' / ')
        : 'Sem integração registrada'} · {overviews[x.tenantId].diagnostics.length ? 'Diagnóstico disponível' : 'Dados de diagnóstico insuficientes'}</p>}
      <button type="button" onClick={() => setSelected(x.tenantId)}>Abrir acompanhamento</button></li>)}</ul>
      {selected && <PortfolioDetail key={selected} config={config} tenant={selected} overview={overviews[selected]} canManage={canManage} canGovern={canGovern}
      onSessionExpired={onSessionExpired} onChanged={() => setRevision(n => n + 1)} />}
    <button type="button" onClick={() => setRevision(n => n + 1)}>Atualizar carteira</button>
  </section>;
}

function PortfolioDetail({ config, tenant, overview, canManage, canGovern, onSessionExpired, onChanged }: {
  config: Config; tenant: string; overview?: PortfolioOverview; canManage: boolean; canGovern: boolean; onSessionExpired: () => void; onChanged: () => void;
}) {
  const [capacity, setCapacity] = useState<ConsultantCapacity[]>([]);
  const [consultants, setConsultants] = useState<PortfolioConsultant[]>([]);
  const [history, setHistory] = useState<AssignmentHistory[]>([]);
  const [support, setSupport] = useState<ManagedSupport[]>([]);
  const [notes, setNotes] = useState<ConsultativeNote[]>([]);
  const [context, setContext] = useState<ConsultativeContext | null>(null);
  const [requests, setRequests] = useState<SubscriptionRequest[]>([]);
  const [diagnostic, setDiagnostic] = useState('');
  const [revision, setRevision] = useState(0);
  const [message, setMessage] = useState('');
  const { baseUrl } = config;
  useEffect(() => {
    let active = true;
    const c = { baseUrl };
    void Promise.all([portfolioGet<ConsultantCapacity[]>(c, tenant, 'capacity'), portfolioGet<AssignmentHistory[]>(c, tenant, 'assignments'),
      portfolioGet<ManagedSupport[]>(c, tenant, 'support')]).then(([a, b, d]) => {
      if (active) { setCapacity(a); setHistory(b); setSupport(d); }
    }).catch((cause: unknown) => {
      if (!active) return;
      if (cause instanceof AccessApiError && cause.status === 401) onSessionExpired(); else setMessage('Falha ao consultar acompanhamento.');
    });
    void portfolioGet<PortfolioConsultant[]>(c, tenant, 'consultants').then(data => { if (active) setConsultants(data); }).catch(() => {});
    if (canGovern) void portfolioGet<SubscriptionRequest[]>(c, tenant, 'subscription/requests')
      .then(data => { if (active) setRequests(data); }).catch(() => { if (active) setMessage('Não foi possível consultar pedidos de plano.'); });
    return () => { active = false; };
  }, [baseUrl, tenant, revision, onSessionExpired, canGovern]);
  useEffect(() => {
    if (!diagnostic) return;
    let active = true;
    void portfolioGet<ConsultativeNote[]>({ baseUrl }, tenant, `diagnostics/${diagnostic}/notes`)
      .then(data => { if (active) setNotes(data); }).catch(() => { if (active) setMessage('Falha ao consultar comentários.'); });
    void portfolioGet<ConsultativeContext>({ baseUrl }, tenant, `diagnostics/${diagnostic}/context`)
      .then(data => { if (active) setContext(data); }).catch(() => { if (active) setMessage('Falha ao consultar diagnóstico.'); });
    return () => { active = false; };
  }, [baseUrl, tenant, diagnostic, revision]);
  async function save(path: string, input: unknown) {
    try { await portfolioPost(config, tenant, path, input); setMessage('Alteração registrada.'); setRevision(n => n + 1); onChanged(); }
    catch (cause) { if (cause instanceof AccessApiError && cause.status === 401) onSessionExpired();
      else setMessage('Não foi possível salvar. Confira a permissão e os dados.'); }
  }
  function submit(event: FormEvent<HTMLFormElement>, path: string, fields: (f: FormData) => unknown) {
    event.preventDefault(); const form = event.currentTarget;
    void save(path, fields(new FormData(form)));
  }
  return <section><h3>Acompanhamento</h3>{message && <p role="status">{message}</p>}
    {canGovern && <section><h4>Pedidos de plano e serviço</h4>
      {requests.length === 0 && <p>Nenhum pedido disponível.</p>}
      <ul>{requests.map(r => <li key={r.id}>{r.kind} · {r.status} · {r.details}
        {r.status === 'requested' && <><button type="button" onClick={() => void save('subscription/requests/' + r.id, { status: 'approved' })}>Aprovar</button>
          <button type="button" onClick={() => void save('subscription/requests/' + r.id, { status: 'rejected' })}>Recusar</button></>}</li>)}</ul>
    </section>}
    <p>Entregas consultivas registradas {overview?.consultativeDeliveries ?? 'indisponível'}</p>
    <h4>Capacidade declarada</h4><ul>{capacity.map(c => <li key={c.consultantId}>{c.name} · {c.assignedClients} empresas · limite {c.declaredLimit ?? 'não informado'}</li>)}</ul>
    {canManage && !!capacity.length && <form className="data-form" onSubmit={e => submit(e, 'capacity', f => ({
      consultantId: f.get('consultant'), clientLimit: Number(f.get('limit')), note: f.get('note') }))}>
      <label>Consultor<select name="consultant">{capacity.map(c => <option key={c.consultantId} value={c.consultantId}>{c.name}</option>)}</select></label>
      <label>Limite declarado<input required type="number" min="0" name="limit" /></label>
      <label>Observação<input required name="note" maxLength={1000} /></label><button>Registrar capacidade</button>
    </form>}
    {canManage && !!consultants.length && <form className="data-form" onSubmit={e => submit(e, 'assignment', f => ({ consultantId: f.get('consultant'), reason: f.get('reason') }))}>
      <label>Consultor<select name="consultant">{consultants.map(c => <option key={c.id} value={c.id}>{c.name}</option>)}</select></label>
      <label>Justificativa<input required name="reason" maxLength={1000} /></label><button>Salvar atribuição</button>
    </form>}
    <ul>{history.map((h, i) => <li key={i}>{h.name ?? h.consultantId} · {h.startsAt} · {h.reason}</li>)}</ul>
    <h4>Solicitações de apoio</h4><ul>{support.map(s => <li key={s.id}>{s.title} · {s.status}
      {s.priorityVersion && <span> · Prioridade v{s.priorityVersion}</span>}<p>{s.context}</p>
      {s.status !== 'resolved' && <button type="button" onClick={() => void save('support/' + s.id,
        { expectedStatus: s.status, status: s.status === 'requested' ? 'in_review' : 'resolved' })}>Avançar atendimento</button>}</li>)}</ul>
    {!!overview?.diagnostics.length && <><h4>Revisões e comentários</h4>
      <label>Diagnóstico<select value={diagnostic} onChange={e => { setDiagnostic(e.target.value); setNotes([]); setContext(null); }}>
        <option value="">Selecione</option>{overview.diagnostics.map(d => <option key={d.id} value={d.id}>{d.status} · {d.createdAt}</option>)}</select></label>
      {diagnostic && <>{context && <><h5>Respostas</h5><ul>{context.diagnostic.template.questions.map(q => {
        const a = context.diagnostic.answers.find(x => x.questionId === q.id);
        return <li key={q.id}>{q.prompt} · {q.options.find(o => o.id === a?.optionId)?.text ?? a?.response ?? 'Sem resposta'}</li>;
      })}</ul><h5>Evidências atuais</h5><ul>{context.diagnostic.evidence.filter(e => e.isCurrentAnswer && !e.isSuperseded)
        .map(e => <li key={e.id}>{e.description}</li>)}</ul></>}
        <ul>{notes.map(n => <li key={n.id}>{n.kind} · {n.body} · {n.authorId} · {n.createdAt}</li>)}</ul>
        <form className="data-form" onSubmit={e => submit(e, `diagnostics/${diagnostic}/notes`, f => ({ kind: f.get('kind'), body: f.get('body'), planId: f.get('plan') || null }))}>
          <label>Tipo<select name="kind"><option value="review">Revisão</option><option value="comment">Comentário</option></select></label>
          <label>Plano opcional<select name="plan"><option value="">Diagnóstico</option>{context?.plans.map(p => <option key={p.id} value={p.id}>{p.title}</option>)}</select></label>
          <label>Conteúdo<textarea required name="body" maxLength={2000} /></label><button>Registrar</button>
        </form></>}
    </>}
    {canManage && <form className="data-form" onSubmit={e => submit(e, 'health', f => ({ assessment: f.get('assessment'), rationale: f.get('rationale') }))}>
      <label>Saúde informada<input required name="assessment" maxLength={120} /></label>
      <label>Justificativa<textarea required name="rationale" maxLength={2000} /></label><button>Registrar avaliação</button>
    </form>}
  </section>;
}
