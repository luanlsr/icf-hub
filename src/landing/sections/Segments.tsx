'use client';
import { useRef, useState, type KeyboardEvent } from 'react';
import { gsap, useGSAP } from '../motion-engine/gsap';
import { segments } from '../content';

// DOBRA 17 — Interactive Tabs + Content Morphing.
export function Segments() {
  const root = useRef<HTMLElement>(null);
  const [active, setActive] = useState(0);
  const seg = segments.items[active];

  useGSAP(() => {
    const mm = gsap.matchMedia();
    mm.add('(prefers-reduced-motion: no-preference)', () => {
      const tl = gsap.timeline({ scrollTrigger: { trigger: root.current, start: 'top 70%', once: true } });
      tl.from('[data-seg-copy] > *', { y: 24, opacity: 0, stagger: 0.06, duration: 0.6, ease: 'expo.out' })
        .from('[data-seg-panel]', { y: 30, opacity: 0, duration: 0.8, ease: 'expo.out' }, 0.1);
    });
    return () => mm.revert();
  }, { scope: root });

  const navigateTabs = (event: KeyboardEvent<HTMLDivElement>) => {
    const last = segments.items.length - 1;
    const nextByKey: Record<string, number> = {
      ArrowRight: active === last ? 0 : active + 1,
      ArrowLeft: active === 0 ? last : active - 1,
      Home: 0,
      End: last,
    };
    const next = nextByKey[event.key];
    if (typeof next !== 'number') return;
    event.preventDefault();
    setActive(next);
    event.currentTarget.querySelectorAll<HTMLButtonElement>('button')[next]?.focus();
  };

  return (
    <section ref={root} className="lp-seg" aria-labelledby="lp-seg-title">
      <div className="lp-seg-copy" data-seg-copy>
        <p className="lp-overline">{segments.overline}</p>
        <h2 id="lp-seg-title" className="lp-title">{segments.title}</h2>
      </div>
      <div className="lp-seg-tabs" role="tablist" aria-label="Segmentos" onKeyDown={navigateTabs}>
        {segments.items.map((s, i) => (
          <button key={s.name} type="button" role="tab" id={`lp-seg-tab-${i}`} aria-selected={i === active} aria-controls="lp-seg-panel" tabIndex={i === active ? 0 : -1} className={i === active ? 'is-active' : ''} onClick={() => setActive(i)}>{s.name}</button>
        ))}
      </div>
      <div className="lp-seg-panel" id="lp-seg-panel" role="tabpanel" tabIndex={0} aria-labelledby={`lp-seg-tab-${active}`} data-seg-panel>
        <h3>{seg.name}</h3>
        {seg.kpis.map((k, i) => (
          <div key={k} className="lp-seg-kpi"><span>{k}</span><i><b style={{ width: `${[72, 54, 63][i]}%` }} /></i></div>
        ))}
        <p className="lp-note">Exemplos de indicadores que o ICF Hub organiza para este segmento.</p>
      </div>
    </section>
  );
}
