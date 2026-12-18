# Instruções para agentes — Landing do ICF Hub

Pasta da landing pública de vendas, servida na página inicial `/` (`src/app/page.tsx`). O login fica em `/login`.

## Estrutura
- `sections/`: uma dobra por arquivo, na ordem do `STORYBOARD.md`.
- `motion-engine/`: tokens, registro do GSAP, Lenis, presets e o estado do Intelligence Core.
- `components/`: peças reutilizáveis (núcleo, painel do hero, botão magnético, microdemonstrações).
- `design-system/landing.css`: tokens visuais e estilos, tudo escopado em `.lp`.
- `content.ts`: textos. Documentação em `docs/landing/`.

## Regras
1. Leia `docs/landing/STORYBOARD.md` e `MOTION-DESIGN-SYSTEM.md` antes de criar uma dobra.
2. Uma dobra nova escreve no `core-store` (`setCore`) em vez de desenhar seu próprio núcleo. Defina de qual forma e âncora ela recebe o núcleo e para qual entrega.
3. Toda animação dentro de `useGSAP` com `gsap.matchMedia()` separando movimento normal e reduzido.
4. Não invente métricas, clientes, logos ou depoimentos. Números do produto são fictícios e marcados na tela. Funcionalidades futuras (ICF Coach, conectores) aparecem como roadmap.
5. iLimit é a gestora, ICF é a metodologia, ICF Hub é o produto.
6. CTAs são links comuns e não esperam animação.
7. Sem fontes serifadas. Cores só dos tokens `--lp-*`.
8. Push em `main` publica em produção: só com confirmação do Luan.
