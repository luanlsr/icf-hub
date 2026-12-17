import Link from 'next/link';
import { useEffect, useState } from 'react';
import { AccessApiError, getManagementWorkspace, type AccessApiConfig, type ManagementWorkspace } from '@/lib/access-api';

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
    </div>}
    <Link className="secondary-button account-environment-link" href="/cliente">Abrir Portal do Cliente</Link>
  </section>;
}
