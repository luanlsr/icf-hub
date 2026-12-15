# Design system — Motion Lab e dashboards de vidro azul

Data: 2026-12-12. Referência executável: `/design-system`. Escopo: frontend demonstrativo, sem novas dependências ou serviços externos.

## Direção aplicada

As sete imagens fornecidas orientaram a composição de widgets, superfícies de vidro, contadores, curvas, barras, anéis e diagramas. O GIF foi visualizado no navegador em quadros sucessivos: entrada por etapas, números chegando ao valor final, gráficos desenhados e um elemento central conectando os painéis. Não foi baixado, copiado ou incorporado como asset do produto.

O fundo principal permanece `#00002D`; ouro segue como destaque. Ciano e violeta foram adicionados como apoio visual, com texto e ícones para identificar estados. A nova referência operacional é a página viva Motion Lab e os componentes compartilhados; o HTML estático anterior continua como registro histórico.

Skills aplicadas:

- `Skills/agent-skills/web-design/animation-systems/SKILL.md`: hierarquia, sequência, durações e microinterações.
- `Skills/agent-skills/web-design/glass-dark-ui/SKILL.md`: superfícies de vidro, bordas graduais e fallback sem blur.
- `Skills/agent-skills/codex/optimize-web-animations/SKILL.md`: observação de visibilidade, pausa de trabalho fora da tela, limpeza e ciclos limitados de navegação.
- Modern Web Guidance: motion, efeitos visuais, contraste, movimento reduzido e controle de pausa.

O navegador integrado estava indisponível no ambiente; as verificações foram feitas no Chrome local por CDP, como alternativa. A análise de performance é limitada aos estados e rotas amostrados, não uma certificação geral de memória ou FPS.

## Componentes e comportamento

- **MotionSystem:** controla reprodução, preferência de movimento reduzido e visibilidade do documento. Observa superfícies e elementos animados individualmente. Interrompe trabalho fora de vista, cancela animações e limpa observers/listeners/frames ao desmontar. A entrada do dashboard aguarda a conclusão da cena da logo.
- **MotionSurface:** painel reutilizável com vidro azul, borda gradual e luz seguindo o ponteiro com transform em uma camada decorativa. O recorte da luz fica separado dos controles e seus indicadores de foco.
- **MotionNumber / MotionStat:** contadores finitos e cards de indicadores. Texto acessível apresenta o valor final, sem anunciar cada frame. Alterações de valor partem do anterior; valores zero e estados estáticos não criam loop de contagem. Há fallback estático quando observação de interseção não está disponível.
- **RevenueChart:** curva suavizada e modo de barras, seleção de unidade e mês, com os mesmos valores fictícios anteriores. Sem previsão ou crescimento fabricado.
- **DimensionOrbit:** sete dimensões em um núcleo orbital, anéis decorativos, contexto no foco/hover e abertura da dimensão selecionada. Valores continuam explicitamente ilustrativos; dados ausentes permanecem ausentes.
- **PortfolioNetwork:** empresas fictícias ligadas ao núcleo da carteira; foco/hover identifica o contexto e o clique abre a empresa. O anel de distribuição ganhou total central.
- **ExecutionMatrix:** distribuição das ações existentes por dimensão e estado. Foco ou hover mostra contexto; clique abre o plano. A intensidade visual é apenas representação da contagem, sem criar score ou prioridade.
- **Motion Lab:** demonstração interativa dos mesmos componentes, replay da cena, carregamento demonstrativo e amostras de tokens. O carregamento é uma simulação visual local, sem job ou API.
- **Abas e controles:** linguagem de cápsulas, feedback de pressionamento e View Transitions em navegadores compatíveis. Sem suporte, a troca de estado funciona normalmente. Movimento reduzido e pausa desativam as transições espaciais.

## Tokens e coreografia

| Token | Valor | Uso |
|---|---|---|
| Fundo | `#00002D` | Base do produto |
| Superfície | `#08083F` | Base dos componentes |
| Ouro | `#D9AD3F` | Ações e destaques |
| Ciano | `#69E5E2` | Apoio visual aos dados |
| Microinteração | 160 ms | Hover e pressionamento |
| Estado | 320 ms | Alternância de composição |
| Entrada | 560 ms | Revelação de superfície |
| Contador | 900 ms | Chegada ao valor final |
| Traçado | 1000 ms | Desenho da curva |
| Stagger | 45 ms | Intervalo entre cards |

Sequência: formação/brilho da logo existente → passagem para a interface → revelação de superfícies com pequeno deslocamento → contagem e traçados → órbitas decorativas enquanto visíveis. A repetição é controlada no Motion Lab. O controle global de pausa atende também aos movimentos persistentes, além da preferência do dispositivo.

As durações/easing ficam nos tokens CSS; a entrada JavaScript e os contadores leem os tokens uma vez por execução, sem medições de layout por frame. A composição usa CSS, SVG e Web Animations API; nenhum motor WebGL ou biblioteca adicional foi instalado.

## Validação

- TypeScript passou após a inicialização do Next; o primeiro comando coincidiu com a regeneração de `.next/types`, e foi repetido depois dos arquivos gerados estarem disponíveis.
- Build final aprovado: `/` com 72 kB e 187 kB de JS inicial; `/design-system` com 4,92 kB e 120 kB de JS inicial.
- O aviso preexistente do SWC nativo do Windows permanece; a compilação concluiu com a alternativa disponível. O aviso de alinhamento CSS foi corrigido com `flex-end`.
- Lint isolado não foi revalidado: a instalação já tinha falha de dependência `estraverse`, registrada na revisão anterior. Build aprovado não significa lint aprovado.
- Regressão de 167 estados de telas/abas, incluindo quatro larguras: sem transbordamento horizontal da página, controles visíveis sem rótulo, imagens visíveis quebradas ou campos maiores que a viewport nos checks finais. Dois grids de formulários foram ajustados para não crescer por tamanho intrínseco das abas no mobile.
- Produção: abertura de empresa no mapa, seleção de unidade do gráfico, curva/barras, abertura de dimensão, contexto da matriz no foco, abas, pausa/retomada, movimento reduzido, replay e carregamento demonstrativo passaram. A página de teste teve foco explicitamente emulado para validar eventos de foco como no uso real.
- Onboarding e menu mobile: edição de dados fictícios, retorno ao guia, diagnóstico, atalho de conteúdo, Tab, Escape e redimensionamento passaram na regressão dos fluxos existentes.
- Larguras adicionais: 1024, 900, 850, 375 e 320 px, com controles do cabeçalho alcançáveis; inspeção visual do núcleo orbital no celular.
- Console/exceções: nenhum erro capturado no roteiro de motion executado sobre o build de produção.
- PWA: cache v5 inclui os shells `/` e `/design-system`, preservando a restrição a shells/arquivos estáticos. Após visitas online, o Motion Lab recarregou offline e sua demonstração de carregamento continuou interativa.

### Amostragem de animações em produção

| Posição no dashboard cliente | Animações em execução | Fora da área visível em execução | Contadores ainda ativos |
|---|---:|---:|---:|
| Topo | 3 | 0 | 0 |
| Meio | 2 | 0 | 0 |
| Final | 0 | 0 | 0 |
| Retorno ao topo | 2 | 0 | 0 |

A primeira amostra pode incluir uma animação finita ainda encerrando. Cinco ciclos entre metas e a mesma aba inicial do dashboard retornaram de **794 para 794 elementos**, com **zero canvases**. Esses números demonstram estabilidade de nós nesse roteiro, sem concluir ausência geral de vazamentos de memória. Pausa e movimento reduzido encerraram as animações em execução nos checks realizados.

## Arquivos

Novos: `src/app/hub-motion.tsx`, `src/app/hub-motion-widgets.tsx`, `src/app/hub-motion.css`, `src/app/design-system/page.tsx`, `docs/previews/motion-lab-2026-12-12.png` e este registro.

Alterados: `src/app/layout.tsx`, `src/app/page.tsx`, `src/app/hub-dashboard.tsx`, `src/app/hub-portfolio.tsx`, `src/app/hub-charts.tsx`, `src/app/hub-insights.tsx`, `src/app/hub-insights.css`, `public/sw.js`, `README.md` e `docs/DECISIONS.md`.

## Limites e continuidade

Dados e permissões continuam demonstrativos. Não foram implementados backend, autenticação, integração externa ou fórmulas metodológicas. Maturidade, performance e XP permanecem separados. As contagens são derivadas dos mocks ou do estado da sessão; a receita ilustrativa usa as séries fictícias de unidades já existentes.

Os testes não substituem aceite visual do cliente, leitores de tela, dispositivos físicos ou Safari/Firefox. O teste offline exige visitas online anteriores e não garante todo cenário de atualização de versão. Os scripts CDP de verificação não foram instalados como suíte permanente.

Demonstração local de produção: `http://127.0.0.1:3002`. Motion Lab: `http://127.0.0.1:3002/design-system`. Próximo passo sugerido: validação visual desta direção e retomada da fundação do backend quando solicitada; sem início automático de backend.
