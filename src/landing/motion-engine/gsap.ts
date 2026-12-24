'use client';
// Ponto único de registro dos plugins. Importe gsap daqui, nunca direto,
// para que o ScrollTrigger esteja sempre registrado.
import { gsap } from 'gsap';
import { ScrollTrigger } from 'gsap/ScrollTrigger';
import { useGSAP } from '@gsap/react';

let registered = false;
export function registerMotion() {
  if (registered || typeof window === 'undefined') return;
  gsap.registerPlugin(ScrollTrigger, useGSAP);
  ScrollTrigger.config({ ignoreMobileResize: true });
  registered = true;
}
registerMotion();

export { gsap, ScrollTrigger, useGSAP };

export function prefersReducedMotion() {
  return typeof window !== 'undefined' && window.matchMedia('(prefers-reduced-motion: reduce)').matches;
}

export function isCoarsePointer() {
  return typeof window !== 'undefined' && window.matchMedia('(pointer: coarse)').matches;
}

// Só em desenvolvimento: avança o relógio do GSAP à mão (painéis de teste em
// segundo plano pausam o requestAnimationFrame).
if (typeof window !== 'undefined' && process.env.NODE_ENV !== 'production') {
  (window as unknown as { __lpGsapTick: () => void }).__lpGsapTick = () => {
    gsap.ticker.lagSmoothing(0);
    gsap.ticker.tick();
  };
}
