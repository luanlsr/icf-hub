'use client';
import { useRef } from 'react';
import { gsap, useGSAP, ScrollTrigger } from '../motion-engine/gsap';
import { scrub } from '../motion-engine/tokens';
import { setCore } from '../motion-engine/core-store';
import { management } from '../content';

// DOBRA 08 — Horizontal Scroll + Dashboard Animation.
// Desktop: a seção fica fixa e os módulos passam na horizontal; o módulo em foco
// ganha escala e luz, os outros recuam. Mobile: módulos empilhados (sem scroll
// horizontal obrigatório). Daqui até a dobra 20 o núcleo vira pano de fundo.
const bars = [[42, 58, 50, 66, 72], [70, 64, 82, 78, 75], [60, 72, 68, 80, 84], [55, 61, 70, 74, 88], [30, 38, 41, 49, 57]];

export function Management() {
  const root = useRef<HTMLElement>(null);

  useGSAP(() => {
    const el = root.current!;
    const radar = document.querySelector<HTMLElement>('[data-radar]');
    ScrollTrigger.create({
      trigger: el, start: 'top bottom', end: 'top top',
      onUpdate: self => setCore({ from: 'radar', fromAnchor: radar, to: 'scatter', toAnchor: null, t: self.progress, opacity: 1 - self.progress * 0.65, glow: 0.3 }),
    });

    const mm = gsap.matchMedia();
    mm.add('(min-width: 900px) and (prefers-reduced-motion: no-preference)', () => {
      const track = el.querySelector<HTMLElement>('[data-mgmt-track]')!;
      const panels = gsap.utils.toArray<HTMLElement>('[data-mgmt-panel]', el);
      const distance = () => track.scrollWidth - el.clientWidth + parseFloat(getComputedStyle(track).paddingLeft);
      const move = gsap.to(track, {
        x: () => -distance(), ease: 'none',
        scrollTrigger: { trigger: el, start: 'top top', end: () => `+=${distance()}`, pin: true, scrub: scrub.tight, anticipatePin: 1, invalidateOnRefresh: true },
      });
      panels.forEach(panel => {
        gsap.fromTo(panel, { scale: 0.9, opacity: 0.35 }, { scale: 1, opacity: 1, ease: 'none', scrollTrigger: { trigger: panel, containerAnimation: move, start: 'left 85%', end: 'left 35%', scrub: true } });
        gsap.to(panel, { scale: 0.92, opacity: 0.35, ease: 'none', scrollTrigger: { trigger: panel, containerAnimation: move, start: 'right 45%', end: 'right 5%', scrub: true } });
        gsap.from(panel.querySelectorAll('[data-mgmt-bar]'), { scaleY: 0, transformOrigin: 'bottom', stagger: 0.05, ease: 'power3.out', scrollTrigger: { trigger: panel, containerAnimation: move, start: 'left 70%', toggleActions: 'play none none reverse' } });
      });
    });
    mm.add('(max-width: 899px) and (prefers-reduced-motion: no-preference)', () => {
      gsap.utils.toArray<HTMLElement>('[data-mgmt-panel]', el).forEach(panel => {
        gsap.from(panel, { y: 40, opacity: 0, duration: 0.7, ease: 'expo.out', scrollTrigger: { trigger: panel, start: 'top 85%', once: true } });
      });
    });
    return () => mm.revert();
  }, { scope: root });

  return (
    <section ref={root} className="lp-mgmt" id="management" aria-labelledby="lp-mgmt-title">
      <div className="lp-mgmt-head">
        <p className="lp-overline">{management.overline}</p>
        <h2 id="lp-mgmt-title" className="lp-title">{management.title}</h2>
        <p className="lp-note">{management.note}</p>
      </div>
      <div className="lp-mgmt-viewport">
        <ol className="lp-mgmt-track" data-mgmt-track>
          {management.modules.map((mod, i) => (
            <li key={mod.id} className="lp-mgmt-panel" data-mgmt-panel>
              <header><span>{String(i + 1).padStart(2, '0')}</span><h3>{mod.name}</h3></header>
              <p>{mod.detail}</p>
              <dl className="lp-mgmt-kpis">
                {mod.kpis.map(([label, value]) => <div key={label}><dt>{label}</dt><dd>{value}</dd></div>)}
              </dl>
              <div className="lp-mgmt-chart" aria-hidden="true">
                {bars[i].map((h, b) => <i key={b} data-mgmt-bar style={{ height: `${h}%` }} />)}
              </div>
            </li>
          ))}
        </ol>
      </div>
    </section>
  );
}
