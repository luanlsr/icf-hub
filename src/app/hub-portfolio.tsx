import { ArrowUpRight,Building2,ClipboardCheck,Handshake,RefreshCw } from 'lucide-react';
import {MotionStat} from './hub-motion';
import {useConsultants} from './use-crm-session';
import { type Company } from '@/lib/mock';
import { emptyPortfolioFilters, evolutionLabels, filterPortfolio, type PortfolioFacts, type PortfolioFilters } from '@/lib/portfolio';
import { dataTimestamp } from '@/lib/data-workspace';
import './hub-portfolio.css';
import type { Navigate } from './hub-navigation';
const quantity=(count:number,one:string,many:string)=>`${count} ${count===1?one:many}`;

export function PortfolioOverview({facts,onNavigate}:{facts:PortfolioFacts[];onNavigate:Navigate}) {
  const pending=facts.reduce((sum,row)=>sum+row.reviewPending,0);
  const support=facts.reduce((sum,row)=>sum+row.openSupport,0);
  const failures=facts.reduce((sum,row)=>sum+row.syncErrors,0);
  return <section className="portfolio-home-summary"><header className="insight-heading"><div><span className="eyebrow">OPERAÇÃO DA SESSÃO</span><h2>O que precisa de acompanhamento</h2><p>Contagens dos registros demonstrativos, sem estimativa de saúde ou crescimento.</p></div></header>
    <div className="motion-stat-grid" style={{marginTop:20}}><MotionStat label="Empresas na carteira" value={facts.length} detail={`${facts.filter(row=>row.metrics===0).length} sem indicadores na sessão`} icon={Building2} tone="gold" onOpen={()=>onNavigate('companies')}/><MotionStat label="Revisão / complementação" value={pending} detail="Pedidos registrados na sessão" icon={ClipboardCheck} tone="violet" order={1} onOpen={()=>onNavigate('history')}/><MotionStat label="Apoios em aberto" value={support} detail="Solicitações de acompanhamento" icon={Handshake} tone="cyan" order={2} onOpen={()=>onNavigate('support')}/><MotionStat label="Sincronizações com falha" value={failures} detail="Execuções simuladas para revisar" icon={RefreshCw} order={3} onOpen={()=>onNavigate('integrations')}/></div>
    <div className="priority-actions"><button type="button" className="secondary-button" onClick={event=>onNavigate('companies',event.currentTarget)}>Ver carteira e pendências</button><button type="button" className="secondary-button" onClick={event=>onNavigate('consultants',event.currentTarget)}>Ver consultores</button><button type="button" className="secondary-button" onClick={event=>onNavigate('support',event.currentTarget)}>Ver atendimentos</button></div>
  </section>;
}

export function CompanyPortfolio({ facts, filters, onFilters, onOpen }: {
  facts:PortfolioFacts[]; filters:PortfolioFilters; onFilters:(filters:PortfolioFilters)=>void;
  onOpen:(company:Company,button:HTMLElement)=>void;
}) {
  const consultants = useConsultants();
  const visible=filterPortfolio(facts,filters);
  return <div className="hub-dashboard portfolio-workspace">
    <section className="insight-panel"><header className="insight-heading"><div><span className="eyebrow">CARTEIRA DEMONSTRATIVA</span><h2>Empresas e acompanhamento</h2><p>Dados e pendências desta sessão. Estados de exemplo não representam avaliação de performance.</p></div></header>
      <search className="portfolio-filters" aria-label="Filtrar carteira">
        <label>Buscar empresa<input type="search" value={filters.query} onChange={event=>onFilters({...filters,query:event.target.value})}/></label>
        <label>Acompanhamento<select value={filters.status} onChange={event=>onFilters({...filters,status:event.target.value})}><option value="">Todos os estados</option>{['Em acompanhamento','Onboarding','Atenção'].map(state=><option key={state}>{state}</option>)}</select></label>
        <label>Consultor<select value={filters.consultant} onChange={event=>onFilters({...filters,consultant:event.target.value})}><option value="">Todos</option>{consultants.map(name=><option key={name}>{name}</option>)}</select></label>
        <label>Segmento<select value={filters.sector} onChange={event=>onFilters({...filters,sector:event.target.value})}><option value="">Todos</option>{[...new Set(facts.map(row=>row.company.sector))].map(sector=><option key={sector}>{sector}</option>)}</select></label>
        <label>Histórico de evolução<select value={filters.evolution} onChange={event=>onFilters({...filters,evolution:event.target.value})}><option value="">Todos</option>{Object.entries(evolutionLabels).map(([key,label])=><option key={key} value={key}>{label}</option>)}</select></label>
        <label>Pendência<select value={filters.pending} onChange={event=>onFilters({...filters,pending:event.target.value})}><option value="">Todas</option><option value="data">Sem indicadores na sessão</option><option value="review">Revisão ou complementação</option><option value="support">Apoio em aberto</option><option value="late">Ações atrasadas</option><option value="sync">Falha de sincronização</option><option value="diagnostic">Diagnóstico processando ou com falha</option></select></label>
      </search>
      <div className="portfolio-context"><p role="status">{visible.length} de {facts.length} empresas · {filters.status||'Todos os estados'} · {filters.consultant||'Todos os consultores'} · {filters.sector||'Todos os segmentos'} · {filters.evolution?evolutionLabels[filters.evolution as keyof typeof evolutionLabels]:'Todo o histórico'}</p><button type="button" className="secondary-button" onClick={()=>onFilters(emptyPortfolioFilters)}>Limpar filtros</button></div>
    </section>
    {visible.length===0&&<section className="insight-panel"><h2>Nenhuma empresa neste contexto</h2><p>Ajuste ou limpe os filtros para voltar à carteira.</p></section>}
    <ul className="portfolio-cards">{visible.map(row=><li className="insight-panel portfolio-company" key={row.company.id} data-company-id={row.company.id}>
      <header className="insight-heading"><div><h2>{row.company.name}</h2><p>{row.company.sector} · {row.company.consultant}</p></div><span className="pill">{row.company.status}</span></header>
      <div className="portfolio-signals"><span>{row.metrics?quantity(row.metrics,'indicador','indicadores'):'Sem indicadores na sessão'}</span><span>{evolutionLabels[row.evolution]}</span>{row.syncErrors>0&&<span className="portfolio-warning">{quantity(row.syncErrors,'sincronização com falha','sincronizações com falha')}</span>}{row.processing>0&&<span>{quantity(row.processing,'diagnóstico processando','diagnósticos processando')}</span>}{row.diagnosticErrors>0&&<span className="portfolio-warning">{quantity(row.diagnosticErrors,'diagnóstico com falha','diagnósticos com falha')}</span>}</div>
      <dl className="portfolio-counts"><div><dt>Revisão / complementação</dt><dd>{row.reviewPending}</dd></div><div><dt>Apoio em aberto</dt><dd>{row.openSupport}</dd></div><div><dt>Ações atrasadas</dt><dd>{row.overdue}</dd></div></dl>
      <p className="helper">{row.lastUpdate?`Última movimentação: ${dataTimestamp.format(new Date(row.lastUpdate))} · Cuiabá`:'Sem movimentações registradas nesta sessão.'}</p>
      <button type="button" className="hub-shortcut" onClick={event=>onOpen(row.company,event.currentTarget)}>Ver empresa <ArrowUpRight size={16} aria-hidden="true"/></button>
    </li>)}</ul>
  </div>;
}
