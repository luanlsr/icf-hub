import { useEffect, useState } from 'react';
import { AccessApiError, clientSupport, portfolioNotes, type AccessApiConfig, type ConsultativeNote, type ManagedSupport } from '@/lib/access-api';

export function ConsultativeUpdates({ config, id, onSessionExpired }: { config: AccessApiConfig; id: string; onSessionExpired: () => void }) {
  const { baseUrl, tenantId } = config;
  const [notes, setNotes] = useState<ConsultativeNote[]>([]);
  const [support, setSupport] = useState<ManagedSupport[]>([]);
  const [error, setError] = useState('');
  const [revision, setRevision] = useState(0);
  useEffect(() => {
    let active = true;
    void Promise.all([portfolioNotes({ baseUrl }, tenantId, id), clientSupport({ baseUrl, tenantId }, id)])
      .then(([n, s]) => { if (active) { setNotes(n); setSupport(s); } })
      .catch((cause: unknown) => {
        if (!active) return;
        if (cause instanceof AccessApiError && cause.status === 401) onSessionExpired();
        else setError('Não foi possível consultar o retorno da iLimit.');
      });
    return () => { active = false; };
  }, [baseUrl, tenantId, id, onSessionExpired, revision]);
  return <section><h4>Retorno da iLimit</h4>
    {error && <p role="alert">{error}</p>}
    <ul>{notes.map(n => <li key={n.id}>{n.kind} · {n.body} · {n.createdAt}</li>)}</ul>
    <ul>{support.map(s => <li key={s.id}>{s.title} · {s.status}{s.priorityVersion && ` · Prioridade v${s.priorityVersion}`}</li>)}</ul>
    <button type="button" onClick={() => setRevision(n => n + 1)}>Atualizar retorno</button>
  </section>;
}
