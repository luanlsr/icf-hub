import { useEffect, useState, type FormEvent } from 'react';
import { AccessApiError, listExecutedActions, updateExecutedAction, reviewActionXp, type AccessApiConfig,
  inboxOperation, listInbox, type InboxItem, type DiagnosticPlanDto, type ExecutedActionDto } from '@/lib/access-api';

const labels: Record<string, string> = { draft: 'Rascunho', active: 'A fazer', in_progress: 'Em andamento', completed: 'Concluída' };

export function PlanExecution({ config, id, plans, goals, canManage, onSessionExpired }: {
  config: AccessApiConfig; id: string; plans: DiagnosticPlanDto[]; goals: { id: string; title: string }[]; canManage:boolean; onSessionExpired: () => void;
}) {
  const { baseUrl, tenantId } = config;
  const [items, setItems] = useState<ExecutedActionDto[] | null>(null);
  const [revision, setRevision] = useState(0);
  const [message, setMessage] = useState('');
  useEffect(() => {
    let cancelled = false;
    void listExecutedActions({ baseUrl, tenantId }, id).then(data => { if (!cancelled) setItems(data); })
      .catch((cause: unknown) => {
        if (cancelled) return;
        if (cause instanceof AccessApiError && cause.status === 401) onSessionExpired();
        else setMessage('Não foi possível consultar a execução.');
      });
    return () => { cancelled = true; };
  }, [baseUrl, tenantId, id, revision, onSessionExpired]);
  useEffect(() => {
    const action = new URLSearchParams(window.location.search).get('action');
    if (items && action && /^[0-9a-f-]{36}$/i.test(action)) document.getElementById('action-' + action)?.scrollIntoView();
  }, [items]);
  function saved(item: ExecutedActionDto) {
    setItems(current => current?.map(x => x.id === item.id ? item : x) ?? []);
    setMessage('Ação atualizada.');
  }
  function refresh() { setRevision(value => value + 1); }
  return <section>
    <h4>Execução e evidências</h4>
    {message && <p role="status">{message} <button type="button" onClick={refresh}>Atualizar</button></p>}
    {!items && !message && <p>Consultando ações…</p>}
    {goals.map(goal => {
      const planIds = plans.filter(p => p.goalId === goal.id && p.status === 'active').map(p => p.id);
      const actions = items?.filter(a => planIds.includes(a.planId) && a.status !== 'draft') ?? [];
      return <p key={goal.id}>{goal.title} · {actions.length
        ? `${actions.filter(a => a.status === 'completed').length} de ${actions.length} ações concluídas`
        : 'Sem ações vinculadas'}</p>;
    })}
    {plans.map(plan => {
      const actions = items?.filter(item => item.planId === plan.id && item.status !== 'draft') ?? [];
      if (!actions.length) return null;
      const completed = actions.filter(item => item.status === 'completed').length;
      return <article key={plan.id}>
        <h5>{plan.title}</h5>
        <p>{completed} de {actions.length} ações concluídas</p>
        <progress aria-label={'Progresso de ' + plan.title} value={completed} max={actions.length} />
        <p role="status">{actions.filter(item => item.scheduleState === 'overdue').length} atrasadas · {actions.filter(item => item.scheduleState === 'at_risk').length} em risco</p>
        {actions.map(item => <ActionExecution key={item.id} item={item} config={config} id={id} canManage={canManage} onSaved={saved}
          onSessionExpired={onSessionExpired} onConflict={refresh} />)}
      </article>;
    })}
  </section>;
}

function ActionExecution({ item, config, id, canManage, onSaved, onSessionExpired, onConflict }: {
  item: ExecutedActionDto; config: AccessApiConfig; id: string; onSaved: (item: ExecutedActionDto) => void;
  canManage:boolean; onSessionExpired: () => void; onConflict: () => void;
}) {
  const [status, setStatus] = useState(item.status);
  const [evidence, setEvidence] = useState('');
  const [message, setMessage] = useState('');
  const [busy, setBusy] = useState(false);
  useEffect(() => { setStatus(item.status); }, [item.status]);
  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setBusy(true); setMessage('');
    try {
      const updated = await updateExecutedAction(config, id, item.id, { status, expectedStatus: item.status, evidence: evidence.trim() || null });
      onSaved(updated); setEvidence(''); setStatus(updated.status);
    } catch (cause) {
      if (cause instanceof AccessApiError && cause.status === 401) onSessionExpired();
      else if (cause instanceof AccessApiError && cause.status === 409) { setMessage('A ação mudou. Atualize a consulta.'); onConflict(); }
      else if (cause instanceof AccessApiError && cause.status === 400) setMessage('Informe uma alteração ou evidência válida. A conclusão exige evidência.');
      else setMessage('Não foi possível atualizar a ação.');
    } finally { setBusy(false); }
  }
  return <div id={'action-' + item.id}>
    <strong>{item.title} · {labels[item.status] ?? item.status}</strong>
    {item.scheduleState !== 'none' && <p role="status">{item.scheduleState === 'overdue'
      ? 'Prazo ultrapassado.'
      : 'Prazo em até três dias e ação ainda não iniciada.'} Regra provisória {item.scheduleRuleVersion}.</p>}
    {item.dueAt && <p>Prazo {new Date(item.dueAt).toLocaleString('pt-BR')} · Responsável {item.assigneeId ?? 'não definido'}</p>}
    {item.completedAt && <p>Concluída em {new Date(item.completedAt).toLocaleString('pt-BR')}</p>}
    <ul>{item.evidence.map(entry => <li key={entry.id}>{entry.description} · {entry.submittedBy} · {new Date(entry.createdAt).toLocaleString('pt-BR')}</li>)}</ul>
    {item.status==='completed' && <p>XP · {item.xpState==='approved'?'Verificado':item.xpState==='reversed'?'Revertido':'Aguardando verificação'}</p>}
    {canManage && item.status==='completed' && item.xpState!=='reversed' && <form className="data-form" onSubmit={async e=>{
      e.preventDefault(); const reason=String(new FormData(e.currentTarget).get('reason'));
      try { await reviewActionXp(config,id,item.id,item.xpState==='approved'?'reversed':'approved',reason); onConflict(); }
      catch(cause) { if(cause instanceof AccessApiError && cause.status===401) onSessionExpired(); else setMessage('Verifique a regra de XP publicada e a autorização.'); }
    }}><label>Justificativa da verificação<input name="reason" required maxLength={2000} /></label>
      <button>{item.xpState==='approved'?'Reverter XP':'Verificar e aprovar XP'}</button></form>}
    {item.canExecute && <form className="data-form" onSubmit={event => void submit(event)}>
      <label>Estado<select value={status} onChange={event => setStatus(event.target.value)}>
        {Object.entries(labels).filter(([key]) => key !== 'draft' &&
          (item.status === 'completed' ? key === 'completed' : item.status === 'in_progress' ? key !== 'active' : true))
          .map(([key, label]) => <option key={key} value={key}>{label}</option>)}
      </select></label>
      <label>Evidência textual<textarea maxLength={2000} value={evidence} onChange={event => setEvidence(event.target.value)} /></label>
      <button className="secondary-button" disabled={busy || (status === item.status && !evidence.trim())}>Salvar execução</button>
    </form>}
    {message && <p role="alert">{message}</p>}
  </div>;
}

export function ActionInbox({ config, diagnosticId, onSessionExpired }: {
  config: AccessApiConfig; diagnosticId?: string; onSessionExpired: () => void;
}) {
  const [items, setItems] = useState<InboxItem[] | null>(null);
  const [error, setError] = useState('');
  const [revision, setRevision] = useState(0);
  const { baseUrl, tenantId } = config;
  useEffect(() => {
    let active = true;
    void listInbox({ baseUrl, tenantId }).then(async data => {
      const pending = data.filter(item => item.status === 'pending');
      if (pending.length) {
        await Promise.all(pending.map(item => inboxOperation({ baseUrl, tenantId }, item.id, 'deliver')));
        data = await listInbox({ baseUrl, tenantId });
      }
      if (active) setItems(data);
    }).catch((cause: unknown) => {
      if (!active) return;
      if (cause instanceof AccessApiError && cause.status === 401) onSessionExpired();
      else setError('Não foi possível consultar as notificações.');
    });
    return () => { active = false; };
  }, [baseUrl, tenantId, revision, onSessionExpired]);
  async function act(item: InboxItem) {
    try {
      await inboxOperation(config, item.id, item.status === 'delivered' ? 'read' : 'deliver');
      setError(''); setRevision(n => n + 1);
    } catch (cause) {
      if (cause instanceof AccessApiError && cause.status === 401) onSessionExpired();
      else setError('Não foi possível atualizar a notificação.');
    }
  }
  return <aside><h5>Notificações pessoais</h5>
    {error && <p role="alert">{error}</p>}
    {!items && !error && <p>Consultando notificações…</p>}
    {items?.length === 0 && <p>Nenhuma notificação.</p>}
    <ul>{items?.map(item => <li key={item.id}>{item.title} · {item.status} · {item.attempts} tentativa(s)
      {item.failure && <span> · {item.failure}</span>}
      {item.status === 'delivered' && item.diagnosticId === diagnosticId && <a href={'#action-' + item.actionId}> Ver ação</a>}
      {item.status === 'delivered' && item.diagnosticId !== diagnosticId &&
        <a href={`?diagnostic=${item.diagnosticId}&action=${item.actionId}#empresa?tenantId=${tenantId}`}> Abrir ação</a>}
      {!item.readAt && <button type="button" onClick={() => void act(item)}>{item.status === 'delivered' ? 'Marcar como lida' : 'Processar entrega'}</button>}
    </li>)}</ul>
  </aside>;
}
