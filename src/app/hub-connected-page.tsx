'use client';

import Link from 'next/link';
import { accountApiConfig } from '@/lib/access-api';
import { HubAccount } from './hub-account';
import './hub-shell.css';
import './hub-insights.css';
import './hub-product-ui.css';

export function ConnectedWorkspacePage({ workspace }: { workspace: 'client' | 'management' }) {
  if (accountApiConfig) return <HubAccount config={accountApiConfig} workspace={workspace} />;
  return <main className="account-page"><div className="account-content">
    <section className="insight-panel account-card">
      <h1>{workspace === 'management' ? 'iLimit Management' : 'Portal do Cliente'}</h1>
      <p>O acesso conectado está desativado neste ambiente.</p>
      <Link className="secondary-button account-environment-link" href="/login">Abrir demonstração</Link>
    </section>
  </div></main>;
}
