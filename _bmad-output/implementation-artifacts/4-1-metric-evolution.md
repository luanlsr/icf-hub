# 4.1 — Visualizar indicadores e evolução

## Status

Review — implementada no Portal conectado.

## Tasks/Subtasks

- [x] Agrupar métricas autorizadas por definição e filial, usando a versão mais recente de cada período.
- [x] Exibir evolução, valores, origem e data de atualização.
- [x] Identificar lacunas, sobreposições e mudanças de origem.
- [x] Orientar o usuário quando houver somente um período ou nenhum indicador.
- [x] Validar a lógica com testes, TypeScript e ESLint.
- [x] Atualizar `docs/STATUS_HISTORIAS.md`.

## Dev Agent Record

### Implementation Plan

Reutilizar a consulta de métricas autorizadas existente. A série usa períodos ordenados e interrompe linhas quando a continuidade ou a origem muda. A tabela mantém os detalhes disponíveis.

### Completion Notes

Dois testes de evolução aprovados. TypeScript e ESLint passaram. A interface usa os dados da API de métricas já existente e não calcula maturidade ou XP.

### File List

- src/lib/metric-evolution.ts
- src/app/hub-metric-evolution.tsx
- src/app/hub-account-metrics.tsx
- tests/metric-evolution.test.cjs
- docs/STATUS_HISTORIAS.md

### Change Log

- 2026-12-25 — Evolução temporal conectada com indicação de lacunas e origem.
