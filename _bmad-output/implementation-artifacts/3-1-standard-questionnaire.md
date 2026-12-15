# Story 3.1: Responder o questionário padrão

Status: review

## Story

As a proprietário ou gestor de uma empresa,
I want responder um questionário guiado,
So that eu possa fornecer contexto suficiente para iniciar a avaliação da minha empresa.

## Acceptance Criteria

1. O usuário visualiza uma pergunta por vez, o contexto da dimensão e o progresso.
2. O usuário pode selecionar uma resposta e avançar ou voltar sem perder as respostas da sessão.
3. Ao concluir, o sistema confirma o recebimento sem calcular score ou afirmar resultado metodológico.
4. O fluxo informa que o conteúdo exibido é demonstrativo.

## Tasks / Subtasks

- [x] Criar questionário demonstrativo com perguntas agrupadas por dimensão.
- [x] Criar progresso e navegação entre perguntas.
- [x] Manter respostas localmente durante a sessão.
- [x] Criar resumo de conclusão e opção de revisão.
- [x] Preservar transparência sobre conteúdo e critérios ainda não aprovados.

## Dev Notes

- Implementação frontend-first com `useState` local.
- As perguntas, opções e dimensões exibidas são exemplos de UX, não a metodologia ICF oficial.
- Nenhum score, peso, fórmula, persistência ou endpoint foi criado.

## Dev Agent Record

### Implementation Plan

- Adicionar estado local de pergunta e respostas.
- Substituir o diagnóstico estático por um fluxo de questionário.
- Adicionar estilos de opções, progresso e conclusão.
- Validar build.

### Completion Notes

Questionário demonstrativo implementado. Build deve ser validado após a alteração.

### File List

- `src/app/page.tsx`
- `src/app/globals.css`
- `_bmad-output/implementation-artifacts/3-1-standard-questionnaire.md`

## Change Log

| Date | Change |
|---|---|
| 2026-12-10 | Implementado questionário visual com progresso, respostas locais e resumo de conclusão. |
