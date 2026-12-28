# História 3.3 — Registrar evidências e contexto do diagnóstico

Status: review — evidências textuais do MVP implementadas. Anexos e retenção pendentes.

## Entrega

- [x] Registrar evidência textual por resposta com fonte, período e responsável autenticado.
- [x] Preservar revisões por referência à evidência anterior.
- [x] Impedir correções concorrentes da mesma evidência e alterações após conclusão.
- [x] Exigir evidência vinculada à resposta atual para concluir perguntas que a exigem.
- [x] Restringir consultas e gravações à empresa autorizada.
- [ ] Implementar anexos físicos e validar regras de retenção e revisão com a iLimit.

## Limites

Fonte e período são informados quando aplicáveis. A evidência é textual. Uma correção cria um registro novo e preserva o anterior. O conteúdo oficial do Manual ICF segue pendente.

## Arquivos

- `apps/api/src/IcfHub.Api/Controllers/DiagnosticsController.cs`
- `apps/api/src/IcfHub.Domain/IntelligenceModel.cs`
- `apps/api/src/IcfHub.Infrastructure/Migrations/20261224200000_DiagnosticEvidenceContext.cs`
- `apps/api/src/IcfHub.Infrastructure/Migrations/20261224220000_DiagnosticEvidenceRevisions.cs`
- `apps/api/tests/IcfHub.Api.Tests/DiagnosticDraftHttpTests.cs`
- `src/app/hub-account-diagnostics.tsx`
- `src/lib/access-api.ts`
