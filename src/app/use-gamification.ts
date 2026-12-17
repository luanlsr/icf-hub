import { useDemoState } from './use-demo-state';
import { useEffect, useMemo, useRef, useState } from 'react';
import type { PlanAction } from '@/lib/mock';
import type { MetricRecord } from '@/lib/data-workspace';
import type { DiagnosticSnapshot } from './hub-diagnostic-history';
import type { Reward } from './hub-rewards';
import { achievementCandidates,reconcileAchievements,xpTotal,type AchievementEvent,type XpRules } from '@/lib/gamification';

export function useGamification(companyId:string,actions:PlanAction[],records:MetricRecord[],snapshots:DiagnosticSnapshot[]) {
  const [events,setEvents]=useDemoState<AchievementEvent[]>('xpEvents');
  const [rules,setRules]=useDemoState<XpRules[]>('xpRules');
  const [notice,setNotice]=useState<Reward|null>(null);
  const previousEarned=useRef<Reward[]>([]);
  const candidates=useMemo(()=>achievementCandidates(companyId,actions,records,snapshots),[companyId,actions,records,snapshots]);
  useEffect(()=>{setEvents(current=>reconcileAchievements(current,candidates,companyId,rules[0],new Date().toISOString()));},[candidates,companyId,rules]);
  const earned=useMemo(()=>[...new Set(events.filter(item=>item.companyId===companyId&&item.active).map(item=>item.reward))],[events,companyId]);
  useEffect(()=>{const fresh=earned.filter(item=>!previousEarned.current.includes(item));previousEarned.current=earned;if(fresh.length) setNotice(fresh[fresh.length-1]);},[earned]);
  function publish(points:XpRules['points'],reason:string) {
    if(!reason.trim()||Object.values(points).some(value=>value!==null&&(!Number.isSafeInteger(value)||value<0))) return false;
    setRules(current=>[{version:current[0].version+1,points:{...points},reason:reason.trim(),at:new Date().toISOString(),author:'Gestor iLimit demonstrativo'},...current]);
    return true;
  }
  return {events:events.filter(item=>item.companyId===companyId),rules:rules[0],ruleHistory:rules,earned,notice,setNotice,publish,xp:xpTotal(events.filter(item=>item.companyId===companyId))};
}
