import { validDate } from './execution';
import type { ExecutionEvent } from './execution';

export const dataCategories={all:'Todas as categorias',company:'Cadastro e unidades',metrics:'Indicadores',diagnostics:'Diagnósticos',execution:'Metas e ações',support:'Apoio consultivo',ai:'Prévias e notas do ICF Coach'} as const;
export type DataCategory=keyof typeof dataCategories;
export const privacyOperations={export:'Exportação',correct:'Correção',anonymize:'Anonimização',delete:'Exclusão'} as const;
export type PrivacyOperation=keyof typeof privacyOperations;
export type PrivacyDataItem={id:string;companyId:string;unitId:string;category:Exclude<DataCategory,'all'>;label:string;recordedAt?:string;fields:Record<string,string|number>};
export type DataScope={unitId:string;unitName:string;category:DataCategory};
export type PrivacyPolicy={id:string;companyId:string;category:DataCategory;version:number;sensitivity:string;purpose:string;legalBasis:string;retentionMode:'manual'|'duration';retentionDays:number|null;retentionNote:string;action:'review'|'anonymize'|'delete';responsible:string;reason:string;at:string};
export type PolicyDraft=Omit<PrivacyPolicy,'id'|'version'|'at'>;
export type AuditEntry={id:string;companyId:string;actor:string;at:string;module:string;action:string;targetId:string;result:string;area:'client'|'management'};
export type PrivacyAssessment={purpose:string;legalBasis:string;reason:string;policy?:PrivacyPolicy;preservedIds:string[];preservationReason:string;retentionReviewed:boolean;at:string;actor:string};
export type PrivacyResult={selected:number;processed:number;preserved:number;message:string;preservationReason:string;data?:PrivacyDataItem[]};
export type PrivacyState='Recebida'|'Em análise'|'Aprovada'|'Rejeitada'|'Processando'|'Concluída'|'Parcial'|'Falha';
export type PrivacyAttempt={id:string;startedAt:string;endedAt?:string;state:'running'|'success'|'error';simulateFailure:boolean;error?:string};
export type PrivacyRequest={id:string;companyId:string;companyName:string;operation:PrivacyOperation;scope:DataScope;description:string;state:PrivacyState;createdAt:string;snapshot:PrivacyDataItem[];correction?:{itemId:string;field:string;value:string};assessment?:PrivacyAssessment;attempts:PrivacyAttempt[];result?:PrivacyResult;history:ExecutionEvent[]};
export type PrivacyRequestDraft={operation:PrivacyOperation;scope:DataScope;description:string;correction?:PrivacyRequest['correction']};
export type AssessmentDraft=Omit<PrivacyAssessment,'at'|'actor'|'policy'> & {policyId:string;confirmed:boolean};
export type RetentionRun={id:string;signature:string;companyId:string;policy:PrivacyPolicy;referenceDate:string;due:number;unknown:number;at:string;actor:string;reason:string;message:string};
export const incidentStates=['Aberto','Em investigação','Contido','Encerrado'] as const;
export type IncidentState=typeof incidentStates[number];
export type Incident={id:string;companyId:string;title:string;category:string;severity:'Baixa'|'Média'|'Alta'|'Crítica';responsible:string;summary:string;state:IncidentState;createdAt:string;history:ExecutionEvent[]};
export type IncidentDraft=Pick<Incident,'companyId'|'title'|'category'|'severity'|'responsible'|'summary'>;

export function scopeData(data:PrivacyDataItem[],companyId:string,scope:DataScope) {
  return data.filter(item=>item.companyId===companyId&&(scope.unitId==='all'||item.unitId===scope.unitId)&&(scope.category==='all'||item.category===scope.category));
}
export function currentPolicies(policies:PrivacyPolicy[]) {
  return [...policies.reduce((map,item)=>{const key=JSON.stringify([item.companyId,item.category]);if(!map.has(key)||map.get(key)!.version<item.version) map.set(key,item);return map;},new Map<string,PrivacyPolicy>()).values()];
}
export function policyError(draft:PolicyDraft) {
  if(!Object.keys(dataCategories).includes(draft.category)||!draft.sensitivity.trim()||!draft.purpose.trim()||!draft.legalBasis.trim()||!draft.responsible.trim()||!draft.reason.trim()||!draft.retentionNote.trim()) return 'Informe classificação, finalidade, base legal, responsável, retenção e justificativa.';
  if(!['manual','duration'].includes(draft.retentionMode)) return 'Defina revisão caso a caso ou duração informada.';
  if(draft.retentionMode==='duration'&&(draft.retentionDays===null||!Number.isSafeInteger(draft.retentionDays)||draft.retentionDays<0)) return 'Informe uma duração inteira a partir de zero; nenhum prazo legal é presumido.';
  if(!['review','anonymize','delete'].includes(draft.action)) return 'Escolha uma ação de retenção válida.';
  return '';
}
export function correctionError(snapshot:PrivacyDataItem[],correction:PrivacyRequest['correction']) {
  const item=snapshot.find(row=>row.id===correction?.itemId);
  if(!item||!correction||!Object.hasOwn(item.fields,correction.field)) return 'Escolha um registro e um campo disponíveis no escopo.';
  if(!correction.value.trim()||correction.value.length>1000) return 'Informe o valor proposto com até 1.000 caracteres.';
  if(typeof item.fields[correction.field]==='number'&&!Number.isFinite(Number(correction.value))) return 'Este campo exige um número válido.';
  return '';
}
export function assessmentError(request:PrivacyRequest,draft:AssessmentDraft,policy:PrivacyPolicy|undefined) {
  if(!draft.reason.trim()||!draft.purpose.trim()||!draft.legalBasis.trim()||!draft.confirmed) return 'Revise finalidade, base legal e escopo; informe a justificativa e a confirmação.';
  if(draft.preservedIds.some(id=>!request.snapshot.some(item=>item.id===id))) return 'Há um item preservado fora do escopo solicitado.';
  if(draft.preservedIds.length&&!draft.preservationReason.trim()) return 'Explique o motivo e o escopo da preservação.';
  if(policy&&(policy.companyId!==request.companyId||(policy.category!=='all'&&policy.category!==request.scope.category))) return 'A política selecionada não corresponde à empresa e categoria do pedido.';
  if(['anonymize','delete'].includes(request.operation)) {
    if(!policy||policy.companyId!==request.companyId||(policy.category!=='all'&&policy.category!==request.scope.category)) return 'Selecione uma política de demonstração aplicável à empresa e categoria.';
    if(!draft.retentionReviewed) return 'Confirme a revisão das restrições de retenção antes de aprovar.';
  }
  return '';
}
export function simulatePrivacyOperation(request:PrivacyRequest):PrivacyResult {
  const rows=structuredClone(request.snapshot),preserved=new Set(request.assessment?.preservedIds??[]);
  const common={selected:rows.length,processed:rows.length-preserved.size,preserved:preserved.size,preservationReason:request.assessment?.preservationReason??''};
  if(request.operation==='export') return {...common,processed:rows.length,preserved:0,message:'Cópia fictícia preparada para download local. A entrega autenticada de produção depende do backend.',data:rows};
  if(request.operation==='correct') {
    const correction=request.correction!;const row=rows.find(item=>item.id===correction.itemId)!;
    row.fields[correction.field]=typeof row.fields[correction.field]==='number'?Number(correction.value):correction.value.trim();
    return {...common,processed:1,preserved:0,message:'Proposta de correção aplicada somente à cópia fictícia. O cadastro original da demonstração não foi alterado.',data:rows};
  }
  return {...common,message:request.operation==='delete'?'Prévia de exclusão concluída na cópia: contagens registradas, sem excluir registros originais.':'Prévia de anonimização concluída na cópia: conteúdo omitido do resultado. Não comprova anonimização irreversível para produção.'};
}
export function retentionPreview(policy:PrivacyPolicy,data:PrivacyDataItem[],referenceDate:string) {
  const scoped=data.filter(item=>item.companyId===policy.companyId&&(policy.category==='all'||item.category===policy.category));
  if(policy.retentionMode!=='duration'||policy.retentionDays===null||!validDate(referenceDate)) return {due:[] as PrivacyDataItem[],unknown:scoped.length,total:scoped.length};
  const calendar=new Intl.DateTimeFormat('en-CA',{timeZone:'America/Cuiaba',year:'numeric',month:'2-digit',day:'2-digit'});
  const unknown:PrivacyDataItem[]=[],due:PrivacyDataItem[]=[];
  scoped.forEach(item=>{
    if(!item.recordedAt||!Number.isFinite(Date.parse(item.recordedAt))){unknown.push(item);return;}
    const parts=calendar.formatToParts(new Date(item.recordedAt));const day=['year','month','day'].map(type=>parts.find(part=>part.type===type)!.value).join('-');
    const elapsed=Math.round((Date.parse(`${referenceDate}T12:00:00Z`)-Date.parse(`${day}T12:00:00Z`))/86400000);
    if(elapsed>=policy.retentionDays!) due.push(item);
  });
  return {due,unknown:unknown.length,total:scoped.length};
}
