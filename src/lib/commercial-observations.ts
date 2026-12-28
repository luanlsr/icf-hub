import type { CommercialObservation } from './access-api';

export function latestCommercialObservations(rows:CommercialObservation[]) {
  const latest=new Map<string,CommercialObservation>();
  for(const row of rows) {
    const key=JSON.stringify([row.definitionId,row.unitId,row.grain,row.subjectKey,row.source,row.periodStart,row.periodEnd]);
    if(!latest.has(key) || latest.get(key)!.version<row.version) latest.set(key,row);
  }
  return [...latest.values()].sort((a,b)=>b.periodEnd.localeCompare(a.periodEnd) || a.subjectKey.localeCompare(b.subjectKey));
}
