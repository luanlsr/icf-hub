'use client';

import { useState, type FormEvent } from 'react';
import { useDemoState } from './use-demo-state';
import './hub-pilot.css';

type GateState = 'pending' | 'review' | 'complete' | 'blocked';
type Gate = { id: string; label: string; owner: string; evidence: string; state: GateState };
type LaunchReadiness = { gates: Gate[]; decision: { outcome: 'approved' | 'rejected'; owner: string; rationale: string; decidedAt: string } | null };

const requiredGates = [
  ['environment', 'Ambiente de homologação'],
  ['runtime', 'Conta runtime e configuração segura'],
  ['authorization', 'Autorização e escopo do piloto'],
  ['isolation', 'Isolamento, RLS e autorização no servidor'],
  ['audit', 'Auditoria das operações'],
  ['retention', 'Política de retenção e privacidade'],
  ['restore', 'Backup e restauração verificados'],
  ['support', 'Suporte e responsável operacional'],
  ['reconciliation', 'Reconciliação da carga inicial'],
  ['incident', 'Responsável por incidentes'],
] as const;

export function LaunchGates() {
  const [readiness, setReadiness] = useDemoState<LaunchReadiness>('launchReadiness');
  const [feedback, setFeedback] = useState('');
  const gateById = new Map(readiness.gates.map(gate => [gate.id, gate]));
  const gates = requiredGates.map(([id, label]) => gateById.get(id) ?? { id, label, owner: '', evidence: '', state: 'pending' as const });
  const completed = gates.filter(gate => gate.state === 'complete' && gate.owner.trim() && gate.evidence.trim()).length;
  const blockers = gates.length - completed;

  function updateGate(id: string, patch: Partial<Gate>) {
    setReadiness(current => ({
      ...current,
      gates: requiredGates.map(([gateId, label]) => {
        const previous = current.gates.find(gate => gate.id === gateId) ?? { id: gateId, label, owner: '', evidence: '', state: 'pending' as const };
        return gateId === id ? { ...previous, ...patch } : previous;
      }),
      decision: current.decision?.outcome === 'approved' ? null : current.decision,
    }));
    setFeedback('Checklist salvo neste navegador.');
  }

  function decide(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const fields = new FormData(event.currentTarget);
    const outcome = fields.get('outcome') === 'rejected' ? 'rejected' : 'approved';
    const owner = String(fields.get('owner') ?? '').trim();
    const rationale = String(fields.get('rationale') ?? '').trim();
    if (!owner || !rationale) {
      setFeedback('Informe o responsável e a justificativa da decisão.');
      return;
    }
    if (outcome === 'approved' && blockers) {
      setFeedback(`Aprovação bloqueada: ${blockers} gate(s) ainda sem conclusão, responsável ou evidência.`);
      return;
    }
    setReadiness(current => ({ ...current, decision: { outcome, owner, rationale, decidedAt: new Date().toISOString() } }));
    setFeedback(outcome === 'approved' ? 'Prontidão aprovada no mock. Nenhum acesso ou lançamento foi habilitado.' : 'Rejeição registrada no mock; nenhuma habilitação foi acionada.');
  }

  return <section className="insight-panel launch-gates">
    <p className="eyebrow">Épico 19 · checklist de governança</p>
    <h2>Gates para piloto ou lançamento</h2>
    <p className="helper">Registre evidência, dono e estado de cada gate. Aprovar o checklist documenta uma decisão de prontidão, mas não habilita usuários, dados ou conexões.</p>
    <div className="launch-gate-summary"><strong>{completed} de {gates.length} gates completos</strong><span>{blockers ? `${blockers} pendência(s) bloqueiam aprovação` : 'Todos os gates têm evidência e responsável'}</span></div>
    <div className="launch-gate-list">{gates.map(gate => <article key={gate.id} className="launch-gate-row">
      <div className="launch-gate-title"><strong>{gate.label}</strong><label>Estado<select value={gate.state} onChange={event => updateGate(gate.id, { state: event.target.value as GateState })}><option value="pending">Pendente</option><option value="review">Em revisão</option><option value="complete">Concluído</option><option value="blocked">Bloqueado</option></select></label></div>
      <div className="pilot-form-grid"><label>Dono do gate<input value={gate.owner} maxLength={100} onChange={event => updateGate(gate.id, { owner: event.target.value })} placeholder="Responsável" /></label><label>Evidência ou referência<input value={gate.evidence} maxLength={300} onChange={event => updateGate(gate.id, { evidence: event.target.value })} placeholder="O que foi verificado" /></label></div>
    </article>)}</div>
    <form className="pilot-form" onSubmit={decide}>
      <h3>Decisão de prontidão</h3>
      <div className="pilot-form-grid"><label>Resultado<select name="outcome" defaultValue={readiness.decision?.outcome ?? 'approved'}><option value="approved">Aprovar prontidão</option><option value="rejected">Rejeitar ou devolver para ajustes</option></select></label><label>Responsável pela decisão<input name="owner" defaultValue={readiness.decision?.owner} maxLength={100} required /></label></div>
      <label>Justificativa<textarea name="rationale" defaultValue={readiness.decision?.rationale} maxLength={600} rows={3} required /></label>
      <button type="submit" className="primary-button">Registrar decisão no mock</button>
    </form>
    {readiness.decision && <p className={`notice ${readiness.decision.outcome === 'approved' ? 'status-good' : ''}`}>Decisão {readiness.decision.outcome === 'approved' ? 'aprovada' : 'rejeitada'} por {readiness.decision.owner} em {new Intl.DateTimeFormat('pt-BR', { dateStyle: 'short', timeZone: 'America/Cuiaba' }).format(new Date(readiness.decision.decidedAt))}: {readiness.decision.rationale}. Esta decisão não ativa o produto.</p>}
    {feedback && <p className="goal-feedback" role="status">{feedback}</p>}
  </section>;
}
