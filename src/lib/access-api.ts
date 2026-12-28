export type AccessApiConfig = { baseUrl: string; tenantId: string };

export type ExecutionEvidenceDto = { id: string; actionItemId: string; description: string; submittedBy: string; createdAt: string };
export type ExecutedActionDto = { id: string; planId: string; title: string; status: string; completedAt: string | null;
  canExecute: boolean; evidence: ExecutionEvidenceDto[]; assigneeId: string | null; dueAt: string | null; xpState?:string|null;
  scheduleState: 'none' | 'overdue' | 'at_risk'; scheduleRuleVersion: string };
export function reviewActionXp(config:AccessApiConfig, diagnostic:string, action:string, kind:string, reason:string) {
  return request<void>(config,`/api/v1/tenants/${config.tenantId}/diagnostics/${diagnostic}/execution/${action}/xp-review`,
    {method:'POST',body:JSON.stringify({kind,reason})});
}
export type InboxItem = { id: string; title: string; body: string; readAt: string | null; createdAt: string;
  status: string; attempts: number; failure: string | null; diagnosticId: string; actionId: string };
export function listInbox(config: AccessApiConfig) {
  return request<InboxItem[]>(config, `/api/v1/tenants/${config.tenantId}/notifications`);
}
export function inboxOperation(config: AccessApiConfig, id: string, operation: 'deliver' | 'read') {
  return request<void>(config, `/api/v1/tenants/${config.tenantId}/notifications/${id}/${operation}`, { method: 'POST' });
}
export function listExecutedActions(config: AccessApiConfig, id: string) {
  return request<ExecutedActionDto[]>(config, `/api/v1/tenants/${config.tenantId}/diagnostics/${encodeURIComponent(id)}/execution`);
}
export function updateExecutedAction(config: AccessApiConfig, id: string, itemId: string, input: {
  status: string; expectedStatus: string; evidence: string | null;
}) {
  return request<ExecutedActionDto>(config, `/api/v1/tenants/${config.tenantId}/diagnostics/${encodeURIComponent(id)}/execution/${encodeURIComponent(itemId)}`, {
    method: 'POST', body: JSON.stringify(input),
  });
}

export type PlanItemDto = { id: string; planId: string; title: string; description: string | null; dimensionId: string | null;
  assigneeId: string | null; dueAt: string | null; status: string; priority: string | null };
export type DiagnosticPlanDto = { id: string; title: string; goalId: string | null; status: string; items: PlanItemDto[] };
export type PlanAssigneeDto = { id: string; name: string };
export type ConfigureDiagnosticPlan = { title: string; goalId: string | null; priorityVersion: number | null; draftId: string | null;
  items: { title: string; description: string | null; dimensionId: string; assigneeId: string; dueAt: string; priority: string | null }[] };
export function listDiagnosticPlans(config: AccessApiConfig, id: string) {
  return request<DiagnosticPlanDto[]>(config, `/api/v1/tenants/${config.tenantId}/diagnostics/${encodeURIComponent(id)}/plans`);
}
export function listPlanAssignees(config: AccessApiConfig, id: string) {
  return request<PlanAssigneeDto[]>(config, `/api/v1/tenants/${config.tenantId}/diagnostics/${encodeURIComponent(id)}/plans/assignees`);
}
export function configureDiagnosticPlan(config: AccessApiConfig, id: string, input: ConfigureDiagnosticPlan) {
  return request<DiagnosticPlanDto>(config, `/api/v1/tenants/${config.tenantId}/diagnostics/${encodeURIComponent(id)}/plans`, {
    method: 'POST', body: JSON.stringify(input),
  });
}

export type DiagnosticGoalDto = {
  id: string; title: string; dimensionId: string; dimensionName: string; periodStart: string; dueOn: string | null;
  status: string; unitId: string | null; priorityVersion: number | null;
};
export function listDiagnosticGoals(config: AccessApiConfig, id: string) {
  return request<DiagnosticGoalDto[]>(config, `/api/v1/tenants/${config.tenantId}/diagnostics/${encodeURIComponent(id)}/goals`);
}
export function createDiagnosticGoal(config: AccessApiConfig, id: string, input: {
  title: string; dimensionId: string; periodStart: string; dueOn: string; priorityVersion: number | null;
}) {
  return request<DiagnosticGoalDto>(config, `/api/v1/tenants/${config.tenantId}/diagnostics/${encodeURIComponent(id)}/goals`, {
    method: 'POST', body: JSON.stringify(input),
  });
}

export type GuidanceFollowupDto = { kind: string; supportId: string | null; planId: string | null };
export type DiagnosticGuidanceDto = {
  priorityVersion: number | null; dimensionName: string | null; reason: string | null;
  recommendations: string[]; followups: GuidanceFollowupDto[];
};
export function getDiagnosticGuidance(config: AccessApiConfig, id: string) {
  return request<DiagnosticGuidanceDto>(config, `/api/v1/tenants/${config.tenantId}/diagnostics/${encodeURIComponent(id)}/guidance`);
}
export function createGuidanceFollowup(config: AccessApiConfig, id: string, kind: 'support' | 'plan', input: {
  priorityVersion: number; title: string; details: string;
}) {
  return request<GuidanceFollowupDto>(config, `/api/v1/tenants/${config.tenantId}/diagnostics/${encodeURIComponent(id)}/guidance/${kind}`, {
    method: 'POST', body: JSON.stringify(input),
  });
}

export type DiagnosticPriorityDto = {
  ruleVersion: string; state: string; action: string | null; reason: string; diagnosticId: string; unitId: string | null;
  periodStart: string; periodEnd: string; templateId: string; templateVersion: number;
  dimensionId: string | null; dimensionName: string | null; questionId: string | null;
  runId: string | null; version: number | null; selectedBy: string | null; selectedAt: string | null;
};

export function getDiagnosticPriority(config: AccessApiConfig, id: string) {
  return request<DiagnosticPriorityDto>(config, `/api/v1/tenants/${config.tenantId}/diagnostics/${encodeURIComponent(id)}/priority`);
}

export function selectDiagnosticPriority(config: AccessApiConfig, id: string, input: {
  runId: string; dimensionId: string; reason: string; expectedVersion: number;
}) {
  return request<DiagnosticPriorityDto>(config, `/api/v1/tenants/${config.tenantId}/diagnostics/${encodeURIComponent(id)}/priority`, {
    method: 'POST', body: JSON.stringify(input),
  });
}

export type DiagnosticReviewDto = {
  id: string; runId: string; version: number; reviewerId: string; decision: string; reason: string; createdAt: string;
};

export function listDiagnosticReviews(config: AccessApiConfig, id: string) {
  return request<DiagnosticReviewDto[]>(config, `/api/v1/tenants/${config.tenantId}/diagnostics/${encodeURIComponent(id)}/reviews`);
}

export function createDiagnosticReview(config: AccessApiConfig, id: string, input: {
  runId: string; decision: string; reason: string; expectedVersion: number;
}) {
  return request<DiagnosticReviewDto>(config, `/api/v1/tenants/${config.tenantId}/diagnostics/${encodeURIComponent(id)}/reviews`, {
    method: 'POST', body: JSON.stringify(input),
  });
}
export type DiagnosticAssessment = {id:string;runId:string;dimensionId:string;kind:string;source:string;detail:string;actorId:string};
export type AssessmentPublication = {id:string;reviewId:string;actorId:string;reason:string};
export function diagnosticAssessments(config:AccessApiConfig,id:string,operation?:'add'|'publish',body?:unknown) {
  const path=`/api/v1/tenants/${config.tenantId}/diagnostics/${id}/assessments`;
  return operation ? request<{id:string}>(config,path+(operation==='publish'?'/publish':''),{method:'POST',body:JSON.stringify(body)}) :
    request<{assessments:DiagnosticAssessment[];publications:AssessmentPublication[]}>(config,path);
}

export type DiagnosticResultDto = {
  id: string; ruleVersion: string; status: string; failure: string | null; completedAt: string | null; provisional: boolean;
  consolidated: { ruleVersion: string; state: string; questions: number; answered: number; missingEvidence: number; nextStep: string } | null;
  dimensions: { id: string; name: string; coverage: {
    ruleVersion: string; state: string; questions: number; answered: number; missingEvidence: number; nextStep: string;
  } }[];
};

export function listDiagnosticResults(config: AccessApiConfig, id: string) {
  return request<DiagnosticResultDto[]>(config, `/api/v1/tenants/${config.tenantId}/diagnostics/${encodeURIComponent(id)}/results`);
}

export function requestDiagnosticResult(config: AccessApiConfig, id: string) {
  return request<DiagnosticResultDto>(config, `/api/v1/tenants/${config.tenantId}/diagnostics/${encodeURIComponent(id)}/results`, { method: 'POST' });
}
type ApiConnection = Pick<AccessApiConfig, 'baseUrl'>;
export type CoachSuggestion = { title: string; dimensionId: string; priorityVersion: number };
export type CoachRun = { id: string; diagnosticId: string | null; status: string; createdAt: string;
  source: { diagnosticId: string; diagnosticRunId: string; periodStart: string; periodEnd: string } | null;
  result: { version: string; dimensions: { id: string; name: string; state: string; questions: number; answered: number; missingEvidence: number }[];
    limitations: string[]; suggestion: CoachSuggestion | null } | null;
  drafts: { id: string; kind: string; content: CoachSuggestion | null; decision: string | null;
    review: { actorId: string; decision: string; reason: string; createdAt: string } | null; resourceId: string | null }[] };
export function coachRuns(config: AccessApiConfig) { return request<CoachRun[]>(config, `/api/v1/tenants/${config.tenantId}/coach/runs`); }
export function coachRequest(config: AccessApiConfig, diagnosticId: string, diagnosticRunId: string) {
  return request<unknown>(config, `/api/v1/tenants/${config.tenantId}/coach/runs`, {
    method: 'POST', body: JSON.stringify({ diagnosticId, diagnosticRunId }),
  });
}
export function coachReview(config: AccessApiConfig, id: string, decision: string, reason: string) {
  return request<void>(config, `/api/v1/tenants/${config.tenantId}/coach/drafts/${id}/review`, {
    method: 'POST', body: JSON.stringify({ decision, reason }),
  });
}
export function coachApply(config: AccessApiConfig, id: string, periodStart: string, dueOn: string, planId?: string) {
  return request<string>(config, `/api/v1/tenants/${config.tenantId}/coach/drafts/${id}/apply`, {
    method: 'POST', body: JSON.stringify({ periodStart, dueOn, planId: planId || null }),
  });
}
export type PlanEntitlement = { enabled: boolean; limit: number | null };
export type PlanVersion = { id: string; code: string; name: string; version: number; features: Record<string, PlanEntitlement> };
export type SubscriptionRequest = { id: string; kind: string; status: string; requestedPlanVersionId: string | null;
  requestedByUserId: string; createdAt: string; reviewedByUserId: string | null; reviewedAt: string | null; details: string | null };
export type SubscriptionView = { current: PlanVersion | null; available: PlanVersion[]; requests: SubscriptionRequest[] };
export type GamificationView = { totalXp: number; events: { id: string; points: number; missionAssignmentId: string | null; createdAt: string }[];
  missions: { id: string; name: string; actionItemId: string | null; status: string }[]; achievements: string[] };
export function getSubscription(config: AccessApiConfig) { return request<SubscriptionView>(config, `/api/v1/tenants/${config.tenantId}/subscription`); }
export function getGamification(config: AccessApiConfig) { return request<GamificationView>(config, `/api/v1/tenants/${config.tenantId}/gamification`); }
export function requestSubscription(config: AccessApiConfig, input: { kind: string; planVersionId: string | null; details: string }) {
  return request<void>(config, `/api/v1/tenants/${config.tenantId}/subscription/requests`, { method: 'POST', body: JSON.stringify(input) });
}
export function publishCatalog(config: ApiConnection, path: string, input: unknown) {
  return request<unknown>(config, `/api/v1/management/catalog/${path}`, { method: 'POST', body: JSON.stringify(input) });
}
export type ConnectionDecision={id:string;area:string;provider:string;accessModel:string;scopes:string;evidence:string;salesDecisionId?:string|null;
  fallback:string;decision:string;version:number;actorId:string};
export function connectionDecisions(config:ApiConnection, input?:Omit<ConnectionDecision,'id'|'version'|'actorId'|'salesDecisionId'> & {confirmed:boolean}) {
  return request<ConnectionDecision[]>(config,'/api/v1/management/connection-decisions',
    input ? {method:'POST',body:JSON.stringify(input)} : {});
}
export type CatalogHistory = { plans: PlanVersion[]; rules: { id: string; version: number; points: number | null; status: string }[];
  achievements: { id: string; name: string }[]; publications: { id: string; actorId: string; kind: string; resourceId: string; createdAt: string }[] };
export function getCatalogHistory(config: ApiConnection) { return request<CatalogHistory>(config, '/api/v1/management/catalog'); }
export type PortfolioEntry = { tenantId: string; name: string; status: string; consultant: string | null;
  assessment: string | null; assessedOn: string | null; assessmentCount: number; evolution: 'insufficient' | 'unchanged' | 'changed'; consultantId: string | null };
export type PortfolioOverview = { tenantId: string; name: string; diagnostics: { id: string; status: string; createdAt: string }[];
  pendingSupport: number; actions: number; overdue: number; consultativeDeliveries: number; connections: { provider: string; status: string }[] };
export type PortfolioConsultant = { id: string; name: string };
export type ConsultantCapacity = { consultantId: string; name: string; assignedClients: number; declaredLimit: number | null };
export type ConsultativeNote = { id: string; diagnosticId: string; planId: string | null; kind: string; body: string; authorId: string; createdAt: string };
export type ManagedSupport = { id: string; diagnosticId: string | null; title: string; context: string | null; status: string; createdAt: string; priorityVersion: number | null };
export type AssignmentHistory = { consultantId: string; name: string | null; startsAt: string; endsAt: string | null; reason: string; assignedBy: string };
export type ConsultativeContext = { diagnostic: DiagnosticDetailDto; plans: { id: string; title: string }[] };
export function clientSupport(config: AccessApiConfig, diagnostic: string) {
  return request<ManagedSupport[]>(config, `/api/v1/tenants/${config.tenantId}/diagnostics/${diagnostic}/support-status`);
}
export function portfolioList(config: ApiConnection) { return request<PortfolioEntry[]>(config, '/api/v1/management/portfolio'); }
export function portfolioGet<T>(config: ApiConnection, tenant: string, path: string) {
  return request<T>(config, `/api/v1/tenants/${tenant}/management/${path}`);
}
export function portfolioPost(config: ApiConnection, tenant: string, path: string, input: unknown) {
  return request<void>(config, `/api/v1/tenants/${tenant}/management/${path}`, { method: 'POST', body: JSON.stringify(input) });
}
export function portfolioNotes(config: ApiConnection, tenant: string, diagnostic: string) {
  return request<ConsultativeNote[]>(config, `/api/v1/tenants/${tenant}/diagnostics/${diagnostic}/consultative-notes`);
}
export function linkIlimit(config: AccessApiConfig) {
  return request<void>(config, `/api/v1/tenants/${config.tenantId}/ilimit-link`, { method: 'POST' });
}
export function unlinkIlimit(config: AccessApiConfig) {
  return request<void>(config, `/api/v1/tenants/${config.tenantId}/ilimit-unlink`, { method: 'POST' });
}

export function confirmCommercialLink(config: AccessApiConfig, token: string) {
  return request<void>(config, `/api/v1/tenants/${config.tenantId}/ilimit-link/confirm`, {
    method: 'POST', body: JSON.stringify({ token, confirmed: true }),
  });
}
export type AccountSession = { id: string; email: string; emailConfirmed: boolean };
export type AccessTenant = { id: string; name: string; sector: string; role: string; canManageAccess: boolean };
export type TenantSummary = Pick<AccessTenant, 'id' | 'name' | 'sector' | 'role'>;
export type TenantSetup = {
  name: string;
  sector: string;
  objective: string | null;
  employeeCount: number | null;
  productCount: number | null;
  step: number;
  revision: number;
};
export type ManagementWorkspace = { organizationId: string; organizationName: string; roleCode: string; roleName: string };

export type AccessInvitationDto = {
  id: string;
  email: string;
  role: string;
  unitIds: string[];
  expiresAt: string;
  acceptedAt?: string | null;
  acceptedByUserId?: string | null;
  revokedAt?: string | null;
  revokedByUserId?: string | null;
  revocationReason?: string | null;
};

export type AccessMemberDto = { id: string; name: string; email: string; role: string; status: string; unitIds: string[] };
export type AccessUnitDto = { id: string; name: string; location: string; owner: string };
export type SupportGrantDto = { id: string; reason: string; scope: string; expiresAt: string; active: boolean };
export type MetricDto = { id: string; definitionId: string; name: string; dimension: string | null; measureUnit: string; unitId: string | null; value: number; periodStart: string; periodEnd: string; version: number; source: string | null; enteredByUserId: string | null; createdAt: string; importBatchId: string | null };
export type CommercialObservation = {id:string;definitionId:string;unitId:string;grain:string;subjectKey:string;subjectLabel:string;
  source:string;value:number;periodStart:string;periodEnd:string;version:number;enteredBy:string;createdAt:string};
export function commercialObservations(config:AccessApiConfig) {
  return request<CommercialObservation[]>(config,`/api/v1/tenants/${config.tenantId}/commercial-observations`);
}
export function saveCommercialObservation(config:AccessApiConfig,input:Omit<CommercialObservation,'id'|'version'|'enteredBy'|'createdAt'|'value'> & {value:string;expectedVersion:number}) {
  return request<{id:string;version:number}>(config,`/api/v1/tenants/${config.tenantId}/commercial-observations`,
    {method:'POST',body:JSON.stringify(input)});
}
export type ManualMetricInput = { name: string; dimension: string; measureUnit: string; unitId: string | null; value: string; periodStart: string; periodEnd: string; source: string; expectedVersion: number };
export type MetricProvenance = { snapshotId: string; source: string | null; enteredByUserId: string | null; createdAt: string; importBatchId: string | null; rowNumber: number | null; fileName: string | null; fileSha256: string | null; importVersion: number | null; previousBatchId: string | null };

export function getMetricProvenance(config: AccessApiConfig, id: string) {
  return request<MetricProvenance>(config, `/api/v1/tenants/${config.tenantId}/metrics/${encodeURIComponent(id)}/provenance`);
}

export function listMetrics(config: AccessApiConfig) {
  return request<MetricDto[]>(config, `/api/v1/tenants/${config.tenantId}/metrics`);
}

export type MetricInterpretation = { id: string; definitionId: string; category: string; grain: string; source: string;
  description: string; formulaReference: string | null; version: number; approvedBy: string; createdAt: string };
export type MetricAlertRule = { id:string; interpretationId:string; kind:string; comparison:string; threshold:number;
  reason:string; nextStep:string; approvedBy:string };
export function listMetricAlerts(config: AccessApiConfig) {
  return request<MetricAlertRule[]>(config, `/api/v1/tenants/${config.tenantId}/metric-interpretations/alerts`);
}
export type CommercialOffer = { id:string; planVersionId:string; planName:string; audience:string; conditions:string;
  currency:string; price:number; effectiveFrom:string; effectiveUntil:string|null; approvedBy:string };
export function listCommercialOffers(config: ApiConnection, tenantId?: string) {
  return request<CommercialOffer[]>(config, tenantId ? `/api/v1/tenants/${tenantId}/offers` : '/api/v1/management/catalog/offers');
}
export function approveMetricAlert(config: AccessApiConfig, input: Omit<MetricAlertRule,'id'|'approvedBy'>) {
  return request<{id:string}>(config, `/api/v1/tenants/${config.tenantId}/metric-interpretations/alerts`,
    {method:'POST',body:JSON.stringify(input)});
}
export function listMetricInterpretations(config: AccessApiConfig) {
  return request<MetricInterpretation[]>(config, `/api/v1/tenants/${config.tenantId}/metric-interpretations`);
}
export function approveMetricInterpretation(config: AccessApiConfig, input: Pick<MetricInterpretation,
  'definitionId' | 'category' | 'grain' | 'source' | 'description' | 'formulaReference'>) {
  return request<{id: string; version: number}>(config, `/api/v1/tenants/${config.tenantId}/metric-interpretations`,
    { method: 'POST', body: JSON.stringify(input) });
}

export function saveMetric(config: AccessApiConfig, input: ManualMetricInput) {
  return request<MetricDto>(config, `/api/v1/tenants/${config.tenantId}/metrics`, { method: 'POST', body: JSON.stringify(input) });
}
export type ImportSummary = { id: string; fileName: string; version: number; status: string; createdAt: string };
export type ImportPreview = { id: string; fileName: string; version: number; previousBatchId: string | null; status: string; attempts: number; failure: string | null; rows: { rowNumber: number; status: string; errors: string | null }[] };

export function listMetricImports(config: AccessApiConfig) {
  return request<ImportSummary[]>(config, `/api/v1/tenants/${config.tenantId}/metric-imports`);
}
export function getMetricImport(config: AccessApiConfig, id: string) {
  return request<ImportPreview>(config, `/api/v1/tenants/${config.tenantId}/metric-imports/${encodeURIComponent(id)}`);
}
export function stageMetricImport(config: AccessApiConfig, input: { fileName: string; content: string; previousBatchId: string | null }) {
  return request<ImportPreview>(config, `/api/v1/tenants/${config.tenantId}/metric-imports`, { method: 'POST', body: JSON.stringify(input) });
}
export function stageMetricWorkbook(config: AccessApiConfig, input: { fileName: string; contentBase64: string; previousBatchId: string | null }) {
  return request<ImportPreview>(config, `/api/v1/tenants/${config.tenantId}/metric-imports/excel`, { method: 'POST', body: JSON.stringify(input) });
}
export function confirmMetricImport(config: AccessApiConfig, id: string) {
  return request<ImportPreview>(config, `/api/v1/tenants/${config.tenantId}/metric-imports/${encodeURIComponent(id)}/confirm`, { method: 'POST' });
}
export function retryMetricValidation(config: AccessApiConfig, id: string) {
  return request<ImportPreview>(config, `/api/v1/tenants/${config.tenantId}/metric-imports/${encodeURIComponent(id)}/retry-validation`, { method: 'POST' });
}

export type DiagnosticTemplateDto = { id: string; name: string; version: number; questions: {
  id: string; dimensionId: string; dimension: string; prompt: string; evidenceRequired: boolean; options: { id: string; text: string }[];
}[]; dimensions: { id: string; name: string; position: number }[] };
export type DiagnosticSummaryDto = { id: string; templateId: string; unitId: string | null; periodStart: string; periodEnd: string; status: string };
export type DiagnosticDetailDto = Omit<DiagnosticSummaryDto, 'templateId'> & {
  template: DiagnosticTemplateDto; answers: { questionId: string; optionId: string | null; response: string | null }[]; evidenceQuestionIds: string[];
  progress: { answered: number; total: number; nextQuestionId: string | null };
  dimensions: { id: string; name: string; status: 'no_questions' | 'pending' | 'in_progress' | 'answered'; questions: number; answered: number; missingEvidence: number }[];
  evidence: { id: string; questionId: string; description: string; source: string | null; periodStart: string | null; periodEnd: string | null; submittedByUserId: string; createdAt: string; isCurrentAnswer: boolean; previousEvidenceId: string | null; isSuperseded: boolean }[];
};
export function listDiagnosticTemplates(config: AccessApiConfig) {
  return request<DiagnosticTemplateDto[]>(config, `/api/v1/tenants/${config.tenantId}/diagnostics/templates`);
}
export function listDiagnostics(config: AccessApiConfig) {
  return request<DiagnosticSummaryDto[]>(config, `/api/v1/tenants/${config.tenantId}/diagnostics`);
}
export function getDiagnostic(config: AccessApiConfig, id: string) {
  return request<DiagnosticDetailDto>(config, `/api/v1/tenants/${config.tenantId}/diagnostics/${encodeURIComponent(id)}`);
}
export function createDiagnostic(config: AccessApiConfig, input: { templateId: string; unitId: string | null; periodStart: string; periodEnd: string }) {
  return request<DiagnosticDetailDto>(config, `/api/v1/tenants/${config.tenantId}/diagnostics`, { method: 'POST', body: JSON.stringify(input) });
}
export function answerDiagnostic(config: AccessApiConfig, id: string, questionId: string, input: { optionId: string | null; response: string | null }) {
  return request<DiagnosticDetailDto>(config, `/api/v1/tenants/${config.tenantId}/diagnostics/${encodeURIComponent(id)}/answers/${encodeURIComponent(questionId)}`, { method: 'POST', body: JSON.stringify(input) });
}
export function completeDiagnostic(config: AccessApiConfig, id: string) {
  return request<DiagnosticDetailDto>(config, `/api/v1/tenants/${config.tenantId}/diagnostics/${encodeURIComponent(id)}/complete`, { method: 'POST' });
}
export function addDiagnosticEvidence(config: AccessApiConfig, id: string, questionId: string, input: {
  description: string; source: string | null; periodStart: string | null; periodEnd: string | null; previousEvidenceId?: string | null;
}) {
  return request<DiagnosticDetailDto>(config, `/api/v1/tenants/${config.tenantId}/diagnostics/${encodeURIComponent(id)}/questions/${encodeURIComponent(questionId)}/evidence`, {
    method: 'POST', body: JSON.stringify(input),
  });
}
export type SupportRead = { company: { id: string; name: string; sector: string } | null; units: { id: string; name: string; location: string }[] };

export function readSupportWorkspace(config: ApiConnection, tenantId: string, scope: 'empresa' | 'estrutura') {
  return request<SupportRead>(config, `/api/v1/tenants/${encodeURIComponent(tenantId)}/support/${scope}`);
}

const roleToApi: Record<string, string> = {
  Administrador: 'Administrator',
  Gestor: 'Manager',
  Analista: 'Analyst',
  Visualizador: 'Viewer',
};

export const defaultTenantId = process.env.NEXT_PUBLIC_ICF_TENANT_ID?.trim() || null;
const baseUrl = process.env.NEXT_PUBLIC_API_BASE_URL?.trim().replace(/\/+$/, '');
export const accountApiConfig = baseUrl && process.env.NEXT_PUBLIC_DATA_MODE === 'api' ? { baseUrl } : null;

export class AccessApiError extends Error {
  constructor(readonly status: number) {
    super(`A API recusou a operação (${status}).`);
  }
}

async function csrf(config: ApiConnection) {
  const response = await fetch(`${config.baseUrl}/api/v1/auth/csrf`, { credentials: 'include', cache: 'no-store' });
  if (!response.ok) throw new AccessApiError(response.status);
  const data = await response.json() as { token?: string };
  if (!data.token) throw new Error('A API não retornou um token CSRF.');
  return data.token;
}

async function request<T>(config: ApiConnection, path: string, init: RequestInit = {}) {
  const method = (init.method ?? 'GET').toUpperCase();
  const headers = new Headers(init.headers);
  headers.set('Accept', 'application/json');
  if (method !== 'GET' && method !== 'HEAD') {
    headers.set('Content-Type', 'application/json');
    headers.set('X-CSRF-TOKEN', await csrf(config));
  }
  const response = await fetch(`${config.baseUrl}${path}`, { ...init, headers, credentials: 'include', cache: 'no-store' });
  if (!response.ok) throw new AccessApiError(response.status);
  if (response.status === 204) return undefined as T;
  return await response.json() as T;
}

export function privacyRequest<T>(config: AccessApiConfig, path: string, body?: unknown) {
  return request<T>(config, `/api/v1/tenants/${config.tenantId}/privacy/${path}`,
    body === undefined ? {} : { method: 'POST', body: JSON.stringify(body) });
}

export function crmRequest<T>(config: ApiConnection, org: string, path: string, body?: unknown) {
  return request<T>(config, `/api/v1/management/organizations/${org}/crm/${path}`,
    body === undefined ? {} : { method: 'POST', body: JSON.stringify(body) });
}

export function workRequest<T>(config: ApiConnection, org: string, path: string, body?: unknown) {
  return request<T>(config, `/api/v1/management/organizations/${org}/work/${path}`,
    body === undefined ? {} : { method: 'POST', body: JSON.stringify(body) });
}

export function workIntelligenceRequest<T>(config: ApiConnection, tenantId: string, path: string, body?: unknown) {
  return request<T>(config, `/api/v1/tenants/${tenantId}/management/work-intelligence/${path}`,
    body === undefined ? {} : { method: 'POST', body: JSON.stringify(body) });
}

export function workOperationsRequest<T>(config: ApiConnection, org: string, area: 'work-automation' | 'work-imports', path = '', body?: unknown) {
  return request<T>(config, `/api/v1/management/organizations/${org}/${area}${path ? '/'+path : ''}`,
    body === undefined ? {} : { method: 'POST', body: JSON.stringify(body) });
}

export function getSharedWork(config: AccessApiConfig) {
  return request<{ id: string; content: string; createdAt: string }[]>(config, `/api/v1/tenants/${config.tenantId}/shared-work`);
}

export async function getAccountSession(config: ApiConnection) {
  try {
    return await request<AccountSession>(config, '/api/v1/auth/session');
  } catch (error) {
    if (error instanceof AccessApiError && error.status === 401) return null;
    throw error;
  }
}

type AuthInput = {
  login: { email: string; password: string };
  register: { email: string; password: string };
  'forgot-password': { email: string };
  'confirm-email': { userId: string; token: string };
  'reset-password': { userId: string; token: string; password: string };
  logout: Record<string, never>;
};

export function submitAccountRequest<Action extends keyof AuthInput>(config: ApiConnection, action: Action, input: AuthInput[Action]) {
  return request<unknown>(config, `/api/v1/auth/${action}`, { method: 'POST', body: JSON.stringify(input) });
}

export function getAccessTenant(config: AccessApiConfig) {
  return request<AccessTenant>(config, `/api/v1/tenants/${config.tenantId}`);
}

export function listOwnTenants(config: ApiConnection) {
  return request<TenantSummary[]>(config, '/api/v1/tenants');
}

export function createAccountTenant(config: ApiConnection, input: Pick<TenantSummary, 'name' | 'sector'>) {
  return request<Omit<TenantSummary, 'role'>>(config, '/api/v1/tenants', { method: 'POST', body: JSON.stringify(input) });
}

export function getTenantSetup(config: AccessApiConfig) {
  return request<TenantSetup>(config, `/api/v1/tenants/${config.tenantId}/setup`);
}

export function updateTenantSetup(config: AccessApiConfig, input: Omit<TenantSetup, 'step'>) {
  return request<TenantSetup>(config, `/api/v1/tenants/${config.tenantId}/setup`, { method: 'PUT', body: JSON.stringify(input) });
}

export function advanceTenantOnboarding(config: AccessApiConfig, revision: number) {
  return request<TenantSetup>(config, `/api/v1/tenants/${config.tenantId}/onboarding/advance`, {
    method: 'POST', body: JSON.stringify({ revision }),
  });
}

export function getManagementWorkspace(config: ApiConnection) {
  return request<ManagementWorkspace>(config, '/api/v1/management/workspace');
}

export function acceptAccessInvitation(config: AccessApiConfig, invitationId: string) {
  return request<void>(config, `/api/v1/tenants/${config.tenantId}/access/invitations/${invitationId}/accept`, { method: 'POST', body: '{}' });
}

export function listAccessInvitations(config: AccessApiConfig) {
  return request<AccessInvitationDto[]>(config, `/api/v1/tenants/${config.tenantId}/access/invitations`);
}

export function listAccessMembers(config: AccessApiConfig) {
  return request<AccessMemberDto[]>(config, `/api/v1/tenants/${config.tenantId}/access/members`);
}

export function listAccessUnits(config: AccessApiConfig) {
  return request<AccessUnitDto[]>(config, `/api/v1/tenants/${config.tenantId}/units`);
}

export function saveAccessUnit(config: AccessApiConfig, input: Omit<AccessUnitDto, 'id'>, id?: string) {
  const path = `/api/v1/tenants/${config.tenantId}/units`;
  return request<AccessUnitDto>(config, id ? `${path}/${id}` : path, {
    method: id ? 'PUT' : 'POST', body: JSON.stringify(input),
  });
}

export function changeAccessMemberStatus(config: AccessApiConfig, memberId: string, activate: boolean) {
  return request<void>(config, `/api/v1/tenants/${config.tenantId}/access/members/${memberId}/${activate ? 'activate' : 'suspend'}`, { method: 'POST', body: '{}' });
}

export function removeAccessMember(config: AccessApiConfig, memberId: string) {
  return request<void>(config, `/api/v1/tenants/${config.tenantId}/access/members/${memberId}`, { method: 'DELETE' });
}

export function listSupportGrants(config: AccessApiConfig) {
  return request<SupportGrantDto[]>(config, `/api/v1/tenants/${config.tenantId}/access/support-grants`);
}

export function createSupportGrant(config: AccessApiConfig, input: { reason: string; scope: string; expiresAt: string }) {
  return request<SupportGrantDto>(config, `/api/v1/tenants/${config.tenantId}/access/support-grants`, {
    method: 'POST',
    body: JSON.stringify({ ...input, expiresAt: `${input.expiresAt}T23:59:59.000Z` }),
  });
}

export function revokeSupportGrant(config: AccessApiConfig, grantId: string) {
  return request<void>(config, `/api/v1/tenants/${config.tenantId}/access/support-grants/${grantId}`, { method: 'DELETE' });
}

export function createAccessInvitation(config: AccessApiConfig, input: { email: string; role: string; unitIds: string[]; expiresAt: string }) {
  return request<AccessInvitationDto>(config, `/api/v1/tenants/${config.tenantId}/access/invitations`, {
    method: 'POST',
    body: JSON.stringify({ ...input, role: roleToApi[input.role] ?? input.role, expiresAt: `${input.expiresAt}T23:59:59.000Z` }),
  });
}

export function revokeAccessInvitation(config: AccessApiConfig, invitationId: string, reason: string) {
  return request<void>(config, `/api/v1/tenants/${config.tenantId}/access/invitations/${invitationId}/revoke`, {
    method: 'POST',
    body: JSON.stringify({ reason }),
  });
}
