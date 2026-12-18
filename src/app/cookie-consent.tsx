'use client';

import { useEffect, useRef, useState } from 'react';
import { allChoices, consentChangeEvent, currentCookieChoices, openCookiePreferencesEvent, saveCookieChoices, type CookieChoices } from '@/lib/consent';
import { cookieCategories, legalDocuments, type CookieCategory } from '@/lib/legal';
import './legal.css';

// Banner de cookies (LGPD art. 8º e Guia Orientativo de Cookies da ANPD, 2022):
// - categorias não necessárias começam desligadas (nada pré-marcado);
// - "Rejeitar" tem o mesmo peso visual de "Aceitar";
// - a escolha pode ser revista a qualquer momento pelo link "Preferências de cookies".
export function CookieConsent() {
  const [open, setOpen] = useState(false);
  const [customizing, setCustomizing] = useState(false);
  const [choices, setChoices] = useState<CookieChoices>(allChoices(false));
  const dialog = useRef<HTMLDivElement>(null);

  useEffect(() => {
    const current = currentCookieChoices();
    if (!current) setOpen(true);
    else setChoices(current);
    const reopen = () => { setChoices(currentCookieChoices() ?? allChoices(false)); setCustomizing(true); setOpen(true); };
    const sync = () => { const next = currentCookieChoices(); if (next) setChoices(next); };
    window.addEventListener(openCookiePreferencesEvent, reopen);
    window.addEventListener(consentChangeEvent, sync);
    return () => { window.removeEventListener(openCookiePreferencesEvent, reopen); window.removeEventListener(consentChangeEvent, sync); };
  }, []);

  useEffect(() => { if (open && customizing) dialog.current?.querySelector<HTMLElement>('input:not([disabled]), button')?.focus(); }, [open, customizing]);

  if (!open) return null;
  const decide = (next: CookieChoices, origin: string) => { saveCookieChoices(next, origin); setChoices(next); setOpen(false); setCustomizing(false); };

  return <div ref={dialog} className="cookie-consent" role="dialog" aria-modal="false" aria-labelledby="cookie-consent-title" onKeyDown={event => { if (event.key === 'Escape' && currentCookieChoices()) setOpen(false); }}>
    <div className="cookie-consent-body">
      <h2 id="cookie-consent-title">Sua privacidade</h2>
      <p>Usamos cookies e armazenamento local necessários para o ICF Hub funcionar. Outros tipos só são usados se você permitir. Saiba mais na <a href={legalDocuments.cookies.path}>Política de Cookies</a> e na <a href={legalDocuments.privacy.path}>Política de Privacidade</a>.</p>
      {customizing && <fieldset className="cookie-consent-options">
        <legend>Escolha por categoria</legend>
        {(Object.keys(cookieCategories) as CookieCategory[]).map(key => <label key={key} className="cookie-consent-option">
          <input type="checkbox" checked={key === 'necessary' || choices[key]} disabled={cookieCategories[key].required} onChange={event => setChoices({ ...choices, [key]: event.target.checked })} />
          <span><strong>{cookieCategories[key].label}{cookieCategories[key].required ? ' · sempre ativos' : ''}</strong><small>{cookieCategories[key].description}</small></span>
        </label>)}
      </fieldset>}
    </div>
    <div className="cookie-consent-actions">
      <button type="button" className="cookie-button" onClick={() => decide(allChoices(false), 'Banner')}>Rejeitar não necessários</button>
      {customizing
        ? <button type="button" className="cookie-button" onClick={() => decide(choices, 'Preferências')}>Salvar escolhas</button>
        : <button type="button" className="cookie-button cookie-button-ghost" onClick={() => setCustomizing(true)}>Personalizar</button>}
      <button type="button" className="cookie-button" onClick={() => decide(allChoices(true), 'Banner')}>Aceitar todos</button>
    </div>
  </div>;
}

export function CookiePreferencesLink({ className }: { className?: string }) {
  return <button type="button" className={className ?? 'legal-link-button'} onClick={() => window.dispatchEvent(new Event(openCookiePreferencesEvent))}>Preferências de cookies</button>;
}
