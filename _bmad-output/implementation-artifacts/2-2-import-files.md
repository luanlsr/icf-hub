# Story 2.2: Importar arquivos empresariais

Status: in-progress

## Story

As a proprietário ou gestor de uma empresa,
I want selecionar um arquivo empresarial para importação,
So that eu possa preparar dados existentes para análise sem redigitar tudo.

## Acceptance Criteria

1. O usuário seleciona um formato suportado e consulta os limites.
2. O sistema registra uma prévia com origem, versão e motivos de rejeição.
3. A confirmação aplica linhas válidas sem duplicar valores existentes.
4. Processamento assíncrono e suporte aos formatos restantes continuam pendentes.

## Tasks / Subtasks

- [x] Adicionar área de importação à tela de dados e métricas.
- [x] Permitir seleção local de CSV, Excel e PDF.
- [x] Criar estados de arquivo selecionado, formato reconhecido e erro.
- [x] Informar no modo demonstrativo que o conteúdo não é enviado nem armazenado.
- [x] No modo conectado, validar e confirmar CSV com persistência de linhas e auditoria.
- [ ] Implementar processamento assíncrono durável e os formatos Excel e PDF.
- [x] Processar a aplicação de linhas CSV em fila persistida com retomada e tentativas limitadas.
- [x] Mover também a leitura e validação inicial para processamento assíncrono.
- [x] Validar XLSX da primeira planilha com limites de leitura e aplicar pela fila existente.

## Dev Notes

- Implementação frontend-first; a validação atual verifica somente a extensão.
- Não foram criados parser, upload, armazenamento, integração ou processamento assíncrono.
- Arquivos reais de clientes não devem ser usados nas demonstrações.

## Dev Agent Record

### Implementation Plan

- Criar componente de seleção de arquivo com estado local.
- Mostrar feedback de extensão reconhecida ou inválida.
- Validar build de produção.

### Completion Notes

O modo conectado enfileira a validação de CSV e XLSX, guarda hash, linhas e motivos de rejeição e permite confirmar linhas válidas. Validação e aplicação usam fila persistida, com retomada, revalidação de permissão e tentativas limitadas. O conteúdo temporário é removido após validação ou rejeição. PDF permanece pendente de contrato de extração.

### File List

- `src/app/page.tsx`
- `src/app/globals.css`
- `_bmad-output/implementation-artifacts/2-2-import-files.md`
- `apps/api/src/IcfHub.Api/Controllers/MetricImportsController.cs`
- `apps/api/src/IcfHub.Infrastructure/Migrations/20261224150000_MetricImportStaging.cs`
- `apps/api/tests/IcfHub.Api.Tests/MetricImportHttpTests.cs`
- `src/app/hub-account-metric-imports.tsx`
- `src/lib/access-api.ts`
- `docs/METRIC_DATA.md`
- `apps/api/src/IcfHub.Api/MetricImportQueue.cs`
- `apps/api/src/IcfHub.Api/MetricImportProcessor.cs`
- `apps/api/src/IcfHub.Infrastructure/Migrations/20261224160000_MetricImportQueue.cs`
- `apps/api/src/IcfHub.Infrastructure/PostgresRequestDataScope.cs`
- `apps/api/src/IcfHub.Api/Program.cs`
- `apps/api/tests/IcfHub.Api.Tests/PostgresIsolationTests.cs`
- `infra/database/supabase/provision-runtime.sql`
- `src/app/hub-account-company.tsx`
- `apps/api/src/IcfHub.Api/MetricWorkbook.cs`
- `apps/api/tests/IcfHub.Api.Tests/MetricWorkbookTests.cs`
- `apps/api/src/IcfHub.Api/MetricFileValidator.cs`
- `apps/api/src/IcfHub.Api/MetricValidationProcessor.cs`
- `apps/api/src/IcfHub.Infrastructure/Migrations/20261224170000_MetricImportValidation.cs`

## Change Log

| Date | Change |
|---|---|
| 2026-12-10 | Adicionada seleção e validação visual de formatos de arquivo. |
| 2026-12-23 | Conectada prévia e confirmação de CSV com histórico e isolamento. |
| 2026-12-24 | Adicionada leitura limitada da primeira planilha XLSX com a mesma fila de confirmação. |
