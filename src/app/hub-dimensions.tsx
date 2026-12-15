import { ArrowUpRight } from 'lucide-react';
import { formatActionDate, type PlanAction } from '@/lib/mock';
import { dimensionLinks } from './hub-dimension-links';
import { DashboardLink } from './hub-insights';
import { goalStatus, type Goal } from './hub-goals';
import type { Navigate } from './hub-navigation';
import {DiagnosticResults} from './hub-diagnostic-results';
import type {DiagnosticSnapshot} from './hub-diagnostic-history';

type DimensionLink = (typeof dimensionLinks)[number];

function DimensionMeter({ dimension }: { dimension: DimensionLink }) {
  const { score, icon: Icon } = dimension;
  return <span className="dimension-meter" aria-hidden="true">
    <svg viewBox="0 0 52 52">
      <circle cx="26" cy="26" r="22" className="dimension-meter-track" />
      {score !== null && <circle cx="26" cy="26" r="22" pathLength="100"
        strokeDasharray={`${score} 100`} transform="rotate(-90 26 26)" className="dimension-meter-fill" />}
    </svg>
    <Icon size={19} />
  </span>;
}

export function DimensionMap({ onNavigate, clientExample }: { onNavigate: Navigate; clientExample?: string }) {
  return <section className="insight-panel dimension-map" aria-labelledby="dimension-map-title">
    <header className="insight-heading">
      <div><h2 id="dimension-map-title">As 7 dimensões ICF</h2><p>{clientExample ? `Exemplo de cliente · ${clientExample} · valores simulados` : 'Maturidade demonstrativa · selecione uma dimensão para acompanhar'}</p></div>
    </header>
    <ul>
      {dimensionLinks.map(dimension => (
        <li key={dimension.id}>
          <button type="button" onClick={event => onNavigate(dimension.tab, event.currentTarget.querySelector<HTMLElement>('.dimension-meter') ?? event.currentTarget)}>
            <DimensionMeter dimension={dimension} />
            <strong>{dimension.name}</strong>
            <span>{dimension.score === null ? 'Sem dados' : `${dimension.score}%`}</span>
            <ArrowUpRight className="dimension-open-icon" size={14} aria-hidden="true" />
          </button>
        </li>
      ))}
    </ul>
  </section>;
}

export function DimensionView({ dimension, actions, goals, onNavigate, snapshot }: {
  dimension: DimensionLink;
  actions: PlanAction[];
  goals: Goal[];
  onNavigate: Navigate;
  snapshot?:DiagnosticSnapshot;
}) {
  const relatedGoals = goals.filter(goal => goal.dimension === dimension.name);
  const relatedActions = actions.filter(action => action.dimension === dimension.name);
  return <div className="hub-dashboard">
    <section className="insight-panel dimension-overview">
      <DimensionMeter dimension={dimension} />
      <div>
        <h2>{dimension.score === null ? 'Dados insuficientes' : `${dimension.score}% de maturidade demonstrativa`}</h2>
        <p>{dimension.score === null ? 'Adicione métricas com período e origem para complementar o contexto.' : 'Valor ilustrativo para explorar o painel.'}</p>
      </div>
      <DashboardLink page={dimension.score === null ? 'data' : 'diagnostic'} onNavigate={onNavigate}>
        {dimension.score === null ? 'Adicionar dados' : 'Abrir diagnóstico'}
      </DashboardLink>
    </section>
    {snapshot&&<section className="insight-panel"><DiagnosticResults snapshot={snapshot} dimension={dimension.name}/></section>}
    <div className="insight-grid">
      <section className="insight-panel">
        <h2>Metas da dimensão</h2>
        {relatedGoals.length ? <ul className="execution-list">
          {relatedGoals.map(goal => <li key={goal.id}><strong>{goal.title}</strong><span>{goalStatus(goal)}</span></li>)}
        </ul> : <p className="helper">Nenhuma meta nesta dimensão.</p>}
        <DashboardLink page="goals" onNavigate={onNavigate}>Abrir metas</DashboardLink>
      </section>
      <section className="insight-panel">
        <h2>Ações da dimensão</h2>
        {relatedActions.length ? <ul className="execution-list">
          {relatedActions.map(action => <li key={action.id}>
            <div><strong>{action.title}</strong><small>{action.owner} · {formatActionDate(action.due)}</small></div>
            <span>{action.completed ? 'Concluída' : action.status}</span>
          </li>)}
        </ul> : <p className="helper">Nenhuma ação nesta dimensão.</p>}
        <DashboardLink page="actions" onNavigate={onNavigate}>Abrir plano de ação</DashboardLink>
      </section>
    </div>
  </div>;
}
