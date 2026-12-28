# Story 2.1: Inserir dados e métricas manualmente

Status: review

## Story

As a proprietário ou gestor de uma empresa,
I want inserir métricas com dimensão, período e origem,
So that eu consiga organizar os dados necessários para uma avaliação futura.

## Acceptance Criteria

1. O usuário autorizado informa dimensão declarada, métrica, valor, unidade, período, filial e origem.
2. A API registra responsável autenticado, data e versões sem sobrescrever o histórico.
3. O servidor valida acesso, filial, valor e versão esperada. O fluxo não calcula scores metodológicos.
4. A interface mostra o estado vazio e permite confirmar uma nova versão.

## Tasks / Subtasks

- [x] Adicionar entrada “Dados e métricas” à navegação.
- [x] Criar formulário manual com contexto da métrica.
- [x] Criar lista de registros e estado vazio.
- [x] Manter registros em estado local e limpar o formulário após salvar.
- [x] Preservar separação entre dados, maturidade, performance e XP.
- [x] Conectar entrada e histórico à API com autorização por associação e isolamento PostgreSQL.
- [x] Impedir versões duplicadas e auditar a criação de cada versão.

## Dev Notes

- A demonstração continua local. O modo conectado usa a API e as tabelas de métricas.
- A dimensão informada é um rótulo declarado pelo usuário. Não representa aprovação do Manual ICF.
- A escrita exige proprietário ou administrador da empresa. A leitura respeita o escopo de filiais existente.
- Nenhuma fórmula, peso ou score foi criado.

## Dev Agent Record

### Implementation Plan

- Adicionar o tipo local de registro e estado de sessão.
- Implementar formulário e lista de métricas.
- Adicionar estilos responsivos e transparência de estado.
- Validar build.

### Completion Notes

Entrada manual conectada com histórico imutável, controle de versão, auditoria e políticas RLS. A validação usa PostgreSQL isolado e testes HTTP.

### File List

- `src/app/page.tsx`
- `src/app/globals.css`
- `_bmad-output/implementation-artifacts/2-1-manual-metrics.md`
- `apps/api/src/IcfHub.Api/Controllers/MetricsController.cs`
- `apps/api/src/IcfHub.Domain/DataModel.cs`
- `apps/api/src/IcfHub.Infrastructure/BusinessDomainMapping.cs`
- `apps/api/src/IcfHub.Infrastructure/Migrations/20261224144428_ManualMetrics.cs`
- `apps/api/src/IcfHub.Infrastructure/Migrations/20261224144428_ManualMetrics.Designer.cs`
- `apps/api/src/IcfHub.Infrastructure/Migrations/AppDbContextModelSnapshot.cs`
- `apps/api/tests/IcfHub.Api.Tests/ManualMetricsHttpTests.cs`
- `apps/api/tests/IcfHub.Api.Tests/PostgresIsolationTests.cs`
- `infra/database/supabase/provision-runtime.sql`
- `src/lib/access-api.ts`
- `src/app/hub-account-company.tsx`
- `src/app/hub-account-metrics.tsx`

## Change Log

| Date | Change |
|---|---|
| 2026-12-10 | Implementada entrada manual de métricas com contexto e lista local. |
