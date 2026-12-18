// Tokens de movimento da landing do ICF Hub.
// Os valores seguem a tabela do Motion Design System (docs/landing/MOTION-DESIGN-SYSTEM.md).
// Em segundos, porque é a unidade do GSAP.

export const duration = {
  micro: 0.2, // botões, links, ícones (150–250 ms)
  hover: 0.3, // cards e menus (200–350 ms)
  text: 0.7, // headlines e parágrafos (500–800 ms)
  image: 0.9, // dashboards e imagens (700–1.000 ms)
  section: 1.1, // máscaras e transições de seção (800–1.400 ms)
  cinematic: 1.6, // cenas de assinatura (1.200–2.000 ms)
} as const;

export const stagger = {
  tight: 0.06,
  base: 0.08,
  loose: 0.12,
  word: 0.045,
} as const;

// Curvas: entradas desaceleram (expo/power4.out), cenas ligadas ao scroll usam "none".
export const ease = {
  enter: 'expo.out',
  soft: 'power3.out',
  inOut: 'power2.inOut',
  exit: 'power2.in',
  scrub: 'none',
} as const;

// Atraso do scrub: dá o "peso" cinematográfico sem desgrudar do dedo.
export const scrub = { tight: 0.6, base: 1, heavy: 1.4 } as const;

export const reveal = { start: 'top 82%' } as const;
