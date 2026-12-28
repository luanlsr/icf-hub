'use client';
import type Lenis from 'lenis';
import { gsap, ScrollTrigger, prefersReducedMotion } from './gsap';

// Lenis movido pelo ticker do GSAP: um único relógio para scroll suave e ScrollTrigger.
// Com movimento reduzido, a rolagem nativa é mantida.
let lenis: Lenis | null = null;

export function startSmoothScroll() {
  const media = window.matchMedia('(min-width: 761px) and (pointer: fine) and (prefers-reduced-motion: no-preference)');
  let active = true;
  let instance: Lenis | null = null;
  const tick = (time: number) => instance?.raf(time * 1000);
  const stop = () => {
    if (!instance) return;
    gsap.ticker.remove(tick);
    instance.destroy();
    lenis = instance = null;
  };
  const update = async () => {
    if (!media.matches) { stop(); return; }
    const { default: Lenis } = await import('lenis');
    if (!active || !media.matches || lenis) return;
    instance = new Lenis({ lerp: 0.085, smoothWheel: true, wheelMultiplier: 0.95 });
    lenis = instance;
    instance.on('scroll', ScrollTrigger.update);
    gsap.ticker.add(tick);
    gsap.ticker.lagSmoothing(0);
  };
  const sync = () => { void update().catch(() => { /* A rolagem nativa continua disponível. */ }); };
  media.addEventListener('change', sync);
  sync();
  return () => {
    active = false;
    media.removeEventListener('change', sync);
    stop();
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
