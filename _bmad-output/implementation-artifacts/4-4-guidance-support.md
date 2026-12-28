# 4.4 — Consultar recomendações e solicitar apoio

## Status

Review — escopo provisório do MVP implementado.

## Tasks/Subtasks

- [x] Exibir recomendações vinculadas à prioridade selecionada.
- [x] Registrar solicitação de apoio com contexto, autor e versão da prioridade.
- [x] Criar plano e ação em rascunho vinculados ao diagnóstico e à dimensão.
- [x] Evitar duplicações e rejeitar versões desatualizadas.
- [x] Validar autorização e isolamento por empresa.
- [x] Executar testes PostgreSQL, TypeScript e ESLint.
- [x] Atualizar o status das histórias.

## Dev Agent Record

### Implementation Plan

Reutilizar a seleção de prioridade e a autorização de gestor. Persistir solicitações e planos nas entidades existentes, preservando o vínculo com a versão escolhida.

### Completion Notes

68 testes PostgreSQL aprovados, incluindo criação, repetição, conflito e acesso entre empresas. TypeScript e ESLint passaram. O atendimento permanece no estado inicial e não há envio externo.

### File List

- apps/api/src/IcfHub.Api/Controllers/DiagnosticGuidanceController.cs
- apps/api/src/IcfHub.Infrastructure/Migrations/20261227000000_DiagnosticGuidanceFollowups.cs
- apps/api/tests/IcfHub.Api.Tests/DiagnosticDraftHttpTests.cs
- apps/api/tests/IcfHub.Api.Tests/PostgresIsolationTests.cs
- infra/database/supabase/provision-runtime.sql
- src/lib/access-api.ts
- src/app/hub-account-diagnostics.tsx
- docs/TECHNICAL_DEBT_MVP.md
- docs/STATUS_HISTORIAS.md

### Change Log

- 2026-12-27 — Recomendações provisórias, solicitação de apoio e plano inicial conectados.
