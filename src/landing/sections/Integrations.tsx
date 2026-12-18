'use client';
import { useRef } from 'react';
import { gsap, useGSAP } from '../motion-engine/gsap';
import { integrations } from '../content';

// DOBRA 10 — Data Flow Animation + SVG Path Drawing.
// As fontes entram pela esquerda, os caminhos são desenhados e pulsos de dados
// correm até o núcleo; do núcleo saem análise, diagnóstico e estratégia.
const inY = [40, 100, 160, 220];
const outY = [70, 130, 190];

export function Integrations() {
  const root = useRef<HTMLElement>(null);

  useGSAP(() => {
    const el = root.current!;
    const mm = gsap.matchMedia();
    mm.add('(prefers-reduced-motion: no-preference)', () => {
      const tl = gsap.timeline({ scrollTrigger: { trigger: el.querySelector('.lp-flow'), start: 'top 75%', once: true } });
      tl.from('[data-int-copy] > *', { y: 30, opacity: 0, stagger: 0.08, duration: 0.7, ease: 'expo.out' })
        .from(el.querySelectorAll('[data-flow-src]'), { x: -30, opacity: 0, stagger: 0.08, duration: 0.6, ease: 'expo.out' }, 0.2)
        .from(el.querySelectorAll('[data-flow-path]'), { strokeDashoffset: 1, stagger: 0.06, duration: 0.9, ease: 'power2.out' }, 0.4)
        .from(el.querySelector('[data-flow-core]'), { scale: 0.4, opacity: 0, transformOrigin: '50% 50%', duration: 0.7, ease: 'back.out(1.8)' }, 0.8)
        .from(el.querySelectorAll('[data-flow-out]'), { x: 30, opacity: 0, stagger: 0.1, duration: 0.6, ease: 'expo.out' }, 1.1)
        .add(() => el.classList.add('is-flowing'), 1.2);
    });
    mm.add('(prefers-reduced-motion: reduce)', () => { el.classList.add('is-static'); });
    return () => mm.revert();
  }, { scope: root });

  return (
    <section ref={root} className="lp-int" aria-labelledby="lp-int-title">
      <div className="lp-int-copy" data-int-copy>
        <p className="lp-overline">{integrations.overline}</p>
        <h2 id="lp-int-title" className="lp-title">{integrations.title}</h2>
        <p className="lp-lead">{integrations.lead}</p>
        <p className="lp-roadmap"><span>Roadmap</span>{integrations.note}</p>
      </div>
      <div className="lp-flow">
        <ul className="lp-flow-col lp-flow-in" aria-label="Fontes de dados">
          {integrations.sources.map(s => <li key={s} data-flow-src>{s}</li>)}
        </ul>
        <svg className="lp-flow-svg" viewBox="0 0 400 260" preserveAspectRatio="none" aria-hidden="true">
          {inY.map(y => <path key={`i${y}`} d={`M0 ${y} C 110 ${y}, 110 130, 170 130`} pathLength="1" className="lp-flow-path" data-flow-path />)}
          {outY.map(y => <path key={`o${y}`} d={`M230 130 C 290 130, 290 ${y}, 400 ${y}`} pathLength="1" className="lp-flow-path" data-flow-path />)}
          {inY.map(y => <path key={`pi${y}`} d={`M0 ${y} C 110 ${y}, 110 130, 170 130`} pathLength="1" className="lp-flow-pulse" />)}
          {outY.map(y => <path key={`po${y}`} d={`M230 130 C 290 130, 290 ${y}, 400 ${y}`} pathLength="1" className="lp-flow-pulse lp-flow-pulse-out" />)}
          <g data-flow-core>
            <circle cx="200" cy="130" r="34" className="lp-flow-core" />
            <text x="200" y="134" textAnchor="middle" className="lp-flow-core-label">ICF</text>
          </g>
        </svg>
        <ul className="lp-flow-col lp-flow-out" aria-label="O que o ICF Hub entrega">
          {integrations.outputs.map(s => <li key={s} data-flow-out>{s}</li>)}
        </ul>
      </div>
    </section>
  );
}
