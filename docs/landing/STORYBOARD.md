# Storyboard — Landing de vendas do ICF Hub

Rota: `/`, a página inicial (pública, `noindex` enquanto for prévia). O login fica em `/login`, com botão "Entrar" no topo da landing.

## Fio condutor: o Intelligence Core

Uma única camada de partículas douradas (`src/landing/components/IntelligenceCore.tsx`) fica fixa atrás da página. As seções não desenham o núcleo. Elas escrevem no `core-store` qual forma ele deve ter e a qual elemento do DOM ele se ancora. O canvas mistura a forma de origem e a de destino pelo progresso do scroll. Cada partícula tem um pequeno atraso próprio, então a forma "escorre" de uma cena para a outra.

| Forma | Significado | Onde aparece |
| --- | --- | --- |
| `scatter` | Dados dispersos, sem relação | Hero e início do manifesto |
| `sphere` | Núcleo de inteligência (dados conectados) | Ponto final do manifesto, CTA |
| `orbit` | Núcleo + sete nós com pulsos de dados | Dobra 06 |
| `radar` | Polígono de maturidade + grade | Fim da dobra 06 e dobra 07 |

Formas previstas para as próximas fases: `portal` (dobra 04), `network` (05 e 10), `kanban` (11) e `avatar` (13).

## Atos e dobras

### Ato I — Identificação e impacto

**01 · Hero** (feito). Headline por Text Split Reveal. Painel demonstrativo em HTML/SVG entra inclinado e assenta. Os cards ganham profundidade diferente (`data-layer`) e, no scroll, o painel perde a inclinação e se separa em camadas. Núcleo: dados dispersos, levemente atraídos pelo painel.

**02 · Manifesto** (feito). Seção fixa por 320% da altura da tela. As palavras se preenchem com o scroll (termos-chave em dourado). As partículas convergem para o ponto final da frase. O ponto cresce até cobrir a tela (Dot Expansion) e mostra a tese "O problema não é a falta de dados. É a falta de direção." Depois se recolhe até o tamanho do núcleo e some. As partículas continuam ali, agora como esfera.

**03 · Problemas** (próxima fase). Cards de ferramentas se sobrepõem. A palavra central muda: Dados → Informação → Complexidade → Sobrecarga. Tudo converge para um ponto dourado. Quando existir, ela entra entre 02 e 04 e o ponto final do manifesto passa a ser o ponto de saída da 03.

### Ato II — Revelação da solução

**04 · Solução** e **05 · Ecossistema** (próxima fase). Forma `portal` (anel que a câmera atravessa) e `network`.

**06 · Sete dimensões** (feito). Enquanto a seção entra, a esfera se divide em sete nós. Seção fixa por 620% da tela. O scroll ilumina uma dimensão por vez: o nó cresce, os pulsos de dados aceleram na ligação, o texto troca e uma microdemonstração em SVG roda ao lado. Os botões da base levam a cada dimensão (teclado e toque). Nos últimos 14%, os nós viram os vértices do radar e os nomes viram rótulos dos eixos.

**07 · Diagnóstico** (prévia feita). O radar de partículas desce e se assenta sobre o SVG com eixos e rótulos. Contador até 49/100. O botão Meta mostra a área da meta tracejada. Dados fictícios, identificados na tela.

### Ato III a V

Dobras 08 a 22 seguem o roteiro do briefing (`Texto colado(8).txt` do Luan). Nesta fase, uma seção de fechamento provisória recolhe o radar num núcleo atrás do CTA, para validar a convergência final.

## Transições entre dobras

| De → para | Mecanismo |
| --- | --- |
| 01 → 02 | Núcleo vai de `scatter` t=0,1 para t=0,35; painel some por opacidade no fim do hero |
| 02 → 06 | O ponto recolhido tem o tamanho do núcleo; o ScrollTrigger de entrada da 06 leva `sphere` → `orbit` |
| 06 → 07 | `radar` ancorado na órbita → `radar` ancorado no SVG do diagnóstico |
| 07 → CTA | `radar` → `sphere` ancorada atrás do botão |

## Estado da implementação (2026-12-18)

As 22 dobras estão em `src/landing/sections/`, na ordem de `LandingExperience.tsx`:

| Dobra | Arquivo | Movimento | Núcleo |
|---|---|---|---|
| 01 Hero | Hero.tsx | intro + perspectiva com scrub | scatter → sphere |
| 02 Manifesto | Manifesto.tsx | preenchimento de texto, ponto que cobre a tela | sphere no ponto |
| 03 Problemas | Problems.tsx | cards que se amontoam, palavra que muda | sphere → scatter → ponto |
| 04 Solução | Solution.tsx | portal + máscara circular revelando o painel | sphere → ring (portal) |
| 05 Ecossistema | Ecosystem.tsx | linhas SVG desenhadas, nós e os dois ambientes | ring → orbit |
| 06 Sete dimensões | Dimensions.tsx | órbita fixada, sete passos, vira radar | orbit → radar |
| 07 Diagnóstico | Diagnosis.tsx | radar, contador, Atual/Meta | radar |
| 08 ICF Management | Management.tsx | scroll horizontal fixado (empilhado no celular) | radar → scatter de fundo |
| 09 ICF Client | Client.tsx | bento com luz no cursor e expansão por Flip | fundo |
| 10 Integrações | Integrations.tsx | caminhos com pulsos de dados (roadmap) | fundo |
| 11 Planos de ação | ActionPlans.tsx | linha do processo + tarefas cruzando o quadro | fundo |
| 12 Gamificação | Gamification.tsx | barra de pontos, contador, conquistas | fundo |
| 13 ICF Coach | Coach.tsx | conversa digitada (roadmap, simulação) | fundo |
| 14 Antes e depois | BeforeAfter.tsx | comparador arrastável (input range) | fundo |
| 15 Implementação | Implementation.tsx | linha do tempo desenhada no scroll | fundo |
| 16 Benefícios | Benefits.tsx | tipografia cinética em faixas opostas | fundo |
| 17 Segmentos | Segments.tsx | abas com troca de conteúdo | fundo |
| 18 Depoimentos | Testimonials.tsx | só aparece com depoimentos reais em `content.ts` | — |
| 19 Oferta | Offer.tsx | cartão com faixa de luz e inclinação | fundo |
| 20 FAQ | Faq.tsx | acordeão acessível | fundo |
| 21 CTA final | Closing.tsx | o fundo se reúne num núcleo atrás do botão | scatter → sphere |
| 22 Rodapé | Footer.tsx | navegação e links de privacidade (`legalLinks`) | — |
