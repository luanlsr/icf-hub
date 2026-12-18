// Pedidos de titulares (LGPD art. 18) recebidos pelo canal público /lgpd ou pela plataforma.
// No modo demonstrativo ficam no localStorage (demo-store). No modo conectado, a API grava
// em subject_requests e notifica o encarregado (ver docs/lgpd/BACKEND.md).
import { responseDeadlineDays, subjectRights, type SubjectRight } from './legal';

export type SubjectRequestState = 'Recebido' | 'Identidade em verificação' | 'Em atendimento' | 'Encaminhado ao cliente controlador' | 'Respondido' | 'Indeferido';
export const subjectRequestStates: SubjectRequestState[] = ['Recebido', 'Identidade em verificação', 'Em atendimento', 'Encaminhado ao cliente controlador', 'Respondido', 'Indeferido'];
export const closedStates: SubjectRequestState[] = ['Respondido', 'Indeferido'];

export type SubjectRequest = {
  id: string; protocol: string; right: SubjectRight; name: string; email: string; relation: string; company: string;
  details: string; channel: 'Canal público' | 'Plataforma'; createdAt: string; dueAt: string; state: SubjectRequestState;
  history: { at: string; state: SubjectRequestState; note: string; actor: string }[];
};

export type SubjectRequestDraft = Pick<SubjectRequest, 'right' | 'name' | 'email' | 'relation' | 'company' | 'details' | 'channel'>;

const emailPattern = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

export function subjectRequestError(draft: SubjectRequestDraft) {
  if (!subjectRights.some(item => item.id === draft.right)) return 'Escolha o direito que deseja exercer.';
  if (draft.name.trim().length < 3) return 'Informe seu nome completo.';
  if (!emailPattern.test(draft.email.trim())) return 'Informe um e-mail válido para receber a resposta.';
  if (draft.details.length > 2000) return 'Use no máximo 2.000 caracteres na descrição.';
  return '';
}

export function createSubjectRequest(draft: SubjectRequestDraft, now = new Date()): SubjectRequest {
  const created = now.toISOString();
  // Prazo de 15 dias corridos para a resposta completa (art. 19, II).
  const due = new Date(now.getTime() + responseDeadlineDays * 86400000).toISOString();
  const protocol = `LGPD-${created.slice(0, 10).replace(/-/g, '')}-${crypto.randomUUID().slice(0, 6).toUpperCase()}`;
  return {
    ...draft, id: crypto.randomUUID(), protocol, name: draft.name.trim(), email: draft.email.trim().toLowerCase(), company: draft.company.trim(), details: draft.details.trim(),
    createdAt: created, dueAt: due, state: 'Recebido',
    history: [{ at: created, state: 'Recebido', note: `Pedido recebido pelo ${draft.channel.toLowerCase()}.`, actor: 'Titular' }],
  };
}

export function daysLeft(request: SubjectRequest, now = Date.now()) {
  return Math.ceil((new Date(request.dueAt).getTime() - now) / 86400000);
}
