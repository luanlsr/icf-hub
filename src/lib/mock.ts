import type { ExecutionEvent, ExecutionOrigin } from './execution';
import type { AiOrigin } from './ai-preview';
export type DimensionId = 'posicionamento' | 'marketing' | 'trafego' | 'comercial' | 'operacao' | 'dados' | 'inteligencia';
export type Dimension = { id: DimensionId; name: string; score: number | null; note: string };
export type Company = { id: string; name: string; sector: string; status: 'Em acompanhamento' | 'Onboarding' | 'Atenção'; consultant: string };
export const companies: Company[] = [
 {id:'1',name:'Horizonte Mobile',sector:'Varejo de eletrônicos',status:'Em acompanhamento',consultant:'Consultor A'},
 {id:'2',name:'Atlas Serviços',sector:'Serviços',status:'Atenção',consultant:'Consultor B'},
 {id:'3',name:'Verde Campo',sector:'Agronegócio',status:'Onboarding',consultant:'Consultor A'},
];
export const consultants = Array.from(new Set(companies.map(company => company.consultant)));
// Scores puramente demonstrativos: NÃO correspondem à metodologia ICF aprovada.
export const dimensions: Dimension[] = [
 {id:'posicionamento',name:'Posicionamento',score:82,note:'Exemplo visual'},
 {id:'marketing',name:'Marketing',score:65,note:'Exemplo visual'},
 {id:'trafego',name:'Tráfego',score:47,note:'Exemplo visual'},
 {id:'comercial',name:'Comercial',score:74,note:'Exemplo visual'},
 {id:'operacao',name:'Operação',score:58,note:'Exemplo visual'},
 {id:'dados',name:'Dados',score:null,note:'Dados insuficientes'},
 {id:'inteligencia',name:'Inteligência',score:52,note:'Exemplo visual'},
];
export type ActionDraft = {
  title: string;
  owner: string;
  due: string;
  dimension: string;
  goalId?: string;
  priority?: string;
  origin?: ExecutionOrigin;
  scope?: string;
  importance?: 'Normal' | 'Alta';
  aiOrigin?:AiOrigin;
};
export type PlanAction = ActionDraft & {
  id: string;
  status: 'Em andamento' | 'Pendente';
  completed: boolean;
  evidence?: ActionEvidence[];
  history?: ExecutionEvent[];
};
export type ActionEvidence = {
  id: string;
  description: string;
  recordedAt: string;
  author: string;
};
export const actions: PlanAction[] = [
 {id:'proposal',title:'Revisar proposta de valor',owner:'Gestor comercial',due:'2026-12-12',dimension:'Posicionamento',status:'Em andamento',completed:false},
 {id:'sales',title:'Organizar indicadores de vendas',owner:'Consultor A',due:'2026-12-16',dimension:'Comercial',goalId:'demo-sales',priority:'Organizar indicadores de vendas',status:'Pendente',completed:false},
 {id:'service',title:'Documentar processo de atendimento',owner:'Equipe de operação',due:'2026-12-19',dimension:'Operação',status:'Pendente',completed:false},
];

export function formatActionDate(date: string) {
  return date.split('-').reverse().join('/');
}
