# Story 1.6 — Aceite de convites

Status: review (backend, integração PostgreSQL e Portal conectado; link manual aprovado em 2026-12-23)

## Plano e critérios

- Aceite por cookie de identidade e e-mail confirmado, com CSRF; nenhuma role, e-mail ou filial do body concede acesso.
- Comparar o destinatário normalizado com o e-mail verificado emitido pela fábrica de claims e revalidado por security stamp.
- Validar tenant, prazo, role e escopos persistidos antes de criar membership.
- Registrar usuário/data de aceite, associação, filiais e auditoria na mesma transação.
- Repetição retorna sucesso sem duplicação se o mesmo aceite ainda possui associação ativa; não restaurar role/escopo alterados nem reativar membro suspenso/revogado.
- Serializar aceites por tenant/usuário e bloquear a linha do convite para evitar duplicação concorrente.
- Validar em HTTP real de teste com PostgreSQL e RLS.

## Decisões técnicas

O endpoint é `POST /api/v1/tenants/{tenantId}/access/invitations/{invitationId}/accept`. O filtro mantém a transação/contexto RLS, mas esta ação específica valida o convite em vez de exigir membership que ainda não existe. O marcador é atributo de código no servidor, não parâmetro controlável pelo navegador. Outras ações continuam exigindo associação ativa.

O identificador do convite não é suficiente para aceitar: exige sessão e e-mail confirmado correspondente. Não adicionar endpoint público para ler convites ou descobrir destinatários. O Portal conectado copia o link para compartilhamento manual; esta forma foi aprovada em 2026-12-23. Envio externo de e-mail não faz parte do critério de aceite da história.

A política existente dá visão global de unidades às roles Owner/Administrator/Manager. Owner/Support não podem ser convidados. Para Administrator/Manager, criação/aceite exige todas as unidades, evitando prometer restrição parcial que a role existente não aplica. Viewer/Analyst recebem somente as filiais concedidas. A matriz de permissões definitiva continua aberta; nenhuma permissão global de CRM/Work foi acrescentada.

## Limites

Validação da jornada em staging e no banco remoto continuam pendentes. A revogação de convite pendente foi implementada separadamente, com justificativa, auditoria, idempotência e bloqueio após aceite. Convites anteriores com role desconhecida, escopo vazio ou escopo parcial incompatível são rejeitados, não corrigidos silenciosamente. Falha na auditoria descarta todo o aceite. Não confundir revogação de convite com suspensão de membro já associado.

## Validação e resultado

`infra/database/test-isolation.ps1`: **51/51 testes aprovados**, zero ignorados. Os testes HTTP/PostgreSQL cobrem role/escopos persistidos e idempotência, destinatário incorreto/expiração/tenant errado, sessão/CSRF, membro suspenso, concorrência real com pool de quatro conexões, rollback após falha de auditoria, confirmação de e-mail revogada, criação com roles/filiais inválidas e compatibilidade das migrations. Build da API sem erros. Migrations `20261214211100_InvitationAcceptance` e `20261214212849_InvitationRevocationGenerated` foram aplicadas somente ao banco fictício de testes; serviço parado ao final.

## File List

- `apps/api/src/IcfHub.Domain/AccessModel.cs`
- `apps/api/src/IcfHub.Infrastructure/InvitationService.cs`
- `apps/api/src/IcfHub.Infrastructure/Migrations/20261214211100_InvitationAcceptance.cs` e `.Designer.cs`
- `apps/api/src/IcfHub.Infrastructure/Migrations/AppDbContextModelSnapshot.cs`
- `apps/api/src/IcfHub.Api/HubPrincipalFactory.cs`
- `apps/api/src/IcfHub.Api/InvitationAcceptanceAttribute.cs`
- `apps/api/src/IcfHub.Api/TenantRequestFilter.cs`
- `apps/api/src/IcfHub.Api/Controllers/AccessController.cs`
- `apps/api/src/IcfHub.Api/Program.cs`
- `apps/api/tests/IcfHub.Api.Tests/IdentityHttpTests.cs`
- `apps/api/tests/IcfHub.Api.Tests/IdentityInvitationTests.cs`
- `docs/INVITATION_ACCESS.md`, `docs/AUTH_SESSION.md`, `docs/MVP_STATUS.md`, este artefato e o registro do Epic 1.
