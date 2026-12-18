'use client';
import { useRef, useState } from 'react';
import { gsap, useGSAP, ScrollTrigger } from '../motion-engine/gsap';
import { scrub } from '../motion-engine/tokens';
import { setCore } from '../motion-engine/core-store';
import { scrollToTarget } from '../motion-engine/smooth-scroll';
import { dimensions } from '../content';
import { DimensionDemo } from '../components/DimensionDemo';

// DOBRA 06 — Sticky Storytelling + Scroll Scrubbing.
// O núcleo se divide em sete nós (órbita). O scroll ilumina uma dimensão por vez;
// no fim, os nós viram os vértices do radar que abre a dobra 07.
const STEPS_END = 0.86; // depois disso: transformação em radar

export function Dimensions() {
  const root = useRef<HTMLElement>(null);
  const trigger = useRef<ScrollTrigger | null>(null);
  const [active, setActive] = useState(0);
  const [radar, setRadar] = useState(false);

  useGSAP(() => {
    const el = root.current!;
    const orbit = el.querySelector<HTMLElement>('[data-orbit]')!;
    const eco = document.querySelector<HTMLElement>('[data-eco-orbit]');
    let current = 0, isRadar = false;

    // A órbita do ecossistema (dobra 05) desliza até a órbita das dimensões.
    ScrollTrigger.create({
      trigger: el, start: 'top bottom', end: 'top top',
      onUpdate: self => setCore({ from: 'orbit', fromAnchor: eco, to: 'orbit', toAnchor: orbit, t: self.progress, active: 0, glow: 0.8, opacity: 1 }),
    });

    const mm = gsap.matchMedia();
    const update = (p: number) => {
      const step = Math.min(dimensions.length - 1, Math.floor((Math.min(p, STEPS_END - 0.001) / STEPS_END) * dimensions.length));
      const radarT = Math.max(0, (p - STEPS_END) / (1 - STEPS_END));
      if (step !== current) { current = step; setActive(step); }
      if ((radarT > 0.5) !== isRadar) { isRadar = radarT > 0.5; setRadar(isRadar); }
      setCore(radarT > 0
        ? { from: 'orbit', to: 'radar', fromAnchor: orbit, toAnchor: orbit, t: radarT, active: step }
        : { from: 'orbit', to: 'orbit', fromAnchor: orbit, toAnchor: orbit, t: 1, active: step });
      el.style.setProperty('--lp-progress', String(Math.min(1, p / STEPS_END)));
    };

    mm.add('(prefers-reduced-motion: no-preference)', () => {
      trigger.current = ScrollTrigger.create({
        trigger: el, start: 'top top', end: () => `+=${window.innerHeight * 6.2}`, pin: true, scrub: scrub.tight, anticipatePin: 1, invalidateOnRefresh: true,
        onUpdate: self => update(self.progress),
      });
      gsap.from(el.querySelectorAll('[data-orbit-label]'), { scale: 0.6, opacity: 0, stagger: 0.06, duration: 0.7, ease: 'back.out(1.6)', scrollTrigger: { trigger: el, start: 'top 40%', once: true } });
    });

    // Movimento reduzido: sem fixar a seção; a dimensão é escolhida pelos botões.
    mm.add('(prefers-reduced-motion: reduce)', () => {
      trigger.current = null;
      ScrollTrigger.create({ trigger: el, start: 'top center', end: 'bottom center', onEnter: () => update(0) });
    });

    return () => mm.revert();
  }, { scope: root });

  const goTo = (index: number) => {
    const st = trigger.current;
    if (!st) { setActive(index); setCore({ active: index }); return; }
    const p = ((index + 0.5) / dimensions.length) * STEPS_END;
    scrollToTarget(st.start + (st.end - st.start) * p);
  };

  const d = dimensions[active];
  return (
    <section ref={root} className={`lp-dims${radar ? ' is-radar' : ''}`} id="dimensoes" aria-labelledby="lp-dims-title">
      <div className="lp-dims-copy">
        <p className="lp-overline">Metodologia ICF · Sete dimensões</p>
        <h2 id="lp-dims-title" className="lp-title">Sete dimensões. <span>Uma empresa inteira.</span></h2>
        <div className="lp-dim-stage" key={d.id} aria-live="polite">
          <p className="lp-dim-count"><b>{String(active + 1).padStart(2, '0')}</b> / 07</p>
          <h3 className="lp-dim-name">{d.name}</h3>
          <p className="lp-dim-verb">{d.verb}</p>
          <p className="lp-dim-desc">{d.description}</p>
          <ul className="lp-dim-signals">{d.signals.map(s => <li key={s}>{s}</li>)}</ul>
        </div>
        <DimensionDemo index={active} />
      </div>
      <div className="lp-dims-visual">
        <div className="lp-orbit" data-orbit>
          <span className="lp-orbit-hub" aria-hidden="true"><b>ICF</b><small>HUB</small></span>
          {dimensions.map((dim, i) => {
            const angle = -Math.PI / 2 + (i * Math.PI * 2) / dimensions.length;
            return (
              <span key={dim.id} data-orbit-label className={`lp-orbit-label${i === active ? ' is-active' : ''}`} style={{ '--x': Math.cos(angle).toFixed(3), '--y': Math.sin(angle).toFixed(3) } as React.CSSProperties} aria-hidden="true">
                <i>{i + 1}</i><span>{dim.name}</span>
              </span>
            );
          })}
        </div>
        <p className="lp-radar-caption" aria-hidden={!radar}>As sete dimensões viram os eixos do diagnóstico.</p>
      </div>
      <nav className="lp-dim-tabs" aria-label="Escolher dimensão">
        <span className="lp-dim-progress" aria-hidden="true"><i /></span>
        {dimensions.map((dim, i) => (
          <button key={dim.id} type="button" className={i === active ? 'is-active' : ''} aria-current={i === active ? 'step' : undefined} onClick={() => goTo(i)}>{dim.name}</button>
        ))}
      </nav>
    </section>
  );
}
