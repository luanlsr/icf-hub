import { useState, type FormEvent } from 'react';

export const reviewStates = ['Em revisão','Complementação solicitada','Revisão concluída'] as const;
export type ReviewState = typeof reviewStates[number];
export type DiagnosticReview = { id:string; state:ReviewState; message:string; author:string; at:string };
const timestamp = new Intl.DateTimeFormat('pt-BR', {
  dateStyle:'short',timeStyle:'short',timeZone:'America/Cuiaba',
});

export function DiagnosticReviewPanel({ reviews, onReview }: {
  reviews:DiagnosticReview[];
  onReview?: (state:ReviewState,message:string)=>void;
}) {
  const [feedback,setFeedback] = useState('');
  function save(event:FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const form = event.currentTarget;
    const fields = new FormData(form);
    const message = String(fields.get('message')??'').trim();
    const state = String(fields.get('state')) as ReviewState;
    if (!message || !reviewStates.includes(state)) {
      setFeedback('Informe uma justificativa para registrar o parecer.');
      form.querySelector<HTMLTextAreaElement>('textarea')?.focus();
      return;
    }
    onReview?.(state,message);
    form.reset();
    setFeedback('Parecer registrado nesta versão.');
  }
  return <section className="diagnostic-review-panel">
    <header className="insight-heading"><h3>Revisão consultiva</h3><span className="pill">{reviews[0]?.state??'Aguardando revisão'}</span></header>
    {onReview&&<form className="data-form goal-form" aria-label="Registrar parecer da iLimit" onSubmit={save}>
      <label>Estado da revisão<select name="state" defaultValue="Em revisão">
        {reviewStates.map(state=><option key={state}>{state}</option>)}
      </select></label>
      <label>Parecer e justificativa<textarea name="message" rows={4} maxLength={3000} required/></label>
      <button type="submit" className="secondary-button">Registrar parecer</button>
      <p role="status" className="goal-feedback">{feedback}</p>
    </form>}
    {reviews.length===0&&<p className="helper">Esta versão ainda não recebeu parecer da iLimit.</p>}
    <ol className="evidence-history">{reviews.map(review=><li key={review.id}>
      <strong>{review.state}</strong><p>{review.message}</p>
      <small>{review.author} · <time dateTime={review.at}>{timestamp.format(new Date(review.at))}</time> · Cuiabá</small>
    </li>)}</ol>
  </section>;
}
