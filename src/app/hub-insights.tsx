import dynamic from 'next/dynamic';
import { useState, type ReactNode } from 'react';
import {flushSync} from 'react-dom';
import { ArrowUpRight } from 'lucide-react';
import type { Company } from '@/lib/mock';
import { hubPages, type Navigate, type Tab } from './hub-navigation';

function ChartLoading() {
  return <div className="insight-panel chart-loading" role="status">
    <span><img src="/icons/ilimit.svg" width="22" height="23" alt="" />Carregando gráfico</span><i aria-hidden="true" /><i aria-hidden="true" /><i aria-hidden="true" />
  </div>;
}

export const RevenueChart = dynamic(() => import('./hub-charts').then(module => module.RevenueChart), { loading: ChartLoading });
export const MaturityChart = dynamic(() => import('./hub-charts').then(module => module.MaturityChart), { loading: ChartLoading });
export const PortfolioChart = dynamic(() => import('./hub-charts').then(module => module.PortfolioChart), { loading: ChartLoading });
const WorkloadChart = dynamic(() => import('./hub-charts').then(module => module.WorkloadChart), { loading: ChartLoading });

export function DashboardSections({ sections }: { sections: { label: string; content: ReactNode }[] }) {
  const [active, setActive] = useState(0);
  const activeSection = sections[active];
  function select(index:number) {
    if(index===active)return;
    const update=()=>flushSync(()=>setActive(index));
    if(document.startViewTransition&&!matchMedia('(prefers-reduced-motion: reduce)').matches&&document.querySelector('.icf-motion-system')?.getAttribute('data-motion')==='playing')document.startViewTransition(update);
    else setActive(index);
  }
  return <div className="hub-dashboard expanded-dashboard">
    <div className="dashboard-tabs" role="group" aria-label="Áreas do painel">
      {sections.map((section, index) => <button key={section.label} type="button" aria-pressed={active === index} onClick={() => select(index)}>{section.label}</button>)}
    </div>
    <div className="dashboard-section" style={{viewTransitionName:'icf-dashboard-panel'}} key={activeSection.label}>{activeSection.content}</div>
  </div>;
}

export function DashboardLink({ page, children, onNavigate }: { page: Tab; children?: ReactNode; onNavigate: Navigate }) {
  return <button type="button" className="hub-shortcut" onClick={event => onNavigate(page, event.currentTarget)}>
    {children ?? hubPages[page].label}<ArrowUpRight size={15} aria-hidden="true" />
  </button>;
}

export function InsightList({ title, context, rows, onNavigate }: {
  title: string;
  context?: string;
  rows: { title: string; detail: string; page: Tab }[];
  onNavigate: Navigate;
}) {
  return <section className="insight-panel insight-list">
    <header className="insight-heading"><div><h2>{title}</h2>{context && <p>{context}</p>}</div></header>
    {rows.map(row => {
      const Icon = hubPages[row.page].icon;
      return <button key={row.title} type="button" className="hub-nav-link" onClick={event => onNavigate(row.page, event.currentTarget)}>
        <span className="hub-nav-icon"><Icon size={17} aria-hidden="true" /></span>
        <span><strong>{row.title}</strong><small>{row.detail}</small></span>
        <ArrowUpRight size={15} className="hub-nav-arrow" aria-hidden="true" />
      </button>;
    })}
  </section>;
}

export function ClientOperations({ onNavigate }: { onNavigate: Navigate }) {
  return <div className="insight-grid">
    <InsightList title="Dados e integrações" onNavigate={onNavigate} rows={[
      { title: 'Envio manual e importação', detail: 'Registre indicadores ou teste a seleção de arquivos.', page: 'data' },
      { title: 'Kommo e Reportei', detail: 'Conectores previstos para vendas e marketing.', page: 'integrations' },
      { title: 'Matriz e filiais', detail: 'Consulte unidades e estrutura da empresa fictícia.', page: 'setup' },
    ]} />
    <InsightList title="Conta e apoio" onNavigate={onNavigate} rows={[
      { title: 'ICF Coach', detail: 'Prévia com fontes selecionadas e revisão humana, para plano elegível.', page: 'coach' },
      { title: 'Apoio consultivo', detail: 'Consulte a opção de falar com a iLimit.', page: 'support' },
      { title: 'Plano e IA', detail: 'Veja o plano demonstrativo e a opção de evolução.', page: 'account' },
      { title: 'Notificações', detail: 'Acompanhe as atualizações da empresa nesta sessão.', page: 'notifications' },
      { title: 'Privacidade', detail: 'Solicite operações e acompanhe seus dados fictícios.', page: 'governance' },
    ]} />
  </div>;
}

export function ManagementOperations({ companies, onNavigate }: { companies: Company[]; onNavigate: Navigate }) {
  const attention = companies.find(company => company.status === 'Atenção');
  const onboarding = companies.find(company => company.status === 'Onboarding');
  const pending = [
    ...(attention ? [{ title: attention.name, detail: 'Empresa sinalizada como “Atenção” na carteira.', page: 'companies' as const }] : []),
    ...(onboarding ? [{ title: onboarding.name, detail: 'Onboarding em andamento.', page: 'companies' as const }] : []),
    { title: 'Apoio especializado', detail: 'Consulte o fluxo demonstrativo de apoio.', page: 'support' as const },
  ];
  return <div className="insight-grid">
    <section className="insight-panel">
      <header className="insight-heading"><div><h2>Empresas por consultor</h2><p>Contagem da carteira demonstrativa</p></div></header>
      <WorkloadChart companies={companies} />
      <DashboardLink page="companies" onNavigate={onNavigate}>Ver carteira</DashboardLink>
    </section>
    <InsightList title="Pontos de acompanhamento" onNavigate={onNavigate} rows={pending} />
    <InsightList title="Relatórios e evolução" onNavigate={onNavigate} rows={[
      { title: 'Histórico de diagnósticos', detail: 'Consulte períodos e contexto dos registros simulados.', page: 'history' },
      { title: 'Relatório executivo', detail: 'Prepare uma prévia para apresentação.', page: 'reports' },
    ]} />
    <InsightList title="Administração" onNavigate={onNavigate} rows={[
      { title: 'Consultores e capacidade informada', detail: 'Volumes, pendências e histórico de planejamento.', page: 'consultants' },
      { title: 'Integrações', detail: 'Consulte fontes previstas e estado dos conectores.', page: 'integrations' },
      { title: 'Privacidade e governança', detail: 'Solicitações, políticas e controles demonstrativos.', page: 'governance' },
    ]} />
  </div>;
}
