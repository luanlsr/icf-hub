import { useState, type FormEvent } from 'react';

export type CommentTarget = { kind: 'goal' | 'action'; id: string };
export type ConsultativeComment = {
  id: string;
  companyId: string;
  target: CommentTarget;
  message: string;
  author: string;
  at: string;
};
const timestamp = new Intl.DateTimeFormat('pt-BR', {
  dateStyle: 'short', timeStyle: 'short', timeZone: 'America/Cuiaba',
});

export function CommentThread({ comments, onSubmit }: {
  comments: ConsultativeComment[];
  onSubmit?: (message: string) => void;
}) {
  const [feedback, setFeedback] = useState('');
  function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const form = event.currentTarget;
    const message = String(new FormData(form).get('comment') ?? '').trim();
    if (!message) {
      setFeedback('Escreva um comentário para publicar.');
      return;
    }
    onSubmit?.(message);
    form.reset();
    setFeedback('Comentário publicado nesta sessão.');
  }
  return <details className="consultative-comments">
    <summary>Comentários da iLimit ({comments.length})</summary>
    {comments.length === 0 && <p className="helper">Nenhum comentário registrado.</p>}
    <ol className="evidence-history">
      {comments.map(comment=><li key={comment.id}>
        <p>{comment.message}</p>
        <small>{comment.author} · <time dateTime={comment.at}>{timestamp.format(new Date(comment.at))}</time> · Cuiabá</small>
      </li>)}
    </ol>
    {onSubmit&&<form className="data-form" onSubmit={submit}>
      <label>Orientação para a empresa<textarea name="comment" rows={3} maxLength={2000} required/></label>
      <button type="submit" className="secondary-button">Publicar comentário</button>
      <p className="goal-feedback" role="status">{feedback}</p>
    </form>}
  </details>;
}
