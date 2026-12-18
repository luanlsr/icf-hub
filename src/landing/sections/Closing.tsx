'use client';
import { useRef } from 'react';
import { gsap, useGSAP, ScrollTrigger } from '../motion-engine/gsap';
import { setCore } from '../motion-engine/core-store';
import { cta } from '../content';
import { MagneticButton } from '../components/MagneticButton';

// Fechamento provisório desta fase (substituído pelas dobras 19–22).
// O radar se recolhe num núcleo atrás do CTA: a narrativa converge na conversão.
export function Closing() {
  const root = useRef<HTMLElement>(null);
  useGSAP(() => {
    const el = root.current!;
    const anchor = el.querySelector<HTMLElement>('[data-core-anchor]');
    const radar = document.querySelector<HTMLElement>('[data-radar]');
    ScrollTrigger.create({
      trigger: el, start: 'top bottom', end: 'center center',
      onUpdate: self => setCore({ from: 'radar', to: 'sphere', fromAnchor: radar, toAnchor: anchor, t: self.progress, glow: 0.5 + self.progress * 0.6 }),
    });
    const mm = gsap.matchMedia();
    mm.add('(prefers-reduced-motion: no-preference)', () => {
      gsap.from(el.querySelectorAll('[data-closing] > *'), { y: 30, opacity: 0, stagger: 0.09, duration: 0.8, ease: 'expo.out', scrollTrigger: { trigger: el, start: 'top 60%', once: true } });
    });
    return () => mm.revert();
  }, { scope: root });

  return (
    <section ref={root} className="lp-closing" id="agendar" aria-labelledby="lp-closing-title">
      <span className="lp-core-anchor lp-closing-anchor" data-core-anchor aria-hidden="true" />
      <div className="lp-closing-copy" data-closing>
        <p className="lp-overline">Próximo passo</p>
        <h2 id="lp-closing-title" className="lp-title">O próximo nível da sua empresa começa com clareza.</h2>
        <p className="lp-lead">Transforme informações em decisões. Decisões em ações. Ações em evolução.</p>
        <MagneticButton href={cta.primary.href}>{cta.primary.label}</MagneticButton>
      </div>
      <footer className="lp-foot">
        <span>ICF Hub · uma plataforma iLimit baseada na metodologia ICF</span>
        <span>Prévia em construção · dados fictícios</span>
      </footer>
    </section>
  );
}
