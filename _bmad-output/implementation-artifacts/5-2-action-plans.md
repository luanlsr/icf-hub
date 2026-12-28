# 5.2 — Criar plano de ação com responsáveis e prazos

## Status

Review — escopo do MVP implementado.

## Tasks/Subtasks

- [x] Criar planos vinculados ao diagnóstico e opcionalmente à meta e prioridade.
- [x] Configurar rascunho iniciado pela recomendação.
- [x] Registrar ações com dimensão, responsável, prazo e prioridade informada.
- [x] Validar associação ativa e acesso à filial do responsável.
- [x] Restringir gravação à administração e isolar dados por empresa.
- [x] Exibir planos e ações no Portal conectado.
- [x] Validar persistência, acesso indevido e conflito de ativação.
- [x] Atualizar o status das histórias.

## Dev Agent Record

### Implementation Plan

Reutilizar as entidades de plano e ação. Validar responsáveis no servidor conforme a associação e o escopo existentes. Registrar a origem do plano e a versão da prioridade.

### Completion Notes

68 testes PostgreSQL aprovados. TypeScript e ESLint passaram. A execução das ações e evidências será tratada na 5.3. A prioridade da ação é informada pelo gestor.

### File List

- apps/api/src/IcfHub.Api/Controllers/DiagnosticPlansController.cs
- apps/api/src/IcfHub.Infrastructure/Migrations/20261229000000_PlanExecutionContext.cs
- apps/api/src/IcfHub.Api/MetricImportQueue.cs
- apps/api/tests/IcfHub.Api.Tests/DiagnosticDraftHttpTests.cs
- apps/api/tests/IcfHub.Api.Tests/PostgresIsolationTests.cs
- infra/database/supabase/provision-runtime.sql
- src/app/hub-diagnostic-plans.tsx
- src/app/hub-account-diagnostics.tsx
- src/lib/access-api.ts
- docs/STATUS_HISTORIAS.md

### Change Log

- 2026-12-29 — Planos e ações conectados com validação de escopo. Teste de fila isolado por identificador do trabalho.
