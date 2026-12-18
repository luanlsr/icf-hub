'use client';
import { useRef } from 'react';
import { gsap, useGSAP, ScrollTrigger } from '../motion-engine/gsap';
import { scrub } from '../motion-engine/tokens';
import { setCore } from '../motion-engine/core-store';
import { solution } from '../content';
import { HeroDashboard } from '../components/HeroDashboard';

// DOBRA 04 — Portal Transition + Zoom Through + Image Expansion.
// O ponto dourado vira um anel (portal). A câmera atravessa o anel e o painel
// do ICF Hub é revelado por uma máscara circular, inicializando módulo a módulo.
export function Solution() {
  const root = useRef<HTMLElement>(null);

  useGSAP(() => {
    const el = root.current!;
    const portal = el.querySelector<HTMLElement>('[data-portal]')!;
    const point = document.querySelector<HTMLElement>('[data-problem-point]');
    const screen = el.querySelector<HTMLElement>('[data-portal-screen]')!;

    ScrollTrigger.create({
      trigger: el, start: 'top bottom', end: 'top top',
      onUpdate: self => setCore({ from: 'sphere', fromAnchor: point, to: 'ring', toAnchor: portal, t: self.progress, glow: 0.9, opacity: 1 }),
    });

    const mm = gsap.matchMedia();
    mm.add('(prefers-reduced-motion: no-preference)', () => {
      gsap.set(screen, { clipPath: 'circle(0% at 50% 50%)', scale: 0.7 });
      const items = screen.querySelectorAll('[data-dash-item], [data-float]');
      const tl = gsap.timeline({
        scrollTrigger: {
          trigger: el, start: 'top top', end: '+=240%', pin: true, scrub: scrub.base, anticipatePin: 1,
          onUpdate: self => {
            const p = self.progress;
            // O anel segue o portal enquanto cresce e some quando a câmera o atravessa.
            setCore({ from: 'ring', to: 'ring', fromAnchor: portal, toAnchor: portal, t: 1, opacity: p < 0.4 ? 1 : Math.max(0.15, 1 - (p - 0.4) * 3), glow: 0.9 });
          },
        },
      });
      tl.fromTo(portal, { scale: 0.08 }, { scale: 1, duration: 0.3, ease: 'power2.out' }, 0)
        .to(portal, { scale: 5, duration: 0.3, ease: 'power2.in' }, 0.32)
        .to(screen, { clipPath: 'circle(75% at 50% 50%)', scale: 1, duration: 0.34, ease: 'power2.inOut' }, 0.36)
        .from(items, { opacity: 0.08, y: 14, stagger: 0.025, duration: 0.08 }, 0.66)
        .from(screen.querySelectorAll('[data-bar]'), { scaleX: 0, transformOrigin: 'left center', stagger: 0.015, duration: 0.1 }, 0.72)
        .from('[data-solution-copy] > *', { y: 40, opacity: 0, stagger: 0.04, duration: 0.1 }, 0.62);
    });
    return () => mm.revert();
  }, { scope: root });

  return (
    <section ref={root} className="lp-solution" aria-labelledby="lp-solution-title">
      <span className="lp-portal" data-portal aria-hidden="true" />
      <div className="lp-solution-copy" data-solution-copy>
        <p className="lp-overline">{solution.overline}</p>
        <h2 id="lp-solution-title" className="lp-title">{solution.title}</h2>
        <p className="lp-lead">{solution.lead}</p>
      </div>
      <div className="lp-portal-screen" data-portal-screen>
        <HeroDashboard />
      </div>
    </section>
  );
}
