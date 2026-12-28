import { useEffect, useRef, useState, type FormEvent } from 'react';
import { demoStorageFailed } from '@/lib/demo-store';
import { validDate } from '@/lib/execution';
import { projectStatuses, workPriorities, workStatuses, type Project, type WorkEditResult, type WorkItem } from '@/lib/work-records';

export type WorkEdit =
  | { kind: 'project'; original: Project; fields: Pick<Project, 'name' | 'owner' | 'due' | 'status'> }
  | { kind: 'task'; original: WorkItem; fields: Pick<WorkItem, 'title' | 'owner' | 'due' | 'status' | 'priority' | 'dimension'> };

const dimensions = ['Operação', 'Comercial', 'Dados', 'Marketing'];

export function WorkRecordEditor({ record, onSave, initiallyOpen = false }: {
  record: Project | WorkItem;
  onSave: (edit: WorkEdit) => WorkEditResult;
  initiallyOpen?: boolean;
}) {
  const [original, setOriginal] = useState<Project | WorkItem | null>(initiallyOpen ? record : null);
  const [notice, setNotice] = useState('');
  const [error, setError] = useState('');
  const openButton = useRef<HTMLButtonElement>(null);
  const firstInput = useRef<HTMLInputElement>(null);
  const kind = 'title' in record ? 'tarefa' : 'projeto';
  const recordName = 'title' in record ? record.title : record.name;
  const task = original && 'title' in original ? original : null;

  useEffect(() => {
    if (original) firstInput.current?.focus();
  }, [original]);

  function close(message = '') {
    setOriginal(null);
    setNotice(message);
    setError('');
    openButton.current?.focus();
  }

  function toggle() {
    if (original) {
      close();
      return;
    }
    setNotice('');
    setOriginal(record);
  }

  function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    if (!original) return;
    const data = new FormData(event.currentTarget);
    const value = (key: string) => String(data.get(key) ?? '').trim();
    const name = value('name');
    const owner = value('owner');
    const due = value('due');
    if (!name || !owner || !validDate(due)) {
      setError('Informe nome, responsável e um prazo válido.');
      return;
    }

    let result: WorkEditResult;
    if ('title' in original) {
      const status = workStatuses.find(option => option === value('status'));
      const priority = workPriorities.find(option => option === value('priority'));
      const dimension = value('dimension');
      if (!status || !priority || !dimension) {
        setError('Selecione status, prioridade e dimensão.');
        return;
      }
      result = onSave({ kind: 'task', original, fields: { title: name, owner, due, status, priority, dimension } });
    } else {
      const status = projectStatuses.find(option => option === value('status'));
      if (!status) {
        setError('Selecione um status do projeto.');
        return;
      }
      result = onSave({ kind: 'project', original, fields: { name, owner, due, status } });
    }

    if (result === 'conflict') {
      setError('Outra alteração mudou um desses campos. Reabra a edição para ver os dados atuais.');
      return;
    }
    if (result === 'missing') {
      close('Este registro não está mais disponível.');
      return;
    }
    if (result === 'saved' && demoStorageFailed()) {
      close('Alteração mantida enquanto a página estiver aberta. O navegador não conseguiu gravá-la.');
      return;
    }
    close(result === 'saved' ? 'Alterações registradas.' : 'Nenhuma alteração para salvar.');
  }

  return <div className="work-record-editor">
    <button ref={openButton} type="button" className="secondary-button" aria-expanded={Boolean(original)}
      aria-label={`Editar ${kind}: ${recordName}`} onClick={toggle}>
      Editar {kind}
    </button>
    {original && <form className="data-form operations-form" aria-label={`Editar ${kind}`} onSubmit={submit}>
      <label>
        {task ? 'Título' : 'Nome'}
        <input ref={firstInput} name="name" defaultValue={'title' in original ? original.title : original.name} maxLength={140} required />
      </label>
      <label>Responsável<input name="owner" defaultValue={original.owner} maxLength={120} required /></label>
      <div className="form-row">
        <label>Prazo<input name="due" type="date" defaultValue={original.due} required /></label>
        <label>Status<select name="status" defaultValue={original.status}>
          {(task ? workStatuses : projectStatuses).map(option => <option key={option}>{option}</option>)}
        </select></label>
      </div>
      {task && <div className="form-row">
        <label>Prioridade<select name="priority" defaultValue={task.priority}>
          {workPriorities.map(option => <option key={option}>{option}</option>)}
        </select></label>
        <label>Dimensão<select name="dimension" defaultValue={task.dimension}>
          {[...new Set([...dimensions, task.dimension])].map(option => <option key={option}>{option}</option>)}
        </select></label>
      </div>}
      {error && <p role="alert" className="helper">{error}</p>}
      <div className="work-editor-actions">
        <button className="primary-button" type="submit">Salvar alterações</button>
        <button className="secondary-button" type="button" onClick={() => close()}>Cancelar</button>
      </div>
    </form>}
    {notice && <p className="helper operations-feedback" role="status">{notice}</p>}
  </div>;
}
