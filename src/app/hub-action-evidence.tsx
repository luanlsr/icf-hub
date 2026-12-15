import { useState, type FormEvent } from 'react';
import type { ActionEvidence, PlanAction } from '@/lib/mock';

const timestamp = new Intl.DateTimeFormat('pt-BR', {
  dateStyle: 'short',
  timeStyle: 'short',
  timeZone: 'America/Cuiaba',
});

export function ActionEvidencePanel({ action, onAdd }: {
  action: PlanAction;
  onAdd: (id: string, description: string) => void;
}) {
  const [description, setDescription] = useState('');
  const [feedback, setFeedback] = useState('');
  const evidence: ActionEvidence[] = action.evidence ?? [];

  function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const content = description.trim();
    if (!content) {
      setFeedback('Descreva o que foi realizado para registrar a evidência.');
      return;
    }
    onAdd(action.id, content);
    setDescription('');
    setFeedback('Evidência registrada nesta sessão.');
  }

  return (
    <details className="action-evidence-panel">
      <summary>Evidências ({evidence.length})</summary>
      <form className="data-form" onSubmit={submit}>
        <label>
          O que foi realizado?
          <textarea value={description} onChange={event => setDescription(event.target.value)}
            maxLength={2000} rows={3} required placeholder="Descreva o avanço e os resultados observados." />
        </label>
        <button type="submit" className="secondary-button">Registrar evidência</button>
        <p role="status" className="goal-feedback">{feedback}</p>
      </form>
      {evidence.length === 0
        ? <p className="helper">Nenhuma evidência registrada nesta ação.</p>
        : <ol className="evidence-history" aria-label="Histórico de evidências">
          {evidence.map(item => (
            <li key={item.id}>
              <p>{item.description}</p>
              <small>{item.author} · <time dateTime={item.recordedAt}>{timestamp.format(new Date(item.recordedAt))}</time> · horário de Cuiabá</small>
            </li>
          ))}
        </ol>}
    </details>
  );
}
