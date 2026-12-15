# Story 2.1: Inserir dados e métricas manualmente

Status: review

## Story

As a proprietário ou gestor de uma empresa,
I want inserir métricas com dimensão, período e origem,
So that eu consiga organizar os dados necessários para uma avaliação futura.

## Acceptance Criteria

1. O usuário consegue escolher uma dimensão, informar métrica, valor, período e origem.
2. O sistema mostra os registros adicionados na sessão atual.
3. O fluxo informa claramente que não há persistência, integração ou cálculo metodológico nesta etapa.
4. O estado vazio orienta o usuário sobre como começar.

## Tasks / Subtasks

- [x] Adicionar entrada “Dados e métricas” à navegação.
- [x] Criar formulário manual com contexto da métrica.
- [x] Criar lista de registros e estado vazio.
- [x] Manter registros em estado local e limpar o formulário após salvar.
- [x] Preservar separação entre dados, maturidade, performance e XP.

## Dev Notes

- Implementação frontend-first com `useState` local.
- Nenhuma métrica real, fórmula, peso, score, banco ou integração foi criada.
- O valor digitado é apenas exibido como registro demonstrativo.

## Dev Agent Record

### Implementation Plan

- Adicionar o tipo local de registro e estado de sessão.
- Implementar formulário e lista de métricas.
- Adicionar estilos responsivos e transparência de estado.
- Validar build.

### Completion Notes

Entrada manual de dados implementada. Build será validado após a alteração.

### File List

- `src/app/page.tsx`
- `src/app/globals.css`
- `_bmad-output/implementation-artifacts/2-1-manual-metrics.md`

## Change Log

| Date | Change |
|---|---|
| 2026-12-10 | Implementada entrada manual de métricas com contexto e lista local. |
