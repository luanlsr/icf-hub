import type { PlanAction } from './mock';
import type { MetricRecord } from './data-workspace';
import type { DiagnosticSnapshot } from '@/app/hub-diagnostic-history';
import type { Reward } from '@/app/hub-rewards';
import type { ExecutionEvent } from './execution';

export type XpRules = { version:number; points:Record<Reward,number|null>; reason:string; at?:string; author?:string };
export const initialXpRules:XpRules = {version:0,points:{diagnostic:null,metric:null,action:null,plan:null},reason:'Pontuação ainda não configurada.'};
export type AchievementCandidate = { key:string; reward:Reward; sourceId:string; label:string; page:'history'|'data'|'actions' };
export type AchievementEvent = AchievementCandidate & { companyId:string; active:boolean; points:number|null; ruleVersion:number; at:string; history:ExecutionEvent[] };
export function achievementCandidates(companyId:string,actions:PlanAction[],records:MetricRecord[],snapshots:DiagnosticSnapshot[]):AchievementCandidate[] {
  const candidates:AchievementCandidate[]=[];
  const add=(reward:Reward,sourceId:string,label:string,page:AchievementCandidate['page'])=>candidates.push({key:JSON.stringify([companyId,reward,sourceId]),reward,sourceId,label,page});
  snapshots.filter(item=>item.companyId===companyId&&item.runs?.[0]?.state==='ready').forEach(item=>add('diagnostic',item.id,`Diagnóstico v${item.sequence} · ${item.period}`,'history'));
  records.filter(item=>item.companyId===companyId&&item.versions[0]?.source.reference&&item.versions[0].period).forEach(item=>add('metric',item.id,`${item.versions[0].metric} · ${item.versions[0].period}`,'data'));
  const eligible=actions.filter(item=>item.completed&&item.evidence?.some(evidence=>evidence.description.trim()));
  eligible.forEach(item=>add('action',item.id,item.title,'actions'));
  if(actions.length>0&&eligible.length===actions.length) add('plan','session-plan',`Plano da sessão · ${actions.length} ações com evidência`,'actions');
  return candidates;
}
export function reconcileAchievements(previous:AchievementEvent[],candidates:AchievementCandidate[],companyId:string,rules:XpRules,at:string):AchievementEvent[] {
  let changed=false;
  const active=new Set(candidates.map(item=>item.key));
  const next=previous.map(event=>{
    if(event.companyId!==companyId||event.active===active.has(event.key)) return event;
    changed=true;const valid=active.has(event.key);
    return {...event,active:valid,history:[{id:`${event.key}:${event.history.length}`,at,author:'Validação demonstrativa',description:valid?'Conquista revalidada; pontuação original preservada.':'Conquista suspensa: o critério de conclusão deixou de ser atendido.'},...event.history]};
  });
  const existing=new Set(previous.map(item=>item.key));
  candidates.filter(item=>!existing.has(item.key)).forEach(item=>{
    changed=true;next.unshift({...item,companyId,active:true,points:rules.points[item.reward],ruleVersion:rules.version,at,
      history:[{id:`${item.key}:0`,at,author:'Validação demonstrativa',description:'Critério atendido; origem registrada uma única vez.'}]});
  });
  return changed?next:previous;
}
export function xpTotal(events:AchievementEvent[]) { return events.filter(item=>item.active).reduce((sum,item)=>sum+(item.points??0),0); }
