import { useEffect, useState, type FormEvent } from 'react';
import { AccessApiError, getGamification, getSubscription, requestSubscription, listCommercialOffers, type CommercialOffer, type AccessApiConfig,
  type GamificationView, type SubscriptionView } from '@/lib/access-api';

export function SubscriptionWorkspace({ config, canManage, onSessionExpired }: {
  config: AccessApiConfig; canManage: boolean; onSessionExpired: () => void;
}) {
  const { baseUrl, tenantId } = config;
  const [view, setView] = useState<SubscriptionView | null>(null);
  const [offers,setOffers]=useState<CommercialOffer[]>([]);
  const [game, setGame] = useState<GamificationView | null>(null);
  const [message, setMessage] = useState('');
  const [gameMessage, setGameMessage] = useState('');
  const [revision, setRevision] = useState(0);
  useEffect(() => {
    let active = true;
    const c = { baseUrl, tenantId };
    void listCommercialOffers(c,tenantId).then(rows=>{if(active)setOffers(rows);}).catch(()=>{});
    void getSubscription(c).then(data => { if (active) setView(data); }).catch((e: unknown) => {
      if (!active) return;
      if (e instanceof AccessApiError && e.status === 401) onSessionExpired(); else setMessage('Não foi possível consultar o plano.');
    });
    void getGamification(c).then(data => { if (active) { setGame(data); setGameMessage(''); } }).catch((e: unknown) => {
      if (!active) return;
      if (e instanceof AccessApiError && e.status === 401) onSessionExpired();
      else setGameMessage(e instanceof AccessApiError && e.status === 403 ? 'Gamificação indisponível no plano.' : 'Não foi possível consultar XP.');
    });
    return () => { active = false; };
  }, [baseUrl, tenantId, onSessionExpired, revision]);
  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const f = new FormData(event.currentTarget);
    try {
      await requestSubscription(config, { kind: String(f.get('kind')), planVersionId: f.get('kind') === 'plan' ? String(f.get('plan')) : null,
        details: String(f.get('details')).trim() });
      setMessage('Solicitação recebida. A alteração depende de aprovação.'); setRevision(n => n + 1);
    } catch (e) {
      if (e instanceof AccessApiError && e.status === 401) onSessionExpired();
      else setMessage('Não foi possível registrar. Confira o plano e solicitações pendentes.');
    }
  }
  return <section id="plano-recursos" className="insight-panel account-card"><h2>Plano e recursos</h2>
    {message && <p role="status">{message}</p>}
    {!view && !message && <p>Consultando plano…</p>}
    {view && <>
      {offers.map(o=><p key={o.id}>Oferta vigente · {o.planName} · {o.currency} {o.price} · {o.audience} · {o.conditions}</p>)}
      <p>{view.current ? `${view.current.name} · versão ${view.current.version} · Ativo` : 'Nenhum contrato ativo registrado.'}</p>
      {view.current && <ul>{Object.entries(view.current.features).map(([key, f]) =>
        <li key={key}>{key} · {f.enabled ? 'Disponível' : 'Restrito'}{f.limit !== null && ` · Limite ${f.limit}`}</li>)}</ul>}
      {canManage && <>
        <form className="data-form" onSubmit={e => void submit(e)}>
          <label>Tipo<select name="kind"><option value="plan">Alteração de plano</option><option value="service">Serviço contratado</option></select></label>
          <label>Plano desejado<select name="plan"><option value="">Selecione para alteração de plano</option>
            {view.available.map(p => <option key={p.id} value={p.id}>{p.name} · v{p.version}</option>)}</select></label>
          <label>Contexto<textarea name="details" required maxLength={2000} /></label><button>Solicitar</button>
        </form>
        <ul>{view.requests.map(r => <li key={r.id}>{r.kind} · {r.status} · {r.createdAt}</li>)}</ul>
      </>}
    </>}
    <h3>Missões e XP</h3>
    {gameMessage && <p>{gameMessage}</p>}
    {game && <><p>{game.totalXp} XP</p><ul>{game.missions.map(m => <li key={m.id}>{m.name} · {m.status}</li>)}</ul>
      <p>Conquistas {game.achievements.join(', ') || 'Nenhuma registrada'}</p>
      <ul>{game.events.map(e => <li key={e.id}>+{e.points} XP · {e.createdAt}</li>)}</ul></>}
  </section>;
}
