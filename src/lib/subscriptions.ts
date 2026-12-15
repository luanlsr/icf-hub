import type { ExecutionEvent } from './execution';
export const planFeatures={diagnostic:'Diagnóstico e relatórios',data:'Dados e métricas',actions:'Metas e planos de ação',integrations:'Integrações',gamification:'Missões e conquistas',ai:'Recursos de IA'} as const;
export type PlanFeature=keyof typeof planFeatures;
export type PlanVersion={id:string;name:string;version:number;priceCents:number|null;features:Record<PlanFeature,boolean>;limits:{units:number|null;metrics:number|null};at?:string;reason?:string;author?:string};
const core={diagnostic:true,data:true,actions:true,integrations:true,gamification:true};
export const initialPlans:PlanVersion[]=[
  {id:'essential',name:'Essencial',version:1,priceCents:24900,features:{...core,ai:false},limits:{units:null,metrics:null}},
  {id:'advanced',name:'Evolução com IA',version:1,priceCents:null,features:{...core,ai:true},limits:{units:null,metrics:null}},
];
export const latestPlans=(catalog:PlanVersion[])=>[...catalog.reduce((map,plan)=>{if(!map.has(plan.id)||map.get(plan.id)!.version<plan.version) map.set(plan.id,plan);return map;},new Map<string,PlanVersion>()).values()];
export type Subscription={companyId:string;plan:PlanVersion;history:ExecutionEvent[]};
export const commercialStates=['Recebida','Em análise','Aprovada','Recusada'] as const;
export type CommercialState=typeof commercialStates[number];
export type CommercialDraft={kind:'plan'|'consulting';planId?:string;context:string};
export type CommercialRequest={id:string;companyId:string;companyName:string;kind:CommercialDraft['kind'];desiredPlan?:PlanVersion;context:string;state:CommercialState;history:(ExecutionEvent&{state:CommercialState})[]};
export function planValidation(plan:PlanVersion,others:PlanVersion[],usage:{units:number;metrics:number},active:boolean) {
  if(!plan.name.trim()||plan.name.length>80) return 'Informe um nome de plano com até 80 caracteres.';
  if(others.some(item=>item.id!==plan.id&&item.name.trim().toLocaleLowerCase('pt-BR')===plan.name.trim().toLocaleLowerCase('pt-BR'))) return 'Já existe outro plano com esse nome.';
  if(plan.priceCents!==null&&(!Number.isSafeInteger(plan.priceCents)||plan.priceCents<0)) return 'Informe um preço válido ou deixe sob consulta.';
  if(!Object.values(plan.features).some(Boolean)) return 'Selecione ao menos um recurso para o plano.';
  for(const key of ['units','metrics'] as const) {
    const limit=plan.limits[key];
    if(limit!==null&&(!Number.isSafeInteger(limit)||limit<0)) return 'Limites precisam ser inteiros a partir de zero ou ficar não definidos.';
    if(active&&limit!==null&&limit<usage[key]) return `O limite de ${key==='units'?'unidades':'registros'} é inferior ao uso atual (${usage[key]}).`;
  }
  return '';
}
export const planPrice=(plan:PlanVersion)=>plan.priceCents===null?'Sob consulta':new Intl.NumberFormat('pt-BR',{style:'currency',currency:'BRL'}).format(plan.priceCents/100)+' / mês';
