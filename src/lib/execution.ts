export type ExecutionOrigin = { companyId: string; snapshotId: string; reviewId: string; reference: string };
export type ExecutionEvent = { id: string; at: string; author: string; description: string };
export function executionEvent(description: string): ExecutionEvent {
  return { id: crypto.randomUUID(), at: new Date().toISOString(), author: 'Usuário demonstrativo', description };
}
export function validMonth(value: string) { return /^\d{4}-(0[1-9]|1[0-2])$/.test(value); }
export function monthEnd(period: string) {
  const date = new Date(`${period}-01T12:00:00Z`);
  date.setUTCMonth(date.getUTCMonth()+1,0);
  return date.toISOString().slice(0,10);
}
export function validDate(value: string) {
  if (!/^\d{4}-\d{2}-\d{2}$/.test(value)) return false;
  const date = new Date(`${value}T12:00:00Z`);
  return Number.isFinite(date.getTime()) && date.toISOString().slice(0, 10) === value;
}
export function daysUntil(due: string, today: string) {
  if (!validDate(due) || !validDate(today)) return null;
  return Math.round((Date.parse(`${due}T12:00:00Z`) - Date.parse(`${today}T12:00:00Z`)) / 86400000);
}
export function dueSoon(action: { due: string; completed: boolean }, today: string | null, warningDays: number) {
  if (!today || action.completed || warningDays <= 0) return false;
  const remaining = daysUntil(action.due, today);
  return remaining !== null && remaining >= 0 && remaining <= warningDays;
}
