# 3.5 — Revisar e versionar diagnósticos

## Status

Review — fluxo provisório implementado e validado.

## Tasks/Subtasks

- [x] Criar histórico imutável de revisões com autor, data, decisão e justificativa.
- [x] Autorizar gravação no servidor e aplicar isolamento por empresa.
- [x] Vincular cada revisão ao resultado concluído do próprio diagnóstico.
- [x] Controlar concorrência com versão esperada.
- [x] Exibir histórico e resultado correspondente na interface.
- [x] Validar casos de acesso indevido, justificativa inválida e conflito de versão.

## Dev Agent Record

### Implementation Plan

Reutilizar a autorização existente de gestor da empresa como regra provisória. Registrar decisões em versões anexadas ao histórico, vinculadas a resultados concluídos.

### Completion Notes

Suíte PostgreSQL com 68 testes aprovados. TypeScript e ESLint aprovados. A aprovação registra uma decisão interna ao diagnóstico e não publica dados externamente.

### File List

- apps/api/src/IcfHub.Api/Controllers/DiagnosticReviewsController.cs
- apps/api/src/IcfHub.Infrastructure/Migrations/20261225000000_DiagnosticReviewVersions.cs
- apps/api/tests/IcfHub.Api.Tests/DiagnosticDraftHttpTests.cs
- apps/api/tests/IcfHub.Api.Tests/PostgresIsolationTests.cs
- infra/database/supabase/provision-runtime.sql
- src/lib/access-api.ts
- src/app/hub-account-diagnostics.tsx
- docs/DECISIONS.md
- docs/TECHNICAL_DEBT_MVP.md
- docs/STATUS_HISTORIAS.md

### Change Log

- 2026-12-25 — Revisão conectada, histórico imutável e controle de concorrência.
