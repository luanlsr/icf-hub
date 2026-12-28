# Performance — Landing ICF Hub

## Orçamento
- JS de motion: GSAP e ScrollTrigger na landing. Lenis em um chunk carregado em telas a partir de 761 px com ponteiro fino e preferência por movimento. Sem Three.js nesta fase: o núcleo é Canvas 2D.
- No modo animado, o núcleo é desenhado cerca de 30 vezes por segundo em telas até 760 px, com 180 partículas e DPR limitado a 1,25. Em telas maiores, usa 560 partículas e DPR limitado a 1,75.
- Fontes: Inter e Inter Tight via `next/font` (auto-hospedadas, `display: swap`).
- Nenhuma imagem pesada: o painel do hero é HTML/SVG.

## Práticas aplicadas
- Um único loop `requestAnimationFrame` para o núcleo; pausa com a aba oculta.
- Com movimento reduzido não há loop: o canvas redesenha só quando o estado ou a rolagem mudam.
- O título e os CTAs do hero são exibidos imediatamente. A animação de entrada do painel fica restrita às telas a partir de 761 px com preferência por movimento.
- Animações priorizam `transform` e `opacity`.
- Lenis e ScrollTrigger no mesmo relógio (ticker do GSAP), `lagSmoothing(0)`.
- `ScrollTrigger.refresh()` quando as fontes ainda estão carregando e `document.fonts.ready` é resolvido. O ScrollTrigger já tem atualização automática no evento de carregamento.
- `useGSAP` desfaz timelines e ScrollTriggers ao desmontar.

## Indexação

A rota inicial publica `index, follow` no build de produção. Builds de Preview da Vercel mantêm `noindex, nofollow`.

## A medir na validação
- LCP do hero (headline) e CLS (deve ser 0: os elementos já ocupam o espaço final).
- FPS do núcleo em notebook médio e cadência de desenho em celular intermediário.
- Lighthouse mobile da rota `/`.

## Próximas fases
- Cenas pesadas (portal da dobra 04, se virar WebGL) com `next/dynamic` e `IntersectionObserver`.
- Imagens de segmentos (dobra 17) em AVIF/WebP com `next/image`.
