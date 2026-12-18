'use client';
import { useRef, useState } from 'react';
import { gsap, useGSAP, ScrollTrigger } from '../motion-engine/gsap';
import { countTo } from '../motion-engine/presets';
import { coreState, setCore } from '../motion-engine/core-store';
import { diagnosis, dimensions } from '../content';

// DOBRA 07 (prévia) — Animated Radar Chart + Counter.
// O radar de partículas desce da dobra 06 e se assenta aqui; o SVG acrescenta
// eixos, rótulos e a área da meta. Valores fictícios, identificados na tela.
const goal = [0.82, 0.7, 0.66, 0.74, 0.78, 0.68, 0.64];

function polygon(values: number[], r: number) {
  return values.map((v, i) => {
    const a = -Math.PI / 2 + (i * Math.PI * 2) / values.length;
    return `${(Math.cos(a) * r * v).toFixed(1)},${(Math.sin(a) * r * v).toFixed(1)}`;
  }).join(' ');
}

export function Diagnosis() {
  const root = useRef<HTMLElement>(null);
  const [showGoal, setShowGoal] = useState(false);

  useGSAP(() => {
    const el = root.current!;
    const anchor = el.querySelector<HTMLElement>('[data-radar]')!;
    const orbit = document.querySelector<HTMLElement>('[data-orbit]');
    ScrollTrigger.create({
      trigger: el, start: 'top bottom', end: 'center center',
      onUpdate: self => setCore({ from: 'radar', to: 'radar', fromAnchor: orbit, toAnchor: anchor, t: self.progress, glow: 0.5, opacity: 1 }),
    });
    const mm = gsap.matchMedia();
    mm.add('(prefers-reduced-motion: no-preference)', () => {
      const tl = gsap.timeline({ scrollTrigger: { trigger: el, start: 'top 55%', once: true } });
      tl.from(el.querySelectorAll('[data-axis]'), { attr: { x2: 0, y2: 0 }, duration: 0.8, stagger: 0.05, ease: 'power3.out' })
        .from(el.querySelectorAll('[data-radar-label]'), { opacity: 0, y: 8, stagger: 0.05, duration: 0.5 }, 0.3)
        .add(countTo(el.querySelector('[data-score]')!, 49), 0.2)
        .from(el.querySelectorAll('[data-diag-copy] > *'), { y: 26, opacity: 0, stagger: 0.08, duration: 0.7, ease: 'expo.out' }, 0);
    });
    return () => mm.revert();
  }, { scope: root });

  const R = 120;
  return (
    <section ref={root} className="lp-diag" id="diagnostico" aria-labelledby="lp-diag-title">
      <div className="lp-diag-copy" data-diag-copy>
        <p className="lp-overline">Diagnóstico empresarial</p>
        <h2 id="lp-diag-title" className="lp-title">{diagnosis.title}</h2>
        <p className="lp-lead">{diagnosis.lead}</p>
        <div className="lp-diag-score">
          <small>Maturidade empresarial</small>
          <strong><span data-score>49</span><em>/100</em></strong>
          <div className="lp-toggle" role="group" aria-label="Camada do gráfico">
            <button type="button" aria-pressed={!showGoal} onClick={() => setShowGoal(false)}>Atual</button>
            <button type="button" aria-pressed={showGoal} onClick={() => setShowGoal(true)}>Meta</button>
          </div>
        </div>
        <p className="lp-note">{diagnosis.note}</p>
      </div>
      <figure className="lp-radar" data-radar>
        <svg viewBox="-170 -160 340 320" role="img" aria-label={`Radar fictício de maturidade: ${dimensions.map((d, i) => `${d.name} ${Math.round(coreState.values[i] * 100)}`).join(', ')}`}>
          {[1, 2, 3].map(level => <polygon key={level} points={polygon(Array(7).fill(level / 3), R)} className="lp-radar-grid" />)}
          {dimensions.map((d, i) => {
            const a = -Math.PI / 2 + (i * Math.PI * 2) / 7;
            const x = Math.cos(a) * R, y = Math.sin(a) * R;
            return (
              <g key={d.id}>
                <line x1="0" y1="0" x2={x.toFixed(1)} y2={y.toFixed(1)} className="lp-radar-axis" data-axis />
                <text x={(x * 1.22).toFixed(1)} y={(y * 1.18 + 4).toFixed(1)} textAnchor="middle" className="lp-radar-label" data-radar-label>{d.name}</text>
              </g>
            );
          })}
          <polygon points={polygon(goal, R)} className={`lp-radar-goal${showGoal ? ' is-on' : ''}`} />
        </svg>
      </figure>
    </section>
  );
}
