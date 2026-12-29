import { ArrowUpRight, CheckCircle2 } from 'lucide-react';
import { formatActionDate, type Company, type PlanAction } from '@/lib/mock';
import { hubPages, type Navigate, type Tab } from './hub-navigation';
import {
  ClientOperations, DashboardSections, InsightList, ManagementOperations,
  MaturityChart, PortfolioChart, RevenueChart,
} from './hub-insights';
import { RetailStudio } from './hub-retail';
import { RelationshipOverview } from './hub-crm';
import type { CrmSession } from './use-crm-session';
import { RewardCollection, type Reward } from './hub-rewards';
import { formatGoalPeriod, goalStatus, type Goal } from './hub-goals';
import { DimensionMap } from './hub-dimensions';
import { actionStatus, getOverdueActions, useBusinessDate } from './hub-action-deadlines';
import { CommercialFunnel } from './hub-commercial-funnel';
import type { ActionSource } from './hub-action-plan';
import type { BusinessUnit } from './hub-company-setup';
import { IndicatorExplorer } from './hub-indicators';
import type { MetricRecord } from '@/lib/data-workspace';
import type { PortfolioFacts } from '@/lib/portfolio';
import { PortfolioOverview } from './hub-portfolio';
import {ClientMotionStats,DimensionOrbit,ExecutionMatrix,PortfolioNetwork} from './hub-motion-widgets';
import { ClientExecutiveOverview, ManagementExecutiveOverview } from './hub-executive-overview';

export function ClientDashboard({ answered, questions, metrics, records, company, actions, earned, xpLabel, goals, units, onNavigate, onOpenOverdue, onPlanAction }: {
  answered: number;
  questions: number;
  metrics: number;
  records: MetricRecord[];
  company: Company;
  actions: PlanAction[];
  earned: Reward[];
  xpLabel:string;
  goals: Goal[];
  units: BusinessUnit[];
  onNavigate: Navigate;
  onOpenOverdue: (source?: HTMLElement) => void;
  onPlanAction: (source: ActionSource, button: HTMLElement) => void;
}) {
  const completedCount = actions.filter(action => action.completed).length;
  const today = useBusinessDate();
  const overdueActions = getOverdueActions(actions, today);
  const overdueSummary = overdueActions.length === 1 ? '1 ação atrasada' : `${overdueActions.length} ações atrasadas`;
  const steps: { tab: Tab; label: string; status: string }[] = [
    { tab: 'data', label: 'Organizar dados', status: metrics === 1 ? '1 registro na sessão' : `${metrics} registros na sessão` },
    { tab: 'diagnostic', label: 'Diagnosticar', status: `${answered} de ${questions} respostas` },
    { tab: 'priorities', label: 'Decidir', status: 'Contexto e pedidos de complementação' },
    { tab: 'actions', label: 'Executar', status: `${completedCount} de ${actions.length} ações concluídas` },
  ];
  const nextAction = overdueActions[0] ?? actions.find(action => !action.completed);
  const nextPage = answered < questions ? 'diagnostic' : 'actions';

  function shortcut(tab: Tab, label = hubPages[tab].label) {
    return <button type="button" className="hub-shortcut" onClick={event => onNavigate(tab, event.currentTarget)}>
      {label}<ArrowUpRight size={15} aria-hidden="true" />
    </button>;
  }

  const overview = (
    <div className="hub-dashboard">
      <CommercialFunnel units={units} onPlanAction={onPlanAction}/>
      <ClientMotionStats units={units} metrics={metrics} answered={answered} questions={questions} actions={actions} onNavigate={onNavigate}/>
      <div className="motion-feature-grid"><RevenueChart units={units}/><DimensionOrbit onNavigate={onNavigate}/></div>
      <div className="motion-feature-grid"><ExecutionMatrix actions={actions} onNavigate={onNavigate}/><InsightList title="Atenção agora"
        context={today ? overdueSummary : 'Conferindo prazos…'}
        onNavigate={(page, source) => page === 'actions' ? onOpenOverdue(source) : onNavigate(page, source)} rows={[
        ...overdueActions.slice(0,2).map(action=>({title:action.title,detail:`Atrasada · ${action.owner} · ${formatActionDate(action.due)}`,page:'actions' as const})),
        ...(overdueActions.length > 2 ? [{title:'Ver todas as ações atrasadas',detail:overdueSummary,page:'actions' as const}] : []),
        {title:'Prioridades e contexto',detail:'Confira pedidos de complementação e limitações da análise.',page:'priorities'},
        {title:'Base de indicadores',detail:`${metrics} registros nesta sessão.`,page:'data'},
      ]}/></div>
      <RetailStudio units={units} onNavigate={onNavigate}/>
      <section className="hub-journey dashboard-hero" aria-labelledby="hub-journey-title">
        <div className="hub-journey-head">
          <div>
            <h2 id="hub-journey-title">Jornada ICF</h2>
            <p>Do diagnóstico ao acompanhamento das ações.</p>
          </div>
          {shortcut(nextPage, answered === 0 ? 'Iniciar diagnóstico' : answered < questions ? 'Retomar diagnóstico' : 'Ver plano de ação')}
          <img className="dashboard-hero-art" src="/icf-evolucao.webp" alt="" width="800" height="450" />
        </div>
        <ol className="hub-flow">
          {steps.map(({ tab, label, status }) => {
            const Icon = hubPages[tab].icon;
            return <li key={tab}>
              <button type="button" onClick={event => onNavigate(tab, event.currentTarget.querySelector<HTMLElement>('i') ?? event.currentTarget)}>
                <i aria-hidden="true"><Icon size={20} /></i>
                <strong>{label}</strong>
                <small>{status}</small>
              </button>
            </li>;
          })}
        </ol>
      </section>

      <div className="hub-client-followup">
        <div className="hub-overview-side">
          <section className="hub-current-action">
            <span className="eyebrow">Execução</span>
            <h2>{nextAction?.title ?? 'Ações concluídas'}</h2>
            {nextAction ? <p>{actionStatus(nextAction,today)} · {nextAction.owner} · Prazo {formatActionDate(nextAction.due)}</p> : <p><CheckCircle2 size={16} aria-hidden="true" /> Tudo em dia nesta sessão.</p>}
            {shortcut('actions', 'Abrir plano')}
          </section>
          <section className="hub-snapshot" aria-label="Resumo do ambiente">
            <div><h2>Performance</h2><p>{metrics ? `${metrics} na sessão` : 'Sem métricas na sessão'}</p>{shortcut('data', 'Ver métricas')}</div>
            <div><h2>Progresso e XP</h2><p>{xpLabel}</p>{shortcut('progress', 'Ver progresso')}</div>
            <div>
              <h2>Organização</h2>
              <p>{units.length} unidades</p>
              {shortcut('setup', 'Ver estrutura')}
            </div>
          </section>
        </div>
      </div>
    </div>
  );
  return <DashboardSections sections={[
    { label: 'Visão geral', content: <div className="hub-dashboard">
      <ClientExecutiveOverview units={units} actions={actions} goals={goals} onNavigate={onNavigate} onOpenOverdue={onOpenOverdue} />
      <details className="executive-details"><summary>Detalhar funil e metas</summary><CommercialFunnel units={units} onPlanAction={onPlanAction} /></details>
    </div> },
    { label: 'Indicadores', content: <div className="hub-dashboard">
      <IndicatorExplorer records={records} company={company} units={units} onNavigate={onNavigate} />
      <MaturityChart />
      <InsightList title="Contexto dos indicadores" onNavigate={onNavigate} rows={[
        { title: 'Histórico de evolução', detail: 'Consulte o contexto e os períodos de diagnóstico.', page: 'history' },
        { title: 'Dados e métricas', detail: `${metrics} registros adicionados nesta sessão.`, page: 'data' },
        { title: 'Relatório executivo', detail: 'Prepare uma prévia da visão da empresa.', page: 'reports' },
      ]} />
    </div> },
    { label: 'Execução', content: <div className="insight-grid">
      <section className="insight-panel">
        <header className="insight-heading"><div><h2>Andamento do plano</h2><p>{completedCount} de {actions.length} ações concluídas na sessão</p></div></header>
        <div className="execution-segments" aria-hidden="true">
          {actions.map(action => <i key={action.id} data-complete={action.completed} />)}
        </div>
        <ul className="execution-list">
          {actions.map(action => <li key={action.id}><div><strong>{action.title}</strong><small>{action.owner} · {formatActionDate(action.due)}</small></div>
            <span>{actionStatus(action,today)}</span>
          </li>)}
        </ul>
        {shortcut('actions', 'Abrir plano de ação')}
      </section>
      <InsightList title="Decisões e acompanhamento" onNavigate={onNavigate} rows={[
        { title: 'Prioridades de melhoria', detail: 'Veja o contexto demonstrativo e os próximos passos.', page: 'priorities' },
        { title: 'Histórico', detail: 'Compare períodos e registre o contexto da evolução.', page: 'history' },
        { title: 'Solicitar apoio', detail: 'Consulte a opção de apoio da iLimit.', page: 'support' },
      ]} />
      <InsightList title="Metas da empresa" context={`${goals.length} na sessão`} onNavigate={onNavigate}
        rows={goals.slice(0, 3).map(goal => ({
          title: goal.title, detail: `${goalStatus(goal)} · ${goal.scope} · ${formatGoalPeriod(goal.period)}`, page: 'goals',
        }))} />
    </div> },
    { label: 'Conquistas', content: <div className="dashboard-section">
      <RewardCollection earned={earned} />
      <InsightList title="Como avançar" onNavigate={onNavigate} rows={[
        { title: 'Diagnóstico', detail: `${answered} de ${questions} perguntas respondidas.`, page: 'diagnostic' },
        { title: 'Plano de ação', detail: `${completedCount} de ${actions.length} ações concluídas.`, page: 'actions' },
        { title: 'Missões e XP', detail: 'Consulte os critérios e a origem das conquistas.', page: 'progress' },
      ]} />
    </div> },
    { label: 'Operação', content: <ClientOperations onNavigate={onNavigate} /> },
    { label: 'Jornada ICF', content: overview },
  ]} />;
}

export function ManagementDashboard({ companies, crm, facts, onNavigate, onOpenClientDimension, onOpenCompany }: {
  companies: Company[];
  crm: CrmSession;
  facts:PortfolioFacts[];
  onNavigate: Navigate;
  onOpenClientDimension: Navigate;
  onOpenCompany: (company: Company, button: HTMLElement) => void;
}) {
  const tools: { page: Tab; description: string }[] = [
    { page:'consultants',description:'Volumes, pendências e capacidade informada.' },
    { page: 'history', description: 'Consulte o histórico demonstrativo de diagnósticos.' },
    { page: 'reports', description: 'Prepare uma prévia da visão executiva.' },
    { page: 'integrations', description: 'Consulte as fontes previstas e seus estados.' },
  ];

  const overview = (
    <div className="hub-dashboard">
      <RelationshipOverview companies={companies} crm={crm} onNavigate={onNavigate} onOpen={onOpenCompany}/>
      <PortfolioOverview facts={facts} onNavigate={onNavigate}/>
      <div className="motion-feature-grid"><PortfolioNetwork companies={companies} onOpen={onOpenCompany}/>
      <section className="hub-journey motion-portfolio-distribution" aria-labelledby="hub-portfolio-title">
        <div className="hub-journey-head">
          <div>
            <h2 id="hub-portfolio-title">Carteira de empresas</h2>
            <p>{companies.length} empresas na demonstração</p>
          </div>
          <button type="button" className="hub-shortcut" onClick={event => onNavigate('companies', event.currentTarget)}>
            Abrir carteira<ArrowUpRight size={15} aria-hidden="true" />
          </button>
        </div>
        <PortfolioChart companies={companies} />
      </section></div>
      <DimensionMap clientExample={companies[0].name} onNavigate={onOpenClientDimension} />
      <div className="hub-overview-grid">
        <section className="hub-dimensions" aria-labelledby="hub-portfolio-list">
          <h2 id="hub-portfolio-list">Empresas da carteira</h2>
          <ul className="hub-portfolio-list">
            {companies.map(company => <li key={company.id}>
              <div><button type="button" className="company-name-link" onClick={event=>onOpenCompany(company,event.currentTarget)}>{company.name}</button><small>{company.sector} · {company.consultant}</small></div>
              <span className="pill">{company.status}</span>
            </li>)}
          </ul>
        </section>
        <section className="hub-dimensions" aria-labelledby="hub-management-tools">
          <h2 id="hub-management-tools">Ferramentas da iLimit</h2>
          <div className="hub-management-links">
            {tools.map(({ page, description }) => {
              const Icon = hubPages[page].icon;
              return <button key={page} type="button" className="hub-nav-link" onClick={event => onNavigate(page, event.currentTarget)}>
                <span className="hub-nav-icon"><Icon size={18} aria-hidden="true" /></span>
                <span><strong>{hubPages[page].label}</strong><small>{description}</small></span>
                <ArrowUpRight className="hub-nav-arrow" size={15} aria-hidden="true" />
              </button>;
            })}
          </div>
        </section>
      </div>
    </div>
  );
  return <DashboardSections sections={[
    { label: 'Visão geral', content: <ManagementExecutiveOverview companies={companies} crm={crm} onNavigate={onNavigate} onOpenCompany={onOpenCompany} /> },
    { label: 'Carteira e relacionamento', content: overview },
    { label: 'Acompanhamento e operação', content: <ManagementOperations companies={companies} onNavigate={onNavigate} /> },
  ]} />;
}
