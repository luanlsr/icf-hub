import type { MetricVersion } from './data-workspace';

// Séries só com a mesma grandeza e escopo; nenhuma consolidação implícita.
export const indicatorSeriesKey = (row: MetricVersion) => JSON.stringify([
  row.metric.trim().toLocaleLowerCase('pt-BR'), row.dimension, row.unitId, row.measureUnit,
]);
const monthIndex = (period: string) => Number(period.slice(0, 4)) * 12 + Number(period.slice(5)) - 1;
export function indicatorTimeline(rows: MetricVersion[]) {
  const ordered = [...rows].sort((a, b) => a.period.localeCompare(b.period));
  return ordered.map((row, index) => {
    const previous = ordered[index - 1];
    return { ...row,
      missingMonths: previous ? Math.max(0, monthIndex(row.period) - monthIndex(previous.period) - 1) : 0,
      sourceChanged: Boolean(previous && (previous.source.kind !== row.source.kind || previous.source.name !== row.source.name)),
    };
  });
}
