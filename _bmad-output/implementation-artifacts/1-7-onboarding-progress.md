# Story 1.7: Concluir onboarding com progresso e retomada

Status: review

## Story

As a proprietário ou gestor de uma empresa,
I want seguir um onboarding guiado e retomável,
So that eu saiba o que falta configurar e consiga chegar ao diagnóstico sem depender de um consultor.

## Acceptance Criteria

1. O usuário visualiza a etapa atual, o progresso e o próximo passo.
2. O usuário pode avançar e voltar entre etapas sem perder o estado local da demonstração.
3. Ao concluir a última etapa, o usuário retorna para a visão geral.
4. O fluxo funciona em telas menores sem depender de backend ou dados reais.

## Tasks / Subtasks

- [x] Criar entrada de onboarding na navegação do Portal do Cliente.
- [x] Criar fluxo visual de três etapas com progresso e retomada local.
- [x] Adicionar estado de revisão e retorno para a visão geral.
- [x] Adaptar o layout para desktop e mobile.
- [x] Preservar indicação explícita de dados simulados.

## Dev Notes

- Esta implementação é frontend-first e usa somente `useState` local.
- Não representa persistência, autenticação, tenant ou regras metodológicas reais.
- Dados reais e salvamento no servidor serão implementados somente após a base de autorização e isolamento.

## Dev Agent Record

### Implementation Plan

- Adicionar a aba Onboarding ao shell atual.
- Criar progresso visual, etapas, navegação e retorno ao dashboard.
- Validar build de produção.

### Completion Notes

Fluxo navegável implementado com dados simulados. O progresso da configuração tem persistência conectada à API em modo opt-in. `npm run lint` passou com avisos preexistentes e `npm run build` passou em 2026-12-23; staging ainda não foi validado.

### File List

- `src/app/page.tsx`
- `src/app/globals.css`
- `_bmad-output/implementation-artifacts/1-7-onboarding-progress.md`

## Change Log

| Date | Change |
|---|---|
| 2026-12-09 | Implementado onboarding visual com progresso, retomada local e responsividade. |
