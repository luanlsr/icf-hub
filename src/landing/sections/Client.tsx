'use client';
import { useRef, useState } from 'react';
import { Flip } from 'gsap/Flip';
import { gsap, useGSAP, prefersReducedMotion } from '../motion-engine/gsap';
import { client } from '../content';

gsap.registerPlugin(Flip);

// DOBRA 09 — Bento Reveal + Interactive Hotspots + Card Expansion.
// O mosaico é montado em sequência. Passar o cursor acende o card (luz segue o
// cursor) e roda a microdemonstração; clicar expande o card com Flip.
function Visual({ id }: { id: string }) {
  switch (id) {
    case 'executiva': return <svg viewBox="0 0 120 60" aria-hidden="true"><circle cx="30" cy="30" r="20" className="b-track" /><circle cx="30" cy="30" r="20" className="b-ring" pathLength="100" strokeDasharray="49 100" /><rect x="62" y="16" width="48" height="8" rx="4" className="b-bar" /><rect x="62" y="30" width="34" height="8" rx="4" className="b-bar b-dim" /></svg>;
    case 'diagnostico': return <svg viewBox="0 0 120 60" aria-hidden="true"><polygon points="60,8 82,20 86,42 66,54 42,50 34,28 48,12" className="b-grid" /><polygon points="60,18 74,25 76,38 64,46 50,43 45,30 52,21" className="b-area" /></svg>;
    case 'indicadores': return <svg viewBox="0 0 120 60" aria-hidden="true"><path d="M6 48 L26 40 L46 44 L66 28 L86 32 L114 12" className="b-line" pathLength="1" /></svg>;
    case 'metas': return <svg viewBox="0 0 120 60" aria-hidden="true">{[72, 48, 88].map((w, i) => <g key={i}><rect x="8" y={10 + i * 16} width="104" height="7" rx="3.5" className="b-track-bar" /><rect x="8" y={10 + i * 16} width={w} height="7" rx="3.5" className="b-bar b-grow" /></g>)}</svg>;
    case 'planos': return <svg viewBox="0 0 120 60" aria-hidden="true">{[0, 1, 2].map(i => <g key={i}><rect x="8" y={8 + i * 17} width="12" height="12" rx="3" className={i < 2 ? 'b-check-on' : 'b-check'} /><rect x="28" y={12 + i * 17} width={70 - i * 12} height="5" rx="2.5" className="b-bar b-dim" /></g>)}</svg>;
    default: return <svg viewBox="0 0 120 60" aria-hidden="true">{[20, 28, 26, 36, 42, 52].map((h, i) => <rect key={i} x={10 + i * 18} y={56 - h} width="11" height={h} rx="2" className="b-bar b-col" />)}</svg>;
  }
}

export function Client() {
  const root = useRef<HTMLElement>(null);
  const [open, setOpen] = useState<string | null>(null);

  useGSAP(() => {
    const el = root.current!;
    const mm = gsap.matchMedia();
    mm.add('(prefers-reduced-motion: no-preference)', () => {
      gsap.from(el.querySelectorAll('[data-bento]'), { y: 50, opacity: 0, scale: 0.96, stagger: { each: 0.08, from: 'start' }, duration: 0.8, ease: 'expo.out', scrollTrigger: { trigger: el.querySelector('.lp-bento'), start: 'top 80%', once: true } });
      gsap.from('[data-client-copy] > *', { y: 30, opacity: 0, stagger: 0.08, duration: 0.7, ease: 'expo.out', scrollTrigger: { trigger: el, start: 'top 70%', once: true } });
    });
    return () => mm.revert();
  }, { scope: root });

  const toggle = (id: string) => {
    const grid = root.current?.querySelector('.lp-bento');
    if (!grid || prefersReducedMotion()) { setOpen(o => (o === id ? null : id)); return; }
    const state = Flip.getState(grid.querySelectorAll('[data-bento]'));
    setOpen(o => (o === id ? null : id));
    requestAnimationFrame(() => Flip.from(state, { duration: 0.6, ease: 'power3.inOut', absolute: false, nested: true }));
  };

  const spot = (event: React.PointerEvent<HTMLElement>) => {
    const rect = event.currentTarget.getBoundingClientRect();
    event.currentTarget.style.setProperty('--mx', `${event.clientX - rect.left}px`);
    event.currentTarget.style.setProperty('--my', `${event.clientY - rect.top}px`);
  };

  return (
    <section ref={root} className="lp-client" id="client" aria-labelledby="lp-client-title">
      <div className="lp-client-copy" data-client-copy>
        <p className="lp-overline">{client.overline}</p>
        <h2 id="lp-client-title" className="lp-title">{client.title}</h2>
      </div>
      <div className="lp-bento">
        {client.cards.map(card => (
          <article key={card.id} data-bento className={`lp-bento-card lp-bento-${card.id}${open === card.id ? ' is-open' : ''}`} onPointerMove={spot}>
            <button type="button" aria-expanded={open === card.id} onClick={() => toggle(card.id)}>
              <span className="lp-bento-visual"><Visual id={card.id} /></span>
              <strong>{card.name}</strong>
              <span className="lp-bento-detail">{card.detail}</span>
              <span className="lp-bento-more" aria-hidden="true">{open === card.id ? 'Fechar' : 'Ver mais'}</span>
            </button>
          </article>
        ))}
      </div>
    </section>
  );
}
