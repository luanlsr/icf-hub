'use client';
import { useRef } from 'react';
import { gsap, useGSAP, ScrollTrigger } from '../motion-engine/gsap';
import { implementation } from '../content';

// DOBRA 15 — Scroll Timeline.
// Uma linha dourada é desenhada conforme a leitura avança e cada etapa acende
// quando a linha chega nela.
export function Implementation() {
  const root = useRef<HTMLElement>(null);

  useGSAP(() => {
    const el = root.current!;
    const mm = gsap.matchMedia();
    mm.add('(prefers-reduced-motion: no-preference)', () => {
      gsap.fromTo('[data-impl-line]', { scaleY: 0 }, { scaleY: 1, ease: 'none', scrollTrigger: { trigger: el.querySelector('.lp-impl-list'), start: 'top 60%', end: 'bottom 60%', scrub: true } });
      gsap.utils.toArray<HTMLElement>('[data-impl-step]', el).forEach(step => {
        ScrollTrigger.create({ trigger: step, start: 'top 60%', onToggle: self => step.classList.toggle('is-on', self.isActive || self.progress > 0), end: 'bottom -100%' });
        gsap.from(step.children, { y: 24, opacity: 0, stagger: 0.06, duration: 0.6, ease: 'expo.out', scrollTrigger: { trigger: step, start: 'top 80%', once: true } });
      });
    });
    mm.add('(prefers-reduced-motion: reduce)', () => { el.querySelectorAll('[data-impl-step]').forEach(s => s.classList.add('is-on')); });
    return () => mm.revert();
  }, { scope: root });

  return (
    <section ref={root} className="lp-impl" aria-labelledby="lp-impl-title">
      <div className="lp-impl-copy">
        <p className="lp-overline">{implementation.overline}</p>
        <h2 id="lp-impl-title" className="lp-title">{implementation.title}</h2>
      </div>
      <ol className="lp-impl-list">
        <span className="lp-impl-track" aria-hidden="true"><b data-impl-line /></span>
        {implementation.steps.map((s, i) => (
          <li key={s.name} className="lp-impl-step" data-impl-step>
            <span className="lp-impl-n">{String(i + 1).padStart(2, '0')}</span>
            <h3>{s.name}</h3>
            <p>{s.detail}</p>
          </li>
        ))}
      </ol>
    </section>
  );
}
