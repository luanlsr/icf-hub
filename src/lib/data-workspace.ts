import { demoData } from './demo-store';
import { dimensions } from './mock';

export type MetricDraft = {
  metric: string;
  dimension: string;
  value: number;
  measureUnit: string;
  period: string;
  unitId: string;
  responsible: string;
};
export type DataSource = { kind: 'manual' | 'file' | 'connector'; name: string; reference: string; version?:number };
export type MetricVersion = MetricDraft & { source: DataSource; at: string };
export type MetricRecord = { id: string; companyId: string; versions: MetricVersion[] };
export type CommitResult = { inserted: number; updated: number; unchanged: number };
export type RejectedImportRow = { line:number; metric:string; value:string; period:string; errors:string[] };
export type ImportContext = Pick<MetricDraft,'dimension'|'unitId'|'measureUnit'|'responsible'>;
export type ImportRun = CommitResult & {
  id: string; name: string; version: number; at: string; accepted: number; rejected: number;
  demonstration: boolean;
  rejectedRows: RejectedImportRow[];
  context: ImportContext;
};
export type Provider = 'Kommo' | 'Reportei';
export type Connection = {
  provider: Provider;
  ownership: 'individual' | 'central';
  unitId: string;
  state: 'authorized' | 'denied' | 'revoked';
  at: string;
};
export type SyncRun = {
  id: string; provider: Provider; period: string; unitId: string;
  state: 'running' | 'success' | 'error';
  startedAt: string; endedAt?: string; error?: string;
  simulateFailure: boolean; retryOf?: string; result?: CommitResult;
};
export type DataWorkspaceState = {
  records: MetricRecord[];
  imports: ImportRun[];
  connections: Connection[];
  syncs: SyncRun[];
};
export const initialDataState: DataWorkspaceState = demoData.dataWorkspace;
export const dataTimestamp = new Intl.DateTimeFormat('pt-BR', {
  dateStyle: 'short', timeStyle: 'short', timeZone: 'America/Cuiaba',
});
export const metricKey = (draft: MetricDraft) => JSON.stringify([
  draft.metric.trim().toLocaleLowerCase('pt-BR'), draft.dimension, draft.period, draft.unitId,
]);
export const scopeName = (id: string, units: {id:string;name:string}[]) =>
  id==='all'?'Todas as unidades':units.find(unit=>unit.id===id)?.name??'Unidade indisponível';

export function metricErrors(draft: MetricDraft, unitIds: string[]) {
  const errors: Partial<Record<keyof MetricDraft,string>> = {};
  if (!draft.metric.trim()||draft.metric.length>100) errors.metric = 'Informe um nome de indicador com até 100 caracteres.';
  if (!dimensions.some(item=>item.name===draft.dimension)) errors.dimension = 'Escolha uma dimensão ICF.';
  if (!Number.isFinite(draft.value)) errors.value = 'Informe um número válido, sem separador de milhar.';
  if (!draft.measureUnit.trim()||draft.measureUnit.length>40) errors.measureUnit = 'Informe a unidade de medida com até 40 caracteres.';
  if (!/^\d{4}-(0[1-9]|1[0-2])$/.test(draft.period)) errors.period = 'Use um mês válido no formato AAAA-MM.';
  if (!unitIds.includes(draft.unitId)) errors.unitId = 'Selecione uma unidade existente.';
  if (!draft.responsible.trim()||draft.responsible.length>100) errors.responsible = 'Informe o responsável com até 100 caracteres.';
  return errors;
}

export function parseMetricValue(text: string) {
  const value = text.trim();
  return /^[+-]?(\d+([.,]\d+)?|[.,]\d+)$/.test(value) ? Number(value.replace(',','.')) : NaN;
}

function sameMetricVersion(a: MetricVersion, b: MetricVersion) {
  return a.value===b.value && a.measureUnit===b.measureUnit && a.responsible===b.responsible
    && a.source.kind===b.source.kind && a.source.name===b.source.name;
}

export function mergeMetrics(
  records: MetricRecord[], companyId: string, drafts: MetricDraft[], source: DataSource, at: string,
) {
  const next = [...records];
  const result: CommitResult = { inserted:0,updated:0,unchanged:0 };
  drafts.forEach((draft,index)=>{
    const position = next.findIndex(record=>record.companyId===companyId&&metricKey(record.versions[0])===metricKey(draft));
    const version: MetricVersion = {...draft,source,at};
    if (position<0) {
      next.unshift({id:`${source.reference}:${index}`,companyId,versions:[version]});
      result.inserted++;
    } else if (sameMetricVersion(next[position].versions[0],version)) {
      result.unchanged++;
    } else {
      next[position] = {...next[position],versions:[version,...next[position].versions]};
      result.updated++;
    }
  });
  return {records:next,result};
}

type DataCommand =
  | { type:'manual'; companyId:string; draft:MetricDraft; at:string; id:string }
  | { type:'import'; companyId:string; drafts:MetricDraft[]; run:Omit<ImportRun,keyof CommitResult> }
  | { type:'connection'; connection:Connection }
  | { type:'sync-start'; run:SyncRun }
  | { type:'sync-finish'; id:string; companyId:string; at:string };

export function dataWorkspaceReducer(state: DataWorkspaceState, command: DataCommand): DataWorkspaceState {
  switch(command.type) {
    case 'manual': {
      const merged = mergeMetrics(state.records,command.companyId,[command.draft],
        {kind:'manual',name:'Entrada manual',reference:command.id},command.at);
      return {...state,records:merged.records};
    }
    case 'import': {
      if (state.imports.some(run=>run.id===command.run.id)) return state;
      const merged = mergeMetrics(state.records,command.companyId,command.drafts,
        {kind:'file',name:command.run.demonstration?`${command.run.name} (prévia fictícia)`:command.run.name,
          reference:command.run.id,version:command.run.version},command.run.at);
      return {...state,records:merged.records,imports:[{...command.run,...merged.result},...state.imports]};
    }
    case 'connection':
      return {...state,connections:[command.connection,...state.connections.filter(item=>item.provider!==command.connection.provider)]};
    case 'sync-start':
      if (state.syncs.some(run=>run.provider===command.run.provider&&run.state==='running')) return state;
      return {...state,syncs:[command.run,...state.syncs]};
    case 'sync-finish': {
      const run = state.syncs.find(item=>item.id===command.id);
      if (!run || run.state!=='running') return state;
      if (run.simulateFailure) {
        return {...state,syncs:state.syncs.map(item=>item.id===run.id
          ? {...item,state:'error',endedAt:command.at,error:'Falha simulada na leitura. Os últimos registros válidos foram preservados.'}
          : item)};
      }
      const draft: MetricDraft = {
        metric:run.provider==='Kommo'?'Oportunidades de exemplo':'Leads de exemplo',
        dimension:run.provider==='Kommo'?'Comercial':'Marketing',
        value:run.provider==='Kommo'?42:68,measureUnit:'registros',period:run.period,
        unitId:run.unitId,responsible:'Conector demonstrativo',
      };
      const merged = mergeMetrics(state.records,command.companyId,[draft],
        {kind:'connector',name:run.provider,reference:run.id},command.at);
      return {...state,records:merged.records,syncs:state.syncs.map(item=>item.id===run.id
        ? {...item,state:'success',endedAt:command.at,result:merged.result} : item)};
    }
  }
}
