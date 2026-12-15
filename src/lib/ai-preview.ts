import { validDate, validMonth, type ExecutionEvent } from './execution';
import type { MetricRecord } from './data-workspace';
import type { DiagnosticSnapshot } from '@/app/hub-diagnostic-history';
import type { PlanVersion } from './subscriptions';

export const aiContractVersion='icf-coach-preview/v1';
export type AiContext={companyId:string;companyName:string;dimension:string;period:string;scopeId:string;scopeName:string;objective:string};
export type AiSource={id:string;recordId:string;companyId:string;kind:'metric'|'diagnostic';label:string;dimension:string;period:string;scopeId:string;at:string;reference:string;facts:string[]};
export type AiOrigin={companyId:string;analysisId:string;suggestionId:string;contractVersion:string;sourceIds:string[];period:string;scopeId:string;dimension:string;at:string;author:string};
export type AiDraft={title:string;body:string;owner:string;due:string;target:string;measureUnit:string;direction:''|'minimum'|'maximum';goalId:string;decisionNote:string};
export type AiKind='goal'|'action'|'notification'|'diagnostic';
export type AiPayload=
  |{kind:'goal';title:string;unit:string;target:number;direction:'minimum'|'maximum'}
  |{kind:'action';title:string;owner:string;due:string;goalId?:string}
  |{kind:'notification';title:string;detail:string}
  |{kind:'diagnostic';title:string;body:string};
export type AiResource={id:string;page:'goals'|'actions'|'notifications'|'history';title:string};
export type AiSuggestion={id:string;kind:AiKind;title:string;description:string;impact:string;state:'pending'|'revision'|'rejected'|'applied';draft:AiDraft;history:ExecutionEvent[];application?:{payload:AiPayload;origin:AiOrigin;resource:AiResource}};
export type AiAttempt={id:string;state:'queued'|'processing'|'ready'|'error';startedAt:string;endedAt?:string;error?:string;simulateFailure:boolean;planName:string;planVersion:number};
export type AiAnalysis={id:string;context:AiContext;contractVersion:string;createdAt:string;authorizedBy:string;plan:Pick<PlanVersion,'id'|'name'|'version'>;sources:AiSource[];attempts:AiAttempt[];result?:{version:number;facts:string[];limitations:string[];needsContext:boolean;suggestions:AiSuggestion[]}};
export type AiDiagnosticNote={id:string;companyId:string;title:string;body:string;period:string;dimension:string;scopeId:string;scopeName:string;aiOrigin:AiOrigin};

export function availableAiSources(context:Pick<AiContext,'companyId'|'dimension'|'period'|'scopeId'>,records:MetricRecord[],snapshots:DiagnosticSnapshot[]):AiSource[] {
  const metrics=records.filter(item=>item.companyId===context.companyId).flatMap(record=>{
    const row=record.versions[0];if(!row||row.dimension!==context.dimension||row.period!==context.period||row.unitId!==context.scopeId) return [];
    return [{id:`metric:${record.id}:${row.at}:v${record.versions.length}`,recordId:record.id,companyId:record.companyId,kind:'metric' as const,label:row.metric,dimension:row.dimension,period:row.period,scopeId:row.unitId,at:row.at,
      reference:`${row.source.name} · ${row.source.reference} · registro v${record.versions.length}${row.source.version?` · arquivo versão ${row.source.version}`:''}`,
      facts:[`Valor informado: ${new Intl.NumberFormat('pt-BR',{maximumFractionDigits:6}).format(row.value)} ${row.measureUnit}`,`Responsável: ${row.responsible}`]}];
  });
  const diagnostics=snapshots.filter(item=>item.companyId===context.companyId&&item.period===context.period&&(item.scopeId??'all')===context.scopeId&&item.runs?.[0]?.state==='ready').flatMap(snapshot=>snapshot.responses.filter(row=>row.dimension===context.dimension).map(row=>({
    id:`diagnostic:${snapshot.id}:${row.dimension}:${snapshot.reviews?.[0]?.id??'unreviewed'}`,recordId:snapshot.id,companyId:snapshot.companyId,kind:'diagnostic' as const,label:`Diagnóstico v${snapshot.sequence} · ${row.dimension}`,dimension:row.dimension,period:snapshot.period,scopeId:snapshot.scopeId??'all',at:snapshot.savedAt,
    reference:`${snapshot.questionnaireVersion??'Versão do questionário não informada'} · ${snapshot.scopeName??'Todas as unidades'}`,
    facts:[`Pergunta: ${row.prompt}`,`Resposta registrada: ${row.answer}`,...row.evidence.map(evidence=>`Contexto: ${evidence.context} · fonte ${evidence.source} · período ${evidence.period} · responsável ${evidence.responsible}`),...(snapshot.reviews?.[0]?[`Parecer: ${snapshot.reviews[0].state} · ${snapshot.reviews[0].message}`]:[])],
  })));
  return [...metrics,...diagnostics];
}

export function previewResult(analysis:AiAnalysis):NonNullable<AiAnalysis['result']> {
  const facts=analysis.sources.flatMap((source,index)=>[`Fonte ${index+1}: ${source.label} · ${source.period}`,...source.facts]);
  const limitations=['Prévia determinística local: nenhum modelo de IA foi chamado.','Somente as fontes selecionadas foram consideradas. A veracidade e a completude não são verificadas.','Não há score, confiança estatística, diagnóstico oficial ou previsão de receita/lucro nesta prévia.','Sugestões são rascunhos organizacionais. Qualquer criação depende de revisão e confirmação humana.'];
  if(!analysis.sources.length) return {version:1,facts:[],limitations:[...limitations,'Nenhuma fonte selecionada. Complemente os dados ou solicite apoio consultivo.'],needsContext:true,suggestions:[]};
  const context=analysis.context;
  const templates:{kind:AiKind;title:string;description:string;body:string}[]=[
    {kind:'goal',title:`Acompanhar ${context.dimension}`,description:'Defina o alvo e a unidade de medida; a prévia não escolhe números nem direção de melhoria.',body:''},
    {kind:'action',title:`Revisar fontes de ${context.dimension}`,description:'Escolha responsável, prazo e, se desejar, uma meta para registrar a revisão do contexto.',body:''},
    {kind:'notification',title:`Revisar contexto de ${context.dimension}`,description:'Cria somente um aviso interno nesta sessão, sem e-mail, SMS ou push.',body:`Revisar as fontes de ${context.dimension} · ${context.period} · ${context.scopeName}.`},
    {kind:'diagnostic',title:`Contexto de ${context.dimension}`,description:'Registra uma nota qualitativa revisada, separada do questionário e de qualquer score ICF.',body:facts.join('\n').slice(0,2000)},
  ];
  return {version:1,facts,limitations,needsContext:false,suggestions:templates.map((item,index)=>({
    id:`${analysis.id}:suggestion:${index}`,kind:item.kind,title:item.title,description:item.description,impact:'Organizar um próximo passo rastreável. Nenhum ganho de maturidade, receita ou lucro é presumido.',state:'pending',history:[],
    draft:{title:item.title,body:item.body,owner:'',due:'',target:'',measureUnit:'',direction:'',goalId:'',decisionNote:''},
  }))};
}
export function aiDraftError(kind:AiKind,draft:AiDraft,context:AiContext,goalIds:string[]) {
  if(!draft.title.trim()||draft.title.length>100) return 'Informe um título com até 100 caracteres.';
  if(!draft.decisionNote.trim()) return 'Registre a justificativa da sua decisão.';
  if(!validMonth(context.period)) return 'O período da análise não é válido.';
  if(kind==='goal'&&(!draft.target.trim()||!Number.isFinite(Number(draft.target))||!draft.measureUnit.trim()||draft.measureUnit.length>30||!['minimum','maximum'].includes(draft.direction))) return 'Defina valor-alvo, unidade e tipo de alvo para criar a meta.';
  if(kind==='action'&&(!draft.owner.trim()||draft.owner.length>80||!validDate(draft.due))) return 'Informe responsável e uma data válida para a ação.';
  if(kind==='action'&&draft.goalId&&!goalIds.includes(draft.goalId)) return 'A meta selecionada não está mais disponível.';
  if(['notification','diagnostic'].includes(kind)&&(!draft.body.trim()||draft.body.length>2000)) return 'Informe o conteúdo revisado com até 2.000 caracteres.';
  return '';
}
export function approvedAiPayload(kind:AiKind,draft:AiDraft):AiPayload {
  const title=draft.title.trim();
  if(kind==='goal') return {kind,title,unit:draft.measureUnit.trim(),target:Number(draft.target),direction:draft.direction as 'minimum'|'maximum'};
  if(kind==='action') return {kind,title,owner:draft.owner.trim(),due:draft.due,goalId:draft.goalId||undefined};
  if(kind==='notification') return {kind,title,detail:draft.body.trim()};
  return {kind,title,body:draft.body.trim()};
}
