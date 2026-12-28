import { useCallback, useEffect, useState, type FormEvent } from 'react';
import { AccessApiError, workRequest, type AccessApiConfig } from '@/lib/access-api';
import { WorkIntelligence, WorkOperations } from './hub-work-intelligence';

type Row = { id: string; [key: string]: unknown };
type Workspace = Record<'accounts' | 'contracts' | 'services' | 'contractServices' | 'teams' | 'members' |
  'projects' | 'milestones' | 'tasks' | 'checks' | 'comments' | 'changes' | 'attachments' | 'files' | 'shares' | 'events', Row[]>;
type Field = { key: string; label: string; type?: 'date' | 'datetime-local' | 'number' | 'textarea' | 'ids' | 'checkbox';
  options?: { value: string; label: string }[]; optional?: boolean; initial?: string };
const choices = (values: string[]) => values.map(value => ({ value, label: value }));
const label = (row: Row) => String(row.title ?? row.name ?? row.number ?? row.fileName ?? row.id);
function localDateTime(value: unknown) {
  if (typeof value !== 'string' || !value) return '';
  const date = new Date(value);
  if (Number.isNaN(date.getTime())) return '';
  return new Date(date.getTime() - date.getTimezoneOffset() * 60000).toISOString().slice(0, 16);
}

function WorkForm({ title, fields, onSubmit }: { title: string; fields: Field[]; onSubmit: (data: Record<string, unknown>) => void }) {
  function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const form = new FormData(event.currentTarget);
    const data: Record<string, unknown> = {};
    for (const f of fields) {
      const value = String(form.get(f.key) ?? '').trim();
      data[f.key] = f.type === 'checkbox' ? form.has(f.key) : f.type === 'ids' ? value.split(',').map(x => x.trim()).filter(Boolean) :
        !value && f.optional ? null : f.type === 'number' ? Number(value) :
        f.type === 'datetime-local' && value ? new Date(value).toISOString() : value;
    }
    onSubmit(data);
  }
  return <form className="data-form" onSubmit={submit}>
    <h4>{title}</h4>
    {fields.map(f => <label key={f.key}>{f.label}
      {f.options ? <select name={f.key} defaultValue={f.initial ?? ''} required={!f.optional}>
        <option value="">Selecione</option>{f.options.map(o => <option key={o.value} value={o.value}>{o.label}</option>)}
      </select> : f.type === 'textarea' ? <textarea name={f.key} defaultValue={f.initial} required={!f.optional} maxLength={4000} />
        : <input name={f.key} type={f.type === 'ids' ? 'text' : f.type ?? 'text'} defaultValue={f.initial} required={!f.optional}
          placeholder={f.type === 'ids' ? 'IDs separados por vírgula' : undefined} />}
    </label>)}
    <button type="submit">Salvar</button>
  </form>;
}

export function InternalWork({ config, org, onSessionExpired }: {
  config: Pick<AccessApiConfig, 'baseUrl'>; org: string; onSessionExpired: () => void;
}) {
  const { baseUrl } = config;
  const call = useCallback(<T,>(path: string, body?: unknown) => workRequest<T>({ baseUrl }, org, path, body), [baseUrl, org]);
  const [data, setData] = useState<Workspace | null>(null);
  const [allowed, setAllowed] = useState<boolean | null>(null);
  const [message, setMessage] = useState('');
  const [revision, setRevision] = useState(0);
  const [view, setView] = useState('Lista');
  const [project, setProject] = useState('');
  const [team, setTeam] = useState('');
  const [task, setTask] = useState('');
  const [busy, setBusy] = useState(false);
  useEffect(() => {
    let active = true;
    void call<Workspace>('').then(d => { if (active) { setData(d); setAllowed(true); } }).catch((e: unknown) => {
      if (!active) return;
      if (e instanceof AccessApiError && e.status === 401) onSessionExpired();
      else { setAllowed(false); if (!(e instanceof AccessApiError && e.status === 403)) setMessage('Operação interna indisponível.'); }
    });
    return () => { active = false; };
  }, [call, revision, onSessionExpired]);
  async function act(operation: () => Promise<unknown>) {
    setBusy(true);
    try { await operation(); setMessage('Alteração registrada.'); setRevision(n => n + 1); }
    catch (e) {
      if (e instanceof AccessApiError && e.status === 401) onSessionExpired();
      else setMessage(e instanceof AccessApiError && e.status === 409 ? 'Registro alterado. Atualize e revise os dados.' : 'Operação recusada. Verifique dados e permissões.');
    } finally { setBusy(false); }
  }
  const post = (path: string) => (body: Record<string, unknown>) => void act(() => call(path, body));
  const options = (rows: Row[]) => rows.map(r => ({ value: r.id, label: label(r) }));
  const name = (key = 'name', text = 'Nome'): Field => ({ key, label: text });
  const select = (key: string, text: string, rows: Row[], optional = false): Field => ({ key, label: text, options: options(rows), optional });
  const selectedTask = data?.tasks.find(t => t.id === task);
  const selectedProject = data?.projects.find(p => p.id === project);
  const visibleProjects = data?.projects.filter(p => !team || p.teamId === team) ?? [];
  const tasks = data?.tasks.filter(t => (!project || t.projectId === project) &&
    (!team || visibleProjects.some(p => p.id === t.projectId))) ?? [];
  const overdue = tasks.filter(t => t.status !== 'done' && typeof t.dueAt === 'string' && new Date(t.dueAt).getTime() < Date.now()).length;
  const taskFields: Field[] = [
    name('title', 'Título'), { key: 'description', label: 'Descrição', type: 'textarea', optional: true },
    { key: 'status', label: 'Status', options: choices(['todo','in-progress','done']), initial: 'todo' },
    { key: 'priority', label: 'Prioridade', options: choices(['low','normal','high']), optional: true },
    { key: 'assigneeId', label: 'ID do responsável interno', optional: true },
    { key: 'dueAt', label: 'Prazo', type: 'datetime-local', optional: true },
  ];
  async function upload(file: File) {
    if (file.size > 2097152) throw new Error('Arquivo muito grande');
    const bytes = new Uint8Array(await file.arrayBuffer());
    let binary = '';
    for (const b of bytes) binary += String.fromCharCode(b);
    await call('files', { fileName: file.name, content: btoa(binary) });
  }
  if (allowed === false) return message ? <p role="alert">{message}</p> : null;
  return <section className="account-card"><h2>ICF Work · Operação interna</h2>
    {message && <p role="status">{message}</p>}
    {!data && <p>Carregando operação…</p>}
    {data && <fieldset disabled={busy}>
      <details><summary>Clientes, serviços e contratos</summary>
        <WorkForm title="Cadastrar cliente interno" fields={[name()]} onSubmit={post('accounts')} />
        <WorkForm title="Cadastrar serviço" fields={[name(), { key: 'description', label: 'Descrição', type: 'textarea' }]} onSubmit={post('services')} />
        <WorkForm title="Cadastrar contrato" fields={[select('accountId','Cliente',data.accounts), name('number','Número'),
          { key: 'startsOn', label: 'Início', type: 'date', optional: true }, { key: 'endsOn', label: 'Fim', type: 'date', optional: true },
          { key: 'documentId', label: 'Documento', options: options(data.files), optional: true },
          { key: 'serviceIds', label: 'IDs dos serviços', type: 'ids', optional: true }]} onSubmit={post('contracts')} />
        {data.accounts.map(a => <article key={a.id}><p>{label(a)} · {String(a.status)} · {a.id}</p>
          {!a.tenantId && <WorkForm title="Editar cadastro interno" fields={[{ ...name(), initial: label(a) }]}
            onSubmit={body => post('accounts/'+a.id+'/edit')({ ...body, expectedName: label(a) })} />}</article>)}
        {data.contracts.map(c => <article key={c.id}>{label(c)} · {String(c.status)} · {String(c.startsOn ?? 'Sem início')} a {String(c.endsOn ?? 'Sem fim')}
          <WorkForm key={String(c.revision)} title="Editar contrato cadastral" fields={[
            { ...name('number','Número'), initial: String(c.number) },
            { key: 'startsOn', label: 'Início', type: 'date', optional: true, initial: String(c.startsOn ?? '') },
            { key: 'endsOn', label: 'Fim', type: 'date', optional: true, initial: String(c.endsOn ?? '') },
            { key: 'documentId', label: 'Documento', options: options(data.files), optional: true, initial: String(c.documentId ?? '') }
          ]} onSubmit={body => post('contracts/'+c.id+'/edit')({ ...body, revision: c.revision })} />
          <WorkForm title="Alterar estado" fields={[{ key: 'status', label: 'Status', options: choices(['draft','active','closed']) }]}
            onSubmit={post('contracts/'+c.id+'/status')} /></article>)}
        <form onSubmit={e => { e.preventDefault(); const file = new FormData(e.currentTarget).get('file');
          if (file instanceof File) void act(() => upload(file)); }}>
          <label>Documento PDF até 2 MB<input name="file" type="file" accept=".pdf,application/pdf" required /></label><button>Enviar</button>
        </form>
        {data.files.map(f => <p key={f.id}><a href={baseUrl+'/api/v1/management/organizations/'+org+'/work/files/'+f.id}>{label(f)}</a></p>)}
      </details>
      <details><summary>Equipes</summary>
        <WorkForm title="Criar equipe" fields={[name(), { key: 'description', label: 'Descrição', type: 'textarea' },
          { key: 'userIds', label: 'IDs dos membros internos', type: 'ids', optional: true }]} onSubmit={post('teams')} />
        {data.teams.map(t => <article key={t.id}><p>{label(t)} · {t.id}</p>
          {data.members.filter(m => m.teamId === t.id).map(m => <p key={m.id}>{String(m.userId)}
            <button type="button" onClick={() => void act(() => call('teams/'+t.id+'/members', { userId: m.userId, add: false }))}>Remover</button></p>)}
          <WorkForm title="Adicionar membro" fields={[name('userId','ID do usuário interno')]}
            onSubmit={body => post('teams/'+t.id+'/members')({ ...body, add: true })} /></article>)}
      </details>
      <details open><summary>Projetos e entregas</summary>
        <WorkForm title="Criar projeto" fields={[name('title','Título'), select('accountId','Cliente',data.accounts,true),
          select('contractId','Contrato',data.contracts,true), select('teamId','Equipe',data.teams,true),
          { key: 'ownerId', label: 'ID do responsável interno', optional: true },
          { key: 'status', label: 'Status', options: choices(['planned','active','completed']) },
          { key: 'startsOn', label: 'Início', type: 'date', optional: true }, { key: 'dueOn', label: 'Prazo', type: 'date', optional: true }]} onSubmit={post('projects')} />
        <label>Equipe<select value={team} onChange={e => { setTeam(e.target.value); setProject(''); setTask(''); }}>
          <option value="">Todas</option>{options(data.teams).map(o => <option key={o.value} value={o.value}>{o.label}</option>)}</select></label>
        <label>Projeto<select value={project} onChange={e => { setProject(e.target.value); setTask(''); }}>
          <option value="">Todos</option>{options(visibleProjects).map(o => <option key={o.value} value={o.value}>{o.label}</option>)}</select></label>
        {selectedProject && <WorkForm key={selectedProject.id+':'+selectedProject.revision} title="Editar projeto"
          fields={[{ ...name('title','Título'), initial: label(selectedProject) },
            { key: 'status', label: 'Status', options: choices(['planned','active','completed']), initial: String(selectedProject.status) },
            { key: 'ownerId', label: 'ID do responsável', optional: true, initial: String(selectedProject.ownerUserId ?? '') },
            { key: 'dueOn', label: 'Prazo', type: 'date', optional: true, initial: String(selectedProject.dueOn ?? '') }]}
          onSubmit={body => post('projects/'+project+'/edit')({ ...body, revision: selectedProject.revision })} />}
        {project && <WorkForm title="Criar marco" fields={[name('title','Título'), { key: 'dueOn', label: 'Prazo', type: 'date', optional: true }]}
          onSubmit={body => post('milestones')({ ...body, projectId: project })} />}
        {data.milestones.filter(m => m.projectId === project).map(m => <p key={m.id}>Marco · {label(m)} · {String(m.dueOn ?? 'Sem prazo')}
          <label><input type="checkbox" checked={Boolean(m.completedAt)} onChange={e => void act(() =>
            call('milestones/'+m.id+'/complete', { completed: e.target.checked }))} />Concluído</label></p>)}
        {project && <WorkForm title="Criar tarefa ou subtarefa" fields={[...taskFields,
          select('parentId','Tarefa pai',tasks,true), select('milestoneId','Marco',data.milestones.filter(m => m.projectId === project),true)]}
          onSubmit={body => post('tasks')({ ...body, projectId: project })} />}
      </details>
      <h3>Tarefas</h3>
      {selectedProject && (() => {
        const tenant = data.accounts.find(a => a.id === selectedProject.clientAccountId)?.tenantId;
        return typeof tenant === 'string' ? <WorkIntelligence key={project} config={config} tenant={tenant} project={project} tasks={data.tasks} /> : null;
      })()}
      <WorkOperations config={config} org={org} accounts={data.accounts} />
      <p>{overdue} tarefas em atraso no filtro atual.</p>
      <label>Visualização<select value={view} onChange={e => setView(e.target.value)}>{['Lista','Kanban','Calendário'].map(v => <option key={v}>{v}</option>)}</select></label>
      {(view === 'Kanban' ? ['todo','in-progress','done'] : view === 'Calendário' ?
        [...new Set(tasks.map(t => String(t.dueAt ?? 'Sem prazo').slice(0,10)))].sort() : ['Todas']).map(group =>
        <div key={group}><h4>{group}</h4>{tasks.filter(t => view === 'Lista' || (view === 'Kanban' ? t.status === group :
          String(t.dueAt ?? 'Sem prazo').slice(0,10) === group)).map(t => <button key={t.id} type="button" onClick={() => setTask(t.id)}>
            {label(t)} · {String(t.status)} · {String(t.priority ?? 'Sem prioridade')} · {String(t.assigneeUserId ?? 'Sem responsável')} · {String(t.dueAt ?? 'Sem prazo')}</button>)}</div>)}
      {selectedTask && <div><h3>{label(selectedTask)}</h3>
        <WorkForm key={selectedTask.id+':'+selectedTask.revision} title="Editar tarefa" fields={taskFields.map(f => ({
          ...f, initial: f.key === 'dueAt' ? localDateTime(selectedTask.dueAt) :
            String(selectedTask[f.key === 'assigneeId' ? 'assigneeUserId' : f.key] ?? '') }))} onSubmit={body =>
            post('tasks/'+task+'/edit')({ ...body, revision: selectedTask.revision })} />
        <WorkForm title="Adicionar checklist" fields={[name('name','Item')]} onSubmit={post('tasks/'+task+'/checks')} />
        {data.checks.filter(c => c.workTaskId === task).map(c => <p key={c.id}><label><input type="checkbox" checked={Boolean(c.completedAt)}
          onChange={e => void act(() => call('tasks/'+task+'/checks/'+c.id+'/toggle', { completed: e.target.checked }))} />{String(c.text)}</label></p>)}
        <WorkForm title="Comentário interno" fields={[{ key: 'name', label: 'Comentário', type: 'textarea' }]} onSubmit={post('tasks/'+task+'/comments')} />
        {data.comments.filter(c => c.workTaskId === task).map(c => <p key={c.id}>{String(c.authorUserId)} · {String(c.body)}</p>)}
        <WorkForm title="Anexar evidência existente" fields={[select('fileId','PDF',data.files), { key: 'description', label: 'Descrição', optional: true }]}
          onSubmit={post('tasks/'+task+'/attachments')} />
        {data.attachments.filter(a => a.workTaskId === task).map(a => <p key={a.id}>Evidência · {String(a.description ?? '')} · {String(a.internalFileId)}</p>)}
        <details><summary>Histórico da tarefa</summary>{data.changes.filter(c => c.workTaskId === task).map(c =>
          <p key={c.id}>{String(c.createdAt)} · {String(c.actorUserId)} · {String(c.changeType)}</p>)}</details>
        <WorkForm title="Compartilhar conteúdo com o cliente" fields={[{ key: 'tenantId', label: 'ID do ambiente vinculado' },
          { key: 'content', label: 'Conteúdo visível ao cliente', type: 'textarea' },
          { key: 'confirmed', label: 'Confirmo a publicação deste conteúdo', type: 'checkbox' }]} onSubmit={post('tasks/'+task+'/share')} />
      </div>}
      <details><summary>Compartilhamentos e histórico</summary>
        {data.shares.map(s => <p key={s.id}>{String(s.content)} · {s.revokedAt ? 'Revogado' :
          <button type="button" onClick={() => void act(() => call('shares/'+s.id+'/revoke', {}))}>Revogar</button>}</p>)}
        {data.events.map(e => <p key={e.id}>{String(e.createdAt)} · {String(e.actorId)} · {String(e.kind)} · {String(e.resourceId)}</p>)}
      </details>
    </fieldset>}
    {data && <button type="button" onClick={() => setRevision(n => n+1)}>Atualizar operação</button>}
  </section>;
}
