import { useEffect, useState, type FormEvent } from 'react';
import { AccessApiError, createAccountTenant, listOwnTenants, type AccessApiConfig, type TenantSummary } from '@/lib/access-api';

export function AccountDirectory({ config, onOpen, onSessionExpired }: {
  config: Pick<AccessApiConfig, 'baseUrl'>;
  onOpen: (tenantId: string) => void;
  onSessionExpired: () => void;
}) {
  const [companies, setCompanies] = useState<TenantSummary[] | null>(null);
  const [loadError, setLoadError] = useState(false);
  const [retry, setRetry] = useState(0);
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState('');

  useEffect(() => {
    let cancelled = false;
    listOwnTenants(config).then(
      data => { if (!cancelled) setCompanies(data); },
      failure => {
        if (cancelled) return;
        if (failure instanceof AccessApiError && failure.status === 401) onSessionExpired();
        else setLoadError(true);
      },
    );
    return () => { cancelled = true; };
  }, [config, onSessionExpired, retry]);

  async function create(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const fields = new FormData(event.currentTarget);
    const name = String(fields.get('name') ?? '').trim();
    const sector = String(fields.get('sector') ?? '').trim();
    if (!name || !sector) {
      setError('Informe o nome e o segmento.');
      return;
    }

    setError('');
    setBusy(true);
    try {
      const company = await createAccountTenant(config, { name, sector });
      onOpen(company.id);
    } catch (failure) {
      if (failure instanceof AccessApiError && failure.status === 401) onSessionExpired();
      else if (failure instanceof AccessApiError && failure.status === 409) {
        setError('Uma empresa já está disponível para esta conta.');
        setRetry(current => current + 1);
      } else setError('Não foi possível criar a empresa. Confira os dados e tente novamente.');
    } finally {
      setBusy(false);
    }
  }

  return <section className="insight-panel account-card">
    <h1>Minhas empresas</h1>
    {loadError ? <>
      <p role="alert">Não foi possível consultar suas empresas.</p>
      <button className="secondary-button" type="button" onClick={() => { setLoadError(false); setRetry(current => current + 1); }}>Tentar novamente</button>
    </> : companies === null ? <p role="status">Carregando empresas…</p> : companies.length ? <ul className="account-units">
      {companies.map(company => <li key={company.id}>
        <button className="secondary-button account-environment-link" type="button" onClick={() => onOpen(company.id)}>{company.name}</button>
        <span>{company.sector}</span>
      </li>)}
    </ul> : <>
      <p>Abra um convite recebido ou crie o espaço da sua empresa.</p>
      <form className="data-form" onSubmit={create}>
        <label>Nome da empresa<input name="name" required maxLength={160} autoComplete="organization" /></label>
        <label>Segmento<input name="sector" required maxLength={120} /></label>
        <button className="primary-button" type="submit" disabled={busy}>{busy ? 'Criando…' : 'Criar empresa'}</button>
      </form>
    </>}
    {error && <p className="account-error" role="alert">{error}</p>}
  </section>;
}
