# Story 1.9 — Contexto autorizado por requisição

Status: review (incremento e integração PostgreSQL validados em 2026-12-14; autenticação de produção permanece fora deste incremento)

## Objetivo e rastreabilidade

Incremento técnico dos critérios de isolamento/auditoria das stories 1.3, 1.6 e 1.8; FR7–FR8, FR86, pré-requisito FR109–FR110. A fundação continua em andamento; não certificar RLS aplicada nem autenticação real.

## Plano e aceite

- [x] Resolver usuário e tenant da rota, validando associação ativa no servidor antes da ação; cabeçalho de tenant não concede contexto. Testes de identidade ausente, outro tenant/usuário e suspensão aprovados.
- [x] Delimitar uma transação EF Core por ação; definir contexto PostgreSQL com `set_config(..., true)` parametrizado para duração da transação. Integração real, incluindo reutilização da mesma conexão sem reset do pool, aprovada.
- [x] Confirmar alterações e auditoria juntas somente em resultado de sucesso; erro ou exceção descarta a transação. Bootstrap/commit e rollback após falha real de auditoria aprovados no PostgreSQL.
- [x] Responder 401/403 sem depender de um handler de autenticação ainda não configurado; respostas do filtro verificadas.
- [x] Testar ausência de identidade, associação cruzada/suspensa, execução permitida e rollback em erro/exceção no ciclo do filtro (scope simulado).
- [x] Atualizar documentação e registrar limitações para RLS e autenticação real.

## Limites

A validação de membership agora ocorre dentro da transação, após definir o contexto candidato, antes da ação. RLS foi aplicada pela migration TenantIsolation exclusivamente no banco de testes nesta etapa. A criação de empresa gera tenant no servidor, configura seu contexto e reutiliza identidade existente. O contexto real de autenticação ainda não foi conectado; o fallback demo continua limitado a Development. Autorização por role/filial permanece no servidor.

## Dev Agent Record

Implementados `TenantRequestFilter`, `IRequestDataScope` e `PostgresRequestDataScope`; membership revalidada por usuário/tenant/status. Controllers retornam 403 explícito. Claims são usados apenas de identidade autenticada; fallback demonstrativo continua Development-only. Mutações e auditoria usam o mesmo DbContext e transação da ação.

Validação de 2026-12-14: 24/24 testes aprovados, zero ignorados (13 unitários + 11 de PostgreSQL). Build das camadas sem erros. PostgreSQL 17 via Compose isolado na porta 25439; conta runtime NOSUPERUSER/NOBYPASSRLS, não proprietária. Verificados metadados de RLS nas nove tabelas, contexto ausente, isolamento, WITH CHECK, FK de filial por tenant, filtro com associação negada, bootstrap/commit, rollback real, reuso de conexão, proteção da auditoria e recusa de conta administrativa. Auditoria NuGet não foi reexecutada.

Migration TenantIsolation corrige relacionamentos que antes usavam colunas shadow. O upgrade recusa vínculos legados inconsistentes antes de remover colunas redundantes; o downgrade recompõe os vínculos antigos. Aplicação em banco existente exige backup e revisão; só o banco fictício de testes foi migrado.

## File List

- `apps/api/src/IcfHub.Application/RequestScopeContracts.cs`
- `apps/api/src/IcfHub.Application/AccessContracts.cs`
- `apps/api/src/IcfHub.Infrastructure/PostgresRequestDataScope.cs`
- `apps/api/src/IcfHub.Api/TenantRequestFilter.cs`
- `apps/api/src/IcfHub.Api/Program.cs`
- `apps/api/src/IcfHub.Api/DemoCurrentUserContext.cs`
- `apps/api/src/IcfHub.Api/Controllers/AccessController.cs`
- `apps/api/src/IcfHub.Api/Controllers/TenantsController.cs`
- `apps/api/src/IcfHub.Api/Controllers/UnitsController.cs`
- `apps/api/tests/IcfHub.Api.Tests/TenantRequestFilterTests.cs`
- `infra/database/README.md`
- `infra/database/rls/001-tenant-policies.sql`
- `_bmad-output/implementation-artifacts/14-epic-1-backend-foundation.md`
- Este artefato.
- `apps/api/src/IcfHub.Infrastructure/AppDbContext.cs`
- `apps/api/src/IcfHub.Infrastructure/IcfHub.Infrastructure.csproj`
- `apps/api/src/IcfHub.Infrastructure/TenantSecuritySql.cs`
- `apps/api/src/IcfHub.Infrastructure/Migrations/20261214152332_TenantIsolation.cs`
- `apps/api/src/IcfHub.Infrastructure/Migrations/20261214152332_TenantIsolation.Designer.cs`
- `apps/api/src/IcfHub.Infrastructure/Migrations/AppDbContextModelSnapshot.cs`
- `apps/api/tests/IcfHub.Api.Tests/PostgresIsolationTests.cs`
- `infra/database/compose.tests.yml`
- `infra/database/test-isolation.ps1`
