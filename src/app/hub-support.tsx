import { useState, type FormEvent } from 'react';
import {useConsultants} from './use-crm-session';
import { dimensions, type Company } from '@/lib/mock';
import type { Area } from './hub-navigation';
import './hub-portfolio.css';

export const supportStates = ['Aberta', 'Em atendimento', 'Concluída'] as const;
export type SupportState = typeof supportStates[number];
export type SupportDraft = {
  subject: string;
  context: string;
  dimension: string;
  priority: string;
  source?: { snapshotId: string; reviewId: string; reference: string };
};
export type SupportRequest = SupportDraft & {
  id: string;
  company: string;
  companyId: string;
  state: SupportState;
  assignee?: string;
  history: { id: string; state: SupportState; message: string; author: string; at: string; assignee?:string; kind?:'created'|'status'|'comment'|'assignment' }[];
};
const timestamp = new Intl.DateTimeFormat('pt-BR', {
  dateStyle: 'short', timeStyle: 'short', timeZone: 'America/Cuiaba',
});

export function SupportView({ area, requests, source, companies, companyFilter, onCompanyFilter, onAssign, onCreate, onUpdate }: {
  area: Area;
  requests: SupportRequest[];
  source?: SupportDraft | null;
  companies:Company[];
  companyFilter:string;
  onCompanyFilter:(id:string)=>void;
  onAssign:(id:string,consultant:string,reason:string)=>void;
  onCreate: (draft: SupportDraft) => void;
  onUpdate: (id: string, state: SupportState, message: string) => void;
}) {
  const consultants = useConsultants();
  const [feedback, setFeedback] = useState('');
  const [formOpen, setFormOpen] = useState(Boolean(source));
  const [linkedSource, setLinkedSource] = useState(source);
  const [stateFilter,setStateFilter] = useState('');
  const [ownerFilter,setOwnerFilter] = useState('');
  const [priorityFilter,setPriorityFilter] = useState('');
  const visible = requests.filter(request=>(area!=='management'||!companyFilter||request.companyId===companyFilter)
    &&(!stateFilter||request.state===stateFilter)&&(!ownerFilter||(ownerFilter==='unassigned'?!request.assignee:request.assignee===ownerFilter))&&(!priorityFilter||request.priority===priorityFilter));

  function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const form = event.currentTarget;
    const fields = new FormData(form);
    const subject = String(fields.get('subject') ?? '').trim();
    const context = String(fields.get('context') ?? '').trim();
    if (!subject || !context) {
      setFeedback('Informe o assunto e o contexto para enviar a solicitação.');
      return;
    }
    onCreate({ subject, context, dimension: String(fields.get('dimension')), priority: String(fields.get('priority')), source: linkedSource?.source });
    form.reset();
    setFormOpen(false);
    setLinkedSource(null);
    setFeedback('Solicitação registrada nesta sessão.');
  }

  return <div className="hub-dashboard">
    <section className="insight-panel">
      <header className="insight-heading">
        <div>
          <h2>{area === 'client' ? 'Apoio da iLimit' : 'Atendimento às empresas'}</h2>
          <p>{requests.length} solicitações nesta sessão de demonstração</p>
        </div>
        {area === 'client' && <button type="button" className="primary-button" aria-expanded={formOpen} aria-controls="support-create"
          onClick={() => setFormOpen(!formOpen)}>{formOpen ? 'Ocultar formulário' : 'Solicitar apoio'}</button>}
      </header>
      <search className="support-filters" aria-label="Filtrar atendimentos">
        {area==='management'&&<label>Empresa<select value={companyFilter} onChange={event=>onCompanyFilter(event.target.value)}><option value="">Todas</option>{companies.map(company=><option key={company.id} value={company.id}>{company.name}</option>)}</select></label>}
        <label>Estado<select value={stateFilter} onChange={event=>setStateFilter(event.target.value)}><option value="">Todos</option>{supportStates.map(state=><option key={state}>{state}</option>)}</select></label>
        <label>Responsável<select value={ownerFilter} onChange={event=>setOwnerFilter(event.target.value)}><option value="">Todos</option><option value="unassigned">Não atribuído</option>{consultants.map(name=><option key={name}>{name}</option>)}</select></label>
        <label>Prioridade<select value={priorityFilter} onChange={event=>setPriorityFilter(event.target.value)}><option value="">Todas</option><option>Normal</option><option>Alta</option></select></label>
      </search>
      <div className="portfolio-context"><p role="status">{visible.length} de {requests.length} solicitações neste contexto</p><button type="button" className="secondary-button" onClick={()=>{onCompanyFilter('');setStateFilter('');setOwnerFilter('');setPriorityFilter('');}}>Limpar filtros de atendimento</button></div>
      {area === 'client' && <form key={linkedSource?.subject ?? 'manual'} id="support-create" className="data-form goal-form" hidden={!formOpen} onSubmit={submit}>
        {linkedSource?.source && <p className="helper">Origem vinculada · {linkedSource.source.reference}</p>}
        <div className="goal-fields">
          <label>Assunto<input name="subject" defaultValue={linkedSource?.subject} maxLength={100} required /></label>
          <label>Dimensão<select name="dimension" defaultValue={linkedSource?.dimension}><option>Contexto geral</option>{dimensions.map(item => <option key={item.id}>{item.name}</option>)}</select></label>
          <label>Prioridade solicitada<select name="priority" defaultValue={linkedSource?.priority}><option>Normal</option><option>Alta</option></select></label>
        </div>
        <label>Como podemos ajudar?<textarea name="context" defaultValue={linkedSource?.context} rows={4} maxLength={2000} required /></label>
        <button type="submit" className="primary-button">Enviar solicitação</button>
      </form>}
      <p className="goal-feedback" role="status">{feedback}</p>
    </section>
    {visible.length === 0 && <p className="helper">{requests.length?'Nenhuma solicitação neste contexto. Ajuste os filtros.':'Nenhuma solicitação registrada.'}</p>}
    {visible.map(request => <SupportRecord key={request.id} request={request} area={area} onUpdate={onUpdate} onAssign={onAssign} />)}
  </div>;
}

function SupportRecord({ request, area, onUpdate, onAssign }: {
  request: SupportRequest;
  area: Area;
  onUpdate: (id: string, state: SupportState, message: string) => void;
  onAssign: (id:string,consultant:string,reason:string)=>void;
}) {
  const [feedback, setFeedback] = useState('');
  const consultants = useConsultants();
  const [assignmentFeedback,setAssignmentFeedback] = useState('');

  function assign(event:FormEvent<HTMLFormElement>) {
    event.preventDefault();const form=event.currentTarget;const fields=new FormData(form);
    const consultant=String(fields.get('assignee')??'');const reason=String(fields.get('reason')??'').trim();
    if(!consultants.includes(consultant)||!reason){setAssignmentFeedback('Escolha o consultor e informe a justificativa.');form.querySelector<HTMLTextAreaElement>('textarea')?.focus();return;}
    if(consultant===request.assignee){setAssignmentFeedback('Este consultor já é o responsável pelo atendimento.');return;}
    onAssign(request.id,consultant,reason);setAssignmentFeedback('Responsável do atendimento atualizado.');form.reset();
  }

  function update(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const form = event.currentTarget;
    const fields = new FormData(form);
    const message = String(fields.get('message') ?? '').trim();
    const state = String(fields.get('state')) as SupportState;
    if (!message || !supportStates.includes(state)) {
      setFeedback('Descreva a atualização do atendimento.');
      return;
    }
    onUpdate(request.id, state, message);
    form.reset();
    setFeedback('Atualização registrada.');
  }

  return <article className="insight-panel support-request" data-support-id={request.id} tabIndex={-1}>
    <header className="insight-heading">
      <div><h2>{request.subject}</h2><p>{request.company} · {request.dimension} · prioridade {request.priority}</p></div>
      <span className="pill">{request.state}</span>
    </header>
    <p className="support-context">{request.context}</p>
    <p className="helper">Responsável pelo atendimento: {request.assignee??'Não atribuído'}</p>
    {request.source && <p className="helper">Solicitação vinculada a {request.source.reference} · parecer {request.source.reviewId}</p>}
    <details className="goal-details" open>
      <summary>Histórico do atendimento ({request.history.length})</summary>
      <ol className="evidence-history">
        {request.history.map(entry => <li key={entry.id}>
          <strong>{entry.state}</strong>
          <p>{entry.message}</p>
          <small>{entry.author} · {entry.assignee?`responsável: ${entry.assignee} · `:''}<time dateTime={entry.at}>{timestamp.format(new Date(entry.at))}</time> · Cuiabá</small>
        </li>)}
      </ol>
    </details>
    {area==='management'&&<details className="support-assignment goal-details"><summary>Atribuir responsável do atendimento</summary><form className="data-form goal-form" aria-label={`Atribuir apoio ${request.subject}`} onSubmit={assign}>
      <label>Consultor<select key={request.assignee??'unassigned'} name="assignee" defaultValue={request.assignee??''} required><option value="">Selecione</option>{consultants.map(name=><option key={name}>{name}</option>)}</select></label>
      <label>Justificativa da atribuição<textarea name="reason" rows={2} maxLength={1000} required/></label><button className="secondary-button" type="submit">Salvar responsável do atendimento</button><p className="goal-feedback" role="status">{assignmentFeedback}</p>
    </form></details>}
    {area === 'management' && <form className="data-form goal-form support-update" onSubmit={update}>
      <label>Estado do atendimento<select key={request.state} name="state" defaultValue={request.state}>
        {supportStates.map(state => <option key={state}>{state}</option>)}
      </select></label>
      <label>Resposta para a empresa<textarea name="message" rows={3} maxLength={2000} required /></label>
      <button className="secondary-button" type="submit">Registrar atualização</button>
      <p className="goal-feedback" role="status">{feedback}</p>
    </form>}
  </article>;
}
