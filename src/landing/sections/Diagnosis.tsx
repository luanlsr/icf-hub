'use client';
import { useEffect, useRef, useState } from 'react';
import { gsap, useGSAP, ScrollTrigger } from '../motion-engine/gsap';
import { coreState, setCore } from '../motion-engine/core-store';
import { diagnosis, dimensions } from '../content';

// DOBRA 07 (prévia) — Animated Radar Chart + Counter.
// O radar de partículas desce da dobra 06 e se assenta aqui; o SVG acrescenta
// eixos, rótulos e a área da meta. Valores fictícios, identificados na tela.
const goal = [0.82, 0.7, 0.66, 0.74, 0.78, 0.68, 0.64];
const current = [...coreState.values];
// Pontuação geral fictícia = média das sete dimensões (49 hoje, 72 na meta).
const score = (values: number[]) => Math.round((values.reduce((a, b) => a + b, 0) / values.length) * 100);
const SWITCH_AT = 0.45; // ponto do scroll fixado em que a camada passa de Atual para Meta

function polygon(values: number[], r: number) {
  return values.map((v, i) => {
    const a = -Math.PI / 2 + (i * Math.PI * 2) / values.length;
    return `${(Math.cos(a) * r * v).toFixed(1)},${(Math.sin(a) * r * v).toFixed(1)}`;
  }).join(' ');
}

export function Diagnosis() {
  const root = useRef<HTMLElement>(null);
  const [showGoal, setShowGoal] = useState(false);
  // Um único contador para a entrada e para as trocas Atual/Meta: cada tween
  // novo sobrescreve o anterior, então o número sempre termina no valor da camada.
  const counter = useRef({ v: score(current) });
  const target = useRef(score(current));
  const writeScore = () => {
    const el = root.current?.querySelector('[data-score]');
    if (el) el.textContent = String(Math.round(counter.current.v));
  };

  // Troca de camada (por clique ou scroll): o número conta até o novo valor e
  // o radar de partículas muda de forma junto com o polígono da meta.
  useEffect(() => {
    target.current = score(showGoal ? goal : current);
    setCore({ values: showGoal ? goal : current });
    if (counter.current.v === target.current) return;
    gsap.to(counter.current, { v: target.current, duration: 0.8, ease: 'power3.out', overwrite: true, onUpdate: writeScore });
  }, [showGoal]);
  useEffect(() => () => { gsap.killTweensOf(counter.current); }, []);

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
      // Seção fixada: rolar troca Atual → Meta (e volta ao subir). O clique
      // continua livre; o scroll só reaplica a camada ao cruzar o ponto de troca.
      let side = false;
      ScrollTrigger.create({
        trigger: el, start: 'top top', end: '+=120%', pin: true, anticipatePin: 1,
        onUpdate: self => { const next = self.progress >= SWITCH_AT; if (next !== side) { side = next; setShowGoal(next); } },
      });
      const tl = gsap.timeline({ scrollTrigger: { trigger: el, start: 'top 55%', once: true } });
      tl.from(el.querySelectorAll('[data-axis]'), { attr: { x2: 0, y2: 0 }, duration: 0.8, stagger: 0.05, ease: 'power3.out' })
        .from(el.querySelectorAll('[data-radar-label]'), { opacity: 0, y: 8, stagger: 0.05, duration: 0.5 }, 0.3)
        .fromTo(counter.current, { v: 0 }, { v: () => target.current, duration: 1.4, ease: 'power2.out', overwrite: true, onUpdate: writeScore, immediateRender: false }, 0.2)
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
          <small>Maturidade empresarial · {showGoal ? 'meta' : 'hoje'}</small>
          <strong aria-live="polite"><span data-score>{score(current)}</span><em>/100</em></strong>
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
