import { useState, type FormEvent } from 'react';
import { dimensions, formatActionDate, type PlanAction } from '@/lib/mock';
import { CommentThread, type ConsultativeComment } from './hub-comments';
import { GoalEditor, type GoalChanges } from './hub-item-editors';
import { monthEnd, validDate, validMonth, type ExecutionEvent, type ExecutionOrigin } from '@/lib/execution';
import { ExecutionHistory } from './hub-execution-history';
import type { AiOrigin } from '@/lib/ai-preview';
import { AiOriginNotice } from './hub-ai-origin';

export type GoalDraft = {
  title: string;
  dimension: string;
  scope: string;
  period: string;
  unit: string;
  direction: 'minimum' | 'maximum';
  target: number;
  priority?: string;
  origin?: ExecutionOrigin;
  aiOrigin?:AiOrigin;
};
export type Goal = GoalDraft & { id: string; readings: { value: number; date: string; author?:string; at?:string }[]; history?: ExecutionEvent[] };
export type GoalSource = { dimension: string; title: string; origin?:ExecutionOrigin; scope?:string; period?:string };

export const exampleGoals: Goal[] = [{
  id: 'demo-sales',
  title: 'Acompanhar oportunidades comerciais',
  dimension: 'Comercial',
  scope: 'Todas as unidades',
  period: '2026-12',
  unit: 'oportunidades',
  direction: 'minimum',
  target: 40,
  priority: 'Organizar indicadores de vendas',
  readings: [{ value: 28, date: '2026-12-10' }],
}];

const number = new Intl.NumberFormat('pt-BR', { maximumFractionDigits: 6 });

export function goalStatus(goal: Goal) {
  const latest = goal.readings[0];
  if (!latest) return 'Sem medição';
  const reached = goal.direction === 'minimum' ? latest.value >= goal.target : latest.value <= goal.target;
  return reached ? 'Alvo atingido' : 'Alvo em aberto';
}

export function formatGoalPeriod(period: string) {
  const [year, month] = period.split('-');
  return `${month}/${year}`;
}

export function GoalsView({ goals, actions, source, onAdd, onMeasure, onCreateAction, comments, onEdit, scopes }: {
  goals: Goal[];
  actions: PlanAction[];
  source: GoalSource | null;
  onAdd: (goal: GoalDraft) => void;
  onMeasure: (id: string, value: number, date: string) => void;
  onCreateAction: (id: string, button: HTMLElement) => void;
  comments: ConsultativeComment[];
  onEdit: (id: string, changes: GoalChanges) => void;
  scopes: string[];
}) {
  const [formOpen, setFormOpen] = useState(Boolean(source));
  const [linkedSource, setLinkedSource] = useState(source);
  const [feedback, setFeedback] = useState('');

  function createGoal(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const fields = new FormData(event.currentTarget);
    const title = String(fields.get('title') ?? '').trim();
    const unit = String(fields.get('unit') ?? '').trim();
    const rawTarget = String(fields.get('target') ?? '');
    const target = Number(rawTarget);
    if (!title || !unit || !rawTarget || !Number.isFinite(target) || !validMonth(String(fields.get('period'))) || !scopes.includes(String(fields.get('scope'))) || !dimensions.some(item => item.name === fields.get('dimension'))) {
      setFeedback('Informe título, dimensão, escopo, período, unidade e um valor-alvo válido.');
      event.currentTarget.querySelector<HTMLElement>('input')?.focus();
      return;
    }
    onAdd({
      title, unit, target,
      dimension: String(fields.get('dimension')),
      scope: String(fields.get('scope')),
      period: String(fields.get('period')),
      direction: fields.get('direction') === 'maximum' ? 'maximum' : 'minimum',
      priority: linkedSource?.title,
      origin: linkedSource?.origin,
    });
    event.currentTarget.reset();
    setLinkedSource(null);
    setFormOpen(false);
    setFeedback('Meta cadastrada nesta sessão.');
  }

  return <div className="hub-dashboard">
    <section className="insight-panel">
      <header className="insight-heading">
        <div><h2>Metas da empresa</h2><p>Defina o resultado esperado e acompanhe as medições.</p></div>
        <button type="button" className="primary-button" aria-expanded={formOpen} aria-controls="goal-create"
          onClick={() => { setFormOpen(!formOpen); setFeedback(''); }}>{formOpen ? 'Ocultar formulário' : 'Nova meta'}</button>
      </header>
      <p role="status" className="goal-feedback">{feedback}</p>
      <form key={linkedSource?.title ?? 'manual'} id="goal-create" className="data-form goal-form" hidden={!formOpen} onSubmit={createGoal}>
        {linkedSource && <p className="helper">Prioridade de origem · {linkedSource.title}</p>}
        <div className="goal-fields">
          <label>Nome da meta<input name="title" maxLength={100} required placeholder="Ex.: Aumentar as vendas mensais" /></label>
          <label>Dimensão ICF<select name="dimension" defaultValue={linkedSource?.dimension} required>
            {dimensions.map(dimension => <option key={dimension.name}>{dimension.name}</option>)}
          </select></label>
          <label>Unidade ou filial<select name="scope" defaultValue={linkedSource?.scope} required>{scopes.map(scope => <option key={scope}>{scope}</option>)}</select></label>
          <label>Mês de referência<input name="period" type="month" defaultValue={linkedSource?.period} required /></label>
          <label>Tipo de alvo<select name="direction"><option value="minimum">Atingir no mínimo</option><option value="maximum">Manter no máximo</option></select></label>
          <label>Valor-alvo<input name="target" type="number" step="any" required /></label>
          <label>Unidade de medida<input name="unit" maxLength={30} required placeholder="Ex.: R$, pedidos ou horas" /></label>
        </div>
        <button className="primary-button" type="submit">Salvar meta</button>
      </form>
    </section>
    {goals.map(goal => <GoalRecord key={goal.id} goal={goal} onMeasure={onMeasure} onCreateAction={onCreateAction} onEdit={onEdit}
      comments={comments.filter(comment=>comment.target.kind==='goal'&&comment.target.id===goal.id)}
      actions={actions.filter(action => action.goalId === goal.id)} />)}
  </div>;
}

function GoalRecord({ goal, actions, onMeasure, onCreateAction, comments, onEdit }: {
  goal: Goal;
  actions: PlanAction[];
  onMeasure: (id: string, value: number, date: string) => void;
  onCreateAction: (id: string, button: HTMLElement) => void;
  comments: ConsultativeComment[];
  onEdit: (id: string, changes: GoalChanges) => void;
}) {
  const [feedback, setFeedback] = useState('');

  function saveReading(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const form = event.currentTarget;
    const fields = new FormData(form);
    const rawValue = String(fields.get('reading') ?? '');
    const value = Number(rawValue);
    const date = String(fields.get('date') ?? '');
    if (!rawValue || !Number.isFinite(value) || !validDate(date) || !date.startsWith(`${goal.period}-`)) {
      setFeedback(`Informe um valor válido e uma data de ${formatGoalPeriod(goal.period)}.`);
      return;
    }
    onMeasure(goal.id, value, date);
    form.reset();
    setFeedback('Medição registrada.');
  }

  const latest = goal.readings[0];
  return <article className="insight-panel goal-record" data-goal-id={goal.id} tabIndex={-1}>
    <header className="insight-heading">
      <div><h2>{goal.title}</h2><p>{goal.dimension} · {goal.scope} · {formatGoalPeriod(goal.period)}</p></div>
      <span className="pill">{goalStatus(goal)}</span>
    </header>
    {goal.priority && <p className="helper">Prioridade · {goal.priority}</p>}
    {goal.origin && <p className="helper">Diagnóstico vinculado · {goal.origin.reference}</p>}
    <AiOriginNotice origin={goal.aiOrigin}/>
    <GoalEditor goal={goal} onSave={onEdit}/>
    <dl className="goal-comparison">
      <div><dt>Valor-alvo {goal.direction === 'minimum' ? 'mínimo' : 'máximo'}</dt><dd>{number.format(goal.target)} {goal.unit}</dd></div>
      <div><dt>Última medição</dt><dd>{latest ? `${number.format(latest.value)} ${goal.unit}` : '—'}</dd></div>
    </dl>
    <details className="goal-details">
      <summary>Medições ({goal.readings.length})</summary>
      <form className="data-form goal-form" onSubmit={saveReading}>
        <div className="goal-fields">
          <label>Valor medido<input name="reading" type="number" step="any" required /></label>
          <label>Data da medição<input name="date" type="date" min={`${goal.period}-01`} max={monthEnd(goal.period)} required /></label>
        </div>
        <button className="secondary-button" type="submit">Registrar medição</button>
        <p role="status" className="goal-feedback">{feedback}</p>
      </form>
      <ul className="execution-list">
        {goal.readings.map((reading, index) => <li key={`${reading.date}-${index}`}>
          <time dateTime={reading.date}>{formatActionDate(reading.date)}</time>
          <strong>{number.format(reading.value)} {goal.unit}</strong>
          {reading.author && <small>{reading.author}</small>}
        </li>)}
      </ul>
    </details>
    <details className="goal-details">
      <summary>Ações vinculadas ({actions.filter(action => action.completed).length} de {actions.length} concluídas)</summary>
      {actions.length > 0 && <ul className="execution-list">
        {actions.map(action => <li key={action.id}>
          <div><strong>{action.title}</strong><small>{action.owner} · {formatActionDate(action.due)} · {action.evidence?.length ?? 0} evidências</small></div>
          <span>{action.completed ? 'Concluída' : action.status}</span>
        </li>)}
      </ul>}
    </details>
    <CommentThread comments={comments}/>
    <ExecutionHistory events={goal.history}/>
    <button type="button" className="secondary-button" onClick={event => onCreateAction(goal.id, event.currentTarget)}>Criar ação para esta meta</button>
  </article>;
}
