# Fronteiras do workspace — ICF Hub

## Estado atual do MVP

O frontend do MVP está implementado como um app Next.js + TypeScript na pasta `src/`, usando dados simulados locais. A fundação do backend do Epic 1 também foi criada em `apps/api` com .NET 10, EF Core e PostgreSQL, mas ainda não há autenticação de produção nem dados reais.

Comandos suportados:

```bash
npm install
npm run dev
npm run lint
npm run build
```

## Fronteiras futuras

A arquitetura aprovada prevê a evolução para estas fronteiras:

| Fronteira | Responsabilidade futura | Estado atual |
|---|---|---|
| `apps/web` | Interface Next.js do produto | Representada atualmente por `src/` |
| `apps/api` | API ASP.NET Core, autorização e domínio | Fundação do Epic 1 criada; autenticação real pendente |
| `apps/analytics-worker` | Processamentos analíticos e IA em Python | Não iniciado |
| `packages/contracts` | Contratos compartilhados e versionados | Não iniciado |

O backend só deve avançar para dados reais depois da preparação específica de multi-tenancy, autorização server-side, RLS aplicada e testes de isolamento em banco PostgreSQL.

Em 2026-12-14, a migration TenantIsolation e os testes reais de PostgreSQL comprovaram RLS, bootstrap e rollback no ambiente isolado `icfhub-security-tests`. Isso não substitui login de produção, provisionamento do ambiente de implantação ou validação de novos módulos.

O escopo aprovado inclui CRM e ICF Work internos (Epics 10–13). Seus módulos de domínio serão acrescentados ao monólito .NET por história; não foram criados bancos, workers ou serviços independentes para essa ampliação. A interface atual continua com mocks. Veja `docs/CRM_WORK_PLANO.md`.

## Regras de dados

- Os dados em `src/lib/mock.ts` são fictícios e servem apenas para demonstração visual.
- Nenhum dado real de cliente deve ser inserido no frontend ou em arquivos de demonstração.
- Scores atuais não representam a metodologia ICF aprovada; são valores visuais mockados.
- Maturidade ICF, performance empresarial e XP permanecem conceitos separados.
