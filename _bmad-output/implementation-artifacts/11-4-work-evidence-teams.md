# 11.4 — Acompanhar evidências, equipes e capacidade

## Status
Concluída no escopo MVP, pronta para revisão.

## Aceite
Comentários e anexos internos com autoria. Publicação explícita e revogável para cliente vinculado. Equipes e atribuições ativas delimitam acesso. Capacidade declarada e atrasos são exibidos sem estimativas inventadas.

## Tasks/Subtasks
- [x] Implementar comentários, PDF interno e compartilhamento revogável.
- [x] Implementar equipes e escopo de carteira com revogação.
- [x] Reutilizar capacidade declarada na carteira do Management.
- [x] Validar testes integrados finais.

## Dev Agent Record
Capacidades work.read, work.write, work.share e work.all precisam de concessão explícita. Sem work.all, o acesso a projetos depende de atribuição ativa. Compartilhamento publica somente texto confirmado. Regras e papéis exigem validação com a iLimit.

## File List
- apps/api/src/IcfHub.Api/Controllers/InternalWorkController.cs
- apps/api/src/IcfHub.Infrastructure/Migrations/20270122000000_WorkPortfolioScope.cs
- src/app/hub-shared-work.tsx
- src/app/hub-internal-work.tsx
- apps/api/tests/IcfHub.Api.Tests/InternalWorkHttpTests.cs
- apps/api/src/IcfHub.Infrastructure/Migrations/20270124000000_WorkActiveClientScope.cs

## Change Log
- Evidências e compartilhamento com isolamento por carteira e empresa.
- Suíte PostgreSQL aprovada com 75 testes.
