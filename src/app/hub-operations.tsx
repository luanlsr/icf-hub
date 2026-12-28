import { useDemoState } from './use-demo-state';
import { writeDemoChanges } from '@/lib/demo-store';
import { executionEvent } from '@/lib/execution';
import { editWorkRecord, workHistoryEntry, workStatuses, type Project, type WorkEditResult, type WorkFieldChange, type WorkHistoryEntry, type WorkItem, type WorkStatus } from '@/lib/work-records';
import { WorkRecordEditor, type WorkEdit } from './hub-work-editor';
import { useEffect, useRef, useState, type DragEvent, type FormEvent } from 'react';
import { ArrowRight, Bot, CheckCircle2, CircleDot, Clock3, FileText, ListChecks, Plus, Rocket, Search, UsersRound } from 'lucide-react';

type LeadStage = 'Novo' | 'Qualificado' | 'Proposta' | 'Negociação' | 'Ganho' | 'Perdido';
type Lead = { id: string; name: string; company: string; value: number; source: string; owner: string; stage: LeadStage; next: string };
type Contract = { id: string; company: string; plan: string; value: number; renewal: string; status: 'Ativo' | 'A vencer' | 'Rascunho' };

const leadStages: LeadStage[] = ['Novo', 'Qualificado', 'Proposta', 'Negociação', 'Ganho', 'Perdido'];
const money = (value: number) => value.toLocaleString('pt-BR', { style: 'currency', currency: 'BRL', maximumFractionDigits: 0 });

function ConversionBridge() {
  const [step, setStep] = useState(0);
  const steps = [
    { title: 'Lead ganho', detail: 'Horizonte Mobile · oportunidade aprovada', action: 'Gerar projeto' },
    { title: 'Projeto criado', detail: 'Ciclo de evolução comercial · responsável Ana Lima', action: 'Gerar checklist' },
    { title: 'Checklist vinculado', detail: 'Diagnóstico · Dados · Execução', action: 'Ver no ICF Work' },
  ];
  return <section className="conversion-bridge"><header><div><span className="motion-overline">CRM → ICF WORK</span><h3>Transição assistida</h3><p>Transforme uma oportunidade aprovada em execução acompanhável.</p></div><ArrowRight size={21} /></header><div className="conversion-steps">{steps.map((item, index) => <div className={`conversion-step ${index <= step ? 'is-done' : ''}`} key={item.title}><span>{index + 1}</span><div><strong>{item.title}</strong><small>{item.detail}</small></div>{index < steps.length - 1 && <i aria-hidden="true" />}</div>)}</div><button type="button" className="primary-button" onClick={() => setStep(current => Math.min(steps.length - 1, current + 1))} disabled={step === steps.length - 1}>{steps[step].action}</button>{step === steps.length - 1 && <button type="button" className="secondary-button" onClick={() => setStep(0)}>Reiniciar demonstração</button>}</section>;
}

type WorkDraft = Pick<WorkItem, 'title' | 'company' | 'priority' | 'due' | 'dimension'>;

function WorkTaskForm({ project, onCreate }: {
  project?: Project;
  onCreate: (draft: WorkDraft, project?: Project) => void;
}) {
  const [feedback, setFeedback] = useState('');

  function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const form = event.currentTarget;
    const fields = new FormData(form);
    const title = String(fields.get('title') ?? '').trim();
    const due = String(fields.get('due') ?? '');
    if (!title || !due) return;

    onCreate({
      title,
      due,
      company: String(fields.get('company') ?? '').trim(),
      priority: fields.get('priority') as WorkItem['priority'],
      dimension: String(fields.get('dimension')),
    }, project);
    form.reset();
    setFeedback(`Tarefa criada no backlog: ${title}.`);
  }

  return (
    <details className="operations-editor">
      <summary><Plus size={15} aria-hidden="true" /> {project ? 'Adicionar tarefa ao projeto' : 'Criar tarefa'}</summary>
      <form className="data-form operations-form" aria-label={project ? 'Nova tarefa do projeto' : 'Nova tarefa do quadro'} onSubmit={submit}>
        <label>
          Título (obrigatório)
          <input name="title" required maxLength={140} pattern={String.raw`.*\S.*`} title="Digite ao menos um caractere que não seja espaço." />
        </label>
        {!project && <label>Empresa<input name="company" defaultValue="Horizonte Mobile" /></label>}
        <div className="form-row">
          <label>
            Dimensão
            <select name="dimension">
              <option>Operação</option><option>Comercial</option><option>Dados</option><option>Marketing</option>
            </select>
          </label>
          <label>
            Prioridade
            <select name="priority">
              <option>Alta</option><option>Média</option><option>Baixa</option>
            </select>
          </label>
        </div>
        <label>Prazo (obrigatório)<input name="due" type="date" required /></label>
        <button className="primary-button" type="submit">Criar tarefa</button>
        <p className="helper operations-feedback" role="status">{feedback}</p>
      </form>
    </details>
  );
}

const changeLabels: Record<string, string> = {
  name: 'Nome', title: 'Título', status: 'Status', owner: 'Responsável', due: 'Prazo', priority: 'Prioridade', dimension: 'Dimensão',
};
const historyDate = new Intl.DateTimeFormat('pt-BR', { dateStyle: 'short', timeStyle: 'short' });

function WorkHistory({ entries }: { entries: WorkHistoryEntry[] }) {
  return <section className="detail-history work-change-history" aria-label="Histórico de alterações">
    <h2>Histórico de alterações</h2>
    {entries.length === 0 && <p className="helper">Nenhuma alteração registrada.</p>}
    {entries.length > 0 && <ol>
      {entries.map(entry => <li key={entry.id}>
        <strong>{entry.description}</strong>
        <small>{entry.recordName} · {entry.author} · <time dateTime={entry.at}>{historyDate.format(new Date(entry.at))}</time></small>
        {entry.changes.map(change => <p key={change.field}>
          {changeLabels[change.field] ?? change.field} de <del>{change.before}</del> para <ins>{change.after}</ins>
        </p>)}
      </li>)}
    </ol>}
  </section>;
}

function ProjectDetails({
  project, tasks, comments, history, onClose, onComment, onMoveTask, onCreateTask, onSave,
}: {
  project: Project;
  tasks: WorkItem[];
  comments: string[];
  history: WorkHistoryEntry[];
  onClose: () => void;
  onComment: (message: string) => void;
  onMoveTask: (id: string, status: WorkStatus) => void;
  onCreateTask: (draft: WorkDraft, project?: Project) => void;
  onSave: (edit: WorkEdit) => WorkEditResult;
}) {
  const dialog = useRef<HTMLDialogElement>(null);
  const [draft, setDraft] = useState('');

  useEffect(() => {
    if (dialog.current && !dialog.current.open) dialog.current.showModal();
  }, []);

  function saveComment(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const message = draft.trim();
    if (!message) return;
    onComment(message);
    setDraft('');
  }

  return (
    <dialog ref={dialog} className="operation-record-dialog" closedby="any" aria-labelledby="operation-project-title" onClose={onClose}>
      <div className="detail-dialog">
        <form method="dialog">
          <button type="submit" className="detail-close" aria-label="Fechar detalhes" autoFocus>×</button>
        </form>
        <span className="motion-overline">ICF WORK</span>
        <h1 id="operation-project-title">{project.name}</h1>
        <p className="helper">{project.company} · {project.owner}</p>
        <p>{project.status} · Entrega prevista em <time>{project.due}</time></p>
        <WorkRecordEditor record={project} onSave={onSave} />
        <fieldset className="detail-checklist">
          <legend>Tarefas vinculadas</legend>
          {tasks.length === 0 && <p className="helper">Este projeto ainda não tem tarefas vinculadas.</p>}
          {tasks.map(task => (
            <div key={task.id} className="work-project-task">
              <label>
                <input
                  type="checkbox"
                  checked={task.status === 'Concluído'}
                  onChange={event => onMoveTask(task.id, event.target.checked ? 'Concluído' : 'Backlog')}
                />
                {task.title} · {task.status}
              </label>
              <WorkRecordEditor record={task} onSave={onSave} />
            </div>
          ))}
        </fieldset>
        <WorkTaskForm project={project} onCreate={onCreateTask} />
        <form className="detail-comment" onSubmit={saveComment}>
          <label htmlFor="operation-project-comment">Comentário</label>
          <textarea id="operation-project-comment" rows={3} maxLength={500} value={draft} onChange={event => setDraft(event.target.value)} />
          <button type="submit" className="primary-button" disabled={!draft.trim()}>Adicionar comentário</button>
        </form>
        <div className="detail-history" aria-live="polite">
          <strong>Comentários do projeto</strong>
          {comments.length === 0 && <small>Nenhum comentário registrado.</small>}
          {comments.map((message, index) => <p key={index}>{message}</p>)}
        </div>
        <WorkHistory entries={history} />
      </div>
    </dialog>
  );
}

function TaskDetails({ task, history, onClose, onSave }: {
  task: WorkItem;
  history: WorkHistoryEntry[];
  onClose: () => void;
  onSave: (edit: WorkEdit) => WorkEditResult;
}) {
  const dialog = useRef<HTMLDialogElement>(null);

  useEffect(() => {
    if (dialog.current && !dialog.current.open) dialog.current.showModal();
  }, []);

  return <dialog ref={dialog} className="operation-record-dialog" closedby="any" aria-labelledby="operation-task-title" onClose={onClose}>
    <div className="detail-dialog">
      <form method="dialog">
        <button type="submit" className="detail-close" aria-label="Fechar tarefa">×</button>
      </form>
      <h1 id="operation-task-title">{task.title}</h1>
      <p className="helper">{task.company} · {task.owner}</p>
      <WorkRecordEditor record={task} initiallyOpen onSave={onSave} />
      <WorkHistory entries={history} />
    </div>
  </dialog>;
}

export function OperationsHub({ author }: { author: string }) {
  const [view, setView] = useState<'crm' | 'work' | 'automations'>('crm');
  const [leads, setLeads] = useDemoState<Lead[]>('leads');
  const [work] = useDemoState<WorkItem[]>('work');
  const [projects] = useDemoState<Project[]>('projects');
  const [selectedProjectId, setSelectedProjectId] = useState<string | null>(null);
  const [selectedTaskId, setSelectedTaskId] = useState<string | null>(null);
  const [comments] = useDemoState<Record<string, string[]>>('projectComments');
  const [history] = useDemoState<WorkHistoryEntry[]>('workHistory');
  const selectedProject = projects.find(project => project.id === selectedProjectId);
  const selectedTask = work.find(task => task.id === selectedTaskId);
  const [contracts] = useDemoState<Contract[]>('contracts');
  const [workView, setWorkView] = useState<'tasks' | 'projects' | 'calendar' | 'contracts'>('tasks');
  const [query, setQuery] = useState('');
  const [feedback, setFeedback] = useState('');
  const [draggedLead, setDraggedLead] = useState<string | null>(null);
  const [automationState, setAutomationState] = useDemoState<Record<string, boolean>>('automations');
  const filteredLeads = leads.filter(lead => `${lead.name} ${lead.company} ${lead.source}`.toLocaleLowerCase('pt-BR').includes(query.trim().toLocaleLowerCase('pt-BR')));

  function recordHistory(record: Project | WorkItem, description: string, changes?: WorkFieldChange[]) {
    return workHistoryEntry(record, { ...executionEvent(description), author }, changes);
  }

  function moveLead(id: string, stage: LeadStage) {
    setLeads(current => current.map(lead => lead.id === id ? { ...lead, stage } : lead));
    setFeedback('Lead movimentado no funil demonstrativo.');
  }
  function convertLeadToWork(lead: Lead) {
    const projectId = `project-${lead.id}`;
    const created = writeDemoChanges(read => {
      const projects = read<Project[]>('projects');
      if (projects.some(project => project.id === projectId)) return null;
      const project: Project = { id: projectId, name: `Ciclo de evolução · ${lead.company}`, company: lead.company, owner: lead.owner, due: lead.next, status: 'Planejamento' };
      const task: WorkItem = { id: `work-${lead.id}`, title: 'Definir primeiro ciclo de melhoria', company: lead.company, owner: lead.owner, priority: 'Alta', status: 'Backlog', due: lead.next, dimension: 'Gestão', projectId };
      return {
        projects: [project, ...projects],
        work: [task, ...read<WorkItem[]>('work')],
        workHistory: [
          recordHistory(task, 'Tarefa inicial criada'),
          recordHistory(project, 'Projeto criado a partir de oportunidade'),
          ...read<WorkHistoryEntry[]>('workHistory'),
        ],
      };
    });
    setView('work');
    setWorkView('projects');
    setFeedback(created ? `Projeto e tarefa inicial criados para ${lead.company}.` : `${lead.company} já possui um projeto para esta oportunidade.`);
  }
  function addLead(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const fields = new FormData(event.currentTarget);
    const name = String(fields.get('name') ?? '').trim();
    const company = String(fields.get('company') ?? '').trim();
    const value = Number(fields.get('value'));
    if (!name || !company || !Number.isFinite(value) || value <= 0) { setFeedback('Informe nome, empresa e valor válido.'); return; }
    setLeads(current => [{ id: crypto.randomUUID(), name, company, value, source: String(fields.get('source') ?? 'Manual'), owner: 'Ana Lima', stage: 'Novo', next: String(fields.get('next') ?? '2026-12-20') }, ...current]);
    event.currentTarget.reset();
    setFeedback('Lead fictício adicionado ao funil.');
  }
  function addWork(draft: WorkDraft, project?: Project) {
    const task: WorkItem = {
      ...draft,
      id: crypto.randomUUID(),
      company: project?.company ?? (draft.company || 'Horizonte Mobile'),
      owner: project?.owner ?? 'Ana Lima',
      projectId: project?.id,
      status: 'Backlog',
    };
    writeDemoChanges(read => ({
      work: [task, ...read<WorkItem[]>('work')],
      workHistory: [recordHistory(task, 'Tarefa criada'), ...read<WorkHistoryEntry[]>('workHistory')],
    }));
  }
  function moveWork(id: string, status: WorkStatus) {
    const saved = writeDemoChanges(read => {
      const records = read<WorkItem[]>('work');
      const current = records.find(item => item.id === id);
      if (!current || current.status === status) return null;
      const updated = editWorkRecord(records, current, { status });
      if (updated.result !== 'saved') return null;
      return {
        work: updated.records,
        workHistory: [recordHistory(updated.record, 'Status da tarefa atualizado', updated.changes), ...read<WorkHistoryEntry[]>('workHistory')],
      };
    });
    if (saved) setFeedback('Tarefa movimentada no fluxo de trabalho.');
  }
  function saveWorkEdit(edit: WorkEdit): WorkEditResult {
    let result: WorkEditResult = 'missing';
    writeDemoChanges(read => {
      const updated = edit.kind === 'project'
        ? editWorkRecord(read<Project[]>('projects'), edit.original, edit.fields)
        : editWorkRecord(read<WorkItem[]>('work'), edit.original, edit.fields);
      result = updated.result;
      if (updated.result !== 'saved') return null;
      const description = edit.kind === 'project' ? 'Projeto atualizado' : 'Tarefa atualizada';
      return {
        [edit.kind === 'project' ? 'projects' : 'work']: updated.records,
        workHistory: [recordHistory(updated.record, description, updated.changes), ...read<WorkHistoryEntry[]>('workHistory')],
      };
    });
    return result;
  }
  function dropLead(event: DragEvent<HTMLElement>, stage: LeadStage) {
    event.preventDefault();
    if (draggedLead) moveLead(draggedLead, stage);
    setDraggedLead(null);
  }

  return <div className="operations-shell">
    <header className="operations-hero"><div><span className="motion-overline">iLIMIT OPERATIONS OS</span><h2>CRM comercial e ICF Work</h2><p>Uma visão operacional para transformar relacionamento, execução e inteligência em fluxo acompanhado.</p></div><div className="operations-hero-orbit"><Rocket size={23} /><strong>{leads.filter(item => item.stage !== 'Perdido').length}</strong><small>oportunidades ativas</small></div></header>
    <div className="operations-tabs" role="tablist" aria-label="Módulos de operação"><button type="button" role="tab" aria-selected={view === 'crm'} onClick={() => setView('crm')}><UsersRound size={16} /> CRM comercial</button><button type="button" role="tab" aria-selected={view === 'work'} onClick={() => setView('work')}><ListChecks size={16} /> ICF Work</button><button type="button" role="tab" aria-selected={view === 'automations'} onClick={() => setView('automations')}><Bot size={16} /> Automação e transição</button></div>
    {view === 'crm' && <section className="operations-view" role="tabpanel">
      <div className="operations-toolbar"><div><span className="motion-overline">PIPELINE MANUAL</span><h3>Funil de oportunidades</h3></div><label className="operations-search"><Search size={15} /><input type="search" value={query} onChange={event => setQuery(event.target.value)} placeholder="Buscar lead, empresa ou origem" aria-label="Buscar leads" /></label></div>
      <div className="pipeline-summary"><div><span>Pipeline total</span><strong>{money(leads.reduce((sum, lead) => sum + lead.value, 0))}</strong></div><div><span>Conversão visual</span><strong>32%</strong></div><div><span>Próximos retornos</span><strong>{leads.filter(lead => lead.stage !== 'Ganho' && lead.stage !== 'Perdido').length}</strong></div></div>
      <div className="lead-board">{leadStages.map(stage => <section className="lead-lane" key={stage} onDragOver={event => event.preventDefault()} onDrop={event => dropLead(event, stage)}><header><span><CircleDot size={14} />{stage}</span><b>{filteredLeads.filter(lead => lead.stage === stage).length}</b></header>{filteredLeads.filter(lead => lead.stage === stage).map(lead => <article className="lead-card" key={lead.id}><div className="lead-card-top"><span className="lead-drag-handle" draggable onDragStart={() => setDraggedLead(lead.id)} onDragEnd={() => setDraggedLead(null)} role="button" tabIndex={0} aria-label={`Arrastar lead ${lead.name}`}>⠿ arrastar</span><small>{lead.next}</small></div><strong>{lead.name}</strong><p>{lead.company}</p><div className="lead-card-meta"><b>{money(lead.value)}</b><span>{lead.owner}</span></div><label>Mover<select value={lead.stage} onChange={event => moveLead(lead.id, event.target.value as LeadStage)} aria-label={`Mover ${lead.name}`}>{leadStages.map(option => <option key={option}>{option}</option>)}</select></label>{lead.stage === 'Ganho' && <button type="button" className="lead-convert-button" onClick={() => convertLeadToWork(lead)}><Rocket size={13} /> Gerar projeto no Work</button>}</article>)}{!filteredLeads.some(lead => lead.stage === stage) && <small className="lane-placeholder">Solte leads aqui</small>}</section>)}</div>
      <details className="operations-editor"><summary><Plus size={15} /> Adicionar oportunidade</summary><form className="data-form operations-form" onSubmit={addLead}><label>Nome do contato<input name="name" required maxLength={80} autoComplete="name" /></label><label>Empresa<input name="company" required maxLength={100} /></label><div className="form-row"><label>Valor<input name="value" type="number" min="1" step="100" required inputMode="numeric" /></label><label>Origem<select name="source"><option>Manual</option><option>Indicação</option><option>Instagram</option><option>Evento</option><option>Site</option></select></label></div><label>Próximo contato<input name="next" type="date" required /></label><button className="primary-button" type="submit">Criar oportunidade</button></form></details>
    </section>}
    {view === 'work' && <section className="operations-view" role="tabpanel"><div className="operations-toolbar"><div><span className="motion-overline">EXECUÇÃO OPERACIONAL</span><h3>{workView === 'tasks' ? 'Quadro de trabalho' : workView === 'projects' ? 'Projetos e ciclos' : workView === 'calendar' ? 'Calendário operacional' : 'Contratos e recorrência'}</h3></div><div className="work-kpis"><span><b>{work.filter(item => item.status === 'Em andamento').length}</b> em andamento</span><span><b>{projects.filter(item => item.status === 'Ativo').length}</b> projetos ativos</span></div></div><div className="work-subtabs" role="tablist" aria-label="Visões do ICF Work">{[['tasks','Tarefas'],['projects','Projetos'],['calendar','Calendário'],['contracts','Contratos']].map(([id,label]) => <button type="button" role="tab" aria-selected={workView === id} key={id} onClick={() => setWorkView(id as typeof workView)}>{label}</button>)}</div>{workView === 'tasks' && <><div className="work-board">
        {workStatuses.map(status => {
          const tasks = work.filter(item => item.status === status);
          return <section className="work-lane" key={status}>
            <header><span>{status}</span><b>{tasks.length}</b></header>
            {tasks.map(item => <article className="work-card" key={item.id}>
              <div className="work-card-top">
                <span className={`priority-${item.priority.toLowerCase()}`}>{item.priority}</span>
                <time dateTime={item.due}><Clock3 size={12} />{item.due}</time>
              </div>
              <strong>{item.title}</strong>
              <p>{item.company} · {item.dimension}</p>
              <div className="work-card-bottom">
                <span><UsersRound size={13} />{item.owner}</span>
                <select value={item.status} onChange={event => moveWork(item.id, event.target.value as WorkStatus)} aria-label={`Status de ${item.title}`}>
                  {workStatuses.map(option => <option key={option}>{option}</option>)}
                </select>
              </div>
              <button type="button" className="secondary-button work-card-edit" aria-label={`Editar tarefa: ${item.title}`} onClick={() => setSelectedTaskId(item.id)}>Editar</button>
            </article>)}
          </section>;
        })}
      </div><WorkTaskForm onCreate={addWork} /></>}{workView === 'projects' && <div className="project-grid">{projects.map(project => {
      const tasks = work.filter(task => task.projectId === project.id);
      const completed = tasks.filter(task => task.status === 'Concluído').length;
      const progress = tasks.length ? Math.round(completed / tasks.length * 100) : 0;
      return <article className="project-card" key={project.id}><div className="project-card-top"><span>{project.status}</span><b>{progress}%</b></div><strong>{project.name}</strong><p>{project.company} · {project.owner}</p><div className="project-progress"><span style={{ transform: `scaleX(${progress / 100})` }} /></div><small>Entrega prevista em {project.due}</small><button type="button" className="secondary-button" onClick={() => setSelectedProjectId(project.id)}>Abrir projeto <ArrowRight size={14} /></button></article>;
    })}</div>}{workView === 'calendar' && <div className="calendar-list">{[...work.map(item => ({ id: item.id, date: item.due, label: item.title, company: item.company, kind: 'Tarefa' })), ...projects.map(item => ({ id: item.id, date: item.due, label: item.name, company: item.company, kind: 'Projeto' }))].sort((a,b) => a.date.localeCompare(b.date)).map(item => <div className="calendar-row" key={item.id}><time>{item.date}</time><span><strong>{item.label}</strong><small>{item.kind} · {item.company}</small></span><Clock3 size={15} /></div>)}</div>}{workView === 'contracts' && <div className="contracts-table"><div className="contracts-head"><span>Empresa</span><span>Plano</span><span>Valor</span><span>Renovação</span><span>Status</span></div>{contracts.map(contract => <div className="contracts-row" key={contract.id}><strong>{contract.company}</strong><span>{contract.plan}</span><b>{money(contract.value)}</b><time>{contract.renewal}</time><em>{contract.status}</em></div>)}</div>}</section>}
    {view === 'automations' && <section className="operations-view" role="tabpanel"><div className="operations-toolbar"><div><span className="motion-overline">EVOLUÇÃO DO HUB</span><h3>Automação e transição</h3><p className="helper">Configurações simuladas para visualizar a evolução do sistema sem disparar integrações reais.</p></div></div><div className="automation-grid">{[{id:'onboarding',icon:<Rocket size={18} />,title:'Onboarding guiado',copy:'Cria uma sequência inicial de tarefas após a entrada da empresa.'},{id:'followup',icon:<Clock3 size={18} />,title:'Retornos do CRM',copy:'Sugere próximos contatos quando uma oportunidade fica sem atividade.'},{id:'transition',icon:<ArrowRight size={18} />,title:'Transição CRM → Work',copy:'Converte uma oportunidade ganha em projeto e checklist operacional.'}].map(item => <article className={`automation-card ${automationState[item.id] ? 'is-on' : ''}`} key={item.id}><div className="automation-icon">{item.icon}</div><div><strong>{item.title}</strong><p>{item.copy}</p></div><button type="button" className="secondary-button" aria-pressed={automationState[item.id]} onClick={() => { setAutomationState(current => ({ ...current, [item.id]: !current[item.id] })); setFeedback(`${item.title}: ${automationState[item.id] ? 'desativada' : 'ativada'} (mock).`); }}>{automationState[item.id] ? 'Ativa' : 'Ativar'}</button></article>)}</div><section className="transition-timeline"><header><FileText size={18} /><div><strong>Checklist de migração assistida</strong><small>Importação futura de Kommo/ClickUp com revisão humana</small></div></header>{['Mapear campos e responsáveis','Validar duplicidades e consentimentos','Aprovar lote de importação','Registrar aceite da transição'].map((step, index) => <div key={step} className="transition-step"><span>{index + 1}</span><p>{step}</p><CheckCircle2 size={16} /></div>)}</section></section>}
    {selectedProject && (
      <ProjectDetails
        key={selectedProject.id}
        project={selectedProject}
        tasks={work.filter(task => task.projectId === selectedProject.id)}
        comments={comments[selectedProject.id] ?? []}
        history={history.filter(entry => entry.projectId === selectedProject.id)}
        onClose={() => setSelectedProjectId(null)}
        onMoveTask={moveWork}
        onCreateTask={addWork}
        onSave={saveWorkEdit}
        onComment={message => writeDemoChanges(read => {
          const current = read<Record<string, string[]>>('projectComments');
          return {
            projectComments: { ...current, [selectedProject.id]: [...(current[selectedProject.id] ?? []), message] },
            workHistory: [
              recordHistory(selectedProject, 'Comentário adicionado ao projeto'),
              ...read<WorkHistoryEntry[]>('workHistory'),
            ],
          };
        })}
      />
    )}
    {selectedTask && <TaskDetails key={selectedTask.id} task={selectedTask}
      history={history.filter(entry => entry.recordType === 'task' && entry.recordId === selectedTask.id)}
      onClose={() => setSelectedTaskId(null)} onSave={saveWorkEdit} />}
    <ConversionBridge />
    <p className="helper operations-feedback" role="status">{feedback}</p>
  </div>;
}
