# 5.1 — Criar metas relacionadas ao diagnóstico

## Status

Review — metas qualitativas do MVP implementadas.

## Tasks/Subtasks

- [x] Criar metas com título, dimensão, período e escopo do diagnóstico.
- [x] Vincular a versão da prioridade quando a dimensão selecionada corresponder.
- [x] Validar período, dimensão, autorização e isolamento no servidor.
- [x] Listar metas no Portal conectado.
- [x] Testar persistência, entradas inválidas e acesso entre empresas.
- [x] Atualizar o status das histórias.

## Dev Agent Record

### Implementation Plan

Reutilizar a entidade Goal e registrar o vínculo com a versão da prioridade em tabela isolada por empresa.

### Completion Notes

68 testes PostgreSQL aprovados, TypeScript e ESLint aprovados. Metas quantitativas e medição seguem como dívida técnica.

### File List

- apps/api/src/IcfHub.Api/Controllers/DiagnosticGoalsController.cs
- apps/api/src/IcfHub.Infrastructure/Migrations/20261228000000_DiagnosticGoals.cs
- apps/api/tests/IcfHub.Api.Tests/DiagnosticDraftHttpTests.cs
- apps/api/tests/IcfHub.Api.Tests/PostgresIsolationTests.cs
- infra/database/supabase/provision-runtime.sql
- src/lib/access-api.ts
- src/app/hub-account-diagnostics.tsx
- docs/TECHNICAL_DEBT_MVP.md
- docs/STATUS_HISTORIAS.md

### Change Log

- 2026-12-28 — Metas conectadas ao diagnóstico e à prioridade.
