import { useRef,useState,type FormEvent } from 'react';
import { Sparkles,ShieldCheck } from 'lucide-react';
import { dimensions } from '@/lib/mock';
import { dataTimestamp,type MetricRecord } from '@/lib/data-workspace';
import { availableAiSources,type AiAnalysis,type AiContext,type AiDraft,type AiSource,type AiSuggestion } from '@/lib/ai-preview';
import type { DiagnosticSnapshot } from './hub-diagnostic-history';
import type { BusinessUnit } from './hub-company-setup';
import type { Goal } from './hub-goals';
import type { Navigate } from './hub-navigation';
import type { SupportDraft } from './hub-support';
import type { useAiPreview } from './use-ai-preview';
import { ExecutionHistory } from './hub-execution-history';
import './hub-ai-coach.css';

type Workspace=ReturnType<typeof useAiPreview>;
const kindLabels={goal:'Meta',action:'Ação para o plano',notification:'Aviso interno',diagnostic:'Nota de diagnóstico'};
const states={queued:'Na fila',processing:'Organizando fontes',ready:'Prévia concluída',error:'Falha na prévia'};

export function AiCoachView({workspace,company,units,records,snapshots,goals,targetId,onNavigate,onSupport}:{
  workspace:Workspace;company:{id:string;name:string};units:BusinessUnit[];records:MetricRecord[];snapshots:DiagnosticSnapshot[];goals:Goal[];targetId?:string;
  onNavigate:Navigate;onSupport:(source:SupportDraft,button:HTMLElement)=>void;
}) {
  const [context,setContext]=useState<AiContext>({companyId:company.id,companyName:company.name,dimension:'',period:'',scopeId:'all',scopeName:'Todas as unidades',objective:''});
  const [selectedSources,setSelectedSources]=useState<string[]>([]);const [authorized,setAuthorized]=useState(false);const [simulateFailure,setSimulateFailure]=useState(false);
  const [feedback,setFeedback]=useState('');const [selectedId,setSelectedId]=useState(targetId??'');
  if(!workspace.eligible) return <section className="insight-panel ai-plan-gate"><Sparkles size={32} aria-hidden="true"/><span className="eyebrow">ICF COACH · PRÉVIA</span><h2>O plano vigente não inclui IA.</h2><p>Solicite um plano elegível e aguarde a revisão da iLimit. O catálogo sozinho não altera a assinatura vigente.</p><p className="helper">Esta etapa demonstra a experiência de análise e aprovação. Nenhum modelo ou serviço externo é chamado.</p><button className="primary-button" type="button" onClick={event=>onNavigate('account',event.currentTarget)}>Ver planos e solicitar alteração</button></section>;
  const sources=availableAiSources(context,records,snapshots);
  const selected=workspace.analyses.find(item=>item.id===selectedId)??workspace.analyses[0];
  function change(patch:Partial<AiContext>) {setContext(current=>({...current,...patch}));setSelectedSources([]);setAuthorized(false);setFeedback('');}
  function start(event:FormEvent<HTMLFormElement>) {event.preventDefault();setFeedback(workspace.start(context,selectedSources,authorized,simulateFailure));setSelectedId('');}
  return <div className="hub-dashboard ai-coach">
    <section className="insight-panel ai-coach-hero"><div><span className="eyebrow"><Sparkles size={16} aria-hidden="true"/> ICF COACH</span><h2>Dos dados ao próximo passo revisável.</h2><p>Prévia local e determinística. Organiza os registros escolhidos; não gera uma resposta de IA nem um diagnóstico oficial.</p></div><span className="ai-local-badge"><ShieldCheck size={18} aria-hidden="true"/> Nenhum envio externo</span></section>
    <section className="insight-panel"><h2>Preparar contexto</h2><form className="data-form goal-form ai-request-form" aria-label="Preparar prévia do ICF Coach" onSubmit={start}>
      <div className="goal-fields"><label>Empresa<input value={company.name} readOnly/></label><label>Dimensão<select name="dimension" value={context.dimension} onChange={event=>change({dimension:event.target.value})} required><option value="">Escolha uma dimensão</option>{dimensions.map(item=><option key={item.id}>{item.name}</option>)}</select></label><label>Período<input name="period" type="month" value={context.period} onChange={event=>change({period:event.target.value})} required/></label><label>Escopo<select name="scope" value={context.scopeId} onChange={event=>change({scopeId:event.target.value})}><option value="all">Todas as unidades (registro consolidado)</option>{units.map(unit=><option key={unit.id} value={unit.id}>{unit.name}</option>)}</select></label></div>
      <p className="helper">O escopo consolidado usa somente registros de “Todas as unidades”. Filiais não são somadas ou misturadas automaticamente.</p>
      <label>Objetivo da revisão<textarea name="objective" rows={3} maxLength={1500} value={context.objective} onChange={event=>{setContext(current=>({...current,objective:event.target.value}));setAuthorized(false);}} required placeholder="Qual contexto você quer revisar com as fontes desta sessão?"/></label>
      <fieldset className="ai-source-picker"><legend>Fontes disponíveis neste contexto ({sources.length})</legend>{!sources.length&&<p>Nenhuma fonte disponível. Registre indicadores ou conclua um ciclo do diagnóstico para esta dimensão, período e escopo.</p>}{sources.map(source=><label className="ai-source-option" key={source.id}><input type="checkbox" checked={selectedSources.includes(source.id)} onChange={event=>{setSelectedSources(current=>event.target.checked?[...current,source.id]:current.filter(id=>id!==source.id));setAuthorized(false);}}/><span><strong>{source.label}</strong><small>{source.reference} · {source.period}</small></span></label>)}</fieldset>
      <label className="ai-checkbox"><input name="authorized" type="checkbox" checked={authorized} onChange={event=>setAuthorized(event.target.checked)} required/>Confirmo o uso das fontes fictícias selecionadas nesta prévia local.</label>
      <details className="goal-details"><summary>Testar falha de processamento</summary><label className="ai-checkbox"><input type="checkbox" checked={simulateFailure} onChange={event=>setSimulateFailure(event.target.checked)}/>Simular uma falha antes de gerar os rascunhos</label></details>
      <button type="submit" className="primary-button">Simular análise do contexto</button><p className="goal-feedback" role="status">{feedback}</p>
    </form><div className="priority-actions"><button type="button" className="secondary-button" onClick={event=>onNavigate('data',event.currentTarget)}>Adicionar indicadores</button><button type="button" className="secondary-button" onClick={event=>onNavigate('diagnostic',event.currentTarget)}>Abrir diagnóstico</button></div></section>
    <section className="insight-panel"><h2>Histórico de prévias ({workspace.analyses.length})</h2>{!selected?<p>Nenhuma prévia solicitada nesta sessão.</p>:<><label>Prévia selecionada<select value={selected.id} onChange={event=>setSelectedId(event.target.value)}>{workspace.analyses.map((item,index)=><option key={item.id} value={item.id}>Prévia {workspace.analyses.length-index} · {item.context.dimension} · {item.context.period} · {states[item.attempts[0].state]}</option>)}</select></label>
      <AnalysisResult analysis={selected} workspace={workspace} goals={goals} units={units} onNavigate={onNavigate} onSupport={onSupport}/></>}
    </section>
  </div>;
}

function AnalysisResult({analysis,workspace,goals,units,onNavigate,onSupport}:{analysis:AiAnalysis;workspace:Workspace;goals:Goal[];units:BusinessUnit[];onNavigate:Navigate;onSupport:(source:SupportDraft,button:HTMLElement)=>void}) {
  const attempt=analysis.attempts[0];const processing=['queued','processing'].includes(attempt.state);
  const context=analysis.context;const currentScope=context.scopeId==='all'?'Todas as unidades':units.find(unit=>unit.id===context.scopeId)?.name;
  return <section className="ai-analysis" data-analysis-id={analysis.id} tabIndex={-1}><header className="insight-heading"><div><h3>{context.dimension} · {context.period}</h3><p>{context.companyName} · {context.scopeName}</p></div><span className="pill" role="status">{states[attempt.state]}</span></header><p className="ai-preserve-text">Objetivo registrado: {context.objective}</p><p className="helper">Autorização da prévia: {analysis.authorizedBy} · {dataTimestamp.format(new Date(analysis.createdAt))} · plano {analysis.plan.name} v{analysis.plan.version}</p>
    {processing&&<div className="ai-processing" role="status"><img src="/icons/ilimit.svg" width={40} height={42} alt=""/><div><strong>Organizando as fontes selecionadas</strong><p>Processamento local simulado. Você pode navegar e voltar depois.</p><progress aria-label="Processamento da prévia"/></div></div>}
    {attempt.state==='error'&&<div className="ai-error" role="alert"><p>{attempt.error}</p><button type="button" className="secondary-button" onClick={()=>workspace.retry(analysis.id)}>Reprocessar prévia</button></div>}
    <details className="goal-details"><summary>Fontes preservadas ({analysis.sources.length})</summary><p className="helper">Cópia do contexto usado na solicitação. Atualizações posteriores dos registros não reescrevem esta prévia.</p>{analysis.sources.map(source=><SourceRecord key={source.id} source={source}/>)}</details>
    <details className="goal-details"><summary>Tentativas de processamento ({analysis.attempts.length})</summary><ol className="evidence-history">{analysis.attempts.map((item,index)=><li key={item.id}><strong>Tentativa {analysis.attempts.length-index} · {states[item.state]}</strong><p>{dataTimestamp.format(new Date(item.startedAt))} · plano {item.planName} v{item.planVersion}</p>{item.endedAt&&<small>Finalizada: {dataTimestamp.format(new Date(item.endedAt))}</small>}{item.error&&<p>{item.error}</p>}</li>)}</ol></details>
    {analysis.result&&attempt.state==='ready'&&<><section className="ai-result-summary"><span className="eyebrow">RESULTADO DE DEMONSTRAÇÃO · V{analysis.result.version}</span><h3>{analysis.result.needsContext?'Contexto insuficiente para avançar':'Fatos registrados nas fontes selecionadas'}</h3>{analysis.result.facts.length>0&&<ul>{analysis.result.facts.map((fact,index)=><li key={index}>{fact}</li>)}</ul>}<h4>Limitações e confiança</h4><ul>{analysis.result.limitations.map(item=><li key={item}>{item}</li>)}</ul></section>
      {analysis.result.needsContext?<div className="priority-actions"><button type="button" className="secondary-button" onClick={event=>onNavigate('data',event.currentTarget)}>Complementar dados</button></div>:<><h3>Rascunhos para revisão humana</h3><p>Nenhum recurso abaixo é criado antes de sua confirmação. Você define alvos, responsáveis e prazos.</p><div className="ai-suggestions">{analysis.result.suggestions.map(suggestion=><SuggestionCard key={suggestion.id} analysis={analysis} suggestion={suggestion} workspace={workspace} goals={goals.filter(goal=>goal.dimension===context.dimension&&goal.period===context.period&&goal.scope===currentScope)} onNavigate={onNavigate}/>)}</div></>}
      <button type="button" className="secondary-button" onClick={event=>onSupport({subject:`Apoio para revisar ${context.dimension}`.slice(0,100),dimension:context.dimension,priority:'Normal',context:`Prévia do ICF Coach ${analysis.id} · ${context.period} · ${context.scopeName}\nObjetivo: ${context.objective}\nFontes selecionadas: ${analysis.sources.map(source=>source.label).join('; ')||'nenhuma'}\nSolicito orientação consultiva para complementar o contexto.`.slice(0,2000)},event.currentTarget)}>Pedir apoio de um consultor</button>
    </>}
  </section>;
}

function SourceRecord({source}:{source:AiSource}) {return <article className="ai-source-record"><h4>{source.label}</h4><p>{source.reference}</p><small>{source.period} · registrado em {dataTimestamp.format(new Date(source.at))} · Cuiabá</small><ul>{source.facts.map((fact,index)=><li key={index}>{fact}</li>)}</ul></article>;}

function SuggestionCard({analysis,suggestion,workspace,goals,onNavigate}:{analysis:AiAnalysis;suggestion:AiSuggestion;workspace:Workspace;goals:Goal[];onNavigate:Navigate}) {
  const form=useRef<HTMLFormElement>(null);const [feedback,setFeedback]=useState('');const draft=suggestion.draft;
  const closed=['rejected','applied'].includes(suggestion.state);
  function decide(decision:'apply'|'revision'|'rejected') {
    if(!form.current) return;const fields=new FormData(form.current);
    const edited:AiDraft={title:String(fields.get('title')??''),body:String(fields.get('body')??draft.body),owner:String(fields.get('owner')??''),due:String(fields.get('due')??''),target:String(fields.get('target')??''),measureUnit:String(fields.get('measureUnit')??''),direction:String(fields.get('direction')??'') as AiDraft['direction'],goalId:String(fields.get('goalId')??''),decisionNote:String(fields.get('decisionNote')??'')};
    setFeedback(workspace.decide(analysis.id,suggestion.id,decision,edited,fields.get('confirm')==='on',fields.get('simulateFailure')==='on'));
  }
  return <article className="ai-suggestion-card" data-suggestion-id={suggestion.id} data-kind={suggestion.kind}><header className="insight-heading"><div><span className="eyebrow">{kindLabels[suggestion.kind]}</span><h4>{suggestion.title}</h4></div><span className="pill">{{pending:'Aguardando revisão',revision:'Em revisão',rejected:'Rejeitada',applied:'Aplicada'}[suggestion.state]}</span></header><p>{suggestion.description}</p><p><strong>Impacto esperado:</strong> {suggestion.impact}</p><p className="helper">Fontes: {analysis.sources.map(source=>source.label).join(' · ')}</p>
    {!closed&&<form ref={form} className="data-form goal-form ai-suggestion-form" aria-label={`Revisar ${kindLabels[suggestion.kind]}`} onSubmit={event=>{event.preventDefault();decide('apply');}}>
      <label>Título revisado<input name="title" maxLength={100} defaultValue={draft.title} required/></label>
      {suggestion.kind==='goal'&&<div className="goal-fields"><label>Valor-alvo<input name="target" type="number" step="any" defaultValue={draft.target} required/></label><label>Unidade de medida<input name="measureUnit" maxLength={30} defaultValue={draft.measureUnit} required/></label><label>Tipo de alvo<select name="direction" defaultValue={draft.direction} required><option value="">Escolha o tipo</option><option value="minimum">Atingir no mínimo</option><option value="maximum">Manter no máximo</option></select></label></div>}
      {suggestion.kind==='action'&&<div className="goal-fields"><label>Responsável<input name="owner" maxLength={80} defaultValue={draft.owner} required/></label><label>Prazo<input name="due" type="date" defaultValue={draft.due} required/></label><label>Meta relacionada<select name="goalId" defaultValue={draft.goalId}><option value="">Sem meta vinculada</option>{goals.map(goal=><option key={goal.id} value={goal.id}>{goal.title}</option>)}</select></label></div>}
      {['notification','diagnostic'].includes(suggestion.kind)&&<label>Conteúdo revisado<textarea name="body" rows={5} maxLength={2000} defaultValue={draft.body} required/></label>}
      <label>Justificativa da decisão<textarea name="decisionNote" rows={2} maxLength={1000} defaultValue={draft.decisionNote} required/></label>
      <label className="ai-checkbox"><input name="confirm" type="checkbox" required/>Revisei fontes, limitações e conteúdo; confirmo a criação na demonstração.</label>
      <details className="goal-details"><summary>Testar falha de aplicação</summary><label className="ai-checkbox"><input name="simulateFailure" type="checkbox"/>Simular falha antes de criar o recurso</label></details>
      <div className="priority-actions"><button type="submit" className="primary-button">Aprovar e aplicar</button><button type="button" className="secondary-button" onClick={()=>decide('revision')}>Solicitar revisão</button><button type="button" className="secondary-button" onClick={()=>decide('rejected')}>Rejeitar sugestão</button></div><p className="goal-feedback" role="status">{feedback}</p>
    </form>}
    <ExecutionHistory events={suggestion.history}/>
    {suggestion.application&&<div className="ai-applied"><h4>Conteúdo aplicado</h4><p>{suggestion.application.resource.title}</p><p>{suggestion.application.payload.kind==='goal'?`Alvo ${suggestion.application.payload.target} ${suggestion.application.payload.unit} · ${suggestion.application.payload.direction==='minimum'?'mínimo':'máximo'}`:suggestion.application.payload.kind==='action'?`${suggestion.application.payload.owner} · ${suggestion.application.payload.due}`:suggestion.application.payload.kind==='notification'?suggestion.application.payload.detail:suggestion.application.payload.body}</p><small>{suggestion.application.origin.author} · {dataTimestamp.format(new Date(suggestion.application.origin.at))} · Cuiabá</small><button type="button" className="secondary-button" onClick={event=>onNavigate(suggestion.application!.resource.page,event.currentTarget)}>Abrir recurso criado</button></div>}
  </article>;
}
