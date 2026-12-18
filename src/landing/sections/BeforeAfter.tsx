'use client';
import { useRef, useState } from 'react';
import { gsap, useGSAP } from '../motion-engine/gsap';
import { beforeAfter } from '../content';

// DOBRA 14 — Comparison Slider.
// O scroll faz uma primeira varredura de "antes" para "depois"; depois disso o
// controle é do visitante (arrastar ou teclado, via input range acessível).
export function BeforeAfter() {
  const root = useRef<HTMLElement>(null);
  const [split, setSplit] = useState(50);

  useGSAP(() => {
    const el = root.current!;
    const mm = gsap.matchMedia();
    mm.add('(prefers-reduced-motion: no-preference)', () => {
      const s = { v: 92 };
      setSplit(92);
      gsap.to(s, { v: 50, duration: 1.6, ease: 'power3.inOut', onUpdate: () => setSplit(Math.round(s.v)), scrollTrigger: { trigger: el.querySelector('.lp-ba'), start: 'top 65%', once: true } });
      gsap.from('[data-ba-copy] > *', { y: 30, opacity: 0, stagger: 0.08, duration: 0.7, ease: 'expo.out', scrollTrigger: { trigger: el, start: 'top 70%', once: true } });
    });
    return () => mm.revert();
  }, { scope: root });

  return (
    <section ref={root} className="lp-before" aria-labelledby="lp-ba-title">
      <div className="lp-ba-copy" data-ba-copy>
        <p className="lp-overline">{beforeAfter.overline}</p>
        <h2 id="lp-ba-title" className="lp-title">{beforeAfter.title}</h2>
      </div>
      <div className="lp-ba" style={{ '--split': `${split}%` } as React.CSSProperties}>
        <div className="lp-ba-side lp-ba-before">
          <h3>{beforeAfter.before.label}</h3>
          <ul>{beforeAfter.before.items.map((t, i) => <li key={t} style={{ '--r': `${(i % 2 ? 1 : -1) * (2 + i)}deg` } as React.CSSProperties}>{t}</li>)}</ul>
        </div>
        <div className="lp-ba-side lp-ba-after" aria-hidden={split > 96}>
          <h3>{beforeAfter.after.label}</h3>
          <ul>{beforeAfter.after.items.map(t => <li key={t}>{t}</li>)}</ul>
        </div>
        <span className="lp-ba-handle" aria-hidden="true"><i /></span>
        <input className="lp-ba-range" type="range" min={0} max={100} value={split} onChange={e => setSplit(Number(e.target.value))} aria-label="Comparar antes e depois do ICF Hub" />
      </div>
    </section>
  );
}
