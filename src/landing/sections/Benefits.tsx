'use client';
import { useRef } from 'react';
import { gsap, useGSAP } from '../motion-engine/gsap';
import { benefits } from '../content';

// DOBRA 16 — Kinetic Typography + Mask Reveal.
// Duas faixas de palavras gigantes correm em sentidos opostos com o scroll;
// os benefícios entram por máscara.
export function Benefits() {
  const root = useRef<HTMLElement>(null);

  useGSAP(() => {
    const el = root.current!;
    const mm = gsap.matchMedia();
    mm.add('(prefers-reduced-motion: no-preference)', () => {
      const rows = gsap.utils.toArray<HTMLElement>('[data-kinetic]', el);
      rows.forEach((row, i) => gsap.fromTo(row, { xPercent: i ? -30 : 0 }, { xPercent: i ? 0 : -30, ease: 'none', scrollTrigger: { trigger: el, start: 'top bottom', end: 'bottom top', scrub: 0.6 } }));
      gsap.from(el.querySelectorAll('[data-benefit]'), { clipPath: 'inset(0 0 100% 0)', y: 30, stagger: 0.1, duration: 0.9, ease: 'expo.out', scrollTrigger: { trigger: el.querySelector('.lp-ben-grid'), start: 'top 80%', once: true } });
    });
    return () => mm.revert();
  }, { scope: root });

  const row = [...benefits.words, ...benefits.words];
  return (
    <section ref={root} className="lp-ben" aria-labelledby="lp-ben-title">
      <div className="lp-ben-copy">
        <p className="lp-overline">{benefits.overline}</p>
        <h2 id="lp-ben-title" className="lp-title">{benefits.title}</h2>
      </div>
      <div className="lp-kinetic" aria-hidden="true">
        <p data-kinetic>{row.map((w, i) => <span key={i}>{w}</span>)}</p>
        <p data-kinetic className="is-outline">{row.map((w, i) => <span key={i}>{w}</span>)}</p>
      </div>
      <ul className="lp-ben-grid">
        {benefits.items.map(b => <li key={b.name} data-benefit><strong>{b.name}</strong><span>{b.detail}</span></li>)}
      </ul>
    </section>
  );
}
