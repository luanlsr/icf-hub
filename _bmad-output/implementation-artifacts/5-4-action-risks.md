# 5.4 — Identificar riscos e atrasos

## Status

Concluída no escopo provisório do MVP.

## Tasks/Subtasks

- [x] Identificar atrasos em ações abertas com prazo ultrapassado.
- [x] Sinalizar ações ainda não iniciadas com prazo em até três dias.
- [x] Mostrar prazo, responsável, motivo e versão da regra no Portal.
- [x] Preservar estado da ação, meta e autorização existente.
- [x] Testar limites da regra e consulta isolada por empresa.
- [x] Atualizar status e dívida técnica.

## Dev Agent Record

A avaliação ocorre na consulta com horário UTC do servidor. Ações concluídas e rascunhos não geram sinalização. O estado em andamento não recebe risco antecipado nesta versão.

### Validação

69 testes aprovados na suíte PostgreSQL, TypeScript e ESLint aprovados.

### Arquivos

- apps/api/src/IcfHub.Api/ActionScheduleRules.cs
- apps/api/src/IcfHub.Api/Controllers/DiagnosticExecutionController.cs
- apps/api/tests/IcfHub.Api.Tests/ActionScheduleRulesTests.cs
- apps/api/tests/IcfHub.Api.Tests/DiagnosticDraftHttpTests.cs
- src/app/hub-plan-execution.tsx
- src/lib/access-api.ts
- docs/STATUS_HISTORIAS.md
- docs/TECHNICAL_DEBT_MVP.md
