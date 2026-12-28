# 11.2 — Planejar projetos e entregas

## Status
Concluída no escopo MVP, pronta para revisão.

## Aceite
Projetos por cliente e contrato, equipe, responsáveis ativos, marcos e prazos. Alterações registram histórico e rejeitam revisões desatualizadas.

## Tasks/Subtasks
- [x] Implementar projetos, marcos e edição com revisão.
- [x] Validar escopo de cliente, contrato e responsável.
- [x] Validar testes integrados finais.

## Dev Agent Record
Projetos podem existir sem diagnóstico. Estados planejado, ativo e concluído são provisórios para o MVP.

## File List
- apps/api/src/IcfHub.Api/Controllers/InternalWorkController.cs
- apps/api/src/IcfHub.Infrastructure/Migrations/20270117000000_InternalWork.cs
- src/app/hub-internal-work.tsx
- apps/api/tests/IcfHub.Api.Tests/InternalWorkHttpTests.cs
- apps/api/src/IcfHub.Infrastructure/Migrations/20270122000000_WorkPortfolioScope.cs

## Change Log
- Projetos e marcos persistidos com controle de revisão.
- Suíte PostgreSQL aprovada com 75 testes.
