import { useState, type ReactNode } from 'react';
import { formatActionDate, type PlanAction } from '@/lib/mock';
import { actionStatus, isOverdue, useBusinessDate } from './hub-action-deadlines';
import { formatGoalPeriod, goalStatus, type Goal } from './hub-goals';
import type { NotificationTarget } from './hub-notifications';
import { dueSoon } from '@/lib/execution';
import { ExecutionHistory } from './hub-execution-history';
import './hub-execution.css';

export function ExecutionProgress({ actions, goals, warningDays, onOpen, children }: {
  actions:PlanAction[]; goals:Goal[]; warningDays:number;
  onOpen:(target:NotificationTarget,button:HTMLElement)=>void; children:ReactNode;
}) {
  const today = useBusinessDate();
  const [section,setSection]=useState('execution');
  const complete = actions.filter(item=>item.completed).length;
  const events = [...actions.flatMap(item=>(item.history??[]).map(event=>({...event,description:`${item.title} · ${event.description}`}))),
    ...goals.flatMap(item=>(item.history??[]).map(event=>({...event,description:`${item.title} · ${event.description}`})))].sort((a,b)=>b.at.localeCompare(a.at)).slice(0,20);
  return <div className="hub-dashboard execution-progress">
    <div className="dashboard-tabs" role="group" aria-label="Áreas de progresso"><button type="button" aria-pressed={section==='execution'} onClick={()=>setSection('execution')}>Execução</button><button type="button" aria-pressed={section==='game'} onClick={()=>setSection('game')}>Missões e conquistas</button></div>
    {section==='game'?children:<>
    <section className="insight-panel execution-overview"><span className="eyebrow">ACOMPANHAMENTO DA SESSÃO</span><h2>Da decisão à execução</h2>
      <div className="execution-totals"><div><strong>{complete}/{actions.length}</strong><span>Ações concluídas</span></div><div><strong>{actions.filter(item=>isOverdue(item,today)).length}</strong><span>Atrasadas</span></div><div><strong>{actions.reduce((sum,item)=>sum+(item.evidence?.length??0),0)}</strong><span>Evidências</span></div><div><strong>{goals.filter(item=>goalStatus(item)==='Alvo atingido').length}/{goals.length}</strong><span>Metas com alvo atingido</span></div></div>
      {actions.length > 0 ? <progress className="execution-progress-bar" max={actions.length} value={complete} aria-label="Ações concluídas no plano"/> : <p>Crie a primeira ação para acompanhar o plano.</p>}
      <p className="helper">A barra representa a contagem de ações concluídas. Não mede impacto no negócio, maturidade ICF nem XP.</p>
    </section>
    <section className="insight-panel"><header className="insight-heading"><div><h2>Metas e resultados observados</h2><p>Alvos e medições permanecem independentes do andamento das ações.</p></div></header>
      <div className="execution-goal-grid">{goals.map(goal=>{const linked=actions.filter(item=>item.goalId===goal.id);return <article key={goal.id}>
        <span className="pill">{goalStatus(goal)}</span><h3>{goal.title}</h3><p>{goal.dimension} · {goal.scope} · {formatGoalPeriod(goal.period)}</p>
        <p>Alvo {goal.direction==='minimum'?'mínimo':'máximo'}: {goal.target} {goal.unit} · Última medição: {goal.readings[0] ? `${goal.readings[0].value} ${goal.unit}` : 'Não informada'}</p>
        <p>{linked.filter(item=>item.completed).length}/{linked.length} ações concluídas</p>
        <button type="button" className="secondary-button" onClick={event=>onOpen({kind:'goal',id:goal.id},event.currentTarget)}>Acompanhar meta</button>
      </article>;})}</div>{!goals.length&&<p>Nenhuma meta cadastrada nesta sessão.</p>}
    </section>
    <section className="insight-panel"><h2>Execução por ação</h2><ul className="execution-list">{actions.map(action=><li key={action.id}>
      <div><strong>{action.title}</strong><small>{action.owner} · {action.scope??'Todas as unidades'} · {action.dimension} · {formatActionDate(action.due)}</small><small>{action.evidence?.length??0} evidências · urgência {action.importance??'Normal'}</small></div>
      <span>{dueSoon(action,today,warningDays)?'Prazo próximo':actionStatus(action,today)}</span><button type="button" className="secondary-button" onClick={event=>onOpen({kind:'action',id:action.id},event.currentTarget)}>Abrir ação</button>
    </li>)}</ul></section>
    <section className="insight-panel"><h2>Movimentos recentes</h2><ExecutionHistory events={events}/></section>
    </>}
  </div>;
}
