'use client';
import { useRef } from 'react';
import { gsap, useGSAP, ScrollTrigger } from '../motion-engine/gsap';
import { scrub } from '../motion-engine/tokens';
import { setCore } from '../motion-engine/core-store';
import { manifesto } from '../content';

// DOBRA 02 — Text Fill + Dot Expansion.
// As palavras se preenchem com o scroll enquanto os dados dispersos convergem
// para o ponto final da frase. O ponto cresce, vira um painel dourado com a
// tese da página e se recolhe até o tamanho do núcleo, que segue para a dobra 06.
export function Manifesto() {
  const root = useRef<HTMLElement>(null);

  useGSAP(() => {
    const el = root.current!;
    const dot = el.querySelector<HTMLElement>('[data-dot]')!;
    const words = el.querySelectorAll('[data-fill]');
    const mm = gsap.matchMedia();

    mm.add('(prefers-reduced-motion: no-preference)', () => {
      // Escala em que o ponto cobre a tela e em que fica do tamanho do núcleo.
      const cover = () => (Math.hypot(window.innerWidth, window.innerHeight) * 2.1) / dot.offsetWidth;
      const coreSize = () => (Math.min(window.innerWidth, window.innerHeight) * 0.46) / dot.offsetWidth;

      const tl = gsap.timeline({
        scrollTrigger: {
          trigger: el, start: 'top top', end: '+=320%', pin: true, scrub: scrub.base, anticipatePin: 1, invalidateOnRefresh: true,
          onUpdate: self => {
            const p = self.progress;
            // 0–0.42: convergência dos dados para o ponto; depois o núcleo segue o ponto.
            setCore({ from: 'scatter', to: 'sphere', t: Math.min(1, 0.35 + (p / 0.42) * 0.65), toAnchor: dot, glow: 0.35 + Math.min(p, 0.5), opacity: 1 });
          },
        },
      });
      tl.fromTo(words, { opacity: 0.12 }, { opacity: 1, stagger: 0.4 / words.length, duration: 0.05, ease: 'none' }, 0)
        .to(dot, { scale: cover, duration: 0.2, ease: 'power2.in' }, 0.48)
        .to(words, { opacity: 0, duration: 0.06, ease: 'none' }, 0.6)
        .fromTo('[data-manifesto-reveal] > *', { y: 40, opacity: 0 }, { y: 0, opacity: 1, stagger: 0.04, duration: 0.08, ease: 'power3.out' }, 0.66)
        .to('[data-manifesto-reveal] > *', { y: -30, opacity: 0, stagger: 0.03, duration: 0.06, ease: 'none' }, 0.84)
        .to(dot, { scale: coreSize, duration: 0.1, ease: 'power3.inOut' }, 0.88)
        .to(dot, { opacity: 0, duration: 0.04, ease: 'none' }, 0.96);
    });

    mm.add('(prefers-reduced-motion: reduce)', () => {
      ScrollTrigger.create({ trigger: el, start: 'top bottom', end: 'bottom top', onUpdate: self => setCore({ from: 'scatter', to: 'sphere', t: Math.min(1, 0.35 + self.progress), toAnchor: dot, glow: 0.6 }) });
    });

    return () => mm.revert();
  }, { scope: root });

  const accent = new Set(manifesto.accent);
  const [first, second] = manifesto.lines;
  const secondWords = second.replace(/\.$/, '').split(' ');

  return (
    <section ref={root} className="lp-manifesto" aria-labelledby="lp-manifesto-title">
      <h2 id="lp-manifesto-title" className="lp-manifesto-text" data-manifesto-text>
        <span className="lp-manifesto-line">{first.split(' ').map((w, i) => <span key={i} data-fill className="lp-fill-word">{w} </span>)}</span>
        <span className="lp-manifesto-line">
          {secondWords.map((w, i) => <span key={i} data-fill className={`lp-fill-word${accent.has(w) && i > 0 && i < 6 ? ' is-accent' : ''}`}>{w}{i < secondWords.length - 1 ? ' ' : ''}</span>)}
          <span className="lp-dot-wrap"><span className="lp-dot" data-dot aria-hidden="true" /><span className="lp-visually-hidden">.</span></span>
        </span>
      </h2>
      <div className="lp-manifesto-reveal" data-manifesto-reveal>
        {manifesto.reveal.map(line => <p key={line}>{line}</p>)}
      </div>
    </section>
  );
}
