# Épico 5 — Execução e evolução no frontend

Data: 2026-12-11. Escopo: protótipo navegável com dados fictícios e estado em memória.

## Entrega por história

- **5.1 — Metas:** validação de campos, dimensão, escopo e mês; metas originadas de parecer preservam a referência e os identificadores do diagnóstico e da revisão. Escopo atual e período vêm preenchidos. Medições exigem data válida no mês da meta, registram autor e mantêm o histórico. Alterações de alvo ficam explícitas no histórico.
- **5.2 — Plano:** ações com nome, responsável demonstrativo, prazo, dimensão, escopo, urgência escolhida e vínculo opcional com meta ou parecer. A origem acompanha a ação criada pela meta. Renomear uma filial atualiza o escopo das ações e metas, preservando a referência histórica do diagnóstico.
- **5.3 — Execução:** iniciar, retornar a pendente, concluir e reabrir. Evidências textuais com autor e data. Histórico de criação, mudança de status, evidências e edição de nome, responsável e prazo.
- **5.4 — Prazos:** atraso factual pela data de Cuiabá; janela preventiva de 1, 3, 7 ou 14 dias escolhida pelo usuário e desativada inicialmente. Filtro de prazo próximo, indicação do responsável e escopo, avisos sem duplicação para a mesma ação/prazo/janela na sessão. A regra preventiva considera ações em aberto; não infere percentuais de progresso insuficiente nem altera metas ou prazos.
- **5.5 — Acompanhamento:** painel com contagens de ações, atrasos, evidências, metas e movimentos recentes. Barra acessível representa somente ações concluídas. Alvo e medições ficam separados do progresso das ações. Avisos internos simulados têm criação, disponibilização, falha, histórico de tentativas e reprocessamento manual. Atalhos levam ao item específico e posicionam o foco nele.

## Validação

- TypeScript sem erros.
- Chrome local: meta incompleta rejeitada, medição fora do mês rejeitada, criação de ação pela meta, escopo, status, evidência, conclusão/reabertura, histórico de prazo e alvo, alertas sem duplicatas, falha e reprocessamento com histórico, foco no item e layout de 320 px.
- Diagnóstico → parecer → meta → ação: preservação de origem, período e escopo, inclusive após renomear a filial.
- Modelo de calendário: ano bissexto, datas inexistentes, fim do mês, virada de ano e janela preventiva explícita.
- Inspeção visual do acompanhamento no desktop. Formulários e barra de progresso seguem as orientações consultadas do Modern Web Guidance.
- Build de produção concluído com sucesso: página principal de 47 kB e 150 kB de JavaScript no primeiro carregamento. Permanece o aviso preexistente do SWC nativo do Windows; o Next concluiu usando a alternativa disponível do compilador.

## Limitações

Responsáveis são nomes de demonstração; associação a usuários, permissões por escopo e bloqueios de alteração exigem autenticação e autorização no servidor. Os critérios de segurança de 5.1–5.3 permanecem pendentes do backend.

Avisos são simulados na própria interface: não há envio externo, fila durável, SMS, e-mail ou push. A opção de falhar o próximo aviso e o reprocessamento manual servem à demonstração. Recarregar o navegador limpa os registros da sessão.

Não há regra oficial de risco por progresso, fórmula ICF ou cálculo de XP. Maturidade, resultados empresariais, execução e XP ficam separados. A área de conquistas mantém seus exemplos existentes, sem novas regras de gamificação.

## Arquivos

Novos: `src/lib/execution.ts`, `src/app/hub-execution-history.tsx`, `src/app/hub-execution-progress.tsx`, `src/app/hub-execution.css`, `src/app/use-notification-delivery.ts` e este registro.

Alterados: `src/lib/mock.ts`, `src/app/hub-goals.tsx`, `src/app/hub-priorities.tsx`, `src/app/hub-action-plan.tsx`, `src/app/hub-item-editors.tsx`, `src/app/hub-notifications.tsx`, `src/app/page.tsx` e `README.md`.

Próximo passo: épico 6 — carteira e apoio da iLimit, após confirmação do usuário. Login e página de vendas permanecem adiados.
