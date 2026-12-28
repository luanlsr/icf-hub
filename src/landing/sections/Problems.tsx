'use client';
import { useRef } from 'react';
import { gsap, useGSAP, ScrollTrigger } from '../motion-engine/gsap';
import { scrub } from '../motion-engine/tokens';
import { setCore } from '../motion-engine/core-store';
import { problems } from '../content';

// DOBRA 03 — Card Stacking + Text Morphing.
// As ferramentas chegam organizadas, se amontoam no centro e convergem para
// um ponto dourado. O núcleo se desfaz em dados soltos (complexidade) e se
// refaz nesse ponto, que vira o portal da dobra 04.
export function Problems() {
  const root = useRef<HTMLElement>(null);

  useGSAP(() => {
    const el = root.current!;
    const point = el.querySelector<HTMLElement>('[data-problem-point]')!;
    const dot = document.querySelector<HTMLElement>('[data-dot]');
    const cards = gsap.utils.toArray<HTMLElement>('[data-problem-card]', el);
    const words = gsap.utils.toArray<HTMLElement>('[data-morph-word]', el);

    // Entrada: a esfera do manifesto se desfaz em dados dispersos.
    ScrollTrigger.create({
      trigger: el, start: 'top bottom', end: 'top top',
      onUpdate: self => setCore({ from: 'sphere', fromAnchor: dot, to: 'scatter', toAnchor: null, t: self.progress, glow: 0.5, opacity: 1 }),
    });

    const mm = gsap.matchMedia();
    mm.add('(prefers-reduced-motion: no-preference)', () => {
      // Distância de cada card até o centro da cena (recalculada no resize).
      // Usa a posição de layout (offset), que ignora os transforms do GSAP.
      // Os cards são centrados no ponto (left/top) pela propriedade CSS `translate`.
      const toCenter = (card: HTMLElement, axis: 'x' | 'y') =>
        axis === 'x' ? el.clientWidth / 2 - card.offsetLeft : el.clientHeight * 0.54 - card.offsetTop;
      gsap.set(words.slice(1), { yPercent: 100, opacity: 0 });

      const tl = gsap.timeline({
        scrollTrigger: {
          trigger: el, start: 'top top', end: '+=260%', pin: true, scrub: scrub.base, anticipatePin: 1, invalidateOnRefresh: true,
          onUpdate: self => {
            const p = self.progress;
            const t = Math.max(0, (p - 0.7) / 0.28);
            setCore({ from: 'scatter', to: 'sphere', fromAnchor: null, toAnchor: point, t: Math.min(1, t), glow: 0.4 + t * 0.6 });
          },
        },
      });
      tl.from(cards, {
        x: (i: number) => (i % 2 ? 1 : -1) * window.innerWidth * 0.6,
        y: (i: number) => (i % 3 - 1) * window.innerHeight * 0.5,
        rotate: (i: number) => (i % 2 ? 14 : -14), opacity: 0, stagger: 0.03, duration: 0.22, ease: 'power3.out',
      }, 0)
        // Complexidade: os cards se amontoam e se sobrepõem.
        .to(cards, {
          x: (i: number, c: HTMLElement) => toCenter(c, 'x') * 0.55 + (i - 3) * 14,
          y: (i: number, c: HTMLElement) => toCenter(c, 'y') * 0.55 + ((i * 37) % 40) - 20,
          rotate: (i: number) => ((i * 53) % 24) - 12, duration: 0.3, stagger: 0.02, ease: 'power1.inOut',
        }, 0.34)
        // Sobrecarga: tudo converge para um único ponto.
        .to(cards, { x: (_: number, c: HTMLElement) => toCenter(c, 'x'), y: (_: number, c: HTMLElement) => toCenter(c, 'y'), scale: 0.05, opacity: 0, rotate: 0, duration: 0.18, stagger: 0.012, ease: 'power3.in' }, 0.72)
        .to('[data-problem-copy]', { opacity: 0, y: -40, duration: 0.1 }, 0.72)
        .fromTo(point, { scale: 0 }, { scale: 1, duration: 0.08, ease: 'back.out(2)' }, 0.9);

      // Palavra central: Dados → Informação → Complexidade → Sobrecarga.
      [0.18, 0.4, 0.62].forEach((at, i) => {
        tl.to(words[i], { yPercent: -100, opacity: 0, duration: 0.05, ease: 'power2.in' }, at)
          .to(words[i + 1], { yPercent: 0, opacity: 1, duration: 0.05, ease: 'power2.out' }, at + 0.04);
      });
      tl.to('[data-morph]', { opacity: 0, scale: 0.8, duration: 0.08 }, 0.82);
    });

    mm.add('(prefers-reduced-motion: reduce)', () => {
      ScrollTrigger.create({ trigger: el, start: 'top center', end: 'bottom center', onUpdate: self => setCore({ from: 'scatter', to: 'sphere', toAnchor: point, t: self.progress }) });
    });
    return () => mm.revert();
  }, { scope: root });

  return (
    <section ref={root} className="lp-problems" aria-labelledby="lp-problems-title">
      <div className="lp-problems-copy" data-problem-copy>
        <p className="lp-overline">{problems.overline}</p>
        <h2 id="lp-problems-title" className="lp-title">{problems.title}</h2>
        <p className="lp-lead">{problems.lead}</p>
      </div>
      <ul className="lp-problems-cards">
        {problems.cards.map((card, i) => {
          // Distribui os cards num arco que deixa livre o canto do título (alto à esquerda).
          const angle = ((-80 + i * (250 / (problems.cards.length - 1))) * Math.PI) / 180;
          return (
            <li key={card.label} data-problem-card className="lp-problem-card" style={{ '--px': `${56 + Math.cos(angle) * 32}%`, '--py': `${54 + Math.sin(angle) * 32}%` } as React.CSSProperties}>
              <strong>{card.label}</strong><span>{card.detail}</span>
            </li>
          );
        })}
      </ul>
      <p className="lp-visually-hidden">{problems.morph.join(', ')}</p>
      <p className="lp-morph" data-morph aria-hidden="true">
        {problems.morph.map(word => <span key={word} data-morph-word aria-hidden="true">{word}</span>)}
      </p>
      <span className="lp-problem-point" data-problem-point aria-hidden="true" />
    </section>
  );
}
