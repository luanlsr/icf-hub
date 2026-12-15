import { useState, type FormEvent, type ReactNode } from 'react';
import { commercialStates,planFeatures,planPrice,type CommercialDraft,type CommercialRequest,type CommercialState,type PlanVersion,type Subscription } from '@/lib/subscriptions';
import type { Area, Navigate } from './hub-navigation';
import { ExecutionHistory } from './hub-execution-history';
import { dataTimestamp } from '@/lib/data-workspace';
import './hub-membership.css';

export function SubscriptionWorkspace({area,plans,catalog,subscription,requests,usage,targetId,onCreate,onReview,onPublish,onNavigate,children}:{
  area:Area; plans:PlanVersion[];catalog:PlanVersion[];subscription:Subscription;requests:CommercialRequest[];usage:{units:number;metrics:number};targetId?:string;
  onCreate:(draft:CommercialDraft)=>string;onReview:(id:string,state:CommercialState,message:string,confirmed:boolean)=>string;
  onPublish:(plan:PlanVersion,reason:string,confirmed:boolean)=>string;onNavigate:Navigate;children:ReactNode;
}) {
  const [section,setSection]=useState(targetId?'Pedidos':'Catálogo');
  const [feedback,setFeedback]=useState('');const [aiPreview,setAiPreview]=useState(false);
  const active=subscription.plan;
  function request(event:FormEvent<HTMLFormElement>) {
    event.preventDefault();const form=event.currentTarget;const fields=new FormData(form);
    const context=String(fields.get('context')??'').trim();if(!context){setFeedback('Informe o contexto do pedido.');form.querySelector<HTMLTextAreaElement>('textarea')?.focus();return;}
    const kind=fields.get('kind')==='consulting'?'consulting':'plan';
    setFeedback(onCreate({kind,planId:String(fields.get('plan')),context}));
  }
  return <div className="hub-dashboard subscription-workspace">
    {area==='management'?<><section className="insight-panel"><span className="eyebrow">ADMINISTRAÇÃO COMERCIAL · DEMONSTRAÇÃO</span><h2>Planos, recursos e solicitações</h2><p>Publicar uma versão de catálogo preserva a assinatura e os registros existentes. A adoção de outra versão exige um pedido revisado.</p><div className="dashboard-tabs" role="group" aria-label="Administração de planos">{['Catálogo','Pedidos','Regras de XP'].map(label=><button type="button" key={label} aria-pressed={section===label} onClick={()=>setSection(label)}>{label}</button>)}</div></section>
      {section==='Catálogo'&&<PlanCatalog plans={plans} catalog={catalog} onPublish={onPublish}/>}
      {section==='Regras de XP'&&children}
    </>:<>
      <section className="insight-panel active-subscription"><span className="eyebrow">ASSINATURA DEMONSTRATIVA · ATIVA</span><h2>Plano {active.name}</h2><p>Versão {active.version} · empresa de exemplo · sem cobrança ou contratação real</p><p className="membership-price">{planPrice(active)}</p><PlanSummary plan={active} usage={usage}/><button type="button" className="secondary-button" onClick={()=>setAiPreview(!aiPreview)} aria-expanded={aiPreview}>Consultar recurso de IA</button>
        {aiPreview&&<div className={active.features.ai?'helper':'membership-conflict'} role="status">{active.features.ai?'IA incluída na configuração demonstrativa. O ICF Coach oferece uma prévia local com revisão humana, sem modelo conectado.':'IA não incluída neste plano. Você pode solicitar uma versão elegível abaixo; a mudança depende de revisão da iLimit.'}{active.features.ai&&<button type="button" className="secondary-button" onClick={event=>onNavigate('coach',event.currentTarget)}>Abrir ICF Coach</button>}</div>}
        <ExecutionHistory events={subscription.history}/>
      </section>
      <section className="insight-panel"><h2>Conheça as opções</h2><p>Preços e recursos apresentados para demonstração; condições comerciais ainda serão formalizadas.</p><div className="membership-grid">{plans.map(plan=><article key={plan.id} className="membership-card"><h3>{plan.name} · v{plan.version}</h3><p className="membership-price">{planPrice(plan)}</p><PlanSummary plan={plan}/></article>)}</div></section>
      <section className="insight-panel"><h2>Solicitar plano ou serviço</h2><form className="data-form goal-form" aria-label="Solicitar plano ou serviço" onSubmit={request}>
        <div className="goal-fields"><label>Tipo de solicitação<select name="kind"><option value="plan">Alteração de plano</option><option value="consulting">Apoio consultivo contratado</option></select></label><label>Plano desejado (para alteração de plano)<select name="plan">{plans.map(plan=><option key={plan.id} value={plan.id}>{plan.name} · versão {plan.version}</option>)}</select></label></div>
        <label>O que você precisa?<textarea name="context" rows={3} maxLength={2000} required/></label><button type="submit" className="primary-button">Enviar pedido para revisão</button><p className="goal-feedback" role="status">{feedback}</p>
      </form></section>
    </>}
    {(area==='client'||section==='Pedidos')&&<section className="insight-panel commercial-requests"><h2>Solicitações comerciais ({requests.length})</h2>{!requests.length&&<p>Nenhum pedido registrado nesta sessão.</p>}{requests.map(item=><CommercialRecord key={item.id} request={item} area={area} onReview={onReview}/>)}</section>}
    {area==='client'&&<section className="insight-panel"><h2>Privacidade e controle</h2><p>Consulte políticas informadas e acompanhe pedidos de exportação, correção, anonimização ou exclusão sobre cópias fictícias.</p><button type="button" className="secondary-button" onClick={event=>onNavigate('governance',event.currentTarget)}>Gerenciar meus dados</button></section>}
  </div>;
}

function PlanSummary({plan,usage}:{plan:PlanVersion;usage?:{units:number;metrics:number}}) {
  return <><ul className="membership-features">{Object.entries(planFeatures).map(([key,label])=><li key={key} data-enabled={plan.features[key as keyof typeof planFeatures]}>{label} · {plan.features[key as keyof typeof planFeatures]?'incluído':'não incluído'}</li>)}</ul><p>Unidades: {usage?`${usage.units} em uso · `:''}{plan.limits.units===null?'limite não definido':`limite informado ${plan.limits.units}`}</p><p>Registros de indicadores: {usage?`${usage.metrics} em uso · `:''}{plan.limits.metrics===null?'limite não definido':`limite informado ${plan.limits.metrics}`}</p></>;
}

function PlanCatalog({plans,catalog,onPublish}:{plans:PlanVersion[];catalog:PlanVersion[];onPublish:(plan:PlanVersion,reason:string,confirmed:boolean)=>string}) {
  const [selected,setSelected]=useState(plans[0].id);const [feedback,setFeedback]=useState('');const plan=plans.find(item=>item.id===selected)??plans[0];
  function save(event:FormEvent<HTMLFormElement>) {
    event.preventDefault();const fields=new FormData(event.currentTarget);const price=String(fields.get('price')??'').trim();
    const limit=(key:string)=>{const raw=String(fields.get(key)??'').trim();return raw===''?null:Number(raw);};
    const draft:PlanVersion={...plan,name:String(fields.get('name')??'').trim(),priceCents:price===''?null:Math.round(Number(price)*100),features:{...plan.features,ai:fields.get('ai')==='on'},limits:{units:limit('units'),metrics:limit('metrics')}};
    setFeedback(onPublish(draft,String(fields.get('reason')??''),fields.get('confirm')==='on'));
  }
  return <section className="insight-panel plan-catalog"><h2>Configurar versões do catálogo</h2><label>Plano<select value={plan.id} onChange={event=>{setSelected(event.target.value);setFeedback('');}}>{plans.map(item=><option key={item.id} value={item.id}>{item.name}</option>)}</select></label>
    <form key={`${plan.id}:${plan.version}`} className="data-form goal-form" aria-label="Configurar plano" onSubmit={save}><div className="goal-fields">
      <label>Nome<input name="name" maxLength={80} defaultValue={plan.name} required/></label><label>Preço mensal em reais (vazio: sob consulta)<input name="price" type="number" min={0} step="0.01" defaultValue={plan.priceCents===null?'':plan.priceCents/100}/></label>
      <label>Limite de unidades (vazio: não definido)<input name="units" type="number" min={0} step={1} defaultValue={plan.limits.units??''}/></label><label>Limite de registros (vazio: não definido)<input name="metrics" type="number" min={0} step={1} defaultValue={plan.limits.metrics??''}/></label>
    </div><p className="helper">O fluxo principal permanece incluído nas duas opções deste MVP. A elegibilidade de IA pode ser configurada nesta demonstração.</p><label className="membership-checkbox"><input name="ai" type="checkbox" defaultChecked={plan.features.ai}/>Incluir recursos de IA</label>
      <label>Justificativa da configuração<textarea name="reason" rows={3} maxLength={1000} required/></label><label className="membership-checkbox"><input name="confirm" type="checkbox" required/>Confirmo a publicação desta versão demonstrativa, sem alterar assinaturas vigentes.</label><button type="submit" className="primary-button">Publicar versão do plano</button>
    </form><p className="goal-feedback" role="status">{feedback}</p><h3>Versões publicadas</h3><ol className="evidence-history">{catalog.filter(item=>item.id===plan.id).map(item=><li key={item.version}><strong>{item.name} · v{item.version}</strong><p>{planPrice(item)} · {item.reason??'Configuração inicial de exemplo, sem publicação retroativa.'}</p>{item.at&&<small>{item.author} · {dataTimestamp.format(new Date(item.at))} · Cuiabá</small>}<PlanSummary plan={item}/></li>)}</ol>
  </section>;
}

function CommercialRecord({request,area,onReview}:{request:CommercialRequest;area:Area;onReview:(id:string,state:CommercialState,message:string,confirmed:boolean)=>string}) {
  const [feedback,setFeedback]=useState('');const closed=['Aprovada','Recusada'].includes(request.state);
  function review(event:FormEvent<HTMLFormElement>) {
    event.preventDefault();const fields=new FormData(event.currentTarget);setFeedback(onReview(request.id,String(fields.get('state')) as CommercialState,String(fields.get('message')??''),fields.get('confirm')==='on'));
  }
  return <article className="membership-card commercial-request" data-subscription-id={request.id} tabIndex={-1}><header className="insight-heading"><div><h3>{request.desiredPlan?`Plano ${request.desiredPlan.name} · versão ${request.desiredPlan.version}`:'Apoio consultivo contratado'}</h3><p>{request.companyName}</p></div><span className="pill">{request.state}</span></header><p>{request.context}</p>{request.desiredPlan&&<PlanSummary plan={request.desiredPlan}/>}
    <ExecutionHistory events={request.history}/>
    {area==='management'&&!closed&&<form className="data-form goal-form commercial-review" aria-label="Revisar pedido comercial" onSubmit={review}><label>Decisão<select name="state" defaultValue="Em análise">{commercialStates.filter(state=>state!=='Recebida').map(state=><option key={state}>{state}</option>)}</select></label><label>Justificativa ou retorno<textarea name="message" rows={3} maxLength={2000} required/></label><label className="membership-checkbox"><input name="confirm" type="checkbox"/>{request.desiredPlan?'Para aprovar, confirmo a versão, recursos e limites apresentados neste pedido.':'Confirmo o registro demonstrativo deste serviço, sem contratação real.'}</label><button type="submit" className="primary-button">Registrar decisão</button><p className="goal-feedback" role="status">{feedback}</p></form>}
  </article>;
}
