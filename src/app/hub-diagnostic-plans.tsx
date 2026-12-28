import { useEffect, useState, type FormEvent } from 'react';
import { PlanExecution } from './hub-plan-execution';
import {
  AccessApiError, configureDiagnosticPlan, getDiagnosticPriority, listDiagnosticGoals, listDiagnosticPlans, listPlanAssignees,
  type AccessApiConfig, type DiagnosticDetailDto, type DiagnosticGoalDto, type DiagnosticPlanDto, type PlanAssigneeDto,
} from '@/lib/access-api';

type DraftItem = { title: string; description: string; dimensionId: string; assigneeId: string; due: string; priority: string };
const blankItem = (): DraftItem => ({ title: '', description: '', dimensionId: '', assigneeId: '', due: '', priority: '' });

export function DiagnosticPlans({ config, detail, canWrite, onSessionExpired }: {
  config: AccessApiConfig; detail: DiagnosticDetailDto; canWrite: boolean; onSessionExpired: () => void;
}) {
  const { baseUrl, tenantId } = config;
  const [plans, setPlans] = useState<DiagnosticPlanDto[] | null>(null);
  const [goals, setGoals] = useState<DiagnosticGoalDto[]>([]);
  const [assignees, setAssignees] = useState<PlanAssigneeDto[]>([]);
  const [priorityVersion, setPriorityVersion] = useState<number | null>(null);
  const [draftId, setDraftId] = useState('');
  const [title, setTitle] = useState('');
  const [goalId, setGoalId] = useState('');
  const [items, setItems] = useState<DraftItem[]>([blankItem()]);
  const [message, setMessage] = useState('');
  const [busy, setBusy] = useState(false);
  const [revision, setRevision] = useState(0);
  useEffect(() => {
    let cancelled = false;
    const connection = { baseUrl, tenantId };
    void Promise.all([listDiagnosticPlans(connection, detail.id), listDiagnosticGoals(connection, detail.id),
      canWrite ? listPlanAssignees(connection, detail.id) : Promise.resolve([]),
      getDiagnosticPriority(connection, detail.id)]).then(([p, g, a, priority]) => {
      if (!cancelled) { setPlans(p); setGoals(g); setAssignees(a); setPriorityVersion(priority.version); }
    }).catch((cause: unknown) => {
      if (cancelled) return;
      if (cause instanceof AccessApiError && cause.status === 401) onSessionExpired();
      else setMessage('Não foi possível consultar os planos.');
    });
    return () => { cancelled = true; };
  }, [baseUrl, tenantId, detail.id, canWrite, onSessionExpired, revision]);

  function update(index: number, patch: Partial<DraftItem>) {
    setItems(current => current.map((item, i) => i === index ? { ...item, ...patch } : item));
  }
  function selectDraft(id: string) {
    setDraftId(id);
    const draft = plans?.find(plan => plan.id === id);
    setTitle(draft?.title ?? '');
    setGoalId(draft?.goalId ?? '');
    const first = draft?.items[0];
    setItems(first ? [{ ...blankItem(), title: first.title, description: first.description ?? '',
      dimensionId: first.dimensionId ?? '', assigneeId: first.assigneeId ?? '', priority: first.priority ?? '',
      due: first.dueAt ? new Date(new Date(first.dueAt).getTime() - new Date(first.dueAt).getTimezoneOffset() * 60000).toISOString().slice(0, 16) : '' }] : [blankItem()]);
  }
  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setBusy(true);
    setMessage('');
    try {
      await configureDiagnosticPlan({ baseUrl, tenantId }, detail.id, { title: title.trim(), goalId: goalId || null,
        draftId: draftId || null, priorityVersion, items: items.map(item => ({
          title: item.title.trim(), description: item.description.trim() || null, dimensionId: item.dimensionId,
          assigneeId: item.assigneeId, dueAt: new Date(item.due).toISOString(), priority: item.priority.trim() || null,
        })) });
      setDraftId(''); setTitle(''); setGoalId(''); setItems([blankItem()]);
      setMessage('Plano ativado com responsáveis e prazos.');
      setRevision(value => value + 1);
    } catch (cause) {
      if (cause instanceof AccessApiError && cause.status === 401) onSessionExpired();
      else setMessage('Não foi possível salvar. Confira responsáveis, dimensões e prazos.');
    } finally { setBusy(false); }
  }
  return <section>
    <h4>Planos de ação</h4>
    {message && <p role="status">{message}</p>}
    {plans?.length === 0 && <p>Nenhum plano registrado.</p>}
    <ul>{plans?.map(plan => <li key={plan.id}><strong>{plan.title} · {plan.status === 'draft' ? 'Rascunho' : 'Ativo'}</strong>
      <ul>{plan.items.map(item => <li key={item.id}>{item.title} · {item.dueAt ? new Date(item.dueAt).toLocaleString('pt-BR') : 'Sem prazo'}
        {' · '}{assignees.find(person => person.id === item.assigneeId)?.name ?? (item.assigneeId ? 'Responsável atribuído' : 'Sem responsável')}</li>)}</ul>
    </li>)}</ul>
    <PlanExecution config={config} id={detail.id} plans={plans ?? []} goals={goals} canManage={canWrite} onSessionExpired={onSessionExpired} />
    {canWrite && plans && <form className="data-form" onSubmit={event => void submit(event)}>
      <label>Plano<select value={draftId} onChange={event => selectDraft(event.target.value)}>
        <option value="">Novo plano</option>{plans.filter(plan => plan.status === 'draft' && plan.items.length <= 1)
          .map(plan => <option key={plan.id} value={plan.id}>{plan.title} · rascunho</option>)}
      </select></label>
      <label>Título do plano<input required maxLength={160} value={title} onChange={event => setTitle(event.target.value)} /></label>
      <label>Meta relacionada<select value={goalId} onChange={event => setGoalId(event.target.value)}>
        <option value="">Diagnóstico</option>{goals.map(goal => <option key={goal.id} value={goal.id}>{goal.title}</option>)}
      </select></label>
      {items.map((item, index) => <fieldset key={index}>
        <legend>Ação {index + 1}</legend>
        <label>Título<input required maxLength={160} value={item.title} onChange={event => update(index, { title: event.target.value })} /></label>
        <label>Descrição<textarea maxLength={2000} value={item.description} onChange={event => update(index, { description: event.target.value })} /></label>
        <label>Dimensão<select required value={item.dimensionId} onChange={event => update(index, { dimensionId: event.target.value })}>
          <option value="">Selecione</option>{detail.dimensions.map(d => <option key={d.id} value={d.id}>{d.name}</option>)}
        </select></label>
        <label>Responsável<select required value={item.assigneeId} onChange={event => update(index, { assigneeId: event.target.value })}>
          <option value="">Selecione</option>{assignees.map(person => <option key={person.id} value={person.id}>{person.name}</option>)}
        </select></label>
        <label>Prazo<input type="datetime-local" required value={item.due} onChange={event => update(index, { due: event.target.value })} /></label>
        <label>Prioridade informada<input maxLength={80} value={item.priority} onChange={event => update(index, { priority: event.target.value })} /></label>
        {items.length > 1 && <button type="button" onClick={() => setItems(items.filter((_, i) => i !== index))}>Remover ação</button>}
      </fieldset>)}
      <button type="button" disabled={items.length >= 30} onClick={() => setItems([...items, blankItem()])}>Adicionar ação</button>
      <button className="primary-button" disabled={busy}>Salvar e ativar plano</button>
    </form>}
  </section>;
}
