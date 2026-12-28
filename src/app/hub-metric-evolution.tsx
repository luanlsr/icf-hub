import { useState } from 'react';
import { metricSeries } from '@/lib/metric-evolution';
import type { AccessUnitDto, MetricDto } from '@/lib/access-api';

export function MetricEvolution({ records, units }: { records: MetricDto[]; units: AccessUnitDto[] }) {
  const [selected, setSelected] = useState('');
  const series = metricSeries(records);
  const key = series.has(selected) ? selected : series.keys().next().value ?? '';
  const points = series.get(key) ?? [];
  const values = points.map(point => point.metric.value);
  const min = Math.min(...values);
  const max = Math.max(...values);
  const coordinates = points.map((point, index) => ({
    x: points.length < 2 ? 240 : 20 + index * 440 / (points.length - 1),
    y: max === min ? 75 : 130 - (point.metric.value - min) * 110 / (max - min),
  }));
  return <section className="account-card">
    <h3>Evolução dos indicadores</h3>
    {!series.size ? <p>Sem indicadores registrados. Adicione uma métrica ou importe um arquivo para iniciar.</p> : <>
      <label>Indicador e escopo<select value={key} onChange={event => setSelected(event.target.value)}>
        {[...series.entries()].map(([id, values]) => {
          const row = values[0].metric;
          return <option key={id} value={id}>{row.name} · {row.dimension ?? 'Sem dimensão'} · {row.unitId
            ? units.find(unit => unit.id === row.unitId)?.name ?? 'Filial' : 'Empresa consolidada'}</option>;
        })}
      </select></label>
      {points.length < 2 && <p>Há apenas um período disponível. Registre outro período para comparar a evolução.</p>}
      <svg viewBox="0 0 480 150" role="img" aria-label="Evolução por período em ordem cronológica. Valores e origens na tabela abaixo."
        style={{ width: '100%', maxWidth: 640, color: '#79baff' }}>
        <path d="M20 135 H460" stroke="currentColor" opacity=".35" />
        {coordinates.map((point, index) => <g key={points[index].metric.id}>
          {index > 0 && !points[index].gapBefore && !points[index].sourceChanged && !points[index].overlap &&
            <line x1={coordinates[index - 1].x} y1={coordinates[index - 1].y} x2={point.x} y2={point.y} stroke="currentColor" strokeWidth="2" />}
          <circle cx={point.x} cy={point.y} r="4" fill="currentColor" />
        </g>)}
      </svg>
      <p>Os pontos seguem a ordem dos períodos. Lacunas, sobreposições e mudanças de origem interrompem a linha.</p>
      <div style={{ overflowX: 'auto' }}><table>
        <caption>Valores disponíveis em ordem de período</caption>
        <thead><tr><th>Período</th><th>Valor</th><th>Origem</th><th>Atualização</th></tr></thead>
        <tbody>{points.map(({ metric, gapBefore, sourceChanged, overlap }) => <tr key={metric.id}>
          <td>{metric.periodStart} a {metric.periodEnd}
            {gapBefore && <p>Lacuna entre períodos</p>}
            {overlap && <p>Período sobreposto</p>}
          </td>
          <td>{metric.value.toLocaleString('pt-BR', { maximumFractionDigits: 8 })} {metric.measureUnit}</td>
          <td>{metric.source ?? 'Não informada'}{sourceChanged && <p>Origem alterada</p>}</td>
          <td>{metric.createdAt.slice(0, 10)} · v{metric.version}</td>
        </tr>)}</tbody>
      </table></div>
    </>}
  </section>;
}
