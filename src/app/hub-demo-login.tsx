'use client';

import { useState, type FormEvent } from 'react';
import { demoSignIn, type DemoSession } from '@/lib/demo-auth';
import './hub-account.css';

export function DemoLogin({ onSignIn }: { onSignIn: (session: DemoSession) => void }) {
  const [error, setError] = useState('');

  const submit = (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    const form = new FormData(event.currentTarget);
    const session = demoSignIn(String(form.get('email') ?? ''), String(form.get('password') ?? ''));
    if (session) onSignIn(session);
    else setError('E-mail ou senha não conferem com uma conta de demonstração.');
  };

  return <main className="account-page"><div className="account-content">
    <section className="insight-panel account-card">
      <img src="/icons/ilimit.svg" width="36" height="38" alt="iLimit" />
      <h1>Entrar no ICF Hub</h1>
      <p>Ambiente de demonstração com dados fictícios. A conta define a visão: iLimit Management ou Portal do Cliente.</p>
      <form className="data-form" onSubmit={submit}>
        <label>E-mail<input name="email" type="email" autoComplete="username" required /></label>
        <label>Senha<input name="password" type="password" autoComplete="current-password" required /></label>
        {error && <p className="account-error" role="alert">{error}</p>}
        <button className="primary-button" type="submit">Entrar</button>
      </form>
    </section>
  </div></main>;
}
