import type { AccessUnitDto, MetricDto } from '@/lib/access-api';
import type { MetricFilters } from '@/lib/metric-filters';
import { emptyMetricFilters } from '@/lib/metric-filters';

export function MetricFilterControls({ records, units, filters, onChange }: {
  records: MetricDto[]; units: AccessUnitDto[]; filters: MetricFilters; onChange: (value: MetricFilters) => void;
}) {
  const availableUnits = [...new Set(records.map(row => row.unitId ?? 'company'))];
  const dimensions = [...new Set(records.map(row => row.dimension).filter((value): value is string => !!value))];
  const owners = [...new Set(records.map(row => row.enteredByUserId ?? 'unknown'))];
  return <fieldset className="data-form">
    <legend>Filtrar indicadores da empresa atual</legend>
    <label>Filial<select value={filters.unit} onChange={event => onChange({ ...filters, unit: event.target.value })}>
      <option value="">Todos os escopos autorizados</option>
      {filters.unit && !availableUnits.includes(filters.unit) && <option value={filters.unit}>Escopo indisponível</option>}
      {availableUnits.map(id => <option key={id} value={id}>{id === 'company' ? 'Empresa consolidada' : units.find(unit => unit.id === id)?.name ?? 'Filial'}</option>)}
    </select></label>
    <label>Dimensão<select value={filters.dimension} onChange={event => onChange({ ...filters, dimension: event.target.value })}>
      <option value="">Todas</option>{filters.dimension && !dimensions.includes(filters.dimension) && <option value={filters.dimension}>Dimensão indisponível</option>}
      {dimensions.map(value => <option key={value} value={value}>{value}</option>)}
    </select></label>
    <label>Responsável<select value={filters.responsible} onChange={event => onChange({ ...filters, responsible: event.target.value })}>
      <option value="">Todos</option>{filters.responsible && !owners.includes(filters.responsible) && <option value={filters.responsible}>Responsável indisponível</option>}
      {owners.map(value => <option key={value} value={value}>{value === 'unknown' ? 'Não informado' : value}</option>)}
    </select></label>
    <label>Período de<input type="date" value={filters.start} onChange={event => onChange({ ...filters, start: event.target.value })} /></label>
    <label>Período até<input type="date" value={filters.end} onChange={event => onChange({ ...filters, end: event.target.value })} /></label>
    {filters.start && filters.end && filters.start > filters.end && <p role="alert">O fim deve ser posterior ao início.</p>}
    <button type="button" className="secondary-button" onClick={() => onChange(emptyMetricFilters)}>Limpar filtros</button>
  </fieldset>;
}
