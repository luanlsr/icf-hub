# 11.3 — Executar tarefas em lista, Kanban e calendário

## Status
Concluída no escopo MVP, pronta para revisão.

## Aceite
As visões usam as mesmas tarefas, subtarefas e checklists. Alterações registram ator e horário, rejeitam conflitos e podem ser feitas por teclado. Conclusão não altera maturidade ou XP.

## Tasks/Subtasks
- [x] Implementar tarefas, subtarefas e checklists na API.
- [x] Disponibilizar lista, Kanban e calendário com edição por formulário.
- [x] Persistir histórico e validar revisão.
- [x] Validar testes integrados finais.

## Dev Agent Record
O formulário mantém a edição local após conflito. As três visões compartilham os mesmos identificadores e filtro de projeto.

## File List
- apps/api/src/IcfHub.Api/Controllers/InternalWorkController.cs
- src/app/hub-internal-work.tsx
- apps/api/tests/IcfHub.Api.Tests/InternalWorkHttpTests.cs

## Change Log
- Tarefas conectadas às três visualizações.
- Suíte PostgreSQL, TypeScript e ESLint aprovados.
