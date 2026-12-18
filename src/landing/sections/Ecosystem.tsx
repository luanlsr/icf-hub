'use client';
import { useRef } from 'react';
import { gsap, useGSAP, ScrollTrigger } from '../motion-engine/gsap';
import { setCore } from '../motion-engine/core-store';
import { ecosystem } from '../content';

// DOBRA 05 — SVG Path Drawing + Data Flow.
// O anel do portal se reorganiza em núcleo + sete nós (forma "orbit", sem
// destaque). As linhas são desenhadas, as áreas aparecem e o núcleo se divide
// nos dois ambientes da plataforma. A mesma órbita segue para a dobra 06.
export function Ecosystem() {
  const root = useRef<HTMLElement>(null);

  useGSAP(() => {
    const el = root.current!;
    const orbit = el.querySelector<HTMLElement>('[data-eco-orbit]')!;
    const portal = document.querySelector<HTMLElement>('[data-portal]');
    ScrollTrigger.create({
      trigger: el, start: 'top bottom', end: 'center center',
      onUpdate: self => setCore({ from: 'ring', fromAnchor: portal, to: 'orbit', toAnchor: orbit, t: self.progress, active: -1, glow: 0.8, opacity: Math.max(0.3, self.progress) }),
    });
    const mm = gsap.matchMedia();
    mm.add('(prefers-reduced-motion: no-preference)', () => {
      const tl = gsap.timeline({ scrollTrigger: { trigger: el, start: 'top 55%', once: true } });
      tl.from('[data-eco-copy] > *', { y: 30, opacity: 0, stagger: 0.08, duration: 0.7, ease: 'expo.out' })
        .from(el.querySelectorAll('[data-eco-line]'), { strokeDashoffset: 1, duration: 0.9, stagger: 0.07, ease: 'power2.out' }, 0.2)
        .from(el.querySelectorAll('[data-eco-node]'), { scale: 0.6, opacity: 0, stagger: 0.07, duration: 0.6, ease: 'back.out(1.7)' }, 0.35)
        .from(el.querySelectorAll('[data-eco-env]'), { y: 30, opacity: 0, stagger: 0.12, duration: 0.7, ease: 'expo.out' }, 1.1);
    });
    return () => mm.revert();
  }, { scope: root });

  const n = ecosystem.nodes.length;
  return (
    <section ref={root} className="lp-eco" aria-labelledby="lp-eco-title">
      <div className="lp-eco-copy" data-eco-copy>
        <p className="lp-overline">{ecosystem.overline}</p>
        <h2 id="lp-eco-title" className="lp-title">{ecosystem.title}</h2>
        <p className="lp-lead">{ecosystem.lead}</p>
      </div>
      <div className="lp-eco-stage">
        <div className="lp-eco-orbit" data-eco-orbit>
          <svg viewBox="-100 -100 200 200" aria-hidden="true">
            {ecosystem.nodes.map((node, i) => {
              const a = -Math.PI / 2 + (i * Math.PI * 2) / n;
              return <line key={node} x1={(Math.cos(a) * 24).toFixed(1)} y1={(Math.sin(a) * 24).toFixed(1)} x2={(Math.cos(a) * 72).toFixed(1)} y2={(Math.sin(a) * 72).toFixed(1)} pathLength="1" className="lp-eco-line" data-eco-line />;
            })}
          </svg>
          <span className="lp-orbit-hub" aria-hidden="true"><b>ICF</b><small>HUB</small></span>
          <ul aria-label="Áreas conectadas ao ICF Hub">
            {ecosystem.nodes.map((node, i) => {
              const a = -Math.PI / 2 + (i * Math.PI * 2) / n;
              return <li key={node} data-eco-node className="lp-eco-node" style={{ '--x': Math.cos(a).toFixed(3), '--y': Math.sin(a).toFixed(3) } as React.CSSProperties}>{node}</li>;
            })}
          </ul>
        </div>
        <div className="lp-eco-envs">
          {ecosystem.environments.map(env => (
            <article key={env.name} className="lp-eco-env" data-eco-env>
              <strong>{env.name}</strong><span>{env.detail}</span>
            </article>
          ))}
        </div>
      </div>
    </section>
  );
}
