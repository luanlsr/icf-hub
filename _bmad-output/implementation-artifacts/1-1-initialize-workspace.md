# Story 1.1: Inicializar o workspace do ICF Hub

Status: in-progress

## Story

As a equipe de desenvolvimento,
I want iniciar o workspace web, API, worker e contratos conforme a arquitetura aprovada,
So that as próximas capacidades possam ser implementadas em uma base consistente e reproduzível.

## Acceptance Criteria

1. Given que o repositório está em estado inicial de greenfield, when o workspace é preparado, then o app web atual fica identificado como a superfície executável do MVP e os limites futuros de API, worker e contratos ficam documentados sem criar backend prematuramente.
2. Given que o workspace precisa ser executado localmente, when a equipe inicia o frontend, then o comando documentado funciona sem segredos ou dados reais de clientes.
3. Given que a base precisa ser validada, when a verificação inicial é executada, then lint e build passam, e as convenções de fronteira do workspace ficam documentadas.

## Tasks / Subtasks

- [x] Registrar o estado atual do workspace e seus limites de implementação. (AC: 1, 3)
  - [x] Documentar a correspondência atual entre `src/` e o futuro `apps/web`.
  - [x] Documentar `apps/api`, `apps/analytics-worker` e `packages/contracts` como fronteiras futuras, sem código executável nesta etapa.
- [x] Garantir que a execução local do frontend seja reproduzível. (AC: 2)
  - [x] Conferir scripts de desenvolvimento, lint e build existentes.
  - [x] Confirmar que os mocks são explicitamente fictícios e não contêm dados de clientes.
- [ ] Executar as validações disponíveis e registrar o resultado. (AC: 3)
  - [ ] Executar `npm run lint` — instalação local ainda acusa `estraverse` ausente.
  - [x] Executar `npm run build` — concluído com sucesso; Next exibiu aviso sobre o binário SWC local.

## Dev Notes

- A instrução de projeto em `AGENTS.md` determina frontend navegável com dados simulados como prioridade atual.
- A arquitetura futura prevê Next.js, ASP.NET Core, worker Python, PostgreSQL e contratos compartilhados, mas esta história não autoriza iniciar backend, banco, autenticação ou integrações.
- Não adicionar dependências nesta história.
- Não inventar endpoints, fórmulas, pesos, permissões ou regras metodológicas.
- Preservar a separação entre maturidade ICF, performance empresarial e XP.

## Dev Agent Record

### Implementation Plan

- [x] Documentar fronteiras do workspace.
- [x] Validar scripts existentes.
- [x] Registrar limitações e próximos passos.

### Completion Notes

O workspace foi preparado como frontend-first. O build de produção concluiu com sucesso. O lint ainda depende de uma reinstalação limpa das dependências, pois o `node_modules` local acusa o módulo `estraverse` ausente. Nenhuma dependência nova foi adicionada.

### File List

- `_bmad-output/implementation-artifacts/1-1-initialize-workspace.md`
- `docs/WORKSPACE_BOUNDARIES.md`
- `README.md`

## Change Log

| Date | Change |
|---|---|
| 2026-12-09 | Story materializada para iniciar a implementação com escopo frontend-first. |
