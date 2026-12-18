'use client';
import { gsap, SplitText } from './gsap';
import { duration, ease, reveal, scrub, stagger } from './tokens';

// Presets reutilizáveis. Todos devolvem a animação para que a seção possa
// encaixá-la numa timeline maior. A limpeza fica a cargo do useGSAP (gsap.context).

type Target = string | Element | Element[] | NodeListOf<Element>;

/** Entrada de texto por palavras ou linhas, com máscara (Text Split Reveal). */
export function splitReveal(target: Element, opts: { by?: 'words' | 'lines'; delay?: number; scrollTrigger?: boolean } = {}) {
  const by = opts.by ?? 'words';
  const split = SplitText.create(target, { type: by === 'lines' ? 'lines' : 'words,lines', mask: by, aria: 'auto' });
  const pieces = by === 'lines' ? split.lines : split.words;
  return gsap.from(pieces, {
    yPercent: 110,
    opacity: 0,
    duration: duration.text + 0.2,
    ease: ease.enter,
    stagger: by === 'lines' ? stagger.loose : stagger.word,
    delay: opts.delay ?? 0,
    scrollTrigger: opts.scrollTrigger ? { trigger: target, start: reveal.start, once: true } : undefined,
  });
}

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

/**
 * Preenchimento de texto ligado ao scroll (Text Fill): cada palavra sai de baixa
 * opacidade para cor cheia. Palavras com [data-accent] terminam em dourado.
 */
export function textFill(target: Element, tl: gsap.core.Timeline, position: gsap.Position = 0, span = 1) {
  const split = SplitText.create(target, { type: 'words', aria: 'auto', wordsClass: 'lp-fill-word' });
  return tl.fromTo(split.words, { opacity: 0.14 }, { opacity: 1, ease: ease.scrub, stagger: span / Math.max(split.words.length, 1), duration: span / 2 }, position);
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
