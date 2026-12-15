import type { ExecutionEvent } from '@/lib/execution';
const timestamp = new Intl.DateTimeFormat('pt-BR', { dateStyle:'short', timeStyle:'short', timeZone:'America/Cuiaba' });
export function ExecutionHistory({ events = [] }: { events?: ExecutionEvent[] }) {
  return <details className="execution-history goal-details"><summary>Histórico de alterações ({events.length})</summary>
    {events.length ? <ol className="evidence-history">{events.map(event => <li key={event.id}><p>{event.description}</p><small>{event.author} · <time dateTime={event.at}>{timestamp.format(new Date(event.at))}</time> · Cuiabá</small></li>)}</ol> : <p className="helper">Item de exemplo anterior ao início desta sessão. As próximas alterações serão registradas aqui.</p>}
  </details>;
}
