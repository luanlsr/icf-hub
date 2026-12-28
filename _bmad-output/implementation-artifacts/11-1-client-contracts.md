# 11.1 — Manter clientes e contratos cadastrais

## Status
Concluída no escopo MVP, pronta para revisão.

## Aceite
Cadastro e edição de clientes internos e contratos, serviços e documentos, com histórico e autorização explícita para vínculo ao ambiente do cliente. Contratos cadastrais não executam cobrança ou assinatura.

## Tasks/Subtasks
- [x] Implementar API e interface de cadastros, serviços e contratos.
- [x] Validar referências, revisões e documentos internos.
- [x] Registrar histórico e preservar consentimento de vínculo pelo fluxo 10.4.
- [x] Validar testes integrados finais.

## Dev Agent Record
Documentos PDF limitados a 2 MB, com validação básica de assinatura. Antivírus e regras contratuais definitivas permanecem pendentes. Cadastro interno não cria tenant.

## File List
- apps/api/src/IcfHub.Api/Controllers/InternalWorkController.cs
- apps/api/src/IcfHub.Domain/WorkModel.cs
- src/app/hub-internal-work.tsx
- apps/api/tests/IcfHub.Api.Tests/InternalWorkHttpTests.cs
- apps/api/src/IcfHub.Infrastructure/Migrations/20270117000000_InternalWork.cs
- apps/api/src/IcfHub.Infrastructure/Migrations/20270119000000_WorkContractRevision.cs
- infra/database/supabase/provision-runtime.sql

## Change Log
- Implementação conectada do cadastro operacional.
- Suíte PostgreSQL aprovada com 75 testes.
