# Story 1.2 — Recuperação de senha

Status: review (backend validado; envio externo e interface continuam pendentes)

## Plano e critérios

- Reutilizar a fila privada de mensagens, com propósito `reset-password` e token protegido por Data Protection.
- Resposta genérica de solicitação para conta existente, ausente ou não confirmada; sem token/ID na resposta.
- Reset exige token Identity vinculado à conta e finalidade, senha válida e CSRF; endpoints usam o rate limit de autenticação.
- Reset válido altera o security stamp; revalidar cookies em cada requisição para revogar sessões anteriores imediatamente no próximo acesso.
- Token repetido, inválido, de outra conta ou expirado é rejeitado; senha fraca/CSRF ausente não consomem token válido.
- Validar por HTTP com PostgreSQL e manter todos os testes de isolamento anteriores.

## Limitações

Sem envio externo/worker, UI, templates ou publicação. Revalidar o stamp a cada requisição acrescenta consulta de identidade e deve entrar no teste de capacidade do piloto. Não adicionar cache de stamp sem preservar a revogação exigida. Não concede associação/permissões de tenant nem remove bloqueio de lockout de conta automaticamente.

## Arquivos

- `apps/api/src/IcfHub.Infrastructure/PasswordRecoveryService.cs`
- `apps/api/src/IcfHub.Api/Controllers/AuthController.cs`
- `apps/api/src/IcfHub.Api/Program.cs`
- `apps/api/tests/IcfHub.Api.Tests/IdentityHttpTests.cs`

Não é necessária migration: a outbox e os campos de Identity já existem.

## Validação e resultado

`infra/database/test-isolation.ps1` recompilou as camadas e passou **43/43 testes**, zero ignorados. Quatro novos testes HTTP/PostgreSQL comprovam reset com senha nova, rejeição de senha antiga/replay e revogação do cookie anterior; resposta genérica para conta desconhecida/não confirmada; tokens inválidos, expirados ou de outra conta; CSRF e política de senha sem consumir um token ainda válido. Dados fictícios; serviço de testes parado ao final. Nenhum e-mail enviado ou recurso remoto alterado.

## Próximo passo

Aceite de convite com vínculo à identidade verificada, role/filiais previstas no convite, expiração, idempotência e auditoria; depois concluir envio real e interface de acesso.
