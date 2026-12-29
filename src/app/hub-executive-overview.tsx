import { ArrowRight, BarChart3, CalendarDays, CheckCircle2, CircleAlert, Target, UsersRound, Workflow } from 'lucide-react';
import { funnelRate, funnelSalesPlan, funnelTotals, type FunnelRecord, type FunnelSalesTarget } from '@/lib/commercial-funnel';
import { formatActionDate, type Company, type PlanAction } from '@/lib/mock';
import type { PortfolioFacts } from '@/lib/portfolio';
import type { BusinessUnit } from './hub-company-setup';
import type { Goal } from './hub-goals';
import type { Navigate, Tab } from './hub-navigation';
import type { CrmSession } from './use-crm-session';
import { useDemoState } from './use-demo-state';
import { getOverdueActions, useBusinessDate } from './hub-action-deadlines';

const number = new Intl.NumberFormat('pt-BR');
const percent = new Intl.NumberFormat('pt-BR', { style: 'percent', maximumFractionDigits: 1 });

function OpenLink({ page, children, onNavigate }: { page: Tab; children: React.ReactNode; onNavigate: Navigate }) {
  return <button type="button" className="executive-link" onClick={event => onNavigate(page, event.currentTarget)}>{children}<ArrowRight size={16} aria-hidden="true" /></button>;
}

function Stat({ icon: Icon, label, value, detail }: { icon: typeof Target; label: string; value: string; detail: string }) {
  return <article className="executive-stat"><div className="executive-stat-top"><span>{label}</span><i><Icon size={19} aria-hidden="true" /></i></div><strong>{value}</strong><small>{detail}</small></article>;
}

export function ClientExecutiveOverview({ units, actions, goals, onNavigate, onOpenOverdue }: {
  units: BusinessUnit[]; actions: PlanAction[]; goals: Goal[]; onNavigate: Navigate; onOpenOverdue: (source?: HTMLElement) => void;
}) {
  const [records] = useDemoState<FunnelRecord[]>('commercialFunnel');
  const [targets] = useDemoState<FunnelSalesTarget[]>('commercialSalesTargets');
  const period = records.map(record => record.period).sort().at(-1) ?? '';
  const ids = units.map(unit => unit.id);
  const current = funnelTotals(records, period, ids);
  const plan = funnelSalesPlan(records, targets, period, ids);
  const rate = current ? funnelRate(current.sales, current.received) : null;
  const today = useBusinessDate();
  const overdue = getOverdueActions(actions, today);
  const pending = [...overdue, ...actions.filter(action => !action.completed && !overdue.some(item => item.id === action.id))];
  const completed = actions.length - pending.length;
  return <div className="executive-overview">
    <div className="executive-stats">
      <Stat icon={UsersRound} label="Leads recebidos" value={current ? number.format(current.received) : '—'} detail={period || 'Sem período disponível'} />
      <Stat icon={BarChart3} label="Vendas" value={current ? number.format(current.sales) : '—'} detail="No último período disponível" />
      <Stat icon={Workflow} label="Conversão" value={rate === null ? '—' : percent.format(rate)} detail="Do lead à venda" />
      <Stat icon={CircleAlert} label="Ações atrasadas" value={number.format(overdue.length)} detail={`${pending.length} ações em aberto`} />
    </div>
    <div className="executive-grid">
      <section className="executive-panel"><header><div><span className="executive-kicker">COMERCIAL</span><h2>Metas de vendas</h2></div><Target size={20} aria-hidden="true" /></header>
        <div className="executive-goals">{plan.levels.map(item => {
          const progress = item.target && plan.sales !== null ? Math.min(100, plan.sales / item.target * 100) : null;
          return <div key={item.level}>
            <div className="executive-goal-label"><span>{item.level.toUpperCase()}</span><strong>{item.target === null ? 'Sem meta' : `${number.format(item.target)} vendas`}</strong></div>
            {progress !== null && <div className="executive-goal-track" role="progressbar" aria-label={item.level.toUpperCase()} aria-valuenow={Math.round(progress)} aria-valuemin={0} aria-valuemax={100}><i style={{ width: `${progress}%` }} /></div>}
            <small>{item.remaining === null ? 'Sem base comparável' : item.remaining === 0 ? 'Meta atingida' : `${number.format(item.remaining)} vendas restantes`}</small>
          </div>;
        })}</div>
      </section>
      <section className="executive-panel"><header><div><span className="executive-kicker">EXECUÇÃO</span><h2>Próximas ações</h2></div><CheckCircle2 size={20} aria-hidden="true" /></header>
        <ul className="executive-list">{pending.slice(0, 3).map(action => <li key={action.id}><div><strong>{action.title}</strong><small>{action.owner} · {formatActionDate(action.due)}</small></div></li>)}</ul>
        {!pending.length && <p>Nenhuma ação em aberto.</p>}
        {overdue.length > 0 && <button className="executive-link" type="button" onClick={event => onOpenOverdue(event.currentTarget)}>Ver atrasadas <ArrowRight size={16} /></button>}
        <OpenLink page="actions" onNavigate={onNavigate}>Abrir plano</OpenLink>
      </section>
    </div>
    <div className="executive-footer"><span>{completed} de {actions.length} ações concluídas</span><span>{goals.length} {goals.length === 1 ? 'meta cadastrada' : 'metas cadastradas'}</span><span>{units.length} {units.length === 1 ? 'unidade' : 'unidades'}</span></div>
  </div>;
}

export function ManagementExecutiveOverview({ companies, crm, onNavigate, onOpenCompany }: {
  companies: Company[]; crm: CrmSession; facts?: PortfolioFacts[]; onNavigate: Navigate; onOpenCompany: (company: Company, button: HTMLElement) => void;
}) {
  const agenda = crm.agenda.filter(item => !item.done).sort((a, b) => a.date.localeCompare(b.date));
  return <div className="executive-overview">
    <div className="executive-stats executive-stats-three">
      <Stat icon={UsersRound} label="Empresas" value={number.format(companies.length)} detail="Na carteira" />
      <Stat icon={Workflow} label="Em acompanhamento" value={number.format(companies.filter(company => company.status === 'Em acompanhamento').length)} detail="Empresas na etapa" />
      <Stat icon={CalendarDays} label="Retornos pendentes" value={number.format(agenda.length)} detail="Agenda da equipe" />
    </div>
    <div className="executive-grid">
      <section className="executive-panel"><header><div><span className="executive-kicker">CARTEIRA</span><h2>Empresas</h2></div><UsersRound size={20} /></header>
        <ul className="executive-list">{companies.slice(0, 5).map(company => <li key={company.id}><button type="button" onClick={event => onOpenCompany(company, event.currentTarget)}><span><strong>{company.name}</strong><small>{company.sector} · {company.consultant}</small></span><ArrowRight size={16} /></button></li>)}</ul>
        <OpenLink page="companies" onNavigate={onNavigate}>Abrir carteira</OpenLink>
      </section>
      <section className="executive-panel"><header><div><span className="executive-kicker">AGENDA</span><h2>Próximos retornos</h2></div><CalendarDays size={20} /></header>
        <ul className="executive-list">{agenda.slice(0, 4).map(item => <li key={item.id}><div><strong>{item.title}</strong><small>{companies.find(company => company.id === item.companyId)?.name} · {formatActionDate(item.date)}</small></div></li>)}</ul>
        {!agenda.length && <p>Nenhum retorno pendente.</p>}
        <OpenLink page="crm" onNavigate={onNavigate}>Abrir CRM e agenda</OpenLink>
      </section>
    </div>
  </div>;
}
