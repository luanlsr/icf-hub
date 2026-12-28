# 4.3 — Apresentar uma prioridade explicável

## Status

Review — fluxo provisório do MVP implementado.

## Tasks/Subtasks

- [x] Apresentar a primeira pendência de resposta ou evidência com contexto.
- [x] Informar insuficiência quando não houver prioridade de negócio selecionada.
- [x] Permitir seleção humana de dimensão coberta em resultado concluído, com justificativa.
- [x] Persistir versões imutáveis com autor, período e resultado de origem.
- [x] Validar autorização, isolamento e conflito de versão no servidor.
- [x] Exibir a prioridade e permitir complementar o questionário.
- [x] Executar testes e atualizar o status das histórias.

## Dev Agent Record

### Implementation Plan

Reutilizar o diagnóstico e a autorização existentes. A escolha provisória de negócio é feita pelo gestor, considerando a cobertura disponível.

### Completion Notes

68 testes PostgreSQL aprovados. TypeScript e ESLint aprovados. A cobertura indica preenchimento e não mede impacto ou urgência. A matriz e a metodologia oficiais estão em [dívida técnica](../../docs/TECHNICAL_DEBT_MVP.md).

### File List

- apps/api/src/IcfHub.Api/DiagnosticPriorityRules.cs
- apps/api/src/IcfHub.Api/Controllers/DiagnosticsController.cs
- apps/api/src/IcfHub.Infrastructure/Migrations/20261226000000_DiagnosticPriorities.cs
- apps/api/tests/IcfHub.Api.Tests/DiagnosticDraftHttpTests.cs
- apps/api/tests/IcfHub.Api.Tests/PostgresIsolationTests.cs
- infra/database/supabase/provision-runtime.sql
- src/lib/access-api.ts
- src/app/hub-account-diagnostics.tsx
- docs/TECHNICAL_DEBT_MVP.md
- docs/STATUS_HISTORIAS.md

### Change Log

- 2026-12-26 — Prioridade provisória conectada com seleção humana e rastreabilidade.
