# 4.2 — Filtrar resultados por contexto

## Status

Review — filtros conectados disponíveis.

## Tasks/Subtasks

- [x] Filtrar por filial, dimensão, responsável e período na empresa selecionada.
- [x] Manter contexto visível e restaurável pela URL.
- [x] Restringir os resultados aos registros retornados pela API autorizada.
- [x] Exibir estado vazio para escopos indisponíveis.
- [x] Validar testes, TypeScript e ESLint.
- [x] Atualizar `docs/STATUS_HISTORIAS.md`.

## Dev Agent Record

### Implementation Plan

Reutilizar a listagem de métricas com autorização por empresa e filial. Os filtros locais refinam os registros retornados. A seleção da empresa continua na navegação existente.

### Completion Notes

Quatro testes de evolução e filtros aprovados. TypeScript e ESLint passaram. A URL preserva parâmetros externos e a navegação por hash.

### File List

- src/lib/metric-filters.ts
- src/app/hub-metric-filters.tsx
- src/app/hub-account-metrics.tsx
- tests/metric-filters.test.cjs
- docs/STATUS_HISTORIAS.md

### Change Log

- 2026-12-25 — Filtros restauráveis sobre métricas autorizadas.
