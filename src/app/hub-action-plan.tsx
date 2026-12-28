import { useState, type FormEvent } from 'react';
import { CheckCircle2 } from 'lucide-react';
import { dimensions, formatActionDate, type ActionDraft, type PlanAction } from '@/lib/mock';
import type { Goal, GoalSource } from './hub-goals';
import { ActionEvidencePanel } from './hub-action-evidence';
import { actionStatus, getOverdueActions, isOverdue, useBusinessDate } from './hub-action-deadlines';
import { CommentThread, type ConsultativeComment } from './hub-comments';
import { ActionEditor, type ActionChanges } from './hub-item-editors';
import { dueSoon, validDate } from '@/lib/execution';
import { ExecutionHistory } from './hub-execution-history';
import { AiOriginNotice } from './hub-ai-origin';
import { formatCommercialValue, type CommercialActionBaseline } from '@/lib/commercial-priority';
import { ActionCommercialMeasurement } from './hub-action-commercial-measurement';
import './hub-execution.css';

export type ActionSource = { goalId: string } | (GoalSource & {
  suggestedAction?: string;
  commercialBaseline?: CommercialActionBaseline;
});

export function ActionPlanView({ actions, goals, source, initialFilter = 'all', scopes, warningDays, onWarningDays, onStatus, onAdd, onToggle, onAddEvidence, onAddCommercialMeasurement, comments, onEdit }: {
  actions: PlanAction[];
  goals: Goal[];
  source: ActionSource | null;
  initialFilter?: 'all' | 'overdue';
  onAdd: (draft: ActionDraft) => void;
  onToggle: (id: string) => void;
  onAddEvidence: (id: string, description: string) => void;
  onAddCommercialMeasurement: (id: string, measurement: import('@/lib/commercial-priority').CommercialActionMeasurementDraft) => void;
  comments: ConsultativeComment[];
  onEdit: (id: string, changes: ActionChanges) => void;
  scopes: string[];
  warningDays: number;
  onWarningDays:(days:number)=>void;
  onStatus:(id:string,status:'Pendente'|'Em andamento')=>void;
}) {
  const [formOpen, setFormOpen] = useState(Boolean(source));
  const [goalId, setGoalId] = useState(source && 'goalId' in source ? source.goalId : '');
  const [priority, setPriority] = useState(source && 'title' in source ? source : null);
  const [dimension, setDimension] = useState(priority?.dimension ?? dimensions[0].name);
  const [feedback, setFeedback] = useState('');
  const [filter, setFilter] = useState<string>(initialFilter);
  const today = useBusinessDate();
  const selectedGoal = goals.find(goal => goal.id === goalId);
  const completedCount = actions.filter(action => action.completed).length;
  const overdueActions = getOverdueActions(actions, today);
  const overdueCount = overdueActions.length;
  const visibleActions = filter === 'overdue' ? overdueActions : actions.filter(action => {
    if (filter === 'open') return !action.completed;
    if (filter === 'completed') return action.completed;
    if (filter === 'soon') return dueSoon(action,today,warningDays);
    return true;
  });

  function saveAction(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const form = event.currentTarget;
    const fields = new FormData(form);
    const title = String(fields.get('title') ?? '').trim();
    const owner = String(fields.get('owner') ?? '').trim();
    const due = String(fields.get('due') ?? '');
    if (!title || !owner || !validDate(due)) {
      setFeedback('Informe o nome da ação, o responsável e o prazo.');
      return;
    }

    onAdd({
      title, owner, due,
      dimension: selectedGoal?.dimension ?? priority?.dimension ?? dimension,
      goalId: selectedGoal?.id,
      priority: selectedGoal?.priority ?? priority?.title,
      origin: selectedGoal?.origin ?? priority?.origin,
      ...(priority?.commercialBaseline && { commercialBaseline: priority.commercialBaseline }),
      scope:selectedGoal?.scope ?? priority?.scope ?? String(fields.get('scope')),
      importance:fields.get('importance')==='Alta'?'Alta':'Normal',
    });
    form.reset();
    setGoalId('');
    setPriority(null);
    setDimension(dimensions[0].name);
    setFormOpen(false);
    setFeedback('Ação cadastrada nesta sessão.');
  }

  return <div className="hub-dashboard action-plan">
    <section className="insight-panel">
      <header className="insight-heading">
        <div><h2>Andamento do plano</h2><p>{completedCount} de {actions.length} ações concluídas na sessão</p></div>
        <button type="button" className="primary-button" aria-controls="action-create" aria-expanded={formOpen}
          onClick={() => { setFormOpen(!formOpen); setFeedback(''); }}>{formOpen ? 'Ocultar formulário' : 'Nova ação'}</button>
      </header>
      <p className="goal-feedback" role="status">{feedback}</p>
      <form id="action-create" className="data-form goal-form" hidden={!formOpen} onSubmit={saveAction}>
        {priority && <p className="helper">Prioridade de origem · {priority.title}</p>}
        <div className="goal-fields">
          <label>Nome da ação<input name="title" maxLength={100} required defaultValue={priority?.suggestedAction}/></label>
          <label>Responsável<input name="owner" maxLength={80} required placeholder="Ex.: Equipe comercial" /></label>
          <label>Prazo<input name="due" type="date" required /></label>
          <label>Urgência escolhida<select name="importance"><option>Normal</option><option>Alta</option></select></label>
          <label>Escopo da ação<select key={selectedGoal?.scope ?? priority?.scope ?? 'manual'} name="scope" defaultValue={selectedGoal?.scope ?? priority?.scope} disabled={Boolean(selectedGoal || priority?.scope)}>{scopes.map(scope=><option key={scope}>{scope}</option>)}</select></label>
          <label>Meta relacionada<select name="goal" value={goalId} onChange={event => {
            setGoalId(event.target.value);
            if (event.target.value) setPriority(null);
          }}>
            <option value="">Sem meta vinculada</option>
            {goals.map(goal => <option key={goal.id} value={goal.id}>{goal.title} · {goal.scope}</option>)}
          </select></label>
          <label>Dimensão ICF<select name="dimension" value={selectedGoal?.dimension ?? priority?.dimension ?? dimension}
            disabled={Boolean(selectedGoal || priority)} onChange={event => setDimension(event.target.value)}>
            {dimensions.map(item => <option key={item.name}>{item.name}</option>)}
          </select></label>
        </div>
        <button type="submit" className="primary-button">Salvar ação</button>
      </form>
    </section>
    <div className="action-deadlines">
      <div className="deadline-policy"><label>Alerta preventivo de prazo<select value={warningDays} onChange={event=>onWarningDays(Number(event.target.value))}>
        <option value={0}>Desativado</option>{[1,3,7,14].map(days=><option key={days} value={days}>{days} dias antes</option>)}
      </select></label><p>Janela escolhida por você para ações em aberto. “Prazo próximo” é um sinal preventivo; não modifica prazos, alvos ou scores. Atrasos são identificados pela data de Cuiabá.</p></div>
      <p role="status">{today ? `${overdueCount} ações atrasadas · referência ${formatActionDate(today)} · Cuiabá` : 'Conferindo prazos…'}</p>
      <div className="dashboard-tabs" role="group" aria-label="Filtrar ações por andamento">
        {[{id:'all',label:'Todas'},{id:'open',label:'Em aberto'},{id:'overdue',label:'Atrasadas'},{id:'soon',label:'Prazo próximo'},{id:'completed',label:'Concluídas'}].map(item => (
          <button key={item.id} type="button" aria-pressed={filter === item.id} onClick={()=>setFilter(item.id)}>{item.label}</button>
        ))}
      </div>
    </div>
    {visibleActions.length === 0 && <p className="helper" role="status">Nenhuma ação neste filtro.</p>}
    <div className="action-board">
      {visibleActions.map(action => {
        const goal = goals.find(item => item.id === action.goalId);
        return <article key={action.id} className={`insight-panel action-item ${action.completed ? 'done' : ''}`} data-action-id={action.id} tabIndex={-1} data-overdue={isOverdue(action,today)}>
          <div className="action-card-top">
            <span className="pill">{dueSoon(action,today,warningDays)?'Prazo próximo':actionStatus(action,today)}</span>
            <time dateTime={action.due}>{formatActionDate(action.due)}</time>
          </div>
          <h2>{action.title}</h2>
          <dl className="action-facts">
            <div><dt>Responsável</dt><dd>{action.owner}</dd></div>
            <div><dt>Dimensão ICF</dt><dd>{action.dimension}</dd></div>
            <div><dt>Escopo</dt><dd>{action.scope??goal?.scope??'Todas as unidades'}</dd></div>
            <div><dt>Urgência escolhida</dt><dd>{action.importance??'Normal'}</dd></div>
            <div><dt>Execução</dt><dd>{action.completed?'Concluída':action.status}</dd></div>
            {goal && <div><dt>Meta</dt><dd>{goal.title}</dd></div>}
            {action.priority && <div><dt>Prioridade</dt><dd>{action.priority}</dd></div>}
            {action.origin && <div><dt>Diagnóstico vinculado</dt><dd>{action.origin.reference}</dd></div>}
            {action.commercialBaseline && <div><dt>Linha de base do funil</dt><dd>{action.commercialBaseline.indicator} · {formatCommercialValue(action.commercialBaseline.value, action.commercialBaseline.unit)} · {action.commercialBaseline.period}</dd></div>}
          </dl>
          <ActionEditor action={action} onSave={onEdit}/>
          <AiOriginNotice origin={action.aiOrigin}/>
          <ActionEvidencePanel action={action} onAdd={onAddEvidence} />
          <ActionCommercialMeasurement action={action} onAdd={onAddCommercialMeasurement} />
          <CommentThread comments={comments.filter(comment=>comment.target.kind==='action'&&comment.target.id===action.id)}/>
          <ExecutionHistory events={action.history}/>
          {!action.completed && <button type="button" className="secondary-button" onClick={()=>onStatus(action.id,action.status==='Pendente'?'Em andamento':'Pendente')}>{action.status==='Pendente'?'Iniciar ação':'Voltar para pendente'}</button>}
          <button type="button" className="secondary-button" onClick={() => onToggle(action.id)}>
            {action.completed ? 'Reabrir ação' : 'Marcar como concluída'} <CheckCircle2 size={16} aria-hidden="true" />
          </button>
        </article>;
      })}
    </div>
  </div>;
}
