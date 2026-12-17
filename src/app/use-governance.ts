import { useDemoState } from './use-demo-state';
import { useEffect } from 'react';
import { readDemoState } from '@/lib/demo-store';
import { executionEvent,validDate } from '@/lib/execution';
import { assessmentError,correctionError,currentPolicies,dataCategories,policyError,privacyOperations,scopeData,simulatePrivacyOperation,retentionPreview,incidentStates,type AssessmentDraft,type AuditEntry,type Incident,type IncidentDraft,type IncidentState,type PolicyDraft,type PrivacyPolicy,type PrivacyRequest,type PrivacyRequestDraft,type PrivacyDataItem,type RetentionRun } from '@/lib/governance';
import type { Area } from './hub-navigation';
import type { NotificationDraft } from './hub-notifications';

export function useGovernance({company,companies,unitIds,data,area,notify}:{company:{id:string;name:string};companies:{id:string;name:string}[];unitIds:string[];data:PrivacyDataItem[];area:Area;notify:(draft:NotificationDraft,recipient?:Area)=>void}) {
  const [requests,setRequests]=useDemoState<PrivacyRequest[]>('privacyRequests');
  const [policies,setPolicies]=useDemoState<PrivacyPolicy[]>('privacyPolicies');const [audit,setAudit]=useDemoState<AuditEntry[]>('audit');
  const [incidents,setIncidents]=useDemoState<Incident[]>('incidents');const [retentionRuns,setRetentionRuns]=useDemoState<RetentionRun[]>('retentionRuns');
  function log(action:string,targetId:string,result:string,companyId=company.id,actor=area==='client'?'Solicitante demonstrativo':'Responsável iLimit demonstrativo',module='Governança') {
    setAudit(current=>[{id:crypto.randomUUID(),companyId,actor,at:new Date().toISOString(),module,action,targetId,result,area},...current]);
  }
  useEffect(()=>{
    const timers=requests.filter(item=>item.state==='Processando').map(request=>{
      const attempt=request.attempts[0];
      return window.setTimeout(()=>{
        const live=readDemoState<PrivacyRequest[]>('privacyRequests').find(item=>item.id===request.id);
        if(!live||live.state!=='Processando'||live.attempts[0].id!==attempt.id) return;
        const at=new Date().toISOString();let updated:PrivacyRequest;
        if(attempt.simulateFailure) updated={...live,state:'Falha',attempts:[{...attempt,state:'error',endedAt:at,error:'Falha simulada antes de processar a cópia. Nenhum registro original foi alterado.'},...live.attempts.slice(1)],history:[{...executionEvent('Processamento da cópia falhou. Nova tentativa exige confirmação.'),author:'Processamento local simulado'},...live.history]};
        else {const result=simulatePrivacyOperation(live);updated={...live,state:result.preserved?'Parcial':'Concluída',result,attempts:[{...attempt,state:'success',endedAt:at},...live.attempts.slice(1)],history:[{...executionEvent(`Cópia processada: ${result.processed} itens; ${result.preserved} preservados.`),author:'Processamento local simulado'},...live.history]};}
        setRequests(readDemoState<PrivacyRequest[]>('privacyRequests').map(item=>item.id===live.id?updated:item));
        log('Processamento de cópia finalizado',live.id,updated.state,live.companyId,'Processamento local simulado');
        notify({title:'Solicitação de privacidade atualizada',detail:`${privacyOperations[live.operation]} · ${updated.state}`,page:'governance',target:{kind:'privacy',id:live.id}},'client');
      },Math.max(0,Date.parse(attempt.startedAt)+650-Date.now()));
    });
    return ()=>timers.forEach(window.clearTimeout);
  },[requests]);
  function create(draft:PrivacyRequestDraft) {
    if(area!=='client'||!Object.keys(privacyOperations).includes(draft.operation)||!Object.keys(dataCategories).includes(draft.scope.category)||!['all',...unitIds].includes(draft.scope.unitId)) return 'Escolha operação e escopo válidos.';
    const snapshot=scopeData(data,company.id,draft.scope);
    if(draft.operation==='correct'){const error=correctionError(snapshot,draft.correction);if(error) return error;}
    if(readDemoState<PrivacyRequest[]>('privacyRequests').some(item=>item.companyId===company.id&&item.operation===draft.operation&&item.scope.unitId===draft.scope.unitId&&item.scope.category===draft.scope.category&&['Recebida','Em análise','Aprovada','Processando'].includes(item.state))) return 'Já existe uma solicitação em aberto para esta operação e escopo.';
    const request:PrivacyRequest={...draft,id:crypto.randomUUID(),companyId:company.id,companyName:company.name,description:draft.description.trim(),state:'Recebida',createdAt:new Date().toISOString(),snapshot:structuredClone(snapshot),attempts:[],history:[executionEvent('Solicitação de demonstração recebida. Finalidade e base legal serão avaliadas pelo responsável.')]};
    setRequests([request,...readDemoState<PrivacyRequest[]>('privacyRequests')]);log('Solicitação recebida',request.id,'Recebida');
    notify({title:'Solicitação de privacidade recebida',detail:privacyOperations[request.operation],page:'governance',target:{kind:'privacy',id:request.id}});
    notify({title:'Nova solicitação de privacidade',detail:`${company.name} · ${privacyOperations[request.operation]}`,page:'governance',target:{kind:'privacy',id:request.id}},'management');
    return 'Solicitação recebida para avaliação. Nenhuma operação foi executada.';
  }
  function review(id:string,decision:'review'|'approve'|'reject',draft:AssessmentDraft) {
    const request=readDemoState<PrivacyRequest[]>('privacyRequests').find(item=>item.id===id);
    if(area!=='management'||!request||!['Recebida','Em análise'].includes(request.state)) return 'A solicitação não está disponível para decisão.';
    if(!draft.reason.trim()) return 'Informe a justificativa ou o retorno ao solicitante.';
    const policy=currentPolicies(policies).find(item=>item.id===draft.policyId);
    if(decision==='approve'){const error=assessmentError(request,draft,policy);if(error) return error;}
    const state=decision==='approve'?'Aprovada':decision==='reject'?'Rejeitada':'Em análise';
    const event={...executionEvent(`${state} · ${draft.reason.trim()}`),author:'Responsável iLimit demonstrativo'};
    const assessment=decision==='approve'?{purpose:draft.purpose.trim(),legalBasis:draft.legalBasis.trim(),reason:draft.reason.trim(),policy:policy?structuredClone(policy):undefined,preservedIds:[...new Set(draft.preservedIds)],preservationReason:draft.preservationReason.trim(),retentionReviewed:draft.retentionReviewed,at:event.at,actor:event.author}:request.assessment;
    setRequests(readDemoState<PrivacyRequest[]>('privacyRequests').map(item=>item.id===id?{...item,state,assessment,history:[event,...item.history]}:item));log('Decisão de privacidade registrada',id,state,request.companyId);
    notify({title:'Solicitação de privacidade revisada',detail:`${privacyOperations[request.operation]} · ${state}`,page:'governance',target:{kind:'privacy',id}},'client');
    return state==='Aprovada'?'Aprovação registrada. A execução da cópia ainda exige confirmação.':`Decisão registrada: ${state}.`;
  }
  function execute(id:string,confirmed:boolean,simulateFailure:boolean) {
    const request=readDemoState<PrivacyRequest[]>('privacyRequests').find(item=>item.id===id);
    if(area!=='management'||!request||!request.assessment||!['Aprovada','Falha'].includes(request.state)) return 'É necessária uma aprovação válida antes da execução.';
    if(!confirmed) return 'Confirme a execução somente na cópia fictícia.';
    const attempt={id:crypto.randomUUID(),state:'running' as const,startedAt:new Date().toISOString(),simulateFailure};
    setRequests(readDemoState<PrivacyRequest[]>('privacyRequests').map(item=>item.id===id?{...item,state:'Processando',attempts:[attempt,...item.attempts],history:[executionEvent('Execução em cópia confirmada na demonstração.'),...item.history]}:item));log('Execução em cópia iniciada',id,'Processando',request.companyId);
    return 'Processamento local iniciado.';
  }
  function download(id:string) {
    const request=readDemoState<PrivacyRequest[]>('privacyRequests').find(item=>item.id===id);
    if(!request||!['Concluída','Parcial'].includes(request.state)||!request.result?.data||(area==='client'&&request.companyId!==company.id)) return null;
    log('Download de cópia fictícia',id,'Disponibilizado',request.companyId);
    return {demonstration:true,warning:'Cópia fictícia gerada no navegador. Não constitui entrega autenticada de produção.',operation:request.operation,scope:request.scope,createdAt:request.createdAt,result:request.result};
  }
  function publish(draft:PolicyDraft,confirmed:boolean) {
    if(area!=='management'||!companies.some(item=>item.id===draft.companyId)||!confirmed) return 'Confirme a revisão responsável da política de demonstração.';
    const error=policyError(draft);if(error) return error;
    const previous=currentPolicies(policies).find(item=>item.companyId===draft.companyId&&item.category===draft.category);
    const policy:PrivacyPolicy={...draft,id:crypto.randomUUID(),version:(previous?.version??0)+1,retentionDays:draft.retentionMode==='duration'?draft.retentionDays:null,at:new Date().toISOString()};
    setPolicies(current=>[policy,...current]);log('Política de demonstração publicada',policy.id,`Versão ${policy.version}`,policy.companyId);
    return 'Política versionada registrada. Nenhum descarte automático foi agendado.';
  }
  function runRetention(policyId:string,referenceDate:string,confirmed:boolean,reason:string) {
    const policy=currentPolicies(policies).find(item=>item.id===policyId);
    if(area!=='management'||!policy||!confirmed||!reason.trim()||!validDate(referenceDate)) return 'Escolha uma política, data de referência, justificativa e confirmação.';
    if(policy.retentionMode!=='duration') return 'Esta política exige revisão caso a caso; não define vencimento automático.';
    const preview=retentionPreview(policy,data,referenceDate);
    const signature=JSON.stringify([policy.id,referenceDate,preview.due.map(item=>item.id).sort()]);
    if(retentionRuns.some(item=>item.signature===signature)) return 'Esta mesma rotina e conjunto já foram registrados na sessão.';
    const run:RetentionRun={id:crypto.randomUUID(),signature,companyId:policy.companyId,policy:structuredClone(policy),referenceDate,due:preview.due.length,unknown:preview.unknown,at:new Date().toISOString(),actor:'Responsável iLimit demonstrativo',reason:reason.trim(),message:policy.action==='review'?'Itens elegíveis encaminhados para revisão na prévia, sem descarte.':`Prévia de ${policy.action==='delete'?'exclusão':'anonimização'} em cópia: ${preview.due.length} itens elegíveis. Originais não alterados.`};
    setRetentionRuns(current=>[run,...current]);log('Rotina de retenção simulada',run.id,`${run.due} elegíveis; ${run.unknown} sem data base`,policy.companyId);
    return run.message;
  }
  function createIncident(draft:IncidentDraft,alert:boolean) {
    if(area!=='management'||!companies.some(item=>item.id===draft.companyId)||!draft.title.trim()||!draft.category.trim()||!draft.summary.trim()||!draft.responsible.trim()||!['Baixa','Média','Alta','Crítica'].includes(draft.severity)) return 'Informe empresa, título, severidade, responsável e resumo minimizado.';
    const incident:Incident={...draft,id:crypto.randomUUID(),state:'Aberto',createdAt:new Date().toISOString(),history:[executionEvent('Ocorrência informada manualmente na demonstração.')]};
    setIncidents(current=>[incident,...current]);log('Incidente registrado',incident.id,'Aberto',incident.companyId);
    if(alert) notify({title:'Incidente informado na demonstração',detail:`Empresa ${companies.find(item=>item.id===incident.companyId)!.name} · severidade ${incident.severity}`,page:'governance',target:{kind:'incident',id:incident.id}},'management');
    return 'Incidente registrado. Nenhuma comunicação externa foi realizada.';
  }
  function updateIncident(id:string,state:IncidentState,reason:string) {
    const incident=incidents.find(item=>item.id===id);
    if(area!=='management'||!incident||!incidentStates.includes(state)||!reason.trim()) return 'Informe estado e justificativa do acompanhamento.';
    setIncidents(current=>current.map(item=>item.id===id?{...item,state,history:[executionEvent(`${state} · ${reason.trim()}`),...item.history]}:item));log('Incidente atualizado',id,state,incident.companyId);
    return 'Acompanhamento registrado.';
  }
  return {requests,policies,audit,incidents,retentionRuns,create,review,execute,download,publish,runRetention,createIncident,updateIncident,record:(action:string,targetId:string,result:string,owner:string,module:string)=>log(action,targetId,result,owner,undefined,module)};
}
