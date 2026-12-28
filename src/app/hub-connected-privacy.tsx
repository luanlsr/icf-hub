import { useCallback, useEffect, useState, type FormEvent } from 'react';
import { AccessApiError, privacyRequest, type AccessApiConfig } from '@/lib/access-api';

type PrivacyCase = { id: string; kind: string; scope: string; status: string; purpose: string; reason: string;
  requesterId: string; targetId: string | null; replacement: string | null; legalBasis: string; reviewReason: string | null; outcome: string | null };
type Policy = { id: string; version: number; classification: string; days: number; purpose: string };
type Incident = { id: string; title: string; severity: string; status: string };
type Denial = { id: string; actorId: string; operation: string; createdAt: string };
type Audit = { id: string; actorUserId: string; action: string; resourceType: string; createdAt: string };

export function ConnectedPrivacy({ config, units, onSessionExpired }: {
  config: AccessApiConfig; units: { id: string; name: string }[]; onSessionExpired: () => void;
}) {
  const { baseUrl, tenantId } = config;
  const [cases, setCases] = useState<PrivacyCase[]>([]);
  const [policies, setPolicies] = useState<Policy[]>([]);
  const [incidents, setIncidents] = useState<Incident[]>([]);
  const [denials, setDenials] = useState<Denial[]>([]);
  const [audit, setAudit] = useState<Audit[]>([]);
  const [kind, setKind] = useState('export');
  const [ownerScope, setOwnerScope] = useState(false);
  const [message, setMessage] = useState('');
  const [revision, setRevision] = useState(0);
  const call = useCallback(<T,>(path: string, body?: unknown) => privacyRequest<T>({ baseUrl, tenantId }, path, body), [baseUrl, tenantId]);
  useEffect(() => {
    let active = true;
    void Promise.all([call<PrivacyCase[]>('cases'), call<Policy[]>('retention'), call<Incident[]>('incidents'), call<Audit[]>('audit'), call<Denial[]>('denials')])
      .then(([c, p, i, a, d]) => { if (active) { setCases(c); setPolicies(p); setIncidents(i); setAudit(a); setDenials(d); } })
      .catch((e: unknown) => { if (active) { if (e instanceof AccessApiError && e.status === 401) onSessionExpired(); else setMessage('Consulta de privacidade indisponível.'); } });
    return () => { active = false; };
  }, [call, revision, onSessionExpired]);
  async function act(operation: () => Promise<unknown>) {
    try { await operation(); setMessage('Operação registrada.'); setRevision(n => n + 1); }
    catch (e) { if (e instanceof AccessApiError && e.status === 401) onSessionExpired();
      else setMessage('Operação recusada. Confira os dados, a permissão e a revisão independente.'); }
  }
  function submit(event: FormEvent<HTMLFormElement>, operation: (f: FormData) => Promise<unknown>) {
    event.preventDefault();
    const fields = new FormData(event.currentTarget);
    void act(() => operation(fields));
  }
  async function download(id: string) {
    const result = await call<unknown>(`cases/${id}/result`);
    const url = URL.createObjectURL(new Blob([JSON.stringify(result, null, 2)], { type: 'application/json' }));
    const a = document.createElement('a'); a.href = url; a.download = 'exportacao-privacidade.json'; a.click();
    window.setTimeout(() => URL.revokeObjectURL(url), 1000);
  }
  const exportScope = kind === 'delete' || kind === 'anonymize';
  return <section className="insight-panel account-card"><h2>Privacidade e governança</h2>
    <p>Operações administrativas sobre filiais e cópias de exportação. A revisão exige outro administrador.</p>
    {message && <p role="status">{message}</p>}
    <form className="data-form" onSubmit={e => submit(e, f => call('cases', {
      kind, scope: exportScope ? (ownerScope ? 'unit-owner' : 'export') : 'unit', targetId: f.get('target'), replacement: kind === 'correct' ? f.get('replacement') : null,
      purpose: f.get('purpose'), legalBasis: f.get('basis'), reason: f.get('reason'),
    }))}>
      <label>Operação<select value={kind} onChange={e => setKind(e.target.value)}><option value="export">Exportar filial</option>
        <option value="correct">Corrigir nome da filial</option><option value="anonymize">Anonimizar</option>
        <option value="delete">Excluir dados</option></select></label>
      {exportScope && <label>Escopo<select value={ownerScope ? 'owner' : 'export'} onChange={e => setOwnerScope(e.target.value === 'owner')}>
        <option value="export">Cópia exportada</option><option value="owner">Campo responsável da filial</option></select></label>}
      <label>Alvo<select required name="target" key={exportScope && !ownerScope ? 'exports' : 'units'}><option value="">Selecione</option>
        {exportScope && !ownerScope ? cases.filter(c => c.kind === 'export' && c.status === 'completed').map(c => <option key={c.id} value={c.id}>{c.id}</option>)
          : units.map(u => <option key={u.id} value={u.id}>{u.name}</option>)}</select></label>
      {kind === 'correct' && <label>Novo nome<input name="replacement" required maxLength={120} /></label>}
      <label>Finalidade<input name="purpose" required maxLength={1000} /></label>
      <label>Base legal informada<input name="basis" required maxLength={1000} /></label>
      <label>Justificativa<textarea name="reason" required maxLength={1000} /></label><button>Solicitar</button>
    </form>
    {cases.map(c => <article key={c.id}><h3>{c.kind} · {c.status}</h3><p>{c.id} · {c.purpose}</p>
      <p>Escopo {c.scope} · Alvo {c.targetId} · Base informada {c.legalBasis} {c.replacement && `· Novo valor: ${c.replacement}`}</p>
      <p>{c.reason} {c.reviewReason} {c.outcome}</p>
      {c.status === 'pending' && <form className="data-form" onSubmit={e => submit(e, f => call(`cases/${c.id}/review`, { decision: f.get('decision'), reason: f.get('reason') }))}>
        <label>Decisão<select name="decision"><option value="approved">Aprovar</option><option value="rejected">Rejeitar</option></select></label>
        <label>Justificativa<input name="reason" required maxLength={1000} /></label><button>Revisar</button></form>}
      {c.status === 'approved' && <button onClick={() => void act(() => call(`cases/${c.id}/execute`, {}))}>Executar</button>}
      {c.kind === 'export' && c.status === 'completed' && <button onClick={() => void act(() => download(c.id))}>Baixar cópia disponível</button>}
    </article>)}
    <h3>Políticas de retenção</h3>
    <form className="data-form" onSubmit={e => submit(e, f => call('retention', { classification: f.get('classification'), purpose: f.get('purpose'), days: Number(f.get('days')) }))}>
      <label>Classificação<select name="classification"><option value="unit-export">Cópias exportadas</option><option value="unit-owner">Responsável da filial</option></select></label>
      <label>Finalidade aprovada<input name="purpose" required maxLength={1000} /></label>
      <label>Dias aprovados<input name="days" type="number" min={1} max={36500} required /></label><button>Publicar política</button>
    </form>
    {policies.map(p => <p key={p.id}>{p.classification} · Versão {p.version} · {p.days} dias · {p.purpose} {p.classification === 'unit-export' && !policies.some(other => other.classification === p.classification && other.version > p.version) &&
      <button onClick={() => void act(() => call(`retention/${p.id}/dispose`, {}))}>Aplicar retenção</button>}</p>)}
    <h3>Incidentes</h3>
    {denials.length > 0 && <div role="alert"><p>Acessos negados recentes para membros do ambiente.</p>
      <ul>{denials.map(d => <li key={d.id}>{d.createdAt} · {d.actorId} · {d.operation}</li>)}</ul></div>}
    <form className="data-form" onSubmit={e => submit(e, f => call('incidents', { title: f.get('title'), severity: f.get('severity'), context: f.get('context') }))}>
      <label>Título<input name="title" required maxLength={1000} /></label>
      <label>Severidade<select name="severity">{['low','medium','high','critical'].map(s => <option key={s}>{s}</option>)}</select></label>
      <label>Contexto minimizado<textarea name="context" required maxLength={1000} /></label><button>Registrar incidente</button>
    </form>
    {incidents.map(i => <p key={i.id}>{i.title} · {i.severity} · {i.status} {i.status !== 'resolved' &&
      <button onClick={() => void act(() => call(`incidents/${i.id}/status`, { status: i.status === 'open' ? 'investigating' : 'resolved' }))}>Avançar estado</button>}</p>)}
    <h3>Auditoria recente</h3><ul>{audit.map(a => <li key={a.id}>{a.createdAt} · {a.actorUserId} · {a.action} · {a.resourceType}</li>)}</ul>
  </section>;
}
