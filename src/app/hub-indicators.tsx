import { useEffect, useState } from 'react';
import { dimensions } from '@/lib/mock';
import { dataTimestamp, scopeName, type MetricRecord } from '@/lib/data-workspace';
import { indicatorSeriesKey, indicatorTimeline } from '@/lib/indicator-analysis';
import type { BusinessUnit } from './hub-company-setup';
import type { Navigate } from './hub-navigation';
import './hub-indicators.css';

const emptyFilters = { unit: '', dimension: '', from: '', to: '', responsible: '' };
type Filters = typeof emptyFilters;
const monthPattern = /^\d{4}-(0[1-9]|1[0-2])$/;
const number = new Intl.NumberFormat('pt-BR', { maximumFractionDigits: 6 });

export function IndicatorExplorer({ records, company, units, onNavigate }: {
  records: MetricRecord[]; company: { id: string; name: string }; units: BusinessUnit[]; onNavigate: Navigate;
}) {
  const [filters, setFilters] = useState<Filters>(emptyFilters);
  const [series, setSeries] = useState('');
  const [ready, setReady] = useState(false);
  const rows = records.filter(record => record.companyId === company.id).map(record => record.versions[0]);
  const owners = [...new Set(rows.map(row => row.responsible))].sort();
  useEffect(() => {
    const params = new URLSearchParams(window.location.search);
    const unit = params.get('icf-unit') ?? '';
    const dimension = params.get('icf-dimension') ?? '';
    const responsible = params.get('icf-responsible') ?? '';
    const from = params.get('icf-from') ?? '';
    const to = params.get('icf-to') ?? '';
    setFilters({ unit: unit === 'all' || units.some(item => item.id === unit) ? unit : '',
      dimension: dimensions.some(item => item.name === dimension) ? dimension : '',
      responsible: rows.some(row => row.responsible === responsible) ? responsible : '',
      from: monthPattern.test(from) ? from : '', to: monthPattern.test(to) ? to : '' });
    setReady(true);
    // A leitura ocorre ao abrir a aba; alterações posteriores são controladas pelo formulário.
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, []);
  function update(next: Filters) {
    setFilters(next);
    const url = new URL(window.location.href);
    Object.entries(next).forEach(([key, value]) => {
      if (value) url.searchParams.set(`icf-${key}`, value);
      else url.searchParams.delete(`icf-${key}`);
    });
    window.history.replaceState(window.history.state, '', url);
  }
  const invalidRange = Boolean(filters.from && filters.to && filters.from > filters.to);
  const filtered = invalidRange ? [] : rows.filter(row =>
    (!filters.unit || row.unitId === filters.unit) && (!filters.dimension || row.dimension === filters.dimension)
    && (!filters.from || row.period >= filters.from) && (!filters.to || row.period <= filters.to)
    && (!filters.responsible || row.responsible === filters.responsible));
  const choices = [...new Map(filtered.map(row => [indicatorSeriesKey(row), row])).entries()];
  const chosen = choices.some(([key]) => key === series) ? series : choices[0]?.[0] ?? '';
  const timeline = indicatorTimeline(filtered.filter(row => indicatorSeriesKey(row) === chosen));
  const limits = timeline.length ? [Math.min(0, ...timeline.map(row => row.value)), Math.max(0, ...timeline.map(row => row.value))] : [0, 1];
  const point = (index: number) => `${timeline.length === 1 ? 350 : 30 + index * 640 / (timeline.length - 1)},${170 - (timeline[index].value - limits[0]) / (limits[1] - limits[0] || 1) * 140}`;
  const context = [company.name, filters.unit ? scopeName(filters.unit, units) : 'Todos os escopos registrados', filters.dimension || 'Todas as dimensões', filters.responsible || 'Todos os responsáveis', `${filters.from || 'Início disponível'} → ${filters.to || 'Fim disponível'}`].join(' · ');

  return <section className="insight-panel indicator-explorer" aria-labelledby="indicator-title">
    <header className="insight-heading"><div><span className="eyebrow">PERFORMANCE · DADOS DA SESSÃO</span><h2 id="indicator-title">Indicadores e evolução</h2><p>Valores informados, sem cálculo de score ICF ou XP.</p></div>
      <button className="secondary-button" onClick={event => onNavigate('data', event.currentTarget)}>Adicionar dados</button></header>
    <fieldset className="indicator-filters" disabled={!ready}><legend>Filtrar contexto</legend>
      <label>Empresa<select value={company.id} onChange={() => {}}><option value={company.id}>{company.name}</option></select></label>
      <label>Filial / escopo<select value={filters.unit} onChange={event => update({ ...filters, unit: event.target.value })}><option value="">Todos os escopos</option><option value="all">Todas as unidades (registro consolidado)</option>{units.map(unit => <option key={unit.id} value={unit.id}>{unit.name}</option>)}</select></label>
      <label>Dimensão<select value={filters.dimension} onChange={event => update({ ...filters, dimension: event.target.value })}><option value="">Todas</option>{dimensions.map(item => <option key={item.id}>{item.name}</option>)}</select></label>
      <label>De<input type="month" value={filters.from} onChange={event => update({ ...filters, from: event.target.value })} /></label>
      <label>Até<input type="month" value={filters.to} onChange={event => update({ ...filters, to: event.target.value })} /></label>
      <label>Responsável<select value={filters.responsible} onChange={event => update({ ...filters, responsible: event.target.value })}><option value="">Todos</option>{owners.map(owner => <option key={owner}>{owner}</option>)}</select></label>
    </fieldset>
    <div className="indicator-context"><p role="status">{filtered.length} registros · {context}</p><button className="text-button" onClick={() => update(emptyFilters)}>Limpar filtros</button></div>
    {invalidRange && <p role="alert">O período inicial deve ser anterior ou igual ao final.</p>}
    {!filtered.length ? <div className="indicator-empty"><h3>{rows.length ? 'Nenhum registro neste contexto' : 'Sua evolução começa com o primeiro registro'}</h3><p>{rows.length ? 'Ajuste os filtros ou acrescente dados para o período.' : 'Informe indicador, valor, período e origem em Dados e métricas. Dois períodos comparáveis permitem visualizar a evolução.'}</p></div> : <>
      <label className="indicator-series">Série para comparar<select value={chosen} onChange={event => setSeries(event.target.value)}>{choices.map(([key, row]) => <option key={key} value={key}>{row.metric} · {row.dimension} · {scopeName(row.unitId, units)} · {row.measureUnit}</option>)}</select></label>
      <p className="helper">Cada série preserva indicador, dimensão, unidade de medida e escopo. Filiais não são somadas automaticamente.</p>
      <svg className="indicator-chart" viewBox="0 0 700 215" role="img" aria-label={`Evolução de ${timeline[0]?.metric}: ${timeline.length} períodos. Valores detalhados na tabela abaixo.`}>
        {[30, 100, 170].map(y => <line key={y} x1="30" x2="670" y1={y} y2={y} stroke="currentColor" opacity=".12" />)}
        {timeline.map((row, index) => <g key={row.period}>
          {index > 0 && !row.missingMonths && <path className="indicator-stroke" d={`M${point(index - 1)} L${point(index)}`} fill="none" stroke="currentColor" strokeWidth="3" strokeDasharray={row.sourceChanged ? '6 6' : undefined} />}
          <circle cx={point(index).split(',')[0]} cy={point(index).split(',')[1]} r="5" fill="currentColor"><title>{row.period}: {number.format(row.value)} {row.measureUnit} · {row.source.name}</title></circle>
          {(index % Math.max(1, Math.ceil(timeline.length / 6)) === 0 || index === timeline.length - 1) && <text x={point(index).split(',')[0]} y="200" textAnchor="middle" fill="currentColor" fontSize="11">{row.period}</text>}
        </g>)}
      </svg>
      <p role="status">{timeline.length < 2 ? 'Série parcial: registre outro mês para comparar.' : `${timeline.length} períodos comparáveis.`} {timeline.some(row => row.missingMonths) && 'Há meses sem registro; a linha é interrompida nas lacunas.'} {timeline.some(row => row.sourceChanged) && 'Mudança de fonte identificada: trecho tracejado. Valide a comparabilidade.'}</p>
      <div className="indicator-records"><h3>Valores e rastreabilidade</h3><p>Lista correspondente a todos os registros filtrados, incluindo outras séries.</p>
        {filtered.slice().sort((a, b) => b.period.localeCompare(a.period)).map(row => <article className="indicator-record" key={JSON.stringify([row.metric, row.dimension, row.period, row.unitId])}>
          <div><h4>{row.metric}</h4><strong>{number.format(row.value)} <small>{row.measureUnit}</small></strong><p>{row.dimension} · {row.period} · {scopeName(row.unitId, units)}</p></div>
          <div><p>Origem: {row.source.name}{row.source.version ? ` · versão ${row.source.version}` : ''}</p><p>Referência: {row.source.reference}</p><p>Responsável: {row.responsible}</p><small>Atualizado em {dataTimestamp.format(new Date(row.at))} · Cuiabá</small></div>
        </article>)}
      </div>
    </>}
  </section>;
}
