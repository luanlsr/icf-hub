'use client';

import { useLayoutEffect, useRef, useState, type FormEvent } from 'react';
import ClickSpark, { type ClickSparkHandle } from '@/components/react-bits/ClickSpark';
import StarBorder from '@/components/react-bits/StarBorder';
import { GoldenLogo } from './hub-golden-logo';
import { loginHandoffKey } from './hub-entrance';
import { acceptDocuments, hasConsent } from '@/lib/consent';
import { legalDocuments } from '@/lib/legal';
import './hub-account.css';
import './hub-insights.css';
import './hub-login.css';
import './legal.css';

type Phase = 'form' | 'collapse' | 'logo';

const gold = '#f2c85d';

export function DemoLogin() {
  const [error, setError] = useState('');
  const [pending, setPending] = useState(false);
  const [phase, setPhase] = useState<Phase>('form');
  const [origin, setOrigin] = useState<DOMRect | null>(null);
  const submitArea = useRef<HTMLDivElement>(null);
  const spark = useRef<ClickSparkHandle>(null);
  const mark = useRef<HTMLDivElement>(null);
  const destination = useRef('/');

  const enter = (redirectTo: string) => {
    destination.current = redirectTo;
    const reduced = window.matchMedia('(prefers-reduced-motion: reduce)').matches;
    if (reduced || !submitArea.current) {
      window.location.assign(redirectTo);
      return;
    }
    // 1. O botão encolhe até virar um círculo dourado e solta faíscas.
    spark.current?.spark();
    setPhase('collapse');
    window.setTimeout(() => {
      setOrigin(submitArea.current?.querySelector('button')?.getBoundingClientRect() ?? null);
      setPhase('logo');
    }, 320);
  };

  // 2. O círculo vira a logo, que voa para o centro da tela e se desenha.
  useLayoutEffect(() => {
    if (phase !== 'logo') return;
    const logo = mark.current;
    const leave = window.setTimeout(() => window.location.assign(destination.current), 1500);
    if (logo?.animate && origin) {
      const end = logo.getBoundingClientRect();
      const x = origin.left + origin.width / 2 - (end.left + end.width / 2);
      const y = origin.top + origin.height / 2 - (end.top + end.height / 2);
      const scale = origin.height / end.width;
      logo.animate([
        { transform: `translate3d(${x}px,${y}px,0) scale(${scale})`, opacity: .4 },
        { transform: `translate3d(${x * .35}px,${y * .3}px,0) scale(${.5 + scale * .5})`, opacity: 1, offset: .55 },
        { transform: 'translate3d(0,0,0) scale(1)', opacity: 1 },
      ], { duration: 640, easing: 'cubic-bezier(.45,.04,.2,1)', fill: 'both' });
    }
    // 3. A tela seguinte continua a mesma animação até a logo pousar no menu.
    // Armazenamento de preferência: só com consentimento (Política de Cookies).
    if (hasConsent('preferences')) { try { window.sessionStorage.setItem(loginHandoffKey, '1'); } catch { /* segue sem a continuação */ } }
    return () => window.clearTimeout(leave);
  }, [phase, origin]);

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
        // Registro de ciência dos Termos e da Política vigentes (art. 8º, §2º e art. 9º).
        acceptDocuments(['terms', 'privacy'], String(form.get('email') ?? ''));
        enter(data.redirectTo);
        return;
      }
      setError(data.error ?? 'Não foi possível entrar.');
    } catch {
      setError('Não foi possível entrar. Verifique a conexão.');
    }
    setPending(false);
  };

  return <main className="account-page login-page" data-phase={phase}>
    <div className="account-content">
      <section className="insight-panel account-card login-card">
        <img src="/icons/ilimit.svg" width="36" height="38" alt="iLimit" />
        <h1>Entrar no ICF Hub</h1>
        <p>Ambiente de demonstração com dados fictícios. A conta define a visão: iLimit Management ou Portal do Cliente.</p>
        <form className="data-form" onSubmit={submit}>
          <label>E-mail<input name="email" type="email" autoComplete="username" required /></label>
          <label>Senha<input name="password" type="password" autoComplete="current-password" required /></label>
          <p className="login-legal">Ao entrar, você declara que leu e concorda com os <a href={legalDocuments.terms.path} target="_blank" rel="noreferrer">Termos de Uso</a> e está ciente da <a href={legalDocuments.privacy.path} target="_blank" rel="noreferrer">Política de Privacidade</a>.</p>
          {error && <p className="account-error" role="alert">{error}</p>}
          <div className="login-submit" ref={submitArea}>
            <ClickSpark ref={spark} sparkColor={[gold, '#fff0b0', '#d9ad3f']} sparkCount={12} sparkRadius={34} sparkSize={11} shape="star" glow={.6} duration={620}>
              <StarBorder type="submit" className="login-button" disabled={pending}
                color={gold} trailColor="#d9ad3f" backgroundColor="#d9ad3f" textColor="#00002d" borderColor="rgba(255,240,176,.35)"
                radius={12} thickness={1.5} glow={.8} hover="lap" clickPulse>
                <span className="login-button-label">{pending && phase === 'form' ? 'Entrando…' : 'Entrar'}</span>
              </StarBorder>
            </ClickSpark>
          </div>
        </form>
      </section>
    </div>
    {phase === 'logo' && <div className="hub-brand-stage login-stage" role="status" aria-label="Entrando no ICF Hub">
      <div className="brand-stage-background" aria-hidden="true" />
      <div className="brand-stage-mark" ref={mark}><GoldenLogo /></div>
      <span className="brand-stage-title">ICF Hub</span>
    </div>}
  </main>;
}
