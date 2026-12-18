'use client';
import { useEffect } from 'react';
import { ScrollTrigger } from './motion-engine/gsap';
import { startSmoothScroll } from './motion-engine/smooth-scroll';
import { IntelligenceCore } from './components/IntelligenceCore';
import { Hero } from './sections/Hero';
import { Manifesto } from './sections/Manifesto';
import { Problems } from './sections/Problems';
import { Solution } from './sections/Solution';
import { Ecosystem } from './sections/Ecosystem';
import { Dimensions } from './sections/Dimensions';
import { Diagnosis } from './sections/Diagnosis';
import { Management } from './sections/Management';
import { Client } from './sections/Client';
import { Integrations } from './sections/Integrations';
import { ActionPlans } from './sections/ActionPlans';
import { Gamification } from './sections/Gamification';
import { Coach } from './sections/Coach';
import { BeforeAfter } from './sections/BeforeAfter';
import { Implementation } from './sections/Implementation';
import { Benefits } from './sections/Benefits';
import { Segments } from './sections/Segments';
import { Testimonials } from './sections/Testimonials';
import { Offer } from './sections/Offer';
import { Faq } from './sections/Faq';
import { Closing } from './sections/Closing';
import { Footer } from './sections/Footer';
import { cta } from './content';
import './design-system/landing.css';

// Composição da landing (22 dobras, ver docs/landing/STORYBOARD.md).
// A ordem das seções importa: cada uma lê âncoras das anteriores para manter
// o Intelligence Core contínuo.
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
          <a href="#management">Plataforma</a>
          <a href="#faq">FAQ</a>
          <a className="lp-nav-login" href="/login">Entrar</a>
          <a className="lp-nav-cta" href={cta.primary.href}>{cta.primary.label}</a>
        </div>
      </nav>
      <main className="lp-main">
        <Hero />
        <Manifesto />
        <Problems />
        <Solution />
        <Ecosystem />
        <Dimensions />
        <Diagnosis />
        <Management />
        <Client />
        <Integrations />
        <ActionPlans />
        <Gamification />
        <Coach />
        <BeforeAfter />
        <Implementation />
        <Benefits />
        <Segments />
        <Testimonials />
        <Offer />
        <Faq />
        <Closing />
      </main>
      <Footer />
    </div>
  );
}
