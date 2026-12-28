export type PilotAnalysisScope = 'full' | 'reduced';
export type CommercialSourceProof = {
  id: string;
  sourceName: string;
  category: 'sales_crm' | 'media';
  accountModel: 'ilimit' | 'client';
  operator: string;
  accessAuthorizer: string;
  fields: { leads: boolean; stages: boolean; datedSales: boolean; unit: boolean; origin: boolean; cancellations: boolean; leadSaleLink: boolean };
  historicalMonths: string;
  paginationAndLimits: string;
  readOnlyAvailable: boolean;
  revocationDocumented: boolean;
  syntheticReconciliation: boolean;
  reviewer: string;
  notes: string;
  recordedAt: string;
};

export type PilotWeekReview = {
  id: string;
  candidateId: string;
  week: 1 | 2 | 3 | 4;
  state: 'reviewed' | 'missed';
  participants: string;
  period: string;
  sourceAndCoverage: string;
  discrepancy: string;
  hypothesis: string;
  action: string;
  owner: string;
  due: string;
  measure: string;
  outcome: string;
  decision: string;
  missedReason: string;
  updatedAt: string;
};

export type CommercialPilotCandidate = {
  id: string;
  name: string;
  responsible: string;
  unitIds: string[];
  hasFunnelStages: boolean;
  hasDatedSales: boolean;
  linksLeadToSale: boolean;
  hasHistoricalData: boolean;
  canExport: boolean;
  weeklyCheckIn: boolean;
  authorized: boolean;
  analysisScope: PilotAnalysisScope;
  reducedScopeApproved: boolean;
  reducedScopeApprover: string;
  reducedScopeReason: string;
  decisionMaker: string;
  decision: 'candidate' | 'selected' | 'declined';
  decisionNote: string;
  updatedAt: string;
};

export function pilotCandidateBlockers(candidate: CommercialPilotCandidate) {
  const blockers: string[] = [];
  if (!candidate.responsible.trim()) blockers.push('Definir responsável ativo.');
  if (!candidate.unitIds.length) blockers.push('Selecionar ao menos uma unidade.');
  if (!candidate.hasFunnelStages) blockers.push('Confirmar etapas de funil recuperáveis.');
  if (!candidate.canExport) blockers.push('Confirmar uma forma autorizada de exportação dos dados.');
  if (!candidate.weeklyCheckIn) blockers.push('Confirmar disponibilidade para conferência semanal.');
  if (!candidate.authorized) blockers.push('Registrar autorização de compartilhamento da loja.');
  if (!candidate.decisionMaker.trim()) blockers.push('Registrar responsável pela decisão da iLimit.');
  if (!candidate.decisionNote.trim()) blockers.push('Registrar justificativa da decisão e restrições do escopo.');
  if (candidate.analysisScope === 'full') {
    if (!candidate.hasDatedSales) blockers.push('Obter vendas com data para analisar conversão.');
    if (!candidate.linksLeadToSale) blockers.push('Confirmar vínculo entre lead e venda para analisar conversão.');
    if (!candidate.hasHistoricalData) blockers.push('Confirmar histórico recuperável para comparação.');
  } else {
    if (!candidate.reducedScopeApproved) blockers.push('Obter aprovação da iLimit para o recorte reduzido.');
    if (!candidate.reducedScopeApprover.trim()) blockers.push('Registrar quem aprovou o recorte reduzido.');
    if (!candidate.reducedScopeReason.trim()) blockers.push('Documentar o motivo e as limitações do recorte reduzido.');
  }
  return blockers;
}

