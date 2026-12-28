import Link from 'next/link';
import { useEffect, useState, type FormEvent } from 'react';
import { AccessApiError, getManagementWorkspace, readSupportWorkspace, type AccessApiConfig, type ManagementWorkspace, type SupportRead } from '@/lib/access-api';
import { PortfolioWorkspace } from './hub-portfolio-workspace';
import { CatalogGovernance } from './hub-catalog-governance';
import { CommercialCrm } from './hub-commercial-crm';
import { InternalWork } from './hub-internal-work';

type ManagementResult = ManagementWorkspace | 'denied' | 'unavailable' | null;

export function AccountManagement({ config, showWorkspace, onSessionExpired }: {
  config: Pick<AccessApiConfig, 'baseUrl'>;
  showWorkspace: boolean;
  onSessionExpired: () => void;
}) {
  const [result, setResult] = useState<ManagementResult>(null);
  const [revision, setRevision] = useState(0);

  useEffect(() => {
    let cancelled = false;
    getManagementWorkspace(config).then(workspace => {
      if (!cancelled) setResult(workspace);
    }, error => {
      if (cancelled) return;
      if (error instanceof AccessApiError && error.status === 401) onSessionExpired();
      else setResult(error instanceof AccessApiError && error.status === 403 ? 'denied' : 'unavailable');
    });
    return () => { cancelled = true; };
  }, [config, onSessionExpired, revision]);

  if (!showWorkspace) {
    return result && typeof result === 'object'
      ? <Link className="secondary-button account-environment-link" href="/management">Abrir iLimit Management</Link>
      : null;
  }

  return <section className="insight-panel account-card">
    <h1>iLimit Management</h1>
    {result === null && <p role="status">Verificando acesso à iLimit…</p>}
    {result === 'denied' && <p role="alert">Sua conta precisa de um vínculo interno ativo para acessar este ambiente.</p>}
    {result === 'unavailable' && <>
      <p role="alert">Não foi possível consultar o acesso da equipe.</p>
      <button type="button" className="secondary-button" onClick={() => { setResult(null); setRevision(value => value + 1); }}>Tentar novamente</button>
    </>}
    {result && typeof result === 'object' && <div>
      <p>Organização: {result.organizationName}</p>
      <p>Papel interno: {result.roleName}</p>
      <CommercialCrm config={config} org={result.organizationId} canGovern={['administrator','admin'].includes(result.roleCode.toLowerCase())} onSessionExpired={onSessionExpired} />
      <InternalWork config={config} org={result.organizationId} onSessionExpired={onSessionExpired} />
      {['manager', 'administrator', 'admin', 'gestor', 'consultant', 'consultor'].includes(result.roleCode.toLowerCase()) &&
        <PortfolioWorkspace config={config} canManage={['manager', 'administrator', 'admin', 'gestor'].includes(result.roleCode.toLowerCase())}
          canGovern={['administrator', 'admin'].includes(result.roleCode.toLowerCase())} onSessionExpired={onSessionExpired} />}
      {['administrator', 'admin'].includes(result.roleCode.toLowerCase()) &&
        <CatalogGovernance config={config} onSessionExpired={onSessionExpired} />}
      {['support', 'suporte'].includes(result.roleCode.toLowerCase()) && <SupportWorkspace config={config} onSessionExpired={onSessionExpired} />}
    </div>}
    <Link className="secondary-button account-environment-link" href="/cliente">Abrir Portal do Cliente</Link>
  </section>;
}

function SupportWorkspace({ config, onSessionExpired }: { config: Pick<AccessApiConfig, 'baseUrl'>; onSessionExpired: () => void }) {
  const [data, setData] = useState<SupportRead | null>(null);
  const [message, setMessage] = useState('');
  const [busy, setBusy] = useState(false);

  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const fields = new FormData(event.currentTarget);
    const tenantId = String(fields.get('tenantId') ?? '').trim();
    const scope = fields.get('scope') === 'estrutura' ? 'estrutura' : 'empresa';
    setData(null);
    setMessage('');
    setBusy(true);
    try {
      setData(await readSupportWorkspace(config, tenantId, scope));
    } catch (error) {
      if (error instanceof AccessApiError && error.status === 401) onSessionExpired();
      else setMessage(error instanceof AccessApiError && error.status === 403
        ? 'Acesso negado. Confira a concessão, o escopo e a validade.' : 'Não foi possível consultar a empresa.');
    } finally { setBusy(false); }
  }

  return <section className="account-card">
    <h2>Consulta de suporte</h2>
    <p>Consulta somente de leitura, disponível durante uma concessão válida.</p>
    <form className="data-form" onSubmit={submit}>
      <label>Identificador da empresa<input name="tenantId" required pattern="[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}" /></label>
      <label>Escopo<select name="scope"><option value="empresa">Empresa</option><option value="estrutura">Estrutura e filiais</option></select></label>
      <button className="primary-button" disabled={busy} type="submit">{busy ? 'Consultando…' : 'Consultar'}</button>
    </form>
    {message && <p role="alert">{message}</p>}
    {data && <div role="status">
      {data.company && <p>{data.company.name} · {data.company.sector}</p>}
      {data.units.length ? <ul>{data.units.map(unit => <li key={unit.id}>{unit.name} · {unit.location}</li>)}</ul> : <p>Nenhuma filial cadastrada.</p>}
    </div>}
  </section>;
}
