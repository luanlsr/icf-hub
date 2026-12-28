import { useEffect, useState, type FormEvent } from 'react';
import { AccessApiError, getCatalogHistory, publishCatalog, listCommercialOffers, connectionDecisions, type ConnectionDecision, type CommercialOffer, type CatalogHistory } from '@/lib/access-api';

const features = ['gamification', 'diagnostics', 'action_plans', 'metric_imports', 'consultative_support', 'ai_coach'];
export function CatalogGovernance({ config, onSessionExpired }: { config: { baseUrl: string }; onSessionExpired: () => void }) {
  const [message, setMessage] = useState('');
  const [history, setHistory] = useState<CatalogHistory | null>(null);
  const [offers,setOffers]=useState<CommercialOffer[]>([]);
  const [connections,setConnections]=useState<ConnectionDecision[]>([]);
  const [revision, setRevision] = useState(0);
  const { baseUrl } = config;
  useEffect(() => {
    let active = true;
    void listCommercialOffers({baseUrl}).then(rows=>{if(active)setOffers(rows);}).catch(()=>{});
    void connectionDecisions({baseUrl}).then(rows=>{if(active)setConnections(rows);}).catch(()=>{});
    void getCatalogHistory({ baseUrl }).then(data => { if (active) setHistory(data); }).catch((e: unknown) => {
      if (!active) return;
      if (e instanceof AccessApiError && e.status === 401) onSessionExpired();
      else setMessage('Não foi possível consultar o histórico.');
    });
    return () => { active = false; };
  }, [baseUrl, onSessionExpired, revision]);
  async function publish(event: FormEvent<HTMLFormElement>, path: string, data: (fields: FormData) => unknown) {
    event.preventDefault();
    try {
      await publishCatalog(config, path, data(new FormData(event.currentTarget)));
      setMessage('Versão publicada no catálogo.');
      setRevision(n => n + 1);
    } catch (e) {
      if (e instanceof AccessApiError && e.status === 401) onSessionExpired();
      else setMessage('Não foi possível publicar. Confira os campos e a permissão.');
    }
  }
  return <section className="insight-panel account-card"><h2>Governança do catálogo</h2>
    {message && <p role="status">{message}</p>}
    {history && <details><summary>Versões e histórico de publicação</summary>
      <ul>{history.plans.map(p => <li key={p.id}>{p.name} · v{p.version} · {Object.entries(p.features)
        .filter(([, f]) => f.enabled).map(([key]) => key).join(', ') || 'Sem recursos habilitados'}</li>)}</ul>
      <ul>{history.rules.map(r => <li key={r.id}>Regra XP v{r.version} · {r.points} pontos</li>)}</ul>
      <ul>{history.achievements.map(a => <li key={a.id}>{a.name} · {a.id}</li>)}</ul>
      <ul>{history.publications.map(p => <li key={p.id}>{p.kind} · {p.resourceId} · {p.actorId} · {p.createdAt}</li>)}</ul>
    </details>}
    <form className="data-form" onSubmit={e=>void publish(e,'offers',f=>({
      planVersionId:f.get('plan'),audience:f.get('audience'),conditions:f.get('conditions'),currency:f.get('currency'),
      price:Number(f.get('price')),effectiveFrom:f.get('from'),effectiveUntil:f.get('until') || null,confirmed:f.has('confirmed')
    }))}>
      <h3>Aprovar oferta comercial</h3>
      <label>Versão do plano<select name="plan" required><option value="">Selecione</option>
        {history?.plans.map(p=><option key={p.id} value={p.id}>{p.name} v{p.version}</option>)}</select></label>
      <label>Público<textarea name="audience" required maxLength={500} /></label>
      <label>Condições<textarea name="conditions" required maxLength={2000} /></label>
      <label>Moeda<select name="currency"><option>BRL</option><option>USD</option><option>EUR</option></select></label>
      <label>Preço<input name="price" type="number" min="0" step=".01" required /></label>
      <label>Vigência inicial<input type="date" name="from" required /></label>
      <label>Vigência final opcional<input type="date" name="until" /></label>
      <label><input type="checkbox" name="confirmed" required />Confirmo a aprovação comercial</label>
      <button>Registrar decisão</button>
    </form>
    {offers.map(o=><p key={o.id}>{o.planName} · {o.currency} {o.price} · {o.effectiveFrom} · {o.audience} · {o.conditions}</p>)}
    <details><summary>Decisões de conexão</summary>
      <p>Registre apenas referências e escopos. Não inclua credenciais ou tokens.</p>
      {connections.map(c=><p key={c.id}>{c.area} · {c.provider} · {c.decision} · v{c.version} · {c.fallback}
        {c.area==='media' && <span> · {c.salesDecisionId===connections.find(x=>x.area==='sales')?.id
          ? 'Vinculada à decisão atual de vendas' : 'Reavaliar vínculo com vendas'}</span>}</p>)}
      <form className="data-form" onSubmit={async e=>{
        e.preventDefault(); const f=new FormData(e.currentTarget);
        try { await connectionDecisions(config,{area:String(f.get('area')),provider:String(f.get('provider')),
          accessModel:String(f.get('access')),scopes:String(f.get('scopes')),evidence:String(f.get('evidence')),
          fallback:String(f.get('fallback')),decision:String(f.get('decision')),confirmed:f.has('confirmed')});
          setMessage('Decisão registrada.'); setRevision(n=>n+1);
        } catch {setMessage('Confira a autorização e a decisão de vendas antes de avaliar mídia.');}
      }}>
        <label>Área<select name="area"><option value="sales">Vendas/CRM</option><option value="media">Mídia</option></select></label>
        <label>Fornecedor ou hipótese<input name="provider" required maxLength={160} /></label>
        <label>Modelo de acesso<textarea name="access" required maxLength={500} /></label>
        <label>Escopos<textarea name="scopes" required maxLength={2000} /></label>
        <label>Evidências da avaliação<textarea name="evidence" required maxLength={2000} /></label>
        <label>Contingência por exportação<textarea name="fallback" required maxLength={2000} /></label>
        <label>Decisão<select name="decision"><option value="proposed">Proposta</option><option value="approved">Aprovada</option>
          <option value="deferred">Adiada</option></select></label>
        <label><input type="checkbox" name="confirmed" required />Confirmo o registro</label><button>Registrar decisão</button>
      </form>
    </details>
    <form className="data-form" onSubmit={e => void publish(e, 'plans', f => ({
      code: f.get('code'), name: f.get('name'), features: Object.fromEntries(features.map(key => [key, {
        enabled: f.get(key) === 'on', limit: f.get(key) === 'on' && f.get('limit-' + key) ? Number(f.get('limit-' + key)) : null,
      }]))
    }))}>
      <h3>Publicar versão de plano</h3><label>Código<input name="code" required maxLength={80} /></label>
      <label>Nome<input name="name" required maxLength={160} /></label>
      {features.map(key => <fieldset key={key}><legend>{key}</legend>
        <label><input type="checkbox" name={key} /> Habilitar</label>
        {!['gamification', 'ai_coach'].includes(key) && <label>Limite total opcional<input type="number" min="0" name={'limit-' + key} /></label>}
      </fieldset>)}<button>Publicar versão</button>
    </form>
    <form className="data-form" onSubmit={e => void publish(e, 'achievements', f => ({ code: f.get('code'), name: f.get('name') }))}>
      <h3>Cadastrar conquista</h3><label>Código<input name="code" required maxLength={80} /></label>
      <label>Nome<input name="name" required maxLength={160} /></label><button>Cadastrar</button>
    </form>
    <form className="data-form" onSubmit={e => void publish(e, 'xp-rules', f => ({
      points: Number(f.get('points')), achievementId: f.get('achievement') || null,
      monthlyLimit:f.has('unlimited') ? null : Number(f.get('limit')),unlimited:f.has('unlimited'),
    }))}>
      <h3>Publicar regra de XP por conclusão de ação</h3>
      <label>Pontos aprovados<input name="points" type="number" min="1" required /></label>
      <label>Limite mensal de XP por pessoa<input name="limit" type="number" min="1" /></label>
      <label><input name="unlimited" type="checkbox" />Aprovar sem limite mensal</label>
      <label>Conquista opcional (ID)<input name="achievement" /></label><button>Publicar regra</button>
    </form>
  </section>;
}
