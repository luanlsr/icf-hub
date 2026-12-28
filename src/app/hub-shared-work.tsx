import { useEffect, useState } from 'react';
import { AccessApiError, getSharedWork, type AccessApiConfig } from '@/lib/access-api';

export function SharedWork({ config, onSessionExpired }: { config: AccessApiConfig; onSessionExpired: () => void }) {
  const { baseUrl, tenantId } = config;
  const [items, setItems] = useState<Awaited<ReturnType<typeof getSharedWork>> | null>(null);
  const [error, setError] = useState(false);
  useEffect(() => {
    let active = true;
    void getSharedWork({ baseUrl, tenantId }).then(rows => { if (active) setItems(rows); }).catch((e: unknown) => {
      if (!active) return;
      if (e instanceof AccessApiError && e.status === 401) onSessionExpired();
      else setError(true);
    });
    return () => { active = false; };
  }, [baseUrl, tenantId, onSessionExpired]);
  return <section className="account-card"><h2>Entregas compartilhadas</h2>
    {error ? <p role="alert">Não foi possível consultar as entregas.</p> : items === null ? <p>Carregando…</p> :
      items.length === 0 ? <p>Nenhuma entrega compartilhada.</p> : items.map(i =>
        <article key={i.id}><p>{i.createdAt}</p><p>{i.content}</p></article>)}
  </section>;
}
