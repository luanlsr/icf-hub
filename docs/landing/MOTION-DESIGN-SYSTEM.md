# Motion Design System — Landing ICF Hub

Código em `src/landing/motion-engine/`.

## Tokens (`tokens.ts`)

| Categoria | Token | Valor | Uso |
| --- | --- | --- | --- |
| Microinteração | `duration.micro` | 0,2 s | Botões, links, ícones |
| Hover | `duration.hover` | 0,3 s | Cards e menus |
| Texto | `duration.text` | 0,7 s | Headlines e parágrafos |
| Imagem | `duration.image` | 0,9 s | Dashboards |
| Seção | `duration.section` | 1,1 s | Máscaras e transições |
| Cinematográfica | `duration.cinematic` | 1,6 s | Cenas de assinatura |
| Stagger | `stagger.word` / `tight` / `base` / `loose` | 45 / 60 / 80 / 120 ms | Intervalos |
| Scrub | `scrub.tight` / `base` / `heavy` | 0,6 / 1 / 1,4 | Atraso das cenas ligadas ao scroll |

Curvas: `expo.out` para entradas, `power3.out` para elementos secundários, `none` para scrub. Nada de elástico, exceto o "pop" dos rótulos da órbita (`back.out(1.6)`), que é discreto.

As mesmas durações existem em CSS (`--lp-micro`, `--lp-hover`, `--lp-ease`) em `design-system/landing.css`.

## Peças

- `gsap.ts`: registra ScrollTrigger, SplitText e `useGSAP` uma vez. Importe GSAP daqui.
- `smooth-scroll.ts`: Lenis no ticker do GSAP; `scrollToTarget()` para navegação programática.
- `presets.ts`: `splitReveal` (palavras ou linhas com máscara), `staggerIn`, `textFill`, `parallax`, `countTo`.
- `core-store.ts`: estado do Intelligence Core (`setCore`, `subscribeCore`).

## Regras de uso

1. Toda animação vive dentro de `useGSAP(() => …, { scope })`. Ele cria um `gsap.context` e desfaz tweens e ScrollTriggers ao desmontar.
2. Separe o que depende de movimento com `gsap.matchMedia()`: `(prefers-reduced-motion: no-preference)` para timelines e pins, `(reduce)` para a versão estática.
3. Anime só `transform` e `opacity` em elementos grandes. `filter: blur` apenas em textos curtos.
4. Cenas fixas usam `pin: true`, `anticipatePin: 1` e `invalidateOnRefresh: true` quando a duração depende da tela.
5. Estados de repouso de CSS são o estado final; as keyframes descrevem o "de onde vem". Assim, com animação desligada, tudo aparece no lugar certo.
6. CTAs são links comuns. Nenhuma animação atrasa o clique.
