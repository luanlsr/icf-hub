import { useState } from 'react';
import { funnelRate, funnelSalesPlan, funnelStages, funnelTotals, previousFunnelPeriod, type FunnelRecord, type FunnelSalesTarget } from '@/lib/commercial-funnel';
import { commercialPriority, formatCommercialValue } from '@/lib/commercial-priority';
import type { BusinessUnit } from './hub-company-setup';
import type { ActionSource } from './hub-action-plan';
import { useDemoState } from './use-demo-state';
import { CommercialGoalProgress } from './hub-commercial-goals';

const count = new Intl.NumberFormat('pt-BR');
const percent = new Intl.NumberFormat('pt-BR', { style: 'percent', maximumFractionDigits: 1 });
const currency = new Intl.NumberFormat('pt-BR', { style: 'currency', currency: 'BRL' });
const monthLabel = new Intl.DateTimeFormat('pt-BR', { month: 'short', year: 'numeric', timeZone: 'UTC' });

function formatPeriod(period: string) {
  return monthLabel.format(new Date(`${period}-01T00:00:00Z`));
}

export function CommercialFunnel({ units, onPlanAction }: { units: BusinessUnit[]; onPlanAction: (source: ActionSource, button: HTMLElement) => void }) {
  const [selectedPeriod, setPeriod] = useState('');
  const [selectedUnit, setSelectedUnit] = useState('');
  const [records] = useDemoState<FunnelRecord[]>('commercialFunnel');
  const [targets] = useDemoState<FunnelSalesTarget[]>('commercialSalesTargets');
  const periods = [...new Set([...records, ...targets].map(record => record.period))].sort().reverse();
  const period = periods.includes(selectedPeriod) ? selectedPeriod : records.map(record => record.period).sort().at(-1) ?? periods[0] ?? '';
  const unitId = units.some(unit => unit.id === selectedUnit) ? selectedUnit : '';
  const unitIds = unitId ? [unitId] : units.map(unit => unit.id);
  const previousPeriod = period ? previousFunnelPeriod(period) : '';
  const current = funnelTotals(records, period, unitIds);
  const plan = funnelSalesPlan(records, targets, period, unitIds);
  const priority = commercialPriority(period, current, plan);
  const scopeName = units.find(unit => unit.id === unitId)?.name ?? 'Todas as unidades';
  const currentRecords = records.filter(record => record.period === period && unitIds.includes(record.unitId));
  const previousUnits = records.filter(record => record.period === previousPeriod && unitIds.includes(record.unitId));
  const comparable = currentRecords.length === previousUnits.length &&
    currentRecords.every(record => previousUnits.some(previous => previous.unitId === record.unitId));
  const previous = comparable ? funnelTotals(records, previousPeriod, unitIds) : null;
  const coveredUnits = new Set(currentRecords.map(record => record.unitId)).size;
  const conversion = current && funnelRate(current.sales, current.received);
  const previousConversion = previous && funnelRate(previous.sales, previous.received);
  const comparison = previousConversion === null ? 'Sem base para comparar' : `${percent.format(previousConversion)} em ${formatPeriod(previousPeriod)}`;

  return <section className="insight-panel commercial-funnel" aria-labelledby="commercial-funnel-title">
    <header className="insight-heading commercial-funnel-header">
      <div>
        <h2 id="commercial-funnel-title">Do lead à venda</h2>
        <p>Dados fictícios da demonstração</p>
      </div>
      <div className="commercial-funnel-filters">
        <label>Unidade<select value={unitId} onChange={event => setSelectedUnit(event.target.value)}>
          <option value="">Todas as unidades</option>
          {units.map(unit => <option key={unit.id} value={unit.id}>{unit.name}</option>)}
        </select></label>
        <label>Período<select value={period} onChange={event => setPeriod(event.target.value)}>
          {periods.map(value => <option key={value} value={value}>{formatPeriod(value)}</option>)}
        </select></label>
      </div>
    </header>
    <CommercialGoalProgress plan={plan} unitCount={unitIds.length} context={{ records, period, scope: scopeName, unitIds }}/>
    <section className="commercial-priority" aria-label="Leitura do gargalo">
      <h3>Gargalo e próxima ação</h3>
      {priority.kind === 'missing' ? <p className="helper">{priority.message}</p> : <>
        <p><strong>{priority.kind === 'clear' ? 'Nenhum gargalo sinalizado no recorte' : priority.title}</strong></p>
        <p>{priority.comparison.baseline.indicator} <strong>{formatCommercialValue(priority.comparison.baseline.value, priority.comparison.baseline.unit)}</strong>
          {' · '}{priority.comparison.referenceLabel} <strong>{formatCommercialValue(priority.comparison.reference, priority.comparison.baseline.unit)}</strong></p>
        <p className="helper">Leitura preliminar com dados fictícios. A comparação indica onde investigar.</p>
        {priority.kind !== 'clear' && <>
          <p>{priority.action}</p>
          <button className="secondary-button" type="button" onClick={event => onPlanAction({
            title: priority.title, scope: scopeName, dimension: 'Comercial',
            suggestedAction: priority.action, commercialBaseline: priority.comparison.baseline,
          }, event.currentTarget)}>Preparar ação no Plano</button>
        </>}
      </>}
    </section>
    {current ? <>
      <dl className="commercial-funnel-summary">
        <div><dt>Conversão do lead à venda</dt><dd>{conversion === null ? 'Sem base' : percent.format(conversion)}<small>{comparison}</small></dd></div>
        <div><dt>Investimento em anúncios</dt><dd>{currency.format(current.adSpend)}
          {previous && <small>{currency.format(previous.adSpend)} em {formatPeriod(previousPeriod)}</small>}</dd></div>
      </dl>
      {coveredUnits < unitIds.length && <p className="helper">Dados disponíveis para {coveredUnits} de {unitIds.length} unidades.</p>}
      <table className="commercial-funnel-table">
        <caption>Volumes e passagem entre etapas</caption>
        <thead><tr><th scope="col">Etapa</th><th scope="col">{formatPeriod(period)}</th><th scope="col">Da etapa anterior</th><th scope="col">{formatPeriod(previousPeriod)}</th></tr></thead>
        <tbody>{funnelStages.map(({ key, label }, index) => {
          const rate = index === 0 ? null : funnelRate(current[key], current[funnelStages[index - 1].key]);
          const width = funnelRate(current[key], current.received) ?? 0;
          return <tr key={key}>
            <th scope="row">{label}<span className="commercial-funnel-track" aria-hidden="true"><span style={{ width: `${width * 100}%` }}/></span></th>
            <td>{count.format(current[key])}</td>
            <td>{rate === null ? '—' : percent.format(rate)}</td>
            <td>{previous ? count.format(previous[key]) : '—'}</td>
          </tr>;
        })}</tbody>
      </table>
    </> : <p role="status">Não há dados fictícios para esta unidade no período selecionado.</p>}
  </section>;
}
