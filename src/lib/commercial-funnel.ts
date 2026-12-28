export const funnelStages = [
  { key: 'received', column: 'leads_recebidos', label: 'Leads recebidos', source: 'CRM ou planilha da loja' },
  { key: 'served', column: 'leads_atendidos', label: 'Leads atendidos', source: 'CRM ou planilha da loja' },
  { key: 'qualified', column: 'leads_qualificados', label: 'Leads qualificados', source: 'CRM ou planilha da loja' },
  { key: 'proposals', column: 'propostas', label: 'Propostas ou negociações', source: 'CRM ou planilha da loja' },
  { key: 'sales', column: 'vendas_atribuidas', label: 'Vendas atribuídas a leads', source: 'Sistema de vendas conciliado com o CRM ou planilha da loja' },
] as const;

type FunnelStage = typeof funnelStages[number]['key'];
type FunnelTotals = Record<FunnelStage, number> & { adSpend: number };
export type FunnelRecord = FunnelTotals & {
  unitId: string;
  period: string;
  source?: { file: string; importedAt: string };
};

export type FunnelSalesTarget = { unitId: string; period: string; m1: number; m2: number };

export function funnelTotals(records: readonly FunnelRecord[], period: string, unitIds: readonly string[]): FunnelTotals | null {
  const totals: FunnelTotals = { adSpend: 0, received: 0, served: 0, qualified: 0, proposals: 0, sales: 0 };
  let found = false;
  for (const record of records) {
    if (record.period !== period || !unitIds.includes(record.unitId)) continue;
    found = true;
    totals.adSpend += record.adSpend;
    for (const stage of funnelStages) totals[stage.key] += record[stage.key];
  }
  return found ? totals : null;
}

export function funnelRate(volume: number, base: number) {
  return base > 0 ? volume / base : null;
}

export function previousFunnelPeriod(period: string) {
  const [year, month] = period.split('-').map(Number);
  return month === 1 ? `${year - 1}-12` : `${year}-${String(month - 1).padStart(2, '0')}`;
}

export function funnelSalesPlan(records: readonly FunnelRecord[], targets: readonly FunnelSalesTarget[],
    period: string, unitIds: readonly string[]) {
  const goals = targets.filter(target => target.period === period && unitIds.includes(target.unitId));
  const complete = (rows: readonly { unitId: string; period: string }[], month: string) =>
    unitIds.length > 0 && unitIds.every(unitId => rows.some(row => row.period === month && row.unitId === unitId));
  const measuredUnits = records.filter(record => record.period === period && unitIds.includes(record.unitId)).length;
  const sales = complete(records, period) ? funnelTotals(records, period, unitIds)?.sales ?? null : null;
  const historyMonths = [...new Set(records.map(record => record.period))]
    .filter(month => month < period && complete(records, month)).sort();
  const history = historyMonths.reduce((totals, month) => {
    const result = funnelTotals(records, month, unitIds)!;
    return {
      received: totals.received + result.received,
      served: totals.served + result.served,
      qualified: totals.qualified + result.qualified,
      sales: totals.sales + result.sales,
    };
  }, { received: 0, served: 0, qualified: 0, sales: 0 });
  const historicalRate = funnelRate(history.sales, history.received);

  function estimatedLeads(volume: number | null) {
    if (volume === null) return null;
    if (volume === 0) return 0;
    if (!historicalRate) return null;
    const leads = Math.ceil(volume * history.received / history.sales);
    return Number.isSafeInteger(leads) ? leads : null;
  }

  const levels = (['m1', 'm2'] as const).map(level => {
    const target = complete(goals, period) ? goals.reduce((sum, goal) => sum + goal[level], 0) : null;
    const remaining = sales === null || target === null ? null : Math.max(0, target - sales);
    return {
      level, target, remaining,
      remainingRate: remaining === null || target === null ? null : funnelRate(remaining, target),
      totalLeads: estimatedLeads(target),
      additionalLeads: estimatedLeads(remaining),
    };
  });
  return { configuredUnits: goals.length, measuredUnits, sales, historyMonths, history, historicalRate, levels };
}
