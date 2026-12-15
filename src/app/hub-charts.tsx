import { useId, useState } from 'react';
import {useConsultants} from './use-crm-session';
import { dimensions, type Company } from '@/lib/mock';
import type { BusinessUnit } from './hub-company-setup';
import {MotionNumber} from './hub-motion';

const months = ['Jul', 'Ago', 'Set', 'Out', 'Nov', 'Dez'];
const money = new Intl.NumberFormat('pt-BR', { style: 'currency', currency: 'BRL', maximumFractionDigits: 0 });

export function RevenueChart({ units }: { units: BusinessUnit[] }) {
  const gradient = useId();
  const [unit, setUnit] = useState('all');
  const [month, setMonth] = useState(months.length - 1);
  const [mode,setMode]=useState<'area'|'bars'>('area');
  const selectedUnits = unit === 'all' ? units : units.filter(item=>item.id===unit);
  const availableUnits = selectedUnits.filter(item=>item.revenue);
  const hasData = availableUnits.length > 0;
  const values = months.map((_,index)=>availableUnits.reduce((sum,item)=>sum+(item.revenue?.[index]??0),0));
  const unitName = unit==='all'?'Todas as unidades':selectedUnits[0]?.name??'Unidade indisponível';
  const ceiling = Math.max(1,...values)*1.1;
  const points = values.map((value, index) => [10 + index * 84, 136 - 122 * value / ceiling]);
  const path = points.map(([x,y],index)=>index?`C${(points[index-1][0]+x)/2} ${points[index-1][1]},${(points[index-1][0]+x)/2} ${y},${x} ${y}`:`M${x} ${y}`).join(' ');

  return (
    <section className="insight-panel chart-panel">
      <header className="insight-heading">
        <div><span className="motion-overline">PERFORMANCE ILUSTRATIVA</span><h2>Receita por mês</h2><p>Jul–Dez 2026 · dados fictícios</p></div>
        <select aria-label="Unidade da receita" value={unit} onChange={event => setUnit(event.target.value)}>
          <option value="all">Todas as unidades</option>
          {units.map(item => <option key={item.id} value={item.id}>{item.name}</option>)}
        </select>
      </header>
      <p className="chart-readout"><strong>{hasData?<MotionNumber value={values[month]*1000} kind="currency"/>:'Sem dados de receita'}</strong><span>{months[month]} · {unitName}</span></p>
      {unit==='all'&&<p className="helper revenue-coverage">{availableUnits.length} de {units.length} unidades com dados no período.</p>}
      <div className="motion-chart-mode" role="group" aria-label="Visualização da receita"><button type="button" aria-pressed={mode==='area'} onClick={()=>setMode('area')}>Curva</button><button type="button" aria-pressed={mode==='bars'} onClick={()=>setMode('bars')}>Barras</button></div>
      {hasData&&<div className="revenue-plot">
        <svg viewBox="0 0 440 146" aria-hidden="true">
          <defs><linearGradient id={gradient} x2="0" y2="1"><stop stopColor="#f2c85d" stopOpacity=".32"/><stop offset="1" stopColor="#f2c85d" stopOpacity=".025"/></linearGradient></defs>
          {[24, 60, 98, 136].map(y => <line key={y} x1="0" x2="440" y1={y} y2={y} className="chart-gridline"/>)}
          {mode==='area'?<g key={unit}>
            <path className="chart-area" d={`${path} L430 136 H10 Z`} fill={`url(#${gradient})`}/>
            <path className="chart-trace" d={path} pathLength="100" fill="none" stroke="currentColor" strokeWidth="3" strokeLinejoin="round"/>
          </g>:<g className="revenue-columns" key={`${unit}-bars`}>{values.map((value,index)=><rect key={index} x={points[index][0]-17} y={points[index][1]} width="34" height={136-points[index][1]} rx="5" fill={month===index?'var(--gold-bright)':'var(--motion-cyan)'} opacity={month===index?1:.55} style={{'--bar-delay':`${index*60}ms`} as React.CSSProperties}/>)}</g>}
          <line x1={points[month][0]} x2={points[month][0]} y1={points[month][1]} y2="136" className="chart-guide"/>
          <circle cx={points[month][0]} cy={points[month][1]} r="5" className="chart-point"/>
        </svg>
        <div className="chart-months" role="group" aria-label="Mês da receita">
          {months.map((label, index) => <button key={label} type="button" aria-label={`${label}: ${money.format(values[index] * 1000)}`} aria-pressed={month === index}
            onPointerEnter={event => { if (event.pointerType === 'mouse') setMonth(index); }} onFocus={() => setMonth(index)} onClick={() => setMonth(index)}>{label}</button>)}
        </div>
      </div>}
    </section>
  );
}

function polar(index: number, radius: number) {
  const angle = index * 2 * Math.PI / dimensions.length - Math.PI / 2;
  return [100 + Math.cos(angle) * radius, 100 + Math.sin(angle) * radius] as const;
}

export function MaturityChart() {
  return (
    <section className="insight-panel chart-panel">
      <header className="insight-heading"><div><h2>Maturidade ICF</h2><p>Sete dimensões · valores ilustrativos</p></div></header>
      <div className="radar-layout">
        <svg viewBox="0 0 200 200" aria-hidden="true">
          {[20, 40, 60, 80].map(radius => <polygon key={radius} points={dimensions.map((_, index) => polar(index, radius).join(',')).join(' ')} className="radar-grid"/>)}
          {dimensions.map(({ name }, index) => {
            const [x, y] = polar(index, 80);
            return <line key={name} x1="100" y1="100" x2={x} y2={y} className="chart-gridline"/>;
          })}
          {dimensions.map(({ name, score }, index) => {
            if (score === null) return null;
            const next = (index + 1) % dimensions.length;
            const [x, y] = polar(index, score * .8);
            const nextScore = dimensions[next].score;
            return <g key={name}>
              {nextScore !== null && <path pathLength="100" className="chart-trace" d={`M${x},${y} L${polar(next, nextScore * .8).join(',')}`} stroke="currentColor" strokeWidth="2"/>}
              <circle cx={x} cy={y} r="3.5" className="chart-point"/>
            </g>;
          })}
        </svg>
        <dl className="radar-values">
          {dimensions.map(({ name, score }) => <div key={name}><dt>{name}</dt><dd>{score === null ? 'Sem dados' : `${score}%`}</dd></div>)}
        </dl>
      </div>
    </section>
  );
}

const statusColors = { 'Em acompanhamento': 'var(--mint)', Onboarding: 'var(--gold-bright)', Atenção: 'var(--coral)' };
export const portfolioStatuses = ['Em acompanhamento', 'Onboarding', 'Atenção'] as const;

export function PortfolioChart({ companies }: { companies: Company[] }) {
  let offset = 0;
  return (
    <div className="portfolio-chart">
      <div className="portfolio-ring"><svg viewBox="0 0 120 120" aria-hidden="true">
        <circle cx="60" cy="60" r="48" pathLength="100" fill="none" stroke="var(--line)" strokeWidth="8"/>
        {portfolioStatuses.map(status => {
          const share = companies.length ? 100 * companies.filter(company => company.status === status).length / companies.length : 0;
          const start = offset;
          offset += share;
          return share > 0 && <circle key={status} className="portfolio-segment" cx="60" cy="60" r="48" pathLength="100" transform="rotate(-90 60 60)"
            fill="none" stroke={statusColors[status]} strokeWidth="9" strokeDasharray={`${Math.max(0, share - 2)} 100`} strokeDashoffset={-start}/>;
        })}
      </svg><span className="portfolio-ring-total"><strong><MotionNumber value={companies.length}/></strong><small>empresas</small></span></div>
      <dl>
        {portfolioStatuses.map(status => <div key={status}><dt><i style={{ background: statusColors[status] }}/>{status}</dt><dd>{companies.filter(company => company.status === status).length}</dd></div>)}
      </dl>
    </div>
  );
}

export function WorkloadChart({ companies }: { companies: Company[] }) {
  const consultants = useConsultants();
  return <div className="workload-chart">
    {consultants.map(consultant => {
      const count = companies.filter(company => company.consultant === consultant).length;
      return <div key={consultant}><span>{consultant}</span><i aria-hidden="true"><span style={{ width: `${companies.length ? 100 * count / companies.length : 0}%` }}/></i><strong>{count}</strong></div>;
    })}
  </div>;
}
