# Performance — Landing ICF Hub

## Orçamento
- JS de motion: GSAP + ScrollTrigger + SplitText + Lenis (≈ 70 kB gzip). Sem Three.js nesta fase: o núcleo é Canvas 2D.
- Partículas: 560 no desktop, 280 em telas até 760 px. DPR limitado a 1,75.
- Fontes: Inter e Inter Tight via `next/font` (auto-hospedadas, `display: swap`).
- Nenhuma imagem pesada: o painel do hero é HTML/SVG.

## Práticas aplicadas
- Um único loop `requestAnimationFrame` para o núcleo; pausa com a aba oculta.
- Com movimento reduzido não há loop: o canvas redesenha só quando o estado ou a rolagem mudam.
- Animações em `transform` e `opacity`. Blur só em textos curtos e no conteúdo trocado das dimensões.
- Lenis e ScrollTrigger no mesmo relógio (ticker do GSAP), `lagSmoothing(0)`.
- `ScrollTrigger.refresh()` depois de `document.fonts.ready` e de `load`, para os pins não calcularem alturas erradas.
- `useGSAP` desfaz timelines e ScrollTriggers ao desmontar.

## A medir na validação
- LCP do hero (headline) e CLS (deve ser 0: os elementos já ocupam o espaço final).
- FPS do núcleo em notebook médio e em celular intermediário. Se cair abaixo de 50 fps, reduzir partículas ou desligar o modo `lighter`.
- Lighthouse mobile da rota `/conheca`.

## Próximas fases
- Cenas pesadas (portal da dobra 04, se virar WebGL) com `next/dynamic` e `IntersectionObserver`.
- Imagens de segmentos (dobra 17) em AVIF/WebP com `next/image`.
