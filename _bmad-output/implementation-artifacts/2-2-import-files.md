# Story 2.2: Importar arquivos empresariais

Status: review

## Story

As a proprietário ou gestor de uma empresa,
I want selecionar um arquivo empresarial para importação,
So that eu possa preparar dados existentes para análise sem redigitar tudo.

## Acceptance Criteria

1. O usuário visualiza formatos previstos e consegue selecionar um arquivo local.
2. O sistema informa visualmente quando a extensão é reconhecida ou não prevista.
3. O sistema não envia, lê ou persiste o conteúdo do arquivo nesta etapa.
4. O fluxo mantém linguagem clara sobre a validação real ainda futura.

## Tasks / Subtasks

- [x] Adicionar área de importação à tela de dados e métricas.
- [x] Permitir seleção local de CSV, Excel e PDF.
- [x] Criar estados de arquivo selecionado, formato reconhecido e erro.
- [x] Informar que não há leitura nem armazenamento do conteúdo.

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

Importação demonstrativa implementada com estados visuais. Nenhum arquivo é enviado ou processado.

### File List

- `src/app/page.tsx`
- `src/app/globals.css`
- `_bmad-output/implementation-artifacts/2-2-import-files.md`

## Change Log

| Date | Change |
|---|---|
| 2026-12-10 | Adicionada seleção e validação visual de formatos de arquivo. |
