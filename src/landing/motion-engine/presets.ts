'use client';
import { gsap } from './gsap';
import { duration, ease, reveal, scrub, stagger } from './tokens';

// Presets reutilizáveis. Todos devolvem a animação para que a seção possa
// encaixá-la numa timeline maior. A limpeza fica a cargo do useGSAP (gsap.context).

type Target = string | Element | Element[] | NodeListOf<Element>;

/** Grupo de elementos que entram em sequência ao chegar na tela. */
export function staggerIn(targets: Target, trigger?: Element, from: gsap.TweenVars = { y: 28, opacity: 0 }) {
  return gsap.from(targets, {
    ...from,
    duration: duration.text,
    ease: ease.soft,
    stagger: stagger.base,
    scrollTrigger: trigger ? { trigger, start: reveal.start, once: true } : undefined,
  });
}

/** Parallax suave: o elemento anda uma fração do scroll do gatilho. */
export function parallax(target: Target, trigger: Element, distance = -80) {
  return gsap.to(target, { y: distance, ease: ease.scrub, scrollTrigger: { trigger, start: 'top bottom', end: 'bottom top', scrub: scrub.base } });
}

/** Contador animado (sem inventar valores: recebe o número final). */
export function countTo(el: Element, value: number, opts: { duration?: number; decimals?: number } = {}) {
  const state = { v: 0 };
  return gsap.to(state, {
    v: value,
    duration: opts.duration ?? duration.cinematic,
    ease: ease.soft,
    onUpdate: () => { el.textContent = state.v.toFixed(opts.decimals ?? 0); },
  });
}
