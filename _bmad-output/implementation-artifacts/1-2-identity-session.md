# Story 1.2 — Identidade persistida e sessão web

Status: review (sessão, cadastro, recuperação e UI conectados no ambiente local; entrega externa de mensagens e staging pendentes)

## Plano do incremento

Implementar a base aprovada ASP.NET Core Identity com store EF Core no schema `identity`, separado das tabelas de domínio. Entregar login de conta confirmada, consulta da sessão e logout por cookie seguro; validar CSRF e lockout/rate limiting em HTTP real de teste. Não criar contas de produção ou enviar e-mails.

- [x] Conta persistida, migrations de identidade e grants específicos.
- [x] Login com senha correta e e-mail confirmado, respostas genéricas a falhas e bloqueio por tentativas.
- [x] Cookie HttpOnly/Secure, CSRF para mutações, 401/403 em API sem redirecionamento.
- [x] Sessão/claims conectadas ao contexto atual; header demo não substitui login nas rotas de conta.
- [x] Testes HTTP/Identity no PostgreSQL, além dos testes de isolamento existentes.

## Limites do incremento

Cadastro self-service, confirmação, recuperação, aceite de convite e UI estão implementados no ambiente local conectado. O envio externo de mensagens e a validação em staging seguem pendentes. Uma conta confirmada pode ser criada somente por administração/serviço de identidade autorizado; nenhum endpoint de confirmação arbitrária será exposto. O schema de identidade não será exposto na Data API Supabase. A autenticação de senha exige um store global de identidade; RLS de negócio segue aplicada separadamente.

## Dev Agent Record

Implementados AccountDbContext/HubIdentityUser, migration `20261214155359_InitialIdentity` e quatro rotas (`csrf`, `login`, `session`, `logout`). Identity usa schema/histórico próprios; UserManager/SignInManager e cookies padrão do ASP.NET. Serviços MVC incluem suporte ao filtro antiforgery. O filtro de tenant reconhece somente metadado de identidade declarado no servidor para não exigir tenant antes de login.

Validação em 2026-12-14: `infra/database/test-isolation.ps1` recompilou a API e passou **34/34 testes**, zero ignorados (13 unitários + 12 PostgreSQL existentes + 9 HTTP/Identity). Os testes HTTP usam HTTPS/TestServer, conta runtime sem superprivilégios e store PostgreSQL real; Data Protection efêmero só no host de teste. Fixture de coleção compartilhada evita provisionamento concorrente de roles. Nenhuma conta ou migration foi criada no Supabase real.

Erros intermediários de fixture/configuração foram corrigidos antes da conclusão: compartilhamento do banco de teste, uso da connection string original sem depender da string sanitizada do pool, registro dos serviços de antiforgery MVC. Não houve desativação de CSRF ou RLS para fazer os testes passarem.

DataProtection__KeyPath permite persistência de chaves quando houver volume/configuração. Proxy confiável/HTTPS, origem de cookies entre frontend/API, auditoria de autenticação e revogação centralizada de sessões permanecem parte da preparação de produção. O runtime Docker não foi reconstruído nesta etapa; última validação da imagem antecede este incremento.

## File List

- `apps/api/src/IcfHub.Infrastructure/AccountDbContext.cs`
- `apps/api/src/IcfHub.Infrastructure/IcfHub.Infrastructure.csproj`
- `apps/api/src/IcfHub.Infrastructure/IdentityMigrations/20261214155359_InitialIdentity.cs`
- `apps/api/src/IcfHub.Infrastructure/IdentityMigrations/20261214155359_InitialIdentity.Designer.cs`
- `apps/api/src/IcfHub.Infrastructure/IdentityMigrations/AccountDbContextModelSnapshot.cs`
- `apps/api/src/IcfHub.Api/Controllers/AuthController.cs`
- `apps/api/src/IcfHub.Api/IdentityEndpointAttribute.cs`
- `apps/api/src/IcfHub.Api/Program.cs`
- `apps/api/src/IcfHub.Api/TenantRequestFilter.cs`
- `apps/api/tests/IcfHub.Api.Tests/IcfHub.Api.Tests.csproj`
- `apps/api/tests/IcfHub.Api.Tests/IdentityHttpTests.cs`
- `apps/api/tests/IcfHub.Api.Tests/PostgresIsolationTests.cs`
- `infra/database/supabase/provision-runtime.sql`
- `docs/AUTH_SESSION.md`, `docs/MVP_STATUS.md`, `docs/DEPLOY_VERCEL_RAILWAY_SUPABASE.md`
- `infra/database/README.md`, `README.md`, `docs/DECISIONS.md`, `docs/IDENTIDADE_E_ESCOPO.md`
- `src/app/hub-account.tsx`, `src/app/login/page.tsx`, `src/app/hub-connected-page.tsx`, `src/lib/access-api.ts`
- `_bmad-output/implementation-artifacts/14-epic-1-backend-foundation.md` e este artefato.
