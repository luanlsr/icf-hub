'use client';
import { useRef } from 'react';
import { gsap, useGSAP, ScrollTrigger } from '../motion-engine/gsap';
import { splitReveal } from '../motion-engine/presets';
import { duration, ease, scrub, stagger } from '../motion-engine/tokens';
import { setCore } from '../motion-engine/core-store';
import { cta, hero } from '../content';
import { HeroDashboard } from '../components/HeroDashboard';
import { MagneticButton } from '../components/MagneticButton';

// DOBRA 01 — Cinematic Reveal + Text Split + Dashboard Parallax.
// Núcleo: dados dispersos, levemente atraídos pelo painel (o produto "puxa" os dados).
export function Hero() {
  const root = useRef<HTMLElement>(null);

  useGSAP(() => {
    const el = root.current!;
    const dash = el.querySelector<HTMLElement>('[data-dash]')!;
    const anchor = el.querySelector<HTMLElement>('[data-core-anchor]');
    const mm = gsap.matchMedia();

    // O estado de repouso do núcleo vale com ou sem movimento.
    setCore({ from: 'scatter', to: 'sphere', t: 0.1, fromAnchor: null, toAnchor: anchor, glow: 0.35, opacity: 1 });

    mm.add('(prefers-reduced-motion: no-preference)', () => {
      // Inclina��o de repouso: o intro parte de uma inclina��o maior e assenta aqui.
      gsap.set(dash, { rotateX: 18, rotateY: -6, transformOrigin: '50% 0%' });
      const intro = gsap.timeline({ defaults: { ease: ease.enter } });
      intro
        .from('[data-hero-glow]', { opacity: 0, scale: 0.85, duration: duration.section }, 0)
        .from('.lp-nav', { y: -24, opacity: 0, duration: duration.text }, 0.1)
        .from('[data-hero-overline]', { y: 16, opacity: 0, duration: duration.text }, 0.2)
        .add(splitReveal(el.querySelector('[data-hero-title]')!), 0.2)
        .from('[data-hero-lead]', { y: 20, opacity: 0, duration: duration.text }, 0.55)
        .from(dash, { rotateX: 42, y: 140, opacity: 0, duration: duration.cinematic, ease: 'expo.out' }, 0.6)
        .from(dash.querySelectorAll('[data-dash-item]'), { y: 26, opacity: 0, duration: duration.text, stagger: stagger.base }, 0.8)
        .from(dash.querySelectorAll('[data-bar]'), { scaleX: 0, transformOrigin: 'left center', duration: duration.image, stagger: stagger.tight }, 0.95)
        .from(dash.querySelector('[data-ring]'), { strokeDasharray: '0 100', duration: duration.cinematic }, 0.95)
        .from(dash.querySelector('[data-line]'), { strokeDashoffset: 1, strokeDasharray: 1, duration: duration.cinematic }, 1)
        .from(dash.querySelectorAll('[data-float]'), { y: 40, opacity: 0, scale: 0.92, duration: duration.image, stagger: stagger.loose }, 1.1)
        .from('[data-hero-cta] > *', { y: 18, opacity: 0, duration: duration.text, stagger: stagger.base }, 1.0);

      // Rolagem: o painel perde a inclinação, aproxima-se e se separa em camadas.
      const scroll = gsap.timeline({ scrollTrigger: { trigger: el, start: 'top top', end: 'bottom top', scrub: scrub.base } });
      scroll
        .to(dash, { rotateX: 0, rotateY: 0, scale: 1.08, y: -40, ease: 'none' }, 0)
        .to(dash.querySelectorAll('[data-layer="1"]'), { z: 40, ease: 'none' }, 0)
        .to(dash.querySelectorAll('[data-layer="2"]'), { z: 90, ease: 'none' }, 0)
        .to(dash.querySelector('.lp-float-a'), { z: 160, x: -60, y: -30, ease: 'none' }, 0)
        .to(dash.querySelector('.lp-float-b'), { z: 160, x: 60, y: -50, ease: 'none' }, 0)
        .to('[data-hero-copy]', { y: -90, opacity: 0, ease: 'none' }, 0)
        .to(dash, { opacity: 0, ease: 'none', duration: 0.35 }, 0.65);
    });

    // Núcleo: os dados dispersos começam a ser atraídos enquanto o hero sai.
    ScrollTrigger.create({
      trigger: el, start: 'top top', end: 'bottom top',
      onUpdate: self => setCore({ from: 'scatter', to: 'sphere', t: 0.1 + self.progress * 0.25, toAnchor: anchor }),
    });

    return () => mm.revert();
  }, { scope: root });

  return (
    <header ref={root} className="lp-hero" id="inicio">
      <div className="lp-hero-glow" data-hero-glow aria-hidden="true" />
      <div className="lp-hero-copy" data-hero-copy>
        <p className="lp-overline" data-hero-overline>{hero.overline}</p>
        <h1 className="lp-display" data-hero-title>{hero.title} <span className="lp-gold-text">{hero.titleAccent}</span></h1>
        <p className="lp-lead" data-hero-lead>{hero.lead}</p>
        <div className="lp-hero-cta" data-hero-cta>
          <MagneticButton href={cta.primary.href}>{cta.primary.label}</MagneticButton>
          <MagneticButton href={cta.secondary.href} variant="ghost">{cta.secondary.label}</MagneticButton>
        </div>
      </div>
      <div className="lp-hero-stage">
        <span className="lp-core-anchor lp-hero-anchor" data-core-anchor aria-hidden="true" />
        <HeroDashboard />
      </div>
    </header>
  );
}
