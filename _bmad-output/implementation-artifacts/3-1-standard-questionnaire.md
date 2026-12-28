# Story 3.1: Responder o questionário padrão

Status: review — escopo provisório do MVP implementado. Conteúdo oficial pendente.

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
- [x] Persistir rascunhos e respostas com autorização e isolamento por empresa.
- [x] Retomar na próxima pergunta pendente e apresentar progresso e revisão antes da conclusão.
- [x] Proteger versões publicadas do catálogo contra alterações em perguntas, opções e dimensões.
- [x] Registrar evidências por resposta e exigir evidência atual quando o modelo solicitar.
- [ ] Disponibilizar o conteúdo oficial após aprovação do Manual ICF.

## Dev Notes

- A base conectada usa versões publicadas no catálogo. Nenhum questionário oficial é pré-carregado.
- Rascunhos, respostas e conclusão são isolados por empresa. Evidências textuais registram fonte, período e responsável. Evidências de respostas alteradas deixam de satisfazer a conclusão.
- O contrato inicial disponibiliza apenas modelos publicados sem segmentação até existir correspondência aprovada de segmentos.

- O modo demonstrativo usa estado local e perguntas de exemplo.
- O modo conectado consulta somente modelos publicados sem segmentação. A publicação de uma nova versão exige um modelo em rascunho com perguntas e uma metodologia publicada.
- Nenhum score, peso ou fórmula é calculado.

## Dev Agent Record

### Implementation Plan

- Adicionar estado local de pergunta e respostas.
- Substituir o diagnóstico estático por um fluxo de questionário.
- Adicionar estilos de opções, progresso e conclusão.
- Validar build.

### Completion Notes

API e Portal passaram a oferecer rascunho persistido, retomada, validação de respostas e conclusão sem cálculo de score. Modelos sintéticos são usados apenas em testes.

Questionário demonstrativo implementado. Build deve ser validado após a alteração.

### File List

- `src/app/page.tsx`
- `src/app/globals.css`
- `_bmad-output/implementation-artifacts/3-1-standard-questionnaire.md`
- `apps/api/src/IcfHub.Api/Controllers/DiagnosticsController.cs`
- `apps/api/src/IcfHub.Infrastructure/Migrations/20261224180000_DiagnosticDrafts.cs`
- `apps/api/src/IcfHub.Infrastructure/Migrations/20261224190000_FreezePublishedQuestionnaires.cs`
- `apps/api/src/IcfHub.Infrastructure/Migrations/20261224200000_DiagnosticEvidenceContext.cs`
- `apps/api/src/IcfHub.Domain/IntelligenceModel.cs`
- `apps/api/src/IcfHub.Infrastructure/Migrations/AppDbContextModelSnapshot.cs`
- `apps/api/tests/IcfHub.Api.Tests/DiagnosticDraftHttpTests.cs`
- `src/app/hub-account-diagnostics.tsx`
- `src/app/hub-account-company.tsx`
- `src/lib/access-api.ts`
- `infra/database/supabase/provision-runtime.sql`
- `apps/api/tests/IcfHub.Api.Tests/PostgresIsolationTests.cs`

## Change Log

| Date | Change |
|---|---|
| 2026-12-10 | Implementado questionário visual com progresso, respostas locais e resumo de conclusão. |
| 2026-12-23 | Adicionados progresso conectado, revisão e proteção de versões publicadas. |
| 2026-12-23 | Conectadas evidências textuais e validação de vínculo com a resposta atual. |
