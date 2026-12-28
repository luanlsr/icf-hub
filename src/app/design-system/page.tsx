'use client';
import '../hub-motion.css';
import '../hub-studio.css';
import {useEffect,useState} from 'react';
import Link from 'next/link';
import {ArrowLeft,ArrowUpRight,CheckCircle2,RefreshCw,Sparkles} from 'lucide-react';
import {MotionControl,MotionSurface,MotionSystem} from '../hub-motion';
import {ClientMotionStats,DimensionOrbit,ExecutionMatrix,PortfolioNetwork} from '../hub-motion-widgets';
import {RevenueChart,PortfolioChart} from '../hub-charts';
import {companies,actions} from '@/lib/mock';
import {initialBusinessUnits} from '../hub-company-setup';
import {hubPages,type Navigate} from '../hub-navigation';
import {RetailStudio} from '../hub-retail';
import {RelationshipOverview} from '../hub-crm';
import {useCrmSession} from '../use-crm-session';
import '../hub-shell.css';
import '../hub-insights.css';

function LoadingDemo() {
  const [progress,setProgress]=useState(0),[running,setRunning]=useState(false);
  useEffect(()=>{if(!running)return;const timer=setTimeout(()=>{setProgress(value=>Math.min(100,value+25));if(progress>=75)setRunning(false);},400);return ()=>clearTimeout(timer);},[progress,running]);
  return <MotionSurface tone="gold"><header className="motion-widget-heading"><div><span className="motion-overline">FEEDBACK DE PROCESSAMENTO</span><h2>Carregamento com identidade</h2><p>Demonstração visual · nenhum dado é processado</p></div><Sparkles size={19} aria-hidden="true"/></header><div className="motion-demo-loading"><header><img src="/icons/ilimit.svg" width="35" height="37" alt="iLimit"/><div><strong>{running?'Organizando o contexto…':progress===100?'Cena concluída':'Pronto para começar'}</strong><small>{running?'A composição avança em quatro etapas.':'O movimento acompanha o estado da interface.'}</small></div>{progress===100&&<CheckCircle2 size={20} color="var(--mint)" aria-hidden="true"/>}</header><progress value={progress} max={100} aria-label="Progresso da demonstração visual"/></div><button className="secondary-button" type="button" disabled={running} onClick={()=>{setProgress(0);setRunning(true);}}>{running?'Demonstrando…':'Simular carregamento'}</button></MotionSurface>;
}

export default function DesignSystemPage() {
  const [demoCompanies, setDemoCompanies] = useState(companies);
  const crm = useCrmSession(demoCompanies, setDemoCompanies);
  const [scene,setScene]=useState(0),[feedback,setFeedback]=useState('Explore os gráficos, selecione uma dimensão ou use os controles.');
  const navigate:Navigate=tab=>setFeedback(`Componente selecionado: ${hubPages[tab].label}. Abra o Hub para usar o fluxo completo.`);
  useEffect(()=>{document.title='Motion Lab | ICF Hub';},[]);
  return <MotionSystem><main className="motion-lab-page"><nav className="motion-lab-nav" aria-label="Navegação do design system"><Link href="/"><img src="/icons/ilimit.svg" width="30" height="32" alt="iLimit"/>ICF Hub <span className="motion-overline">/ MOTION LAB</span></Link><MotionControl/><Link className="motion-lab-link" href="/login" style={{marginRight:0,fontSize:11}}><ArrowLeft size={14} aria-hidden="true"/>Voltar ao Hub</Link></nav>
    <header className="motion-lab-hero"><div><span className="motion-overline">DESIGN SYSTEM · AZUL PROFUNDO / OURO / MOVIMENTO</span><h1>Inteligência que<br/><span>ganha movimento.</span></h1><p>Vidro azul, luz direcionada e componentes que revelam os dados em sequência. A mesma base visual usada nos dashboards da iLimit e do cliente.</p></div><button className="secondary-button" type="button" onClick={()=>setScene(value=>value+1)}><RefreshCw size={15} aria-hidden="true"/>Repetir cena</button></header>
    <div className="motion-lab-stack" key={scene}>
      <RetailStudio units={initialBusinessUnits} onNavigate={navigate} detail/>
      <RelationshipOverview companies={demoCompanies} crm={crm} onNavigate={navigate} onOpen={company=>setFeedback(`Empresa fictícia selecionada: ${company.name}.`)}/>
      <ClientMotionStats units={initialBusinessUnits} metrics={0} answered={0} questions={7} actions={actions} onNavigate={navigate}/>
      <div className="motion-feature-grid"><RevenueChart units={initialBusinessUnits}/><DimensionOrbit onNavigate={navigate}/></div>
      <p className="motion-lab-feedback" role="status">{feedback}</p>
      <div className="motion-lab-section-title"><h2>Uma linguagem, várias composições.</h2><span>Foco, toque e mouse · dados fictícios</span></div>
      <div className="motion-feature-grid"><PortfolioNetwork companies={companies} onOpen={company=>setFeedback(`Empresa fictícia selecionada: ${company.name}.`)}/><MotionSurface className="motion-portfolio-distribution"><header className="motion-widget-heading"><div><span className="motion-overline">GRÁFICOS E CONTEXTO</span><h2>Distribuição da carteira</h2><p>Contagens da demonstração por estado</p></div><ArrowUpRight size={18} aria-hidden="true"/></header><PortfolioChart companies={companies}/></MotionSurface></div>
      <div className="motion-feature-grid"><ExecutionMatrix actions={actions} onNavigate={navigate}/><LoadingDemo/></div>
      <MotionSurface><header className="motion-widget-heading"><div><span className="motion-overline">FUNDAÇÃO VISUAL</span><h2>Tokens compartilhados</h2><p>Fundo definido por você; dourado preservado; ciano e violeta como apoio visual.</p></div></header><ul className="motion-token-list">{[{label:'Azul principal',value:'#00002D',note:'Fundo do produto'},{label:'Superfície',value:'#000038',note:'Base dos componentes'},{label:'Ouro',value:'#D9AD3F',note:'Ação e destaque'},{label:'Ciano',value:'#69E5E2',note:'Dados e conexões'}].map(token=><li key={token.label}><i className="motion-token-swatch" style={{background:token.value}}/><b>{token.label}</b><code>{token.value}</code><small>{token.note}</small></li>)}</ul><ul className="motion-token-list">{[{label:'Microinteração',value:'160 ms',note:'Hover e pressionamento'},{label:'Alternância',value:'320 ms',note:'Mudança de estado'},{label:'Entrada',value:'560 ms',note:'Revelação progressiva'},{label:'Sequência',value:'45 ms',note:'Intervalo entre cards'}].map(token=><li key={token.label}><code>{token.value}</code><b>{token.label}</b><small>{token.note}</small></li>)}</ul></MotionSurface>
      <p className="helper">Movimentos persistentes podem ser pausados no topo. Animações fora da área visível são interrompidas; a preferência de movimento reduzido do dispositivo é respeitada. Valores financeiros e de maturidade são ilustrativos; contagens não representam previsão ou score oficial.</p>
    </div>
  </main></MotionSystem>;
}
