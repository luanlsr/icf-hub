import type { MetricDto, MetricInterpretation, MetricAlertRule } from './access-api';

export const alertKinds:Record<string,string>={conversion:'Conversão', 'unanswered-leads':'Leads sem resposta',
  'target-risk':'Risco de meta',stagnation:'Estagnação'};
export function approvedAlerts(rules:MetricAlertRule[], interpretation:MetricInterpretation, coverage:ReturnType<typeof metricCoverage>) {
  if(coverage.warnings.length || !coverage.values.length) return [];
  return rules.filter(rule=>rule.interpretationId===interpretation.id).flatMap(rule=>
    coverage.values.filter(value=>rule.comparison==='lt' ? value.value<rule.threshold :
      rule.comparison==='gt' ? value.value>rule.threshold : rule.comparison==='eq' && value.value===rule.threshold)
      .map(value=>({rule,value})));
}

export const metricCategories: Record<string,string> = {
  service:'Atendimento', 'first-response':'Primeira resposta', 'follow-up':'Follow-up', loss:'Perdas',
  objection:'Objeções', seller:'Vendedor', margin:'Margem', discount:'Desconto', stock:'Estoque', mix:'Mix',
};

export function currentInterpretations(rows: MetricInterpretation[]) {
  const selected=new Map<string,MetricInterpretation>();
  for(const row of rows) {
    const key=JSON.stringify([row.definitionId,row.category,row.grain,row.source]);
    if(!selected.has(key) || selected.get(key)!.version<row.version) selected.set(key,row);
  }
  return [...selected.values()];
}

// Coverage is evaluated against the explicitly selected period and authorized units.
export function metricCoverage(definition: MetricInterpretation, records: MetricDto[], start: string, end: string, units: string[]) {
  const matching=records.filter(r=>r.definitionId===definition.definitionId && r.source===definition.source &&
    (definition.grain==='company' ? r.unitId===null : r.unitId!==null && units.includes(r.unitId)) &&
    r.periodStart<=end && r.periodEnd>=start);
  const latest=new Map<string,MetricDto>();
  for(const r of matching) {
    const key=JSON.stringify([r.unitId,r.periodStart,r.periodEnd]);
    if(!latest.has(key) || latest.get(key)!.version<r.version) latest.set(key,r);
  }
  const values=[...latest.values()];
  const missing=definition.grain==='unit' ? units.filter(id=>!values.some(r=>r.unitId===id && r.periodStart<=start && r.periodEnd>=end)) : [];
  const exact=values.some(r=>r.periodStart<=start && r.periodEnd>=end);
  const warnings:string[]=[];
  if(!values.length) warnings.push('Sem observações da origem aprovada no período.');
  else if(definition.grain==='company' && !exact || missing.length) warnings.push('Cobertura parcial do período ou das unidades.');
  if(definition.grain==='unit' && !units.length) warnings.push('Nenhuma unidade autorizada disponível para comparação.');
  return {values,missing,warnings};
}
