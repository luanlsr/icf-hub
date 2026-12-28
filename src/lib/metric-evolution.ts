import type { MetricDto } from './access-api';

export type EvolutionPoint = { metric: MetricDto; gapBefore: boolean; sourceChanged: boolean; overlap: boolean };

export function metricSeries(records: MetricDto[]): Map<string, EvolutionPoint[]> {
  const groups = new Map<string, Map<string, MetricDto>>();
  for (const row of records) {
    const key = JSON.stringify([row.definitionId, row.unitId]);
    const periods = groups.get(key) ?? new Map<string, MetricDto>();
    const period = JSON.stringify([row.periodStart, row.periodEnd]);
    const current = periods.get(period);
    if (!current || row.version > current.version) periods.set(period, row);
    groups.set(key, periods);
  }
  const result = new Map<string, EvolutionPoint[]>();
  for (const [key, periods] of groups) {
    const ordered = [...periods.values()].sort((a, b) =>
      a.periodStart.localeCompare(b.periodStart) || a.periodEnd.localeCompare(b.periodEnd));
    let latestEnd = '';
    const points = ordered.map((metric, index) => {
      const previous = ordered[index - 1];
      const start = Date.parse(metric.periodStart + 'T00:00:00Z');
      const end = latestEnd ? Date.parse(latestEnd + 'T00:00:00Z') : NaN;
      const point = { metric, gapBefore: !!previous && start > end + 86400000,
        overlap: !!previous && start <= end,
        sourceChanged: !!previous && (previous.source ?? '') !== (metric.source ?? '') };
      if (metric.periodEnd > latestEnd) latestEnd = metric.periodEnd;
      return point;
    });
    result.set(key, points);
  }
  return result;
}
