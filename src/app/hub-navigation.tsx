import { useEffect, useId, useRef, useState, type MouseEvent } from 'react';
import {
  Bell, Building2, ChevronDown, ChevronRight, ClipboardList, Database, FileText,
  Gauge, Handshake, History, LayoutDashboard, LockKeyhole, Menu, Plug,
  Columns3, Store, Network, Settings2, Sparkles, Target, Trophy, UsersRound, Workflow, X, type LucideIcon,
} from 'lucide-react';
import { dimensionLinks, type DimensionTab } from './hub-dimension-links';

export type Area = 'management' | 'client';

export const hubPages = {
  ...Object.fromEntries(dimensionLinks.map(dimension => [dimension.tab, { label: dimension.name, icon: dimension.icon }])) as Record<DimensionTab, { label: string; icon: LucideIcon }>,
  overview: { label: 'Visão geral', icon: LayoutDashboard },
  crm: { label: 'CRM e agenda', icon: Columns3 },
  operations: { label: 'CRM comercial e Work', icon: Workflow },
  organization: { label: 'Estrutura da iLimit', icon: Network },
  retail: { label: 'Produtos e lojas', icon: Store },
  companies: { label: 'Empresas', icon: Building2 },
  consultants: { label: 'Consultores', icon: UsersRound },
  diagnostic: { label: 'Diagnóstico', icon: ClipboardList },
  actions: { label: 'Planos de ação', icon: Target },
  goals: { label: 'Metas', icon: Target },
  onboarding: { label: 'Onboarding', icon: Sparkles },
  data: { label: 'Dados e métricas', icon: Database },
  priorities: { label: 'Prioridades', icon: Gauge },
  progress: { label: 'Progresso e XP', icon: Trophy },
  coach: { label: 'ICF Coach', icon: Sparkles },
  support: { label: 'Apoio consultivo', icon: Handshake },
  account: { label: 'Plano e privacidade', icon: LockKeyhole },
  governance: { label: 'Privacidade e governança', icon: LockKeyhole },
  setup: { label: 'Estrutura da empresa', icon: Settings2 },
  history: { label: 'Histórico', icon: History },
  integrations: { label: 'Integrações', icon: Plug },
  reports: { label: 'Relatórios', icon: FileText },
  pilot: { label: 'Piloto iLimit', icon: ClipboardList },
  manual: { label: 'Manual ICF', icon: FileText },
  notifications: { label: 'Notificações', icon: Bell },
};

export type Tab = keyof typeof hubPages;
export type Navigate = (tab: Tab, origin?: HTMLElement) => void;

const groups: Record<Area, { label: string; tabs: Tab[] }[]> = {
  management: [
    { label: 'Carteira', tabs: ['crm', 'operations', 'companies', 'consultants', 'organization', 'history', 'reports'] },
    { label: 'Operação', tabs: ['pilot', 'manual', 'integrations', 'support', 'notifications', 'account', 'governance'] },
  ],
  client: [
    { label: 'Diagnóstico', tabs: ['diagnostic', 'priorities', ...dimensionLinks.map(dimension => dimension.tab), 'coach'] },
    { label: 'Plano', tabs: ['goals', 'actions', 'progress'] },
    { label: 'Dados', tabs: ['data', 'retail', 'integrations', 'history', 'reports'] },
    { label: 'Conta', tabs: ['onboarding', 'setup', 'notifications', 'account', 'governance', 'support'] },
  ],
};

export const areaNames = { management: 'iLimit Management', client: 'Portal do Cliente' };

export function HubNavigation({ area, tab, onNavigate, menuOpen, onMenuOpen }: {
  area: Area;
  tab: Tab;
  onNavigate: Navigate;
  menuOpen: boolean;
  onMenuOpen: (open:boolean)=>void;
}) {
  const setMenuOpen=onMenuOpen;
  const [collapsed,setCollapsed]=useState<string[]>(['Diagnóstico','Plano','Dados','Conta']);
  const groupId=useId();
  const menuButton = useRef<HTMLButtonElement>(null);
  const menu = useRef<HTMLElement>(null);
  useEffect(() => {
    if (menuOpen) menu.current?.querySelector('button')?.focus();
  }, [menuOpen]);
  useEffect(()=>{
    if(!menuOpen) return;
    const previous=document.body.style.overflow;document.body.style.overflow='hidden';
    return ()=>{document.body.style.overflow=previous;};
  },[menuOpen]);
  useEffect(()=>{
    const group=groups[area].find(item=>item.tabs.includes(tab));
    if(group) setCollapsed(current=>current.filter(label=>label!==group.label));
  },[area,tab]);
  useEffect(()=>{
    const query=window.matchMedia('(max-width: 850px)');
    const closeOnDesktop=()=>{if(!query.matches){setMenuOpen(false);if(menuOpen) menu.current?.querySelector<HTMLElement>('[aria-current="page"]')?.focus();}};
    closeOnDesktop();query.addEventListener('change',closeOnDesktop);
    return ()=>query.removeEventListener('change',closeOnDesktop);
  },[menuOpen,setMenuOpen]);

  function link(page: Tab, label = page==='account'&&area==='management'?'Planos e recursos':hubPages[page].label) {
    const Icon = hubPages[page].icon;
    function select(event: MouseEvent<HTMLButtonElement>) {
      setMenuOpen(false);
      if (tab === page) {
        if (menuOpen) menuButton.current?.focus();
        return;
      }
      onNavigate(page, event.currentTarget.querySelector<HTMLElement>('.hub-nav-icon') ?? event.currentTarget);
    }
    return (
      <button key={page} type="button" className="hub-nav-link" aria-current={tab === page ? 'page' : undefined} onClick={select}>
        <span className="hub-nav-icon"><Icon size={17} aria-hidden="true" /></span>
        <span>{label}</span>
        <ChevronRight className="hub-nav-arrow" size={14} aria-hidden="true" />
      </button>
    );
  }

  return (
    <aside className="hub-sidebar" data-menu-open={menuOpen} role={menuOpen?'dialog':undefined} aria-modal={menuOpen?true:undefined} aria-label={menuOpen?'Navegação principal':undefined} onKeyDown={event => {
      if (event.key === 'Escape' && menuOpen) {
        setMenuOpen(false);
        menuButton.current?.focus();
      }
    }}>
      <button className="hub-menu-backdrop" type="button" tabIndex={-1} aria-label="Fechar menu" onClick={() => {
        setMenuOpen(false);
        menuButton.current?.focus();
      }} />
      <nav ref={menu} className="hub-nav" id="hub-navigation" aria-label="Menu completo">
        <div className="hub-wordmark"><img src="/icons/ilimit.svg" width="38" height="39" alt="iLimit" data-brand-destination /><strong>ICF Hub</strong></div>
        {link('overview', area === 'client' ? 'Início' : 'Visão geral')}
        {groups[area].map((group,index) => (
          <div key={group.label} className="hub-nav-group">
            <button type="button" className="hub-nav-group-toggle" aria-expanded={!collapsed.includes(group.label)} aria-controls={`${groupId}-${index}`} onClick={()=>setCollapsed(current=>current.includes(group.label)?current.filter(label=>label!==group.label):[...current,group.label])}>{group.label}<ChevronDown size={15} aria-hidden="true" /></button>
            <div id={`${groupId}-${index}`} hidden={collapsed.includes(group.label)}>{group.tabs.map(page => link(page))}</div>
          </div>
        ))}
      </nav>
      <nav className="hub-mobile-nav" aria-label="Acesso rápido">
        {link('overview', 'Início')}
        {area === 'client' ? link('diagnostic') : link('companies')}
        {area === 'client' ? link('actions', 'Plano') : link('crm', 'CRM')}
        <button ref={menuButton} className="hub-nav-link" type="button" aria-expanded={menuOpen} aria-controls="hub-navigation" onClick={() => setMenuOpen(!menuOpen)}>
          <span className="hub-nav-icon">{menuOpen ? <X size={18} /> : <Menu size={18} />}</span>
          <span>{menuOpen ? 'Fechar' : 'Menu'}</span>
        </button>
      </nav>
    </aside>
  );
}
