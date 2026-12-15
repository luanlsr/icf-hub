# Épico 4 — Indicadores, contexto e próximos passos

Data: 2026-12-11. Escopo: frontend demonstrativo, com estado em memória.

## Entrega

- 4.1: aba Indicadores do painel do cliente usa os registros da sessão. Cada registro mostra dimensão, período, escopo, responsável, origem, referência e atualização. A série temporal separa indicador, dimensão, unidade de medida e filial; identifica lacunas e mudanças de fonte. Um único período apresenta estado parcial, sem interpolação nem consolidação implícita.
- 4.2: filtros de empresa demonstrativa, filial/escopo, dimensão, intervalo mensal e responsável. Os filtros relevantes são gravados na query string `icf-*` e restaurados ao reabrir a aba. Valores de escopo desconhecidos não selecionam unidades inexistentes. A empresa disponível é a fictícia usada no portal; não há consulta a outras empresas.
- 4.3: removidas as três prioridades fixas que aparentavam conclusões da análise. Pedidos de complementação vêm do último parecer de cada versão processada do diagnóstico. O usuário seleciona o pedido e vê origem, período, escopo, autor, justificativa e limitações. Sem pedido validado, a tela informa a ausência de conclusão confiável. A cobertura por dimensão é apenas uma contagem de registros.
- 4.4: atalhos para complementar dados, consultar parecer, criar meta ou ação com referência da versão e dimensão escolhida pelo usuário. Apoio consultivo vem preenchido para revisão antes do envio e preserva identificadores do diagnóstico e do parecer. O atendimento começa como Aberta e aparece na gestão da iLimit.

## Validação

TypeScript e cenários no Chrome local: vazio, filtros, retorno à aba pela URL, separação de escopos e medidas, lacunas mensais, fonte manual/CSV, período inicial maior que o final, parecer de complementação, origem em formulários de metas/ações, solicitação nas duas visões e viewport mobile de 320 px. Verificação do modelo de séries cobre também ordenação e mudança de fonte.

Build de produção concluído com sucesso. O ambiente continua emitindo o aviso preexistente do SWC nativo do Windows e utiliza a alternativa disponível do compilador do Next.

## Arquivos

Novos: `src/lib/indicator-analysis.ts`, `src/app/hub-indicators.tsx`, `src/app/hub-indicators.css`, `src/app/hub-priorities.tsx` e este registro de implementação.

Alterados: `src/app/page.tsx`, `src/app/hub-dashboard.tsx`, `src/app/hub-support.tsx` e `README.md`.

## Limites e continuidade

Não há motor oficial de priorização, fórmulas ICF, persistência, API, autorização ou isolamento de tenants no servidor. A escolha de dimensão para uma ação é humana; contagem de registros não representa maturidade, performance ou XP. Os critérios de segurança de 4.2 e 4.4 dependem do backend e permanecem pendentes.

Próximo passo: épico 5, somente após confirmação do usuário. Login e página de vendas seguem adiados.
