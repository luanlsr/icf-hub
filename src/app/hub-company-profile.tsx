import { useState, type FormEvent } from 'react';
import { ArrowLeft, ArrowUpRight } from 'lucide-react';
import {useConsultants} from './use-crm-session';
import { formatActionDate, type Company, type PlanAction } from '@/lib/mock';
import { actionStatus, useBusinessDate } from './hub-action-deadlines';
import { goalStatus, formatGoalPeriod, type Goal } from './hub-goals';
import type { SupportRequest } from './hub-support';
import type { Navigate } from './hub-navigation';
import { CommentThread, type CommentTarget, type ConsultativeComment } from './hub-comments';
import {DiagnosticEvidenceHistory,type DiagnosticEvidence} from './hub-diagnostic-evidence';
import type { AssignmentEvent } from '@/lib/portfolio';
import type { DiagnosticSnapshot } from './hub-diagnostic-history';
import { ExecutionHistory } from './hub-execution-history';

export function CompanyProfile({ onRelationship, company, goals, actions, support, answers, snapshots, assignments, onHistory, onSupport, onBack, onNavigate, onAssign, comments, onComment }: {
  onRelationship:(button:HTMLElement)=>void;
  company: Company;
  goals: Goal[];
  actions: PlanAction[];
  support: SupportRequest[];
  answers: { dimension: string; answer: string | undefined; evidence: DiagnosticEvidence[] }[];
  onBack: () => void;
  onNavigate: Navigate;
  onAssign: (id: string, consultant: string, reason:string) => void;
  snapshots:DiagnosticSnapshot[];
  assignments:AssignmentEvent[];
  onHistory:(companyId:string,button:HTMLElement)=>void;
  onSupport:(companyId:string,button:HTMLElement)=>void;
  comments: ConsultativeComment[];
  onComment: (target: CommentTarget, message: string) => void;
}) {
  const consultants = useConsultants();
  const [section, setSection] = useState('Diagnóstico');
  const [feedback, setFeedback] = useState('');
  function assign(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const form=event.currentTarget;const fields=new FormData(form);
    const consultant = String(fields.get('consultant') ?? '');
    const reason=String(fields.get('reason')??'').trim();
    if (!consultants.includes(consultant)||!reason){setFeedback('Escolha o consultor e informe a justificativa.');form.querySelector<HTMLTextAreaElement>('textarea')?.focus();return;}
    if (consultant === company.consultant) {
      setFeedback('Este consultor já é o responsável.');
      return;
    }
    onAssign(company.id, consultant,reason);
    form.reset();
    setFeedback('Consultor responsável atualizado nesta sessão.');
  }
  const today = useBusinessDate();
  const answered = answers.filter(item=>item.answer).length;
  const sections = ['Diagnóstico','Metas','Ações','Apoio'];
  return <div className="hub-dashboard company-profile" data-company-id={company.id} tabIndex={-1}>
    <section className="insight-panel">
      <button type="button" className="hub-shortcut" onClick={onBack}><ArrowLeft size={16} aria-hidden="true"/>Voltar à carteira</button>
      <header className="insight-heading">
        <div><h2>{company.name}</h2><p>{company.sector} · {company.consultant}</p></div><span className="pill">{company.status}</span>
      </header>
      <button type="button" className="hub-shortcut" onClick={e=>onRelationship(e.currentTarget)}>Agenda e contatos desta empresa <ArrowUpRight size={15}/></button>
      <form className="data-form company-assignment" onSubmit={assign}>
        <p className="helper">Escopo do acompanhamento: empresa inteira. Atendimentos existentes mantêm seu próprio responsável.</p>
        <label>Consultor responsável
          <select key={company.consultant} name="consultant" defaultValue={company.consultant}>
            {consultants.map(consultant=><option key={consultant}>{consultant}</option>)}
          </select>
        </label>
        <label>Justificativa da atribuição<textarea name="reason" maxLength={1000} rows={2} required/></label>
        <button type="submit" className="secondary-button">Salvar responsável</button>
      </form>
      <p className="goal-feedback" role="status">{feedback}</p>
      <ExecutionHistory events={assignments}/>
      <dl className="company-summary">
        <div><dt>Respostas do diagnóstico</dt><dd>{answered}</dd></div>
        <div><dt>Metas</dt><dd>{goals.length}</dd></div>
        <div><dt>Ações concluídas</dt><dd>{actions.filter(action=>action.completed).length} de {actions.length}</dd></div>
        <div><dt>Pedidos de apoio</dt><dd>{support.length}</dd></div>
      </dl>
    </section>
    <div className="dashboard-tabs" role="group" aria-label="Áreas da empresa">
      {sections.map(item=><button type="button" key={item} aria-pressed={section===item} onClick={()=>setSection(item)}>{item}</button>)}
    </div>
    <section className="insight-panel" aria-label={section}>
      {section==='Diagnóstico'&&<>
        <h2>Ciclos registrados ({snapshots.length})</h2>
        {snapshots.length ? <><ul className="execution-list">{snapshots.map(snapshot=><li key={snapshot.id}><div><strong>Versão {snapshot.sequence} · {formatGoalPeriod(snapshot.period)}</strong><small>{snapshot.scopeName} · {snapshot.runs?.[0]?.state==='ready'?'Processado':snapshot.runs?.[0]?.state==='error'?'Falha no processamento':'Processando'}</small></div><span>{snapshot.reviews?.[0]?.state??'Sem parecer'}</span></li>)}</ul><button className="secondary-button" type="button" onClick={event=>onHistory(company.id,event.currentTarget)}>Revisar ciclos desta empresa</button></> : <p className="helper">Nenhum ciclo salvo para esta empresa na sessão.</p>}
        <h2>Respostas e contexto</h2>
        {answers.length ? <>
          <p className="helper">Questionário de exemplo · {answered} de {answers.length} respostas nesta sessão</p>
          <ul className="execution-list">{answers.map(item=><li key={item.dimension}>
            <strong>{item.dimension}</strong><span>{item.answer??'Não respondida'}</span>
            {item.evidence.length>0&&<details className="goal-details diagnostic-evidence">
              <summary>Contexto e evidências ({item.evidence.length})</summary>
              <DiagnosticEvidenceHistory evidence={item.evidence}/>
            </details>}
          </li>)}</ul>
          <button type="button" className="hub-shortcut" onClick={event=>onHistory(company.id,event.currentTarget)}>Consultar versões e pareceres <ArrowUpRight size={16} aria-hidden="true"/></button>
        </> : <p className="helper">Nenhum diagnóstico disponível para esta empresa.</p>}
      </>}
      {section==='Metas'&&<>
        <h2>Metas da empresa</h2>
        {goals.length ? <ul className="execution-list">{goals.map(goal=><li key={goal.id}>
          <div><strong>{goal.title}</strong><small>{goal.dimension} · {goal.scope} · {formatGoalPeriod(goal.period)}</small></div><span>{goalStatus(goal)}</span>
          <CommentThread comments={comments.filter(comment=>comment.target.kind==='goal'&&comment.target.id===goal.id)}
            onSubmit={message=>onComment({kind:'goal',id:goal.id},message)}/>
        </li>)}</ul> : <p className="helper">Nenhuma meta disponível para esta empresa.</p>}
      </>}
      {section==='Ações'&&<>
        <h2>Plano de ação</h2>
        {actions.length ? <ul className="execution-list">{actions.map(action=><li key={action.id}>
          <div><strong>{action.title}</strong><small>{action.owner} · {formatActionDate(action.due)} · {action.evidence?.length??0} evidências</small></div><span>{actionStatus(action,today)}</span>
          <CommentThread comments={comments.filter(comment=>comment.target.kind==='action'&&comment.target.id===action.id)}
            onSubmit={message=>onComment({kind:'action',id:action.id},message)}/>
        </li>)}</ul> : <p className="helper">Nenhuma ação disponível para esta empresa.</p>}
      </>}
      {section==='Apoio'&&<>
        <h2>Solicitações de apoio</h2>
        {support.length ? <ul className="execution-list">{support.map(request=><li key={request.id}>
          <div><strong>{request.subject}</strong><small>{request.dimension} · prioridade {request.priority}</small></div><span>{request.state}</span>
        </li>)}</ul> : <p className="helper">Nenhuma solicitação desta empresa.</p>}
        <button type="button" className="hub-shortcut" onClick={event=>onSupport(company.id,event.currentTarget)}>Abrir central de atendimento <ArrowUpRight size={16} aria-hidden="true"/></button>
      </>}
    </section>
  </div>;
}
