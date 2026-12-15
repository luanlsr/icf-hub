import { useState } from 'react';
import { ArrowUpRight } from 'lucide-react';
import { dimensionLinks } from './hub-dimension-links';
import { MotionSurface } from './hub-motion';
import type { Navigate } from './hub-navigation';

type DimensionItem = { dimension?: string };
export function DimensionActivity({ actions, goals, metrics, initial, onNavigate }: {
  actions: DimensionItem[]; goals: DimensionItem[]; metrics: DimensionItem[]; initial: 'Ações'|'Metas'|'Indicadores'; onNavigate:Navigate;
}) {
  const [measure,setMeasure] = useState(initial);
  const rows = { Ações:actions, Metas:goals, Indicadores:metrics }[measure];
  const points = dimensionLinks.map(d => ({ ...d, count:rows.filter(item=>item.dimension===d.name).length }));
  const max = Math.max(1,...points.map(p=>p.count));
  return <MotionSurface className="dimension-activity" tone="violet"><div className="studio-toolbar"><div><span className="motion-overline">REGISTROS DA SESSÃO</span><h2>Distribuição por dimensão</h2></div>
    <div className="motion-chart-mode" role="group" aria-label="Série por dimensão">{(['Ações','Metas','Indicadores'] as const).map(key=><button type="button" aria-pressed={measure===key} key={key} onClick={()=>setMeasure(key)}>{key}</button>)}</div></div>
    <div className="dimension-stems">{points.map((p,i)=><button type="button" key={p.id} aria-label={`${p.name}, ${p.count} registros de ${measure}. Abrir dimensão`} onClick={e=>onNavigate(p.tab,e.currentTarget)}>
      <span className="stem-plot" aria-hidden="true"><i style={{height:`${6+54*p.count/max}px`,background:['#ac9efc','#79deda','#f0c76c'][i%3]}}/><b>{p.count}</b></span>
      <span>{p.name}</span><ArrowUpRight size={12} aria-hidden="true"/></button>)}</div>
    {rows.length===0&&<p className="helper">Nenhum registro de {measure.toLocaleLowerCase('pt-BR')} nesta sessão.</p>}
  </MotionSurface>;
}
