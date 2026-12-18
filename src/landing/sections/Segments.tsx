'use client';
import { useRef, useState } from 'react';
import { gsap, useGSAP, prefersReducedMotion } from '../motion-engine/gsap';
import { segments } from '../content';

// DOBRA 17 — Interactive Tabs + Content Morphing.
// Cada segmento troca o painel: os indicadores saem e os novos entram em cascata.
export function Segments() {
  const root = useRef<HTMLElement>(null);
  const [active, setActive] = useState(0);
  const seg = segments.items[active];

  const { contextSafe } = useGSAP(() => {
    const mm = gsap.matchMedia();
    mm.add('(prefers-reduced-motion: no-preference)', () => {
      const tl = gsap.timeline({ scrollTrigger: { trigger: root.current, start: 'top 70%', once: true } });
      tl.from('[data-seg-copy] > *', { y: 24, opacity: 0, stagger: 0.06, duration: 0.6, ease: 'expo.out' })
        .from('[data-seg-panel]', { y: 30, opacity: 0, duration: 0.8, ease: 'expo.out' }, 0.1);
    });
    return () => mm.revert();
  }, { scope: root });

  const pick = contextSafe((i: number) => {
    if (i === active) return;
    const panel = root.current?.querySelector('[data-seg-panel]');
    if (!panel || prefersReducedMotion()) { setActive(i); return; }
    gsap.to(panel.children, { y: -12, opacity: 0, stagger: 0.03, duration: 0.18, ease: 'power2.in', onComplete: () => {
      setActive(i);
      requestAnimationFrame(() => gsap.fromTo(panel.children, { y: 16, opacity: 0 }, { y: 0, opacity: 1, stagger: 0.05, duration: 0.45, ease: 'expo.out' }));
    } });
  });

  return (
    <section ref={root} className="lp-seg" aria-labelledby="lp-seg-title">
      <div className="lp-seg-copy" data-seg-copy>
        <p className="lp-overline">{segments.overline}</p>
        <h2 id="lp-seg-title" className="lp-title">{segments.title}</h2>
      </div>
      <div className="lp-seg-tabs" role="tablist" aria-label="Segmentos">
        {segments.items.map((s, i) => (
          <button key={s.name} type="button" role="tab" id={`lp-seg-tab-${i}`} aria-selected={i === active} aria-controls="lp-seg-panel" data-seg-tab className={i === active ? 'is-active' : ''} onClick={() => pick(i)}>{s.name}</button>
        ))}
      </div>
      <div className="lp-seg-panel" id="lp-seg-panel" role="tabpanel" aria-labelledby={`lp-seg-tab-${active}`} data-seg-panel>
        <h3>{seg.name}</h3>
        {seg.kpis.map((k, i) => (
          <div key={k} className="lp-seg-kpi"><span>{k}</span><i><b style={{ width: `${[72, 54, 63][i]}%` }} /></i></div>
        ))}
        <p className="lp-note">Exemplos de indicadores que o ICF Hub organiza para este segmento.</p>
      </div>
    </section>
  );
}
