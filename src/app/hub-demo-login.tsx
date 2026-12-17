'use client';

import { useState, type FormEvent } from 'react';
import './hub-account.css';

export function DemoLogin() {
  const [error, setError] = useState('');
  const [pending, setPending] = useState(false);

  const submit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    const form = new FormData(event.currentTarget);
    setPending(true);
    setError('');
    try {
      const response = await fetch('/api/demo-auth', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ email: form.get('email'), password: form.get('password') }),
      });
      const data = await response.json() as { redirectTo?: string; error?: string };
      if (response.ok && data.redirectTo) {
        window.location.assign(data.redirectTo);
        return;
      }
      setError(data.error ?? 'Não foi possível entrar.');
    } catch {
      setError('Não foi possível entrar. Verifique a conexão.');
    }
    setPending(false);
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
        <button className="primary-button" type="submit" disabled={pending}>{pending ? 'Entrando…' : 'Entrar'}</button>
      </form>
    </section>
  </div></main>;
}
