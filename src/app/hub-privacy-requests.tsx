import { useRef,useState,type FormEvent } from 'react';
import { currentPolicies,dataCategories,privacyOperations,scopeData,type AssessmentDraft,type DataCategory,type PrivacyDataItem,type PrivacyOperation,type PrivacyRequest } from '@/lib/governance';
import { dataTimestamp } from '@/lib/data-workspace';
import type { BusinessUnit } from './hub-company-setup';
import type { Area } from './hub-navigation';
import type { useGovernance } from './use-governance';
import { ExecutionHistory } from './hub-execution-history';
export type GovernanceWorkspace=ReturnType<typeof useGovernance>;

export function PrivacyRequests({area,workspace,company,companies,units,data}:{area:Area;workspace:GovernanceWorkspace;company:{id:string;name:string};companies:{id:string;name:string}[];units:BusinessUnit[];data:PrivacyDataItem[]}) {
  const [operation,setOperation]=useState<PrivacyOperation>('export');const [category,setCategory]=useState<DataCategory>('all');const [unitId,setUnitId]=useState('all');
  const [itemId,setItemId]=useState('');const [field,setField]=useState('');const [feedback,setFeedback]=useState('');
  const [companyFilter,setCompanyFilter]=useState('');const [stateFilter,setStateFilter]=useState('');
  const selectedRows=scopeData(data,company.id,{unitId,unitName:'',category});const selectedItem=selectedRows.find(item=>item.id===itemId)??selectedRows[0];
  const selectedField=selectedItem&&Object.hasOwn(selectedItem.fields,field)?field:Object.keys(selectedItem?.fields??{})[0]??'';
  const visible=workspace.requests.filter(request=>(area==='management'?(!companyFilter||request.companyId===companyFilter):request.companyId===company.id)&&(!stateFilter||request.state===stateFilter));
  function submit(event:FormEvent<HTMLFormElement>) {
    event.preventDefault();const fields=new FormData(event.currentTarget);
    setFeedback(workspace.create({operation,scope:{category,unitId,unitName:unitId==='all'?'Toda a empresa':units.find(item=>item.id===unitId)?.name??'Unidade indisponível'},description:String(fields.get('description')??''),correction:operation==='correct'?{itemId:selectedItem?.id??'',field:selectedField,value:String(fields.get('value')??'')}:undefined}));
  }
  return <div className="hub-dashboard">
    {area==='client'&&<section className="insight-panel"><h2>Solicitar uma operação</h2><p>Empresa: {company.name}. A avaliação de finalidade, base legal e retenção cabe ao responsável. O contexto adicional é opcional.</p>
      <form className="data-form goal-form privacy-create" aria-label="Solicitar operação de privacidade" onSubmit={submit}><div className="goal-fields">
        <label>Operação<select name="operation" value={operation} onChange={event=>setOperation(event.target.value as PrivacyOperation)}>{Object.entries(privacyOperations).map(([key,label])=><option value={key} key={key}>{label}</option>)}</select></label>
        <label>Categoria<select name="category" value={category} onChange={event=>{setCategory(event.target.value as DataCategory);setItemId('');setField('');}}>{Object.entries(dataCategories).map(([key,label])=><option value={key} key={key}>{label}</option>)}</select></label>
        <label>Escopo<select name="scope" value={unitId} onChange={event=>{setUnitId(event.target.value);setItemId('');setField('');}}><option value="all">Toda a empresa</option>{units.map(unit=><option value={unit.id} key={unit.id}>{unit.name}</option>)}</select></label>
      </div><p className="helper">{selectedRows.length} registros na cópia atual. O escopo de unidade inclui apenas registros vinculados à unidade; registros globais não são presumidos como pertencentes à filial.</p>
        {operation==='correct'&&<div className="goal-fields"><label>Registro<select value={selectedItem?.id??''} onChange={event=>{setItemId(event.target.value);setField('');}} required>{!selectedRows.length&&<option value="">Nenhum registro no escopo</option>}{selectedRows.map(item=><option value={item.id} key={item.id}>{item.label}</option>)}</select></label><label>Campo<select value={selectedField} onChange={event=>setField(event.target.value)} required>{Object.keys(selectedItem?.fields??{}).map(key=><option key={key}>{key}</option>)}</select></label><label>Valor proposto<input key={`${selectedItem?.id}:${selectedField}`} name="value" type={typeof selectedItem?.fields[selectedField]==='number'?'number':'text'} step="any" maxLength={1000} required/></label></div>}
        <label>Contexto adicional (opcional)<textarea name="description" rows={3} maxLength={1500} placeholder="Use apenas dados fictícios; evite dados pessoais, credenciais ou conteúdo sensível."/></label>
        <button type="submit" className="primary-button">Enviar solicitação para avaliação</button><p role="status" className="goal-feedback">{feedback}</p>
      </form>
    </section>}
    <section className="insight-panel"><h2>{area==='management'?'Fila de solicitações de privacidade':'Minhas solicitações'}</h2><search className="governance-filters" aria-label="Filtrar solicitações de privacidade">{area==='management'&&<label>Empresa<select value={companyFilter} onChange={event=>setCompanyFilter(event.target.value)}><option value="">Todas</option>{companies.map(item=><option value={item.id} key={item.id}>{item.name}</option>)}</select></label>}<label>Estado<select value={stateFilter} onChange={event=>setStateFilter(event.target.value)}><option value="">Todos</option>{['Recebida','Em análise','Aprovada','Rejeitada','Processando','Concluída','Parcial','Falha'].map(state=><option key={state}>{state}</option>)}</select></label></search><p role="status">{visible.length} solicitações neste contexto</p></section>
    {!visible.length&&<p className="helper">Nenhuma solicitação neste contexto.</p>}
    {visible.map(request=><PrivacyRecord key={request.id} request={request} area={area} workspace={workspace}/>)}
  </div>;
}

function PrivacyRecord({request,area,workspace}:{request:PrivacyRequest;area:Area;workspace:GovernanceWorkspace}) {
  const [feedback,setFeedback]=useState('');const form=useRef<HTMLFormElement>(null);
  const policies=currentPolicies(workspace.policies).filter(item=>item.companyId===request.companyId&&(item.category==='all'||item.category===request.scope.category));
  const destructive=['anonymize','delete'].includes(request.operation);
  function review(decision:'review'|'approve'|'reject') {
    if(!form.current) return;const fields=new FormData(form.current);
    const draft:AssessmentDraft={purpose:String(fields.get('purpose')??''),legalBasis:String(fields.get('legalBasis')??''),reason:String(fields.get('reason')??''),policyId:String(fields.get('policy')??''),preservedIds:fields.getAll('preserved').map(String),preservationReason:String(fields.get('preservationReason')??''),retentionReviewed:fields.get('retentionReviewed')==='on',confirmed:fields.get('confirm')==='on'};
    setFeedback(workspace.review(request.id,decision,draft));
  }
  function execute(event:FormEvent<HTMLFormElement>) {event.preventDefault();const fields=new FormData(event.currentTarget);setFeedback(workspace.execute(request.id,fields.get('confirm')==='on',fields.get('failure')==='on'));}
  function download() {
    const payload=workspace.download(request.id);if(!payload){setFeedback('A cópia não está disponível para download.');return;}
    const url=URL.createObjectURL(new Blob([JSON.stringify(payload,null,2)],{type:'application/json'}));const anchor=document.createElement('a');anchor.href=url;anchor.download=`icf-hub-demonstracao-${request.operation}-${request.id.slice(0,8)}.json`;anchor.click();window.setTimeout(()=>URL.revokeObjectURL(url),1000);setFeedback('Cópia fictícia disponibilizada para download local.');
  }
  return <article className="insight-panel privacy-request" data-privacy-id={request.id} tabIndex={-1}><header className="insight-heading"><div><span className="eyebrow">{privacyOperations[request.operation]}</span><h2>{request.companyName}</h2><p>{dataCategories[request.scope.category]} · {request.scope.unitName}</p></div><span className="pill">{request.state}</span></header>
    <p className="helper">Solicitada em {dataTimestamp.format(new Date(request.createdAt))} · {request.snapshot.length} registros preservados na cópia da solicitação</p>{request.description&&<p className="governance-preserve">{request.description}</p>}
    {request.correction&&<p>Correção proposta: campo {request.correction.field} · valor {request.correction.value}</p>}
    <details className="goal-details"><summary>Registros da cópia ({request.snapshot.length})</summary>{request.snapshot.map(item=><article className="governance-data-record" key={item.id}><strong>{item.label}</strong><small>{dataCategories[item.category]}</small><dl>{Object.entries(item.fields).map(([key,value])=><div key={key}><dt>{key}</dt><dd>{String(value)}</dd></div>)}</dl></article>)}</details>
    {request.assessment&&<details className="goal-details"><summary>Avaliação registrada</summary><dl className="governance-facts"><div><dt>Finalidade</dt><dd>{request.assessment.purpose}</dd></div><div><dt>Base legal informada</dt><dd>{request.assessment.legalBasis}</dd></div><div><dt>Política de demonstração</dt><dd>{request.assessment.policy?`${dataCategories[request.assessment.policy.category]} · v${request.assessment.policy.version}`:'Não vinculada'}</dd></div><div><dt>Responsável e data</dt><dd>{request.assessment.actor} · {dataTimestamp.format(new Date(request.assessment.at))}</dd></div></dl></details>}
    <ExecutionHistory events={request.history}/>
    {area==='management'&&['Recebida','Em análise'].includes(request.state)&&<form ref={form} className="data-form goal-form privacy-review" aria-label="Avaliar solicitação de privacidade" onSubmit={event=>{event.preventDefault();review('approve');}}>
      <div className="goal-fields"><label>Finalidade avaliada<input name="purpose" maxLength={500} required/></label><label>Base legal informada pelo responsável<input name="legalBasis" maxLength={500} required/></label><label>Política aplicável<select name="policy" required={destructive}><option value="">Selecione se aplicável</option>{policies.map(policy=><option value={policy.id} key={policy.id}>{dataCategories[policy.category]} · v{policy.version} · {policy.responsible}</option>)}</select></label></div>
      <p className="helper">Nenhuma base legal ou política é pré-aprovada. A validação jurídica e a autorização reais dependem da governança de produção.</p>
      {destructive&&<><fieldset><legend>Itens que precisam ser preservados na cópia</legend>{request.snapshot.map(item=><label className="governance-checkbox" key={item.id}><input type="checkbox" name="preserved" value={item.id}/>{item.label}</label>)}</fieldset><label>Motivo e escopo da preservação<textarea name="preservationReason" rows={2} maxLength={1000}/></label><label className="governance-checkbox"><input name="retentionReviewed" type="checkbox"/>Restrições de retenção revisadas na demonstração.</label></>}
      <label>Justificativa da decisão / retorno<textarea name="reason" rows={3} maxLength={1500} required/></label><label className="governance-checkbox"><input name="confirm" type="checkbox" required/>Confirmo a revisão de finalidade, base legal e escopo somente para esta demonstração.</label>
      <div className="priority-actions"><button type="submit" className="primary-button">Aprovar solicitação</button><button type="button" className="secondary-button" onClick={()=>review('review')}>Marcar em análise</button><button type="button" className="secondary-button" onClick={()=>review('reject')}>Rejeitar solicitação</button></div>
    </form>}
    {area==='management'&&['Aprovada','Falha'].includes(request.state)&&<form className="data-form goal-form privacy-execute" aria-label="Executar operação em cópia" onSubmit={execute}><label className="governance-checkbox"><input name="confirm" type="checkbox" required/>Confirmo a execução somente na cópia fictícia; os registros originais não serão alterados.</label><details className="goal-details"><summary>Testar falha de processamento</summary><label className="governance-checkbox"><input name="failure" type="checkbox"/>Simular falha antes de processar a cópia</label></details><button type="submit" className="primary-button">{request.state==='Falha'?'Reprocessar cópia':'Simular execução em cópia'}</button></form>}
    {request.state==='Processando'&&<div className="governance-processing" role="status"><img src="/icons/ilimit.svg" width={32} height={34} alt=""/><div><p>Processando a cópia fictícia…</p><progress aria-label="Processamento da cópia"/></div></div>}
    {request.attempts.length>0&&<details className="goal-details"><summary>Tentativas ({request.attempts.length})</summary><ol className="evidence-history">{request.attempts.map((attempt,index)=><li key={attempt.id}><strong>{request.attempts.length-index} · {attempt.state==='running'?'Processando':attempt.state==='error'?'Falha':'Concluída'}</strong><p>{dataTimestamp.format(new Date(attempt.startedAt))}</p>{attempt.error&&<p>{attempt.error}</p>}</li>)}</ol></details>}
    {request.result&&<section className="privacy-result"><h3>Resultado da demonstração</h3><p>{request.result.message}</p><p>{request.result.selected} selecionados · {request.result.processed} processados · {request.result.preserved} preservados</p>{request.result.preservationReason&&<p>Preservação: {request.result.preservationReason}</p>}{request.result.data&&<><details className="goal-details"><summary>Ver conteúdo da cópia resultante</summary><pre>{JSON.stringify(request.result.data,null,2)}</pre></details><button type="button" className="secondary-button" onClick={download}>Baixar cópia fictícia (JSON)</button></>}</section>}
    <p className="goal-feedback" role="status">{feedback}</p>
  </article>;
}
