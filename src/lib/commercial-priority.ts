import { funnelRate, type funnelSalesPlan, type funnelTotals } from './commercial-funnel';

export type CommercialActionBaseline = { period: string; indicator: string; value: number; unit: 'count' | 'rate' };
export type CommercialActionMeasurement = {
  id: string;
  period: string;
  value: number;
  source: string;
  recordedAt: string;
  author: string;
};
export type CommercialActionMeasurementDraft = Omit<CommercialActionMeasurement, 'id' | 'recordedAt' | 'author'>;

const count = new Intl.NumberFormat('pt-BR');
const percent = new Intl.NumberFormat('pt-BR', { style: 'percent', maximumFractionDigits: 1 });

export function formatCommercialValue(value: number, unit: CommercialActionBaseline['unit']) {
  return (unit === 'rate' ? percent : count).format(value);
}

export function compareCommercialMeasurement(baseline: CommercialActionBaseline, measurement: CommercialActionMeasurement) {
  const monthlyPeriod = /^\d{4}-(0[1-9]|1[0-2])$/;
  if (!monthlyPeriod.test(baseline.period) || !monthlyPeriod.test(measurement.period)) {
    return { comparable: false as const, reason: 'Os períodos não usam a mesma janela mensal.' };
  }
  if (measurement.period <= baseline.period) {
    return { comparable: false as const, reason: 'A medição precisa pertencer a um mês posterior à linha de base.' };
  }
  const difference = measurement.value - baseline.value;
  if (baseline.unit === 'rate') {
    const points = new Intl.NumberFormat('pt-BR', { maximumFractionDigits: 1 }).format(Math.abs(difference * 100));
    return { comparable: true as const, difference, label: `${difference >= 0 ? '+' : '−'}${points} p.p.` };
  }
  const amount = new Intl.NumberFormat('pt-BR', { maximumFractionDigits: 0 }).format(Math.abs(difference));
  return { comparable: true as const, difference, label: `${difference >= 0 ? '+' : '−'}${amount}` };
}

type Comparison = { baseline: CommercialActionBaseline; reference: number; referenceLabel: string };
type CommercialPriority =
  | { kind: 'missing'; message: string }
  | { kind: 'clear'; comparison: Comparison }
  | { kind: 'volume' | 'quality' | 'conversion'; title: string; action: string; comparison: Comparison };

export function commercialPriority(period: string, current: ReturnType<typeof funnelTotals>, plan: ReturnType<typeof funnelSalesPlan>): CommercialPriority {
  const m1 = plan.levels[0];
  if (!current || m1.remaining === null) {
    return { kind: 'missing', message: 'Complete o funil e a M1 para todas as unidades deste recorte.' };
  }
  if (m1.totalLeads === null) {
    return { kind: 'missing', message: 'Importe meses anteriores comparáveis com vendas atribuídas para estimar o volume de referência.' };
  }
  if (m1.remaining > 0 && current.received < m1.totalLeads) {
    return {
      kind: 'volume', title: 'Volume de leads abaixo da referência',
      action: 'Revisar os canais de captação e a geração de leads',
      comparison: { baseline: { period, indicator: 'Leads recebidos', value: current.received, unit: 'count' },
        reference: m1.totalLeads, referenceLabel: 'Leads estimados para a M1' },
    };
  }

  const qualifiedRate = funnelRate(current.qualified, current.served);
  const historicalQuality = funnelRate(plan.history.qualified, plan.history.served);
  if (qualifiedRate === null || historicalQuality === null) {
    return { kind: 'missing', message: 'Faltam leads atendidos para comparar a qualificação.' };
  }
  if (qualifiedRate < historicalQuality) {
    return {
      kind: 'quality', title: 'Qualificação abaixo do histórico',
      action: 'Revisar uma amostra de leads atendidos e os motivos de desqualificação',
      comparison: { baseline: { period, indicator: 'Qualificados entre os atendidos', value: qualifiedRate, unit: 'rate' },
        reference: historicalQuality, referenceLabel: 'Qualificação histórica' },
    };
  }

  const conversion = funnelRate(current.sales, current.received);
  if (conversion === null || plan.historicalRate === null) {
    return { kind: 'missing', message: 'Faltam leads recebidos para comparar a conversão.' };
  }
  const comparison: Comparison = { baseline: { period, indicator: 'Conversão do lead à venda', value: conversion, unit: 'rate' },
    reference: plan.historicalRate, referenceLabel: 'Conversão histórica' };
  return conversion < plan.historicalRate
    ? { kind: 'conversion', title: 'Conversão abaixo do histórico',
      action: 'Revisar as propostas em aberto e os motivos das perdas', comparison }
    : { kind: 'clear', comparison };
}
