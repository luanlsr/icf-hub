import type { Company,PlanAction } from './mock';
import type { MetricRecord } from './data-workspace';
import type { PrivacyDataItem,AuditEntry } from './governance';
import type { BusinessUnit,CompanyDetails } from '@/app/hub-company-setup';
import type { Goal } from '@/app/hub-goals';
import type { DiagnosticSnapshot } from '@/app/hub-diagnostic-history';
import type { SupportRequest } from '@/app/hub-support';
import type { AiAnalysis,AiDiagnosticNote } from './ai-preview';
import type { AssignmentEvent } from './portfolio';
import type { ConsultativeComment } from '@/app/hub-comments';
import type { CommercialRequest,PlanVersion,Subscription } from './subscriptions';
import type { AchievementEvent,XpRules } from './gamification';

export type GovernanceDataSources={company:Company;details:CompanyDetails;units:BusinessUnit[];records:MetricRecord[];snapshots:DiagnosticSnapshot[];goals:Goal[];actions:PlanAction[];support:SupportRequest[];analyses:AiAnalysis[];notes:AiDiagnosticNote[]};
export function governanceDataset(input:GovernanceDataSources):PrivacyDataItem[] {
  const {company,details,units}=input;const rows:PrivacyDataItem[]=[];
  const scope=(name?:string)=>!name||name==='Todas as unidades'?'all':units.find(unit=>unit.name===name)?.id??'unknown';
  const add=(id:string,category:PrivacyDataItem['category'],unitId:string,label:string,fields:PrivacyDataItem['fields'],recordedAt?:string)=>rows.push({id,companyId:company.id,category,unitId,label,fields,recordedAt});
  add(`company:${company.id}`,'company','all','Cadastro da empresa',{name:company.name,sector:company.sector,objective:details.objective,employees:details.employees,products:details.products});
  units.forEach(unit=>add(`unit:${unit.id}`,'company',unit.id,unit.name,{name:unit.name,location:unit.location,owner:unit.owner}));
  input.records.filter(item=>item.companyId===company.id).forEach(item=>{const row=item.versions[0];add(`metric:${item.id}`,'metrics',row.unitId,row.metric,{metric:row.metric,dimension:row.dimension,value:row.value,measureUnit:row.measureUnit,period:row.period,responsible:row.responsible,source:row.source.name},row.at);});
  input.snapshots.filter(item=>item.companyId===company.id).forEach(item=>add(`diagnostic:${item.id}`,'diagnostics',item.scopeId??'all',`Diagnóstico v${item.sequence}`,{period:item.period,questionnaire:item.questionnaireVersion??'Não informado',responses:JSON.stringify(item.responses)},item.savedAt));
  input.goals.forEach(item=>add(`goal:${item.id}`,'execution',scope(item.scope),item.title,{title:item.title,dimension:item.dimension,period:item.period,target:item.target,unit:item.unit,readings:JSON.stringify(item.readings)},item.history?.at(-1)?.at));
  input.actions.forEach(item=>add(`action:${item.id}`,'execution',scope(item.scope??input.goals.find(goal=>goal.id===item.goalId)?.scope),item.title,{title:item.title,owner:item.owner,due:item.due,dimension:item.dimension,state:item.completed?'Concluída':item.status,evidence:JSON.stringify(item.evidence??[])},item.history?.at(-1)?.at));
  input.support.filter(item=>item.companyId===company.id).forEach(item=>add(`support:${item.id}`,'support','all',item.subject,{subject:item.subject,context:item.context,dimension:item.dimension,state:item.state,assignee:item.assignee??'Não atribuído'},item.history.at(-1)?.at));
  input.analyses.filter(item=>item.context.companyId===company.id).forEach(item=>add(`analysis:${item.id}`,'ai',item.context.scopeId,`Prévia de ${item.context.dimension}`,{dimension:item.context.dimension,period:item.context.period,objective:item.context.objective,state:item.attempts[0].state,facts:JSON.stringify(item.result?.facts??[])},item.createdAt));
  input.notes.filter(item=>item.companyId===company.id).forEach(item=>add(`note:${item.id}`,'ai',item.scopeId,item.title,{title:item.title,body:item.body,dimension:item.dimension,period:item.period},item.aiOrigin.at));
  return rows;
}

export function operationalAudit(input:GovernanceDataSources&{assignments:AssignmentEvent[];comments:ConsultativeComment[];commercial:CommercialRequest[];catalog:PlanVersion[];subscription:Subscription;achievements:AchievementEvent[];xpRules:XpRules[]}):AuditEntry[] {
  const entries:AuditEntry[]=[];const companyId=input.company.id;
  const add=(id:string,at:string,actor:string,module:string,action:string,targetId:string,result:string,owner=companyId,area:AuditEntry['area']='client')=>entries.push({id,at,actor,module,action,targetId,result,companyId:owner,area});
  input.records.forEach(record=>record.versions.forEach(version=>add(`metric:${record.id}:${version.at}:${version.source.reference}`,version.at,'Usuário demonstrativo','Dados','Versão de indicador registrada',record.id,'Registrada',record.companyId)));
  input.snapshots.forEach(snapshot=>{add(`diagnostic:${snapshot.id}`,snapshot.savedAt,'Usuário demonstrativo','Diagnóstico','Versão salva',snapshot.id,'Registrada',snapshot.companyId);snapshot.reviews?.forEach(review=>add(`review:${review.id}`,review.at,review.author,'Diagnóstico','Parecer registrado',snapshot.id,review.state,snapshot.companyId,'management'));});
  input.goals.forEach(goal=>goal.history?.forEach(event=>add(`goal:${event.id}`,event.at,event.author,'Execução','Alteração de meta registrada',goal.id,'Registrada')));
  input.actions.forEach(action=>action.history?.forEach(event=>add(`action:${event.id}`,event.at,event.author,'Execução','Alteração de ação registrada',action.id,'Registrada')));
  input.support.forEach(request=>request.history.forEach(event=>add(`support:${event.id}`,event.at,event.author,'Atendimento','Evento de atendimento registrado',request.id,event.state,request.companyId,event.kind==='created'?'client':'management')));
  input.assignments.forEach(event=>add(`assignment:${event.id}`,event.at,event.author,'Carteira','Atribuição de consultor registrada',event.companyId,'Registrada',event.companyId,'management'));
  input.comments.forEach(event=>add(`comment:${event.id}`,event.at,event.author,'Consultoria','Comentário registrado',event.target.id,'Registrado',event.companyId,'management'));
  input.commercial.forEach(request=>request.history.forEach(event=>add(`commercial:${event.id}`,event.at,event.author,'Planos','Evento de pedido registrado',request.id,event.state,request.companyId,event.author.includes('Gestor')?'management':'client')));
  input.catalog.filter(plan=>plan.at).forEach(plan=>add(`catalog:${plan.id}:${plan.version}`,plan.at!,plan.author??'Gestor demonstrativo','Planos','Configuração de catálogo publicada',plan.id,`Versão ${plan.version}`,'ilimit','management'));
  input.subscription.history.forEach(event=>add(`subscription:${event.id}`,event.at,event.author,'Planos','Versão de assinatura alterada',`subscription:${companyId}`,'Registrada',companyId,'management'));
  input.analyses.forEach(analysis=>{add(`ai:${analysis.id}`,analysis.createdAt,analysis.authorizedBy,'ICF Coach','Prévia solicitada',analysis.id,'Registrada',analysis.context.companyId);analysis.attempts.filter(attempt=>attempt.endedAt).forEach(attempt=>add(`ai-attempt:${attempt.id}`,attempt.endedAt!,'Processamento local simulado','ICF Coach','Tentativa finalizada',analysis.id,attempt.state,analysis.context.companyId));analysis.result?.suggestions.forEach(suggestion=>suggestion.history.forEach(event=>add(`ai-decision:${event.id}:${suggestion.id}`,event.at,event.author,'ICF Coach','Decisão sobre rascunho registrada',suggestion.id,event.description.startsWith('Revisão solicitada')?'Em revisão':event.description.startsWith('Sugestão rejeitada')?'Rejeitada':event.description.startsWith('Aplicação simulada falhou')?'Falha simulada':'Aplicada',analysis.context.companyId)));});
  input.achievements.forEach(item=>item.history.forEach(event=>add(`achievement:${event.id}`,event.at,event.author,'Gamificação','Validação de conquista registrada',item.sourceId,event.description.startsWith('Conquista suspensa')?'Suspensa':'Ativa',item.companyId)));
  input.xpRules.filter(rule=>rule.at).forEach(rule=>add(`xp-rule:${rule.version}`,rule.at!,rule.author??'Gestor demonstrativo','Gamificação','Regra de XP publicada',String(rule.version),'Registrada',companyId,'management'));
  return entries.sort((a,b)=>b.at.localeCompare(a.at));
}
