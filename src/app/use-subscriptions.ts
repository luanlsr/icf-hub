import { useDemoState } from './use-demo-state';
import { readDemoState } from '@/lib/demo-store';
import { executionEvent } from '@/lib/execution';
import { latestPlans,planValidation,type CommercialDraft,type CommercialRequest,type CommercialState,type PlanVersion,type Subscription } from '@/lib/subscriptions';
import type { Area } from './hub-navigation';
import type { NotificationDraft } from './hub-notifications';

export function useSubscriptions(company:{id:string;name:string},usage:{units:number;metrics:number},area:Area,notify:(draft:NotificationDraft,recipient?:Area)=>void) {
  const [catalog,setCatalog]=useDemoState<PlanVersion[]>('catalog');
  const [subscription,setSubscription]=useDemoState<Subscription>('subscription');
  const [requests,setRequests]=useDemoState<CommercialRequest[]>('commercialRequests');
  function create(draft:CommercialDraft) {
    if(area!=='client'||!draft.context.trim()) return 'Informe o contexto da solicitação.';
    const desiredPlan=draft.kind==='plan'?latestPlans(catalog).find(item=>item.id===draft.planId):undefined;
    if(draft.kind==='plan'&&!desiredPlan) return 'Selecione um plano disponível.';
    if(desiredPlan?.id===subscription.plan.id&&desiredPlan.version===subscription.plan.version) return 'Este plano e versão já estão ativos.';
    if(readDemoState<CommercialRequest[]>('commercialRequests').some(item=>item.companyId===company.id&&item.kind===draft.kind&&['Recebida','Em análise'].includes(item.state)&&item.desiredPlan?.id===desiredPlan?.id&&item.desiredPlan?.version===desiredPlan?.version)) return 'Já existe uma solicitação em aberto para esta opção.';
    const request:CommercialRequest={id:crypto.randomUUID(),companyId:company.id,companyName:company.name,kind:draft.kind,desiredPlan:desiredPlan?structuredClone(desiredPlan):undefined,context:draft.context.trim(),state:'Recebida',history:[{...executionEvent('Solicitação recebida na demonstração.'),state:'Recebida'}]};
    setRequests([request,...readDemoState<CommercialRequest[]>('commercialRequests')]);
    notify({title:'Solicitação comercial recebida',detail:desiredPlan?.name??'Apoio consultivo contratado',page:'account',target:{kind:'subscription',id:request.id}});
    notify({title:'Novo pedido comercial',detail:`${company.name} · ${desiredPlan?.name??'Apoio consultivo'}`,page:'account',target:{kind:'subscription',id:request.id}},'management');
    return 'Solicitação recebida. Aguarde a revisão da iLimit.';
  }
  function review(id:string,state:CommercialState,message:string,confirmed:boolean) {
    const request=readDemoState<CommercialRequest[]>('commercialRequests').find(item=>item.id===id);
    if(area!=='management'||!request||!message.trim()) return 'Informe a justificativa da decisão.';
    if(['Aprovada','Recusada'].includes(request.state)) return 'Esta solicitação já foi encerrada.';
    if(!['Em análise','Aprovada','Recusada'].includes(state)) return 'Escolha um estado válido.';
    if(state==='Aprovada'&&!confirmed) return 'Confirme a aprovação da versão e dos recursos apresentados.';
    if(state==='Aprovada'&&request.desiredPlan) {
      const error=planValidation(request.desiredPlan,[],usage,true);if(error) return error;
      const event=executionEvent(`Plano: ${subscription.plan.name} v${subscription.plan.version} → ${request.desiredPlan.name} v${request.desiredPlan.version} · ${message.trim()}`);
      setSubscription(current=>({...current,plan:structuredClone(request.desiredPlan!),history:[event,...current.history]}));
    }
    const event={...executionEvent(message.trim()),state,author:'Gestor iLimit demonstrativo'};
    setRequests(readDemoState<CommercialRequest[]>('commercialRequests').map(item=>item.id===id?{...item,state,history:[event,...item.history]}:item));
    notify({title:'Pedido comercial atualizado',detail:`${request.desiredPlan?.name??'Apoio consultivo'} · ${state}`,page:'account',target:{kind:'subscription',id}});
    return state==='Aprovada'?'Aprovação registrada na demonstração.':'Estado do pedido atualizado.';
  }
  function publish(plan:PlanVersion,reason:string,confirmed:boolean) {
    if(area!=='management'||!reason.trim()||!confirmed) return 'Informe a justificativa e confirme a publicação demonstrativa.';
    const previous=latestPlans(catalog).find(item=>item.id===plan.id);if(!previous) return 'Plano não encontrado.';
    const error=planValidation(plan,latestPlans(catalog),usage,plan.id===subscription.plan.id);if(error) return error;
    const version={...structuredClone(plan),name:plan.name.trim(),version:previous.version+1,at:new Date().toISOString(),reason:reason.trim(),author:'Gestor iLimit demonstrativo'};
    setCatalog(current=>[version,...current]);
    notify({title:'Configuração de plano publicada',detail:`${version.name} · versão ${version.version}`,page:'account'},'management');
    return 'Versão publicada no catálogo. A assinatura vigente foi preservada.';
  }
  return {catalog,plans:latestPlans(catalog),subscription,requests,create,review,publish};
}
