import { useDemoState } from './use-demo-state';
import { useEffect,useRef } from 'react';
import { readDemoState } from '@/lib/demo-store';
import { dimensions } from '@/lib/mock';
import type { MetricRecord } from '@/lib/data-workspace';
import { validMonth,executionEvent } from '@/lib/execution';
import { aiContractVersion,availableAiSources,previewResult,aiDraftError,approvedAiPayload,type AiAnalysis,type AiContext,type AiDraft,type AiOrigin,type AiPayload,type AiResource } from '@/lib/ai-preview';
import type { PlanVersion } from '@/lib/subscriptions';
import type { Area } from './hub-navigation';
import type { DiagnosticSnapshot } from './hub-diagnostic-history';
import type { BusinessUnit } from './hub-company-setup';
import type { Goal } from './hub-goals';
import type { NotificationDraft } from './hub-notifications';

export function useAiPreview({company,plan,area,records,snapshots,units,goals,onApply,notify}:{
  company:{id:string;name:string};plan:PlanVersion;area:Area;records:MetricRecord[];snapshots:DiagnosticSnapshot[];units:BusinessUnit[];goals:Goal[];
  onApply:(payload:AiPayload,origin:AiOrigin,context:AiContext)=>AiResource;
  notify:(draft:NotificationDraft)=>void;
}) {
  const [analyses,setAnalyses]=useDemoState<AiAnalysis[]>('aiAnalyses');
  const eligible=Boolean(plan.features.ai);const eligibility=useRef(eligible);eligibility.current=eligible;
  useEffect(()=>{
    const timers=analyses.filter(item=>['queued','processing'].includes(item.attempts[0].state)).map(analysis=>{
      const attempt=analysis.attempts[0];const delay=attempt.state==='queued'?220:850;
      return window.setTimeout(()=>{
        const live=readDemoState<AiAnalysis[]>('aiAnalyses').find(item=>item.id===analysis.id);if(!live||live.attempts[0].id!==attempt.id||live.attempts[0].state!==attempt.state) return;
        let updated:AiAnalysis;
        if(!eligibility.current) updated={...live,attempts:[{...attempt,state:'error',endedAt:new Date().toISOString(),error:'O plano vigente deixou de incluir IA. Revise a elegibilidade antes de reprocessar.'},...live.attempts.slice(1)]};
        else if(attempt.state==='queued') updated={...live,attempts:[{...attempt,state:'processing'},...live.attempts.slice(1)]};
        else if(attempt.simulateFailure) updated={...live,attempts:[{...attempt,state:'error',endedAt:new Date().toISOString(),error:'Falha de processamento simulada. Nenhum modelo foi chamado e nenhum recurso foi criado.'},...live.attempts.slice(1)]};
        else updated={...live,result:previewResult(live),attempts:[{...attempt,state:'ready',endedAt:new Date().toISOString()},...live.attempts.slice(1)]};
        setAnalyses(readDemoState<AiAnalysis[]>('aiAnalyses').map(item=>item.id===live.id?updated:item));
        if(['ready','error'].includes(updated.attempts[0].state)) notify({title:updated.attempts[0].state==='ready'?'Prévia do ICF Coach concluída':'Prévia do ICF Coach com falha',detail:`${live.context.dimension} · ${live.context.period} · processamento local simulado`,page:'coach',target:{kind:'analysis',id:live.id}});
      },Math.max(0,Date.parse(attempt.startedAt)+delay-Date.now()));
    });
    return ()=>timers.forEach(window.clearTimeout);
  },[analyses]);
  function start(context:AiContext,sourceIds:string[],authorized:boolean,simulateFailure:boolean) {
    if(area!=='client'||!eligible) return 'O plano vigente não inclui IA nesta demonstração.';
    if(context.companyId!==company.id||!validMonth(context.period)||!dimensions.some(item=>item.name===context.dimension)||!['all',...units.map(item=>item.id)].includes(context.scopeId)) return 'Escolha período, dimensão e escopo válidos.';
    if(!context.objective.trim()||!authorized) return 'Informe o objetivo e confirme o uso das fontes fictícias selecionadas.';
    const available=availableAiSources(context,records,snapshots);const selected=available.filter(item=>sourceIds.includes(item.id));
    if(new Set(sourceIds).size!==selected.length) return 'As fontes selecionadas mudaram. Revise a seleção antes de continuar.';
    const signature=JSON.stringify([context.dimension,context.period,context.scopeId,context.objective.trim(),sourceIds.slice().sort()]);
    if(readDemoState<AiAnalysis[]>('aiAnalyses').some(item=>['queued','processing'].includes(item.attempts[0].state)&&JSON.stringify([item.context.dimension,item.context.period,item.context.scopeId,item.context.objective,item.sources.map(source=>source.id).sort()])===signature)) return 'Já existe uma prévia em processamento para este contexto.';
    const at=new Date().toISOString();const id=crypto.randomUUID();
    const request:AiAnalysis={id,context:{...context,companyName:company.name,objective:context.objective.trim(),scopeName:context.scopeId==='all'?'Todas as unidades':units.find(item=>item.id===context.scopeId)!.name},contractVersion:aiContractVersion,createdAt:at,authorizedBy:'Usuário demonstrativo',plan:{id:plan.id,name:plan.name,version:plan.version},sources:structuredClone(selected),attempts:[{id:crypto.randomUUID(),state:'queued',startedAt:at,simulateFailure,planName:plan.name,planVersion:plan.version}]};
    setAnalyses([request,...readDemoState<AiAnalysis[]>('aiAnalyses')]);return 'Prévia local enfileirada. Acompanhe o processamento abaixo.';
  }
  function retry(id:string) {
    const analysis=readDemoState<AiAnalysis[]>('aiAnalyses').find(item=>item.id===id);
    if(area!=='client'||!eligible||analysis?.attempts[0].state!=='error') return;
    setAnalyses(readDemoState<AiAnalysis[]>('aiAnalyses').map(item=>item.id===id?{...item,attempts:[{id:crypto.randomUUID(),state:'queued',startedAt:new Date().toISOString(),simulateFailure:false,planName:plan.name,planVersion:plan.version},...item.attempts]}:item));
  }
  function decide(id:string,suggestionId:string,decision:'revision'|'rejected'|'apply',draft:AiDraft,confirmed:boolean,simulateFailure:boolean) {
    const analysis=readDemoState<AiAnalysis[]>('aiAnalyses').find(item=>item.id===id);const suggestion=analysis?.result?.suggestions.find(item=>item.id===suggestionId);
    if(area!=='client'||!eligible) return 'O plano vigente não permite aplicar sugestões de IA nesta demonstração.';
    if(!analysis?.result||analysis.context.companyId!==company.id||analysis.attempts[0].state!=='ready'||!suggestion) return 'Sugestão não disponível neste contexto.';
    if(['rejected','applied'].includes(suggestion.state)) return 'Esta sugestão já foi encerrada; nenhuma criação foi repetida.';
    if(!draft.decisionNote.trim()) return 'Registre a justificativa da sua decisão.';
    let changed={...suggestion,draft:structuredClone(draft)};let feedback='';
    if(decision==='apply') {
      if(!confirmed) return 'Confirme a revisão do conteúdo e a criação na demonstração.';
      if(!['all',...units.map(item=>item.id)].includes(analysis.context.scopeId)) return 'O escopo original não está mais disponível.';
      const scopeName=analysis.context.scopeId==='all'?'Todas as unidades':units.find(item=>item.id===analysis.context.scopeId)!.name;
      const goalIds=goals.filter(goal=>goal.dimension===analysis.context.dimension&&goal.period===analysis.context.period&&goal.scope===scopeName).map(goal=>goal.id);
      const error=aiDraftError(suggestion.kind,draft,analysis.context,goalIds);if(error) return error;
      if(simulateFailure) {changed={...changed,state:'revision',history:[executionEvent('Aplicação simulada falhou antes de criar qualquer recurso. Revise e tente novamente.'),...suggestion.history]};feedback='Falha de aplicação simulada. Nenhum recurso foi criado.';}
      else {
        const origin:AiOrigin={companyId:company.id,analysisId:id,suggestionId,contractVersion:analysis.contractVersion,sourceIds:analysis.sources.map(item=>item.id),period:analysis.context.period,scopeId:analysis.context.scopeId,dimension:analysis.context.dimension,at:new Date().toISOString(),author:'Usuário demonstrativo'};
        const payload=approvedAiPayload(suggestion.kind,draft);const resource=onApply(payload,origin,analysis.context);
        changed={...changed,state:'applied',application:{payload,origin,resource},history:[executionEvent(`Conteúdo revisado e aplicado: ${draft.title.trim()} · ${draft.decisionNote.trim()}`),...suggestion.history]};feedback='Sugestão aplicada uma única vez na demonstração.';
      }
    } else {changed={...changed,state:decision,history:[executionEvent(`${decision==='revision'?'Revisão solicitada':'Sugestão rejeitada'} · ${draft.decisionNote.trim()}`),...suggestion.history]};feedback=decision==='revision'?'Revisão registrada. Ajuste os campos antes de aprovar; não há reescrita automática.':'Sugestão rejeitada. Nenhum recurso foi criado.';}
    setAnalyses(readDemoState<AiAnalysis[]>('aiAnalyses').map(item=>item.id===id?{...item,result:{...item.result!,suggestions:item.result!.suggestions.map(entry=>entry.id===suggestionId?changed:entry)}}:item));
    return feedback;
  }
  return {analyses:analyses.filter(item=>item.context.companyId===company.id),eligible,start,retry,decide};
}
