'use client';
import { useEffect } from 'react';
import { ScrollTrigger } from './motion-engine/gsap';
import { startSmoothScroll } from './motion-engine/smooth-scroll';
import { IntelligenceCore } from './components/IntelligenceCore';
import { Hero } from './sections/Hero';
import { Manifesto } from './sections/Manifesto';
import { Dimensions } from './sections/Dimensions';
import { Diagnosis } from './sections/Diagnosis';
import { Closing } from './sections/Closing';
import { cta } from './content';
import './design-system/landing.css';

// Composição da landing. A ordem das seções importa: cada uma lê âncoras
// das anteriores para manter o Intelligence Core contínuo.
export function LandingExperience() {
  useEffect(() => {
    const stop = startSmoothScroll();
    const refresh = () => ScrollTrigger.refresh();
    document.fonts?.ready.then(refresh);
    window.addEventListener('load', refresh);
    return () => { stop(); window.removeEventListener('load', refresh); };
  }, []);

  return (
    <div className="lp">
      <a className="lp-skip" href="#dimensoes">Pular para a metodologia</a>
      <IntelligenceCore />
      <nav className="lp-nav" aria-label="Principal">
        <a className="lp-brand" href="#inicio"><img src="/icons/ilimit.svg" width="24" height="26" alt="" />ICF Hub</a>
        <div className="lp-nav-links">
          <a href="#dimensoes">Metodologia</a>
          <a href="#diagnostico">Diagnóstico</a>
          <a className="lp-nav-login" href="/login">Entrar</a>
          <a className="lp-nav-cta" href={cta.primary.href}>{cta.primary.label}</a>
        </div>
      </nav>
      <main className="lp-main">
        <Hero />
        <Manifesto />
        <Dimensions />
        <Diagnosis />
        <Closing />
      </main>
    </div>
  );
}
