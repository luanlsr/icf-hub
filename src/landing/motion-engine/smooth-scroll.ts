'use client';
import Lenis from 'lenis';
import { gsap, ScrollTrigger, prefersReducedMotion } from './gsap';

// Lenis movido pelo ticker do GSAP: um único relógio para scroll suave e ScrollTrigger.
// Com movimento reduzido, a rolagem nativa é mantida.
let lenis: Lenis | null = null;

export function startSmoothScroll() {
  if (lenis || prefersReducedMotion()) return () => {};
  lenis = new Lenis({ lerp: 0.085, smoothWheel: true, wheelMultiplier: 0.95, anchors: true });
  lenis.on('scroll', ScrollTrigger.update);
  const tick = (time: number) => lenis?.raf(time * 1000);
  gsap.ticker.add(tick);
  gsap.ticker.lagSmoothing(0);
  return () => {
    gsap.ticker.remove(tick);
    lenis?.destroy();
    lenis = null;
  };
}

// Rola até um alvo (seletor, elemento ou posição) respeitando o Lenis quando existe.
export function scrollToTarget(target: string | HTMLElement | number, offset = 0) {
  if (lenis) {
    lenis.scrollTo(target, { offset, duration: 1.2 });
    return;
  }
  const top = typeof target === 'number'
    ? target
    : (typeof target === 'string' ? document.querySelector<HTMLElement>(target) : target)?.getBoundingClientRect().top ?? 0;
  window.scrollTo({ top: typeof target === 'number' ? top + offset : window.scrollY + top + offset, behavior: prefersReducedMotion() ? 'auto' : 'smooth' });
}
