import { useDemoState } from './use-demo-state';
import { useCallback, useEffect } from 'react';
import {
  dataWorkspaceReducer, type DataWorkspaceState, type Connection, type MetricDraft, type Provider, type RejectedImportRow, type ImportContext,
} from '@/lib/data-workspace';

export function useDataWorkspace(companyId: string) {
  const [state, setState] = useDemoState<DataWorkspaceState>('dataWorkspace');
  const dispatch = useCallback((action: Parameters<typeof dataWorkspaceReducer>[1]) => {
    setState(current => dataWorkspaceReducer(current, action));
  }, [setState]);
  useEffect(()=>{
    const timers = state.syncs.filter(run=>run.state==='running').map(run=>
      window.setTimeout(()=>dispatch({type:'sync-finish',id:run.id,companyId,at:new Date().toISOString()}),
        Math.max(0,Date.parse(run.startedAt)+800-Date.now())));
    return ()=>timers.forEach(timer=>window.clearTimeout(timer));
  },[state.syncs,companyId,dispatch]);

  return {
    state,
    saveMetric(draft: MetricDraft) {
      dispatch({type:'manual',companyId,draft,at:new Date().toISOString(),id:crypto.randomUUID()});
    },
    importMetrics(name: string, drafts: MetricDraft[], rejectedRows: RejectedImportRow[], demonstration: boolean, context:ImportContext) {
      dispatch({type:'import',companyId,drafts,run:{
        id:crypto.randomUUID(),name,version:state.imports.filter(run=>run.name===name).length+1,
        at:new Date().toISOString(),accepted:drafts.length,rejected:rejectedRows.length,demonstration,rejectedRows,context,
      }});
    },
    connect(connection: Omit<Connection,'at'>) {
      dispatch({type:'connection',connection:{...connection,at:new Date().toISOString()}});
    },
    synchronize(provider: Provider, period: string, unitId: string, simulateFailure=false, retryOf?: string) {
      const connection = state.connections.find(item=>item.provider===provider);
      if (connection?.state!=='authorized'||connection.unitId!==unitId||!/^\d{4}-(0[1-9]|1[0-2])$/.test(period)) return;
      dispatch({type:'sync-start',run:{
        id:crypto.randomUUID(),provider,period,unitId,simulateFailure,retryOf,
        state:'running',startedAt:new Date().toISOString(),
      }});
    },
  };
}
export type DataWorkspace = ReturnType<typeof useDataWorkspace>;
