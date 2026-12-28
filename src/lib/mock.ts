import { demoData } from './demo-store';
import type { ExecutionEvent, ExecutionOrigin } from './execution';
import type { AiOrigin } from './ai-preview';
import type { CommercialActionBaseline, CommercialActionMeasurement } from './commercial-priority';
export type DimensionId = 'posicionamento' | 'marketing' | 'trafego' | 'comercial' | 'operacao' | 'dados' | 'inteligencia';
export type Dimension = { id: DimensionId; name: string; score: number | null; note: string };
export type Company = { id: string; name: string; sector: string; status: 'Em acompanhamento' | 'Onboarding' | 'Atenção'; consultant: string };
export const companies = demoData.companies as Company[];
export const consultants = Array.from(new Set(companies.map(company => company.consultant)));
// Scores puramente demonstrativos: NÃO correspondem à metodologia ICF aprovada.
export const dimensions = demoData.dimensions as Dimension[];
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
  commercialBaseline?: CommercialActionBaseline;
};
export type PlanAction = ActionDraft & {
  id: string;
  status: 'Em andamento' | 'Pendente';
  completed: boolean;
  evidence?: ActionEvidence[];
  commercialMeasurements?: CommercialActionMeasurement[];
  history?: ExecutionEvent[];
};
export type ActionEvidence = {
  id: string;
  description: string;
  recordedAt: string;
  author: string;
};
export const actions = demoData.actions as PlanAction[];

export function formatActionDate(date: string) {
  return date.split('-').reverse().join('/');
}
