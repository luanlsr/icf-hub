import type { MetricDto } from './access-api';

export type MetricFilters = { unit: string; dimension: string; responsible: string; start: string; end: string };
export const emptyMetricFilters: MetricFilters = { unit: '', dimension: '', responsible: '', start: '', end: '' };

export function readMetricFilters(search: string): MetricFilters {
  const params = new URLSearchParams(search);
  return {
    unit: params.get('metricUnit') ?? '', dimension: params.get('metricDimension') ?? '',
    responsible: params.get('metricResponsible') ?? '', start: params.get('metricStart') ?? '', end: params.get('metricEnd') ?? '',
  };
}

export function writeMetricFilters(search: string, filters: MetricFilters): string {
  const params = new URLSearchParams(search);
  const entries = { metricUnit: filters.unit, metricDimension: filters.dimension, metricResponsible: filters.responsible,
    metricStart: filters.start, metricEnd: filters.end };
  for (const [key, value] of Object.entries(entries)) {
    if (value) params.set(key, value);
    else params.delete(key);
  }
  return params.toString();
}

export function filterMetrics(records: MetricDto[], filters: MetricFilters): MetricDto[] {
  return records.filter(row =>
    (!filters.unit || (row.unitId ?? 'company') === filters.unit) &&
    (!filters.dimension || row.dimension === filters.dimension) &&
    (!filters.responsible || (row.enteredByUserId ?? 'unknown') === filters.responsible) &&
    (!filters.start || row.periodEnd >= filters.start) &&
    (!filters.end || row.periodStart <= filters.end));
}
