import type { ExecutionEvent } from './execution';

export const workStatuses = ['Backlog', 'Em andamento', 'Em revisão', 'Concluído'] as const;
export const projectStatuses = ['Planejamento', 'Ativo', 'Em revisão'] as const;
export const workPriorities = ['Alta', 'Média', 'Baixa'] as const;

export type WorkStatus = typeof workStatuses[number];
export type WorkItem = {
  id: string;
  title: string;
  company: string;
  owner: string;
  priority: typeof workPriorities[number];
  status: WorkStatus;
  due: string;
  dimension: string;
  projectId?: string;
};
export type Project = {
  id: string;
  name: string;
  company: string;
  owner: string;
  due: string;
  status: typeof projectStatuses[number];
};

export type WorkEditResult = 'saved' | 'unchanged' | 'conflict' | 'missing';
export type WorkFieldChange = { field: string; before: string; after: string };
export type WorkHistoryEntry = ExecutionEvent & {
  recordType: 'project' | 'task';
  recordId: string;
  recordName: string;
  projectId?: string;
  changes: WorkFieldChange[];
};

type RecordEdit<T> =
  | { result: 'saved'; records: T[]; record: T; changes: WorkFieldChange[] }
  | { result: Exclude<WorkEditResult, 'saved'>; records: T[] };

export function workHistoryEntry(record: Project | WorkItem, event: ExecutionEvent, changes: WorkFieldChange[] = []): WorkHistoryEntry {
  if ('title' in record) {
    return { ...event, recordType: 'task', recordId: record.id, recordName: record.title, projectId: record.projectId, changes };
  }
  return { ...event, recordType: 'project', recordId: record.id, recordName: record.name, projectId: record.id, changes };
}

export function editWorkRecord<T extends { id: string }>(records: T[], original: T, fields: Partial<T>): RecordEdit<T> {
  const current = records.find(record => record.id === original.id);
  if (!current) return { result: 'missing', records };

  const changed = (Object.keys(fields) as (keyof T)[]).filter(key =>
    !Object.is(original[key], fields[key]) && !Object.is(current[key], fields[key]));
  if (!changed.length) return { result: 'unchanged', records };
  if (changed.some(key => !Object.is(current[key], original[key]))) return { result: 'conflict', records };

  const updated = { ...current };
  for (const key of changed) updated[key] = fields[key] as T[typeof key];
  return {
    result: 'saved',
    record: updated,
    records: records.map(record => record.id === original.id ? updated : record),
    changes: changed.map(key => ({ field: String(key), before: String(current[key] ?? ''), after: String(updated[key] ?? '') })),
  };
}

