import { useState, type FormEvent } from 'react';
import type { PlanAction } from '@/lib/mock';
import type { Goal } from './hub-goals';
import { validDate } from '@/lib/execution';

export type GoalChanges = Pick<Goal, 'title' | 'target' | 'direction'>;
export type ActionChanges = Pick<PlanAction, 'title' | 'owner' | 'due'>;

export function GoalEditor({ goal, onSave }: { goal: Goal; onSave: (id: string, changes: GoalChanges) => void }) {
  const [editing, setEditing] = useState(false);
  const [feedback, setFeedback] = useState('');

  function save(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const fields = new FormData(event.currentTarget);
    const title = String(fields.get('title') ?? '').trim();
    const rawTarget = String(fields.get('target') ?? '').trim();
    const target = Number(rawTarget);
    if (!title || !rawTarget || !Number.isFinite(target)) {
      setFeedback('Informe um nome e um valor-alvo válido.');
      return;
    }
    onSave(goal.id, {title,target,direction:fields.get('direction')==='maximum'?'maximum':'minimum'});
    setEditing(false);
    setFeedback('Meta atualizada nesta sessão.');
  }

  return <div className="item-editor">
    <button type="button" className="secondary-button" aria-expanded={editing} onClick={()=>{setEditing(!editing);setFeedback('');}}>
      {editing?'Cancelar edição':'Editar meta'}
    </button>
    {editing&&<form className="data-form goal-form" aria-label={`Editar meta ${goal.title}`} onSubmit={save}>
      <div className="goal-fields">
        <label>Nome da meta<input name="title" defaultValue={goal.title} maxLength={100} required/></label>
        <label>Tipo de alvo<select name="direction" defaultValue={goal.direction}>
          <option value="minimum">Atingir no mínimo</option><option value="maximum">Manter no máximo</option>
        </select></label>
        <label>Valor-alvo em {goal.unit}<input name="target" type="number" step="any" defaultValue={goal.target} required/></label>
      </div>
      <button type="submit" className="primary-button">Salvar alterações da meta</button>
    </form>}
    <p role="status" className="goal-feedback">{feedback}</p>
  </div>;
}

export function ActionEditor({ action, onSave }: { action: PlanAction; onSave: (id: string, changes: ActionChanges) => void }) {
  const [editing, setEditing] = useState(false);
  const [feedback, setFeedback] = useState('');
  function save(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const fields = new FormData(event.currentTarget);
    const title = String(fields.get('title')??'').trim();
    const owner = String(fields.get('owner')??'').trim();
    const due = String(fields.get('due')??'');
    if (!title || !owner || !validDate(due)) {
      setFeedback('Informe nome, responsável e prazo.');
      return;
    }
    onSave(action.id,{title,owner,due});
    setEditing(false);
    setFeedback('Ação atualizada nesta sessão.');
  }
  return <div className="item-editor">
    <button type="button" className="secondary-button" aria-expanded={editing} onClick={()=>{setEditing(!editing);setFeedback('');}}>
      {editing?'Cancelar edição':'Editar ação'}
    </button>
    {editing&&<form className="data-form goal-form" aria-label={`Editar ação ${action.title}`} onSubmit={save}>
      <label>Nome da ação<input name="title" defaultValue={action.title} maxLength={100} required/></label>
      <label>Responsável<input name="owner" defaultValue={action.owner} maxLength={80} required/></label>
      <label>Prazo<input name="due" type="date" defaultValue={action.due} required/></label>
      <button type="submit" className="primary-button">Salvar alterações da ação</button>
    </form>}
    <p role="status" className="goal-feedback">{feedback}</p>
  </div>;
}
