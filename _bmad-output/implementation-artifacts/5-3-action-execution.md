# 5.3 — Executar tarefas e registrar evidências

## Escopo MVP

O responsável atualiza a ação e registra evidências textuais no Portal conectado. A administração da empresa também pode atualizar ações dentro do escopo autorizado.

## Tasks/Subtasks

- [x] Consultar ações e evidências por diagnóstico e empresa.
- [x] Validar autorização, transições e estado esperado no servidor.
- [x] Registrar autor, data, evidência, alterações e auditoria.
- [x] Exigir evidência para concluir a ação.
- [x] Aplicar RLS e permissões mínimas às novas operações.
- [x] Exibir execução e progresso por contagem de ações.
- [x] Cobrir acesso entre empresas e conflitos em teste de integração.
- [x] Atualizar status das histórias.

## Dev Agent Record

O estado permite a fazer, em andamento e concluída. A conclusão aceita evidência já registrada. Ações concluídas não retornam a estados anteriores. A contagem de conclusão é operacional.

### File List

- apps/api/src/IcfHub.Api/Controllers/DiagnosticExecutionController.cs
- apps/api/src/IcfHub.Infrastructure/Migrations/20261230000000_ActionExecutionPolicies.cs
- apps/api/tests/IcfHub.Api.Tests/DiagnosticDraftHttpTests.cs
- apps/api/tests/IcfHub.Api.Tests/PostgresIsolationTests.cs
- infra/database/supabase/provision-runtime.sql
- src/app/hub-plan-execution.tsx
- src/app/hub-diagnostic-plans.tsx
- src/lib/access-api.ts
- docs/STATUS_HISTORIAS.md
- docs/TECHNICAL_DEBT_MVP.md
