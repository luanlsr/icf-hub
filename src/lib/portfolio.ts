import type { Company, PlanAction } from './mock';
import type { MetricRecord, SyncRun } from './data-workspace';
import type { DiagnosticSnapshot } from '@/app/hub-diagnostic-history';
import type { SupportRequest } from '@/app/hub-support';
import type { ExecutionEvent } from './execution';
import type { Goal } from '@/app/hub-goals';
import type { ConsultativeComment } from '@/app/hub-comments';

export type AssignmentEvent = ExecutionEvent & { companyId:string; from:string; to:string; reason:string };
export type ConsultantCapacity = { limit:number; note:string; history:ExecutionEvent[] };
export type PortfolioFacts = {
  company:Company; metrics:number; cycles:number; reviewPending:number; processing:number; diagnosticErrors:number;
  evolution:'empty'|'single'|'comparison'; openSupport:number; overdue:number; syncErrors:number; lastUpdate?:string;
};
export type PortfolioFilters = { query:string; status:string; consultant:string; sector:string; evolution:string; pending:string };
export const emptyPortfolioFilters:PortfolioFilters = {query:'',status:'',consultant:'',sector:'',evolution:'',pending:''};
export const evolutionLabels = {empty:'Nenhum ciclo concluído',single:'Ciclo registrado',comparison:'Períodos comparáveis'};

export function portfolioFacts({companies,records,snapshots,requests,actions,goals,comments,actionCompanyId,syncs,today,assignments}: {
  companies:Company[]; records:MetricRecord[]; snapshots:DiagnosticSnapshot[]; requests:SupportRequest[];
  actions:PlanAction[]; actionCompanyId:string; syncs:SyncRun[]; today:string|null; assignments:AssignmentEvent[];
  goals:Goal[]; comments:ConsultativeComment[];
}):PortfolioFacts[] {
  return companies.map(company=>{
    const metrics = records.filter(item=>item.companyId===company.id);
    const cycles = snapshots.filter(item=>item.companyId===company.id);
    const ready = cycles.filter(item=>item.runs?.[0]?.state==='ready');
    const scopes = new Map<string,Set<string>>();
    ready.forEach(item=>{const scope=JSON.stringify([item.scopeId??'all',item.questionnaireVersion??'']);if(!scopes.has(scope)) scopes.set(scope,new Set());scopes.get(scope)!.add(item.period);});
    const ownRequests = requests.filter(item=>item.companyId===company.id);
    const ownActions = company.id===actionCompanyId?actions:[];
    const latestSyncs = new Map<string,SyncRun>();
    if(company.id===actionCompanyId) [...syncs].sort((a,b)=>b.startedAt.localeCompare(a.startedAt)).forEach(run=>{
      const key=JSON.stringify([run.provider,run.unitId]);if(!latestSyncs.has(key)) latestSyncs.set(key,run);
    });
    const timestamps = [
      ...metrics.map(item=>item.versions[0].at),...cycles.flatMap(item=>[item.savedAt,...(item.reviews??[]).map(review=>review.at),...(item.runs??[]).flatMap(run=>run.endedAt?[run.endedAt]:[run.startedAt])]),
      ...ownRequests.flatMap(item=>item.history.map(event=>event.at)),...ownActions.flatMap(item=>(item.history??[]).map(event=>event.at)),
      ...assignments.filter(item=>item.companyId===company.id).map(item=>item.at),
      ...comments.filter(item=>item.companyId===company.id).map(item=>item.at),
      ...(company.id===actionCompanyId?goals.flatMap(item=>(item.history??[]).map(event=>event.at)):[]),
      ...[...latestSyncs.values()].map(run=>run.endedAt??run.startedAt),
    ].sort();
    return {company,metrics:metrics.length,cycles:ready.length,
      reviewPending:ready.filter(item=>!item.reviews?.length||item.reviews[0].state!=='Revisão concluída').length,
      processing:cycles.filter(item=>item.runs?.[0]?.state==='processing').length,
      diagnosticErrors:cycles.filter(item=>item.runs?.[0]?.state==='error').length,
      evolution:[...scopes.values()].some(periods=>periods.size>1)?'comparison':ready.length?'single':'empty',
      openSupport:ownRequests.filter(item=>item.state!=='Concluída').length,
      overdue:ownActions.filter(item=>today&&!item.completed&&item.due<today).length,
      syncErrors:[...latestSyncs.values()].filter(item=>item.state==='error').length,lastUpdate:timestamps.at(-1),
    };
  });
}
export function filterPortfolio(rows:PortfolioFacts[],filters:PortfolioFilters) {
  const query=filters.query.trim().toLocaleLowerCase('pt-BR');
  return rows.filter(row=>(!query||row.company.name.toLocaleLowerCase('pt-BR').includes(query))
    &&(!filters.status||row.company.status===filters.status)&&(!filters.consultant||row.company.consultant===filters.consultant)
    &&(!filters.sector||row.company.sector===filters.sector)&&(!filters.evolution||row.evolution===filters.evolution)
    &&(!filters.pending||({data:row.metrics===0,review:row.reviewPending>0,support:row.openSupport>0,late:row.overdue>0,sync:row.syncErrors>0,diagnostic:row.processing+row.diagnosticErrors>0}[filters.pending])));
}
