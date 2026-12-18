# Especificação das animações (fase 1)

Formato: estado inicial · gatilho · timeline · estado final · transição para a próxima · mobile · fallback (movimento reduzido).

## 01 · Hero (`sections/Hero.tsx`)
- **Inicial:** fundo sem brilho, painel com `rotateX 42°` e 140 px abaixo, textos ocultos.
- **Gatilho:** carregamento da página.
- **Timeline:** brilho 0–1,1 s · menu 0,1 s · overline 0,2 s · headline por palavras 0,2–1,1 s · lead 0,55 s · painel 0,6–2,2 s · cards em sequência 0,8 s · barras, anel e linha 0,95–2,6 s · cards flutuantes 1,1 s · CTAs 1,0 s.
- **Final:** painel em `rotateX 18° rotateY −6°`.
- **Scroll (scrub 1):** painel vai a 0°, escala 1,08; camadas 1 e 2 sobem 40 e 90 px em Z; cards flutuantes se afastam; texto sobe e some; painel some nos últimos 35%.
- **Próxima:** núcleo passa de t=0,1 a t=0,35 rumo à esfera.
- **Mobile:** painel em uma coluna, sem barra lateral, sem cards flutuantes e sem o card de tendência.
- **Fallback:** tudo visível, painel plano, sem scrub.

## 02 · Manifesto (`sections/Manifesto.tsx`)
- **Inicial:** palavras a 12% de opacidade; ponto dourado do tamanho de um ponto final.
- **Gatilho:** topo da seção no topo da tela; fixa por 320% da altura.
- **Timeline (progresso do pin):** 0–0,45 preenchimento palavra a palavra · 0,48–0,68 ponto cresce até cobrir a tela · 0,6 palavras somem · 0,66 tese em texto escuro sobre dourado · 0,84 tese sai · 0,88–0,98 ponto encolhe até 46% da menor dimensão da tela · 0,96 ponto some.
- **Núcleo:** `scatter` → `sphere` ancorada no ponto, completa em 0,42.
- **Final:** núcleo de partículas no centro, do tamanho do ponto recolhido.
- **Mobile:** igual, com fonte menor.
- **Fallback:** texto cheio, sem pin; a tese aparece num bloco dourado abaixo.

## 06 · Sete dimensões (`sections/Dimensions.tsx`)
- **Inicial:** esfera vinda do manifesto.
- **Entrada (topo da seção do fundo ao topo da tela):** `sphere` → `orbit`.
- **Gatilho:** topo no topo; fixa por 620% da altura; scrub 0,6.
- **Timeline:** 0–0,86 dividido em sete passos; a cada passo o nó ativo cresce, os pulsos aceleram, o texto entra (subida + desfoque, 60 ms entre linhas) e a microdemonstração roda. 0,86–1 `orbit` → `radar`; números dos nós somem e os nomes viram rótulos dos eixos.
- **Interação:** botões das dimensões rolam até o passo; `aria-current="step"`; região `aria-live` anuncia a troca.
- **Mobile:** órbita em cima (78% da largura ou 36% da altura), texto embaixo, sem microdemonstração, botões em linha rolável.
- **Fallback:** sem pin; a seção mostra a dimensão escolhida pelos botões; demonstrações no estado final.

## 07 · Diagnóstico — prévia (`sections/Diagnosis.tsx`)
- **Entrada:** radar de partículas migra da órbita para o SVG.
- **Gatilho:** topo da seção a 55% da tela, uma vez.
- **Timeline:** eixos nascem do centro (0–0,8 s) · rótulos 0,3 s · contador 0 → 49 · textos em sequência.
- **Interação:** Atual/Meta liga a área tracejada da meta (opacidade + escala 0,85 → 1).
- **Mobile:** radar em cima, texto embaixo.
- **Fallback:** valores finais, sem contador.

## Fechamento provisório (`sections/Closing.tsx`)
- Radar → esfera atrás do CTA, brilho sobe até 1,1. Textos entram em sequência. Botão magnético (desligado no toque e com movimento reduzido).
