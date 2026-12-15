import { useState,type FormEvent } from 'react';
import { currentPolicies,dataCategories,retentionPreview,type DataCategory,type PolicyDraft,type PrivacyDataItem,type PrivacyPolicy } from '@/lib/governance';
import { dataTimestamp } from '@/lib/data-workspace';
import type { Area } from './hub-navigation';
import type { GovernanceWorkspace } from './hub-privacy-requests';

export function GovernancePolicies({area,workspace,companyId,companies}:{area:Area;workspace:GovernanceWorkspace;companyId:string;companies:{id:string;name:string}[]}) {
  const [selectedCompany,setSelectedCompany]=useState(companyId);const [category,setCategory]=useState<DataCategory>('all');const [mode,setMode]=useState('');const [feedback,setFeedback]=useState('');
  const existing=currentPolicies(workspace.policies).find(item=>item.companyId===selectedCompany&&item.category===category);
  const retentionMode=mode||existing?.retentionMode||'';
  function submit(event:FormEvent<HTMLFormElement>) {
    event.preventDefault();const fields=new FormData(event.currentTarget);const raw=String(fields.get('days')??'').trim();
    const draft:PolicyDraft={companyId:selectedCompany,category,sensitivity:String(fields.get('sensitivity')??''),purpose:String(fields.get('purpose')??'').trim(),legalBasis:String(fields.get('legalBasis')??'').trim(),retentionMode:retentionMode as PolicyDraft['retentionMode'],retentionDays:raw===''?null:Number(raw),retentionNote:String(fields.get('retentionNote')??'').trim(),action:String(fields.get('action')??'') as PolicyDraft['action'],responsible:String(fields.get('responsible')??'').trim(),reason:String(fields.get('reason')??'').trim()};
    setFeedback(workspace.publish(draft,fields.get('confirm')==='on'));
  }
  return <div className="hub-dashboard">
    <section className="insight-panel"><h2>Classificação e políticas informadas</h2><p>Nenhuma política vem aprovada. Valores informados na demonstração não substituem validação jurídica ou autorização no servidor.</p>
      {area==='management'&&<><div className="goal-fields governance-policy-context"><label>Empresa<select value={selectedCompany} onChange={event=>{setSelectedCompany(event.target.value);setMode('');setFeedback('');}}>{companies.map(company=><option key={company.id} value={company.id}>{company.name}</option>)}</select></label><label>Categoria<select value={category} onChange={event=>{setCategory(event.target.value as DataCategory);setMode('');setFeedback('');}}>{Object.entries(dataCategories).map(([key,label])=><option key={key} value={key}>{label}</option>)}</select></label></div>
        <form key={existing?.id??`${selectedCompany}:${category}`} className="data-form goal-form governance-policy-form" aria-label="Informar política de demonstração" onSubmit={submit}><div className="goal-fields">
          <label>Classificação informada<select name="sensitivity" defaultValue={existing?.sensitivity??''} required><option value="">Não classificada</option>{['Interno','Confidencial','Dados pessoais','Dados pessoais sensíveis'].map(label=><option key={label}>{label}</option>)}</select></label>
          <label>Responsável informado<input name="responsible" defaultValue={existing?.responsible} maxLength={100} required/></label>
          <label>Forma de retenção<select name="mode" value={retentionMode} onChange={event=>setMode(event.target.value)} required><option value="">Defina a abordagem</option><option value="manual">Revisão caso a caso</option><option value="duration">Duração informada</option></select></label>
          {retentionMode==='duration'&&<label>Duração informada em dias<input name="days" type="number" min={0} step={1} defaultValue={existing?.retentionDays??''} required/></label>}
          <label>Ação prevista na demonstração<select name="action" defaultValue={existing?.action??''} required><option value="">Escolha uma ação</option><option value="review">Encaminhar para revisão</option><option value="anonymize">Simular anonimização em cópia</option><option value="delete">Simular exclusão em cópia</option></select></label>
        </div><p className="helper">Duração não é prazo legal recomendado. Quando informada, usa apenas a data de registro conhecida nos dados fictícios. Sem data base, nenhum vencimento é presumido.</p>
          <label>Finalidade<input name="purpose" defaultValue={existing?.purpose} maxLength={500} required/></label><label>Base legal informada pelo responsável<input name="legalBasis" defaultValue={existing?.legalBasis} maxLength={500} required/></label>
          <label>Contexto da retenção e restrições<textarea name="retentionNote" defaultValue={existing?.retentionNote} rows={3} maxLength={1500} required/></label><label>Justificativa desta versão<textarea name="reason" rows={2} maxLength={1000} required/></label>
          <label className="governance-checkbox"><input name="confirm" type="checkbox" required/>Confirmo a revisão responsável desta política somente na demonstração.</label><button type="submit" className="primary-button">Publicar política de demonstração</button>
        </form><p className="goal-feedback" role="status">{feedback}</p>
      </>}
    </section>
    <section className="insight-panel"><h2>Histórico de versões ({workspace.policies.filter(policy=>area==='management'||policy.companyId===companyId).length})</h2>{!workspace.policies.some(policy=>area==='management'||policy.companyId===companyId)&&<p>Nenhuma política informada para este contexto.</p>}{workspace.policies.filter(policy=>area==='management'||policy.companyId===companyId).map(policy=><PolicyRecord key={policy.id} policy={policy} companyName={companies.find(item=>item.id===policy.companyId)?.name??'Empresa de demonstração'}/>)}</section>
  </div>;
}
function PolicyRecord({policy,companyName}:{policy:PrivacyPolicy;companyName:string}) {
  return <article className="governance-policy-record"><h3>{companyName} · {dataCategories[policy.category]} · versão {policy.version}</h3><p>{policy.sensitivity} · {policy.retentionMode==='manual'?'Revisão caso a caso':`${policy.retentionDays} dias informados a partir da data de registro conhecida`}</p><dl className="governance-facts"><div><dt>Finalidade</dt><dd>{policy.purpose}</dd></div><div><dt>Base legal informada</dt><dd>{policy.legalBasis}</dd></div><div><dt>Retenção e restrições</dt><dd>{policy.retentionNote}</dd></div><div><dt>Justificativa</dt><dd>{policy.reason}</dd></div></dl><small>{policy.responsible} · {dataTimestamp.format(new Date(policy.at))} · Cuiabá</small></article>;
}

export function RetentionWorkspace({workspace,data}:{workspace:GovernanceWorkspace;data:PrivacyDataItem[]}) {
  const [policyId,setPolicyId]=useState('');const [reference,setReference]=useState('');const [feedback,setFeedback]=useState('');
  const policies=currentPolicies(workspace.policies);const selected=policies.find(policy=>policy.id===policyId);
  const preview=selected&&reference?retentionPreview(selected,data,reference):undefined;
  function submit(event:FormEvent<HTMLFormElement>) {event.preventDefault();const fields=new FormData(event.currentTarget);setFeedback(workspace.runRetention(policyId,reference,fields.get('confirm')==='on',String(fields.get('reason')??'')));}
  return <div className="hub-dashboard"><section className="insight-panel"><h2>Prévia de retenção e descarte</h2><p>Rotina manual sobre cópias fictícias. Não há agendamento nem exclusão dos registros originais.</p><form className="data-form goal-form governance-retention-form" aria-label="Simular rotina de retenção" onSubmit={submit}>
    <div className="goal-fields"><label>Política vigente na demonstração<select value={policyId} onChange={event=>setPolicyId(event.target.value)} required><option value="">Escolha uma política</option>{policies.map(policy=><option value={policy.id} key={policy.id}>Empresa {policy.companyId} · {dataCategories[policy.category]} · v{policy.version}</option>)}</select></label><label>Data de referência<input type="date" value={reference} onChange={event=>setReference(event.target.value)} required/></label></div>
    {selected?.retentionMode==='manual'&&<p className="helper">Esta política exige revisão caso a caso e não define vencimento automático.</p>}
    {preview&&<p role="status">{preview.total} registros no conjunto · {preview.due.length} elegíveis pelo prazo informado · {preview.unknown} sem data base ou regra automática</p>}
    <label>Justificativa da execução<textarea name="reason" rows={2} maxLength={1000} required/></label><label className="governance-checkbox"><input name="confirm" type="checkbox" required/>Confirmo esta simulação em cópia e a política selecionada.</label><button type="submit" className="primary-button">Simular rotina em cópia</button><p className="goal-feedback" role="status">{feedback}</p>
  </form></section><section className="insight-panel"><h2>Execuções registradas ({workspace.retentionRuns.length})</h2>{!workspace.retentionRuns.length&&<p>Nenhuma rotina simulada.</p>}<ol className="evidence-history">{workspace.retentionRuns.map(run=><li key={run.id}><strong>{dataCategories[run.policy.category]} · política v{run.policy.version}</strong><p>{run.message}</p><p>Referência {run.referenceDate} · {run.unknown} registros sem data base · {run.reason}</p><small>{run.actor} · {dataTimestamp.format(new Date(run.at))}</small></li>)}</ol></section></div>;
}
