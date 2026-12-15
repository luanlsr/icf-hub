# Preparação de hospedagem — 2026-12-14

## Escopo

O solicitante direcionou o trabalho para hospedagem com Vercel/Supabase e perguntou sobre Railway. Foi preparada a composição frontend Vercel, API .NET Railway e PostgreSQL Supabase. Autenticação/aceite de convite permanecem no backlog do Epic 1; não foram substituídos por Supabase Auth.

## Implementação

- Docker multi-stage da API, runtime sem root, configuração Railway e porta `PORT` dinâmica.
- Rota `/health/live` independente de identidade, explicitamente limitada à saúde do processo.
- Configuração Vercel para Next.js e controle de cache do service worker.
- Factory de migrations exige destino administrativo explícito; eliminada conexão local hardcoded.
- Provisionamento SQL repetível da role `icfhub_runtime`, inicialmente sem LOGIN/senha, sem herdar roles e sem privilégio de alteração/exclusão de auditoria. O script não toca nos schemas nativos de Supabase.
- Guia operacional e modelo de variáveis sem credenciais reais. O projeto remoto deve ser dedicado ao ICF para evitar colisões de nomes no schema public.

## Verificações

- Suíte PostgreSQL/local: 25/25 aprovados, zero ignorados; inclui teste de repetição do provisionamento e permissões resultantes.
- Configurações JSON lidas com sucesso; build Next.js finalizado (fallback SWC conhecido do ambiente Windows).
- Imagem Docker reconstruída com sucesso, sem avisos de auditoria NuGet no restore/publicação do runtime final.
- Smoke test do container: porta dinâmica 8087, `/health/live` = 200, rota protegida com header demo em Production = 401, usuário não-root 1654. Container de smoke parado/removido automaticamente ao concluir.
- Confirmada ausência de `Microsoft.EntityFrameworkCore.Design.dll` e dos assemblies antigos Pkcs/Xml no diretório da aplicação publicada. `IncludeEfDesignTime=false` no restore/publish da imagem separa ferramentas de migrations do runtime. As dependências design-time locais da versão atual ainda precisam de atualização; não foi afirmada ausência de vulnerabilidades em todo o workspace.

## Limites e continuação

Não houve criação de contas, recursos externos, conexão Supabase real, migrations remotas ou publicação. Integrações Railway/Vercel/Supabase foram localizadas e sugeridas; instalação/conexão ainda não confirmadas. Healthcheck não certifica conexão de banco ou login. A interface continua usando mocks; API em Production rejeita identidade demonstrativa. Depois da preparação, retomar autenticação, aceite de convite e integração frontend/API antes de disponibilizar fluxo real a clientes.

## Arquivos

- `apps/api/Dockerfile`, `.dockerignore`, `railway.json`, `vercel.json`.
- `apps/api/src/IcfHub.Api/Program.cs`.
- `apps/api/src/IcfHub.Infrastructure/AppDbContextFactory.cs`.
- `apps/api/src/IcfHub.Api/IcfHub.Api.csproj` e `apps/api/src/IcfHub.Infrastructure/IcfHub.Infrastructure.csproj` (separação do build design-time).
- `infra/database/supabase/provision-runtime.sql`.
- `apps/api/tests/IcfHub.Api.Tests/IcfHub.Api.Tests.csproj` e `PostgresIsolationTests.cs`.
- `infra/deploy/railway.env.example`.
- `docs/DEPLOY_VERCEL_RAILWAY_SUPABASE.md`, `README.md`, `.gitignore`, `docs/DECISIONS.md`.
