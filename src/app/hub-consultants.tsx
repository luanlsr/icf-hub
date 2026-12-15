import { useState, type FormEvent } from 'react';
import {useConsultants} from './use-crm-session';
import { type Company } from '@/lib/mock';
import type { ConsultantCapacity, PortfolioFacts } from '@/lib/portfolio';
import type { SupportRequest } from './hub-support';
import type { Navigate } from './hub-navigation';
import { ExecutionHistory } from './hub-execution-history';
import './hub-portfolio.css';

export function ConsultantOperations({ facts, requests, capacities, onCapacity, onOpen, onSupport }: {
  facts:PortfolioFacts[]; requests:SupportRequest[]; capacities:Record<string,ConsultantCapacity>;
  onCapacity:(consultant:string,limit:number,note:string)=>void;
  onOpen:(company:Company,button:HTMLElement)=>void; onSupport:Navigate;
}) {
  const consultants = useConsultants();
  const [selected,setSelected]=useState(consultants[0]);
  const [feedback,setFeedback]=useState('');
  function save(event:FormEvent<HTMLFormElement>) {
    event.preventDefault();const fields=new FormData(event.currentTarget);
    const raw=String(fields.get('limit')??'').trim();const limit=Number(raw);const note=String(fields.get('note')??'').trim();
    if(!raw||!Number.isSafeInteger(limit)||limit<0||!note){setFeedback('Informe um limite inteiro a partir de zero e uma justificativa.');event.currentTarget.querySelector<HTMLElement>(!note?'textarea':'input')?.focus();return;}
    onCapacity(selected,limit,note);setFeedback('Capacidade informada registrada nesta sessão.');
  }
  const owned=facts.filter(row=>row.company.consultant===selected);
  return <div className="hub-dashboard consultant-operations"><section className="insight-panel"><span className="eyebrow">OPERAÇÃO DA ILIMIT</span><h2>Consultores e entregas</h2><p>Volumes observados na sessão. A quantidade de empresas não determina carga em horas, SLA ou capacidade real.</p>
    <div className="consultant-table-wrapper" role="region" aria-label="Volume por consultor" tabIndex={0}><table className="consultant-table"><caption>Carteira atual e atendimentos atribuídos</caption><thead><tr><th scope="col">Consultor</th><th scope="col">Empresas</th><th scope="col">Apoios em aberto</th><th scope="col">Apoios concluídos</th><th scope="col">Revisões pendentes na carteira</th><th scope="col">Limite informado de empresas</th></tr></thead><tbody>{consultants.map(name=>{const rows=facts.filter(row=>row.company.consultant===name);return <tr key={name}><th scope="row">{name}</th><td>{rows.length}</td><td>{requests.filter(item=>item.assignee===name&&item.state!=='Concluída').length}</td><td>{requests.filter(item=>item.state==='Concluída'&&item.history.find(event=>event.kind==='status'&&event.state==='Concluída')?.assignee===name).length}</td><td>{rows.reduce((sum,row)=>sum+row.reviewPending,0)}</td><td>{capacities[name]?.limit??'Não informado'}</td></tr>;})}</tbody></table></div>
    <p className="helper">Apoios seguem o responsável próprio do atendimento. A troca do consultor da empresa não redistribui solicitações silenciosamente. Conclusões são contabilizadas pelo responsável registrado no encerramento.</p>
  </section>
  <section className="insight-panel"><header className="insight-heading"><h2>Planejamento informado pelo gestor</h2><button type="button" className="secondary-button" onClick={event=>onSupport('support',event.currentTarget)}>Abrir atendimentos</button></header>
    <label className="consultant-select">Consultor<select value={selected} onChange={event=>{setSelected(event.target.value);setFeedback('');}}>{consultants.map(name=><option key={name}>{name}</option>)}</select></label>
    <p>{owned.length} empresas atualmente atribuídas · {capacities[selected]?`limite informado: ${capacities[selected].limit}`:'Capacidade não informada'}</p>
    <form key={selected} className="data-form goal-form" aria-label="Informar capacidade do consultor" onSubmit={save}>
      <label>Limite informado de empresas simultâneas<input name="limit" type="number" min={0} step={1} defaultValue={capacities[selected]?.limit} required/></label>
      <label>Contexto ou justificativa<textarea name="note" rows={3} maxLength={1000} defaultValue={capacities[selected]?.note} required/></label>
      <button className="primary-button" type="submit">Salvar capacidade informada</button><p className="goal-feedback" role="status">{feedback}</p>
    </form>
    <ExecutionHistory events={capacities[selected]?.history}/>
    <h3>Empresas acompanhadas por {selected}</h3><ul className="execution-list">{owned.map(row=><li key={row.company.id}><div><strong>{row.company.name}</strong><small>{row.reviewPending} revisões pendentes · {row.overdue} ações atrasadas</small></div><button className="secondary-button" type="button" onClick={event=>onOpen(row.company,event.currentTarget)}>Ver empresa</button></li>)}</ul>
  </section></div>;
}
