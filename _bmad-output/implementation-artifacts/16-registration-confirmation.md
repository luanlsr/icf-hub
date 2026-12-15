# Story 1.2 — Cadastro e confirmação de e-mail

Status: review (backend validado; entrega externa de mensagens e UI pendentes)

## Escopo e aceite

- Cadastro público com CSRF/rate limit, política de senha Identity e resposta genérica para endereço novo ou já cadastrado.
- Conta não confirmada não recebe sessão; senha persistida somente pelo hash do Identity.
- Token gerado pelo provider padrão do Identity, vinculado à conta e sujeito ao prazo do provider.
- Token protegido com Data Protection em outbox privado; não aparece na resposta de cadastro, logs ou frontend.
- Conta e mensagem gravadas na mesma transação; falha na proteção/gravação descarta criação da conta.
- Confirmação POST com token válido; token forjado, de outra conta ou repetido não confirma novamente.
- Provar o fluxo cadastro → confirmação → login por HTTP e PostgreSQL real.

## Limites

Não há envio externo, link público/UI ou worker de entrega. O provedor de e-mail ainda não foi escolhido. Não declarar entrega de e-mail concluída nem liberar acesso sem token. Chaves Data Protection precisam ser persistidas no ambiente de implantação para preservar acesso às mensagens criptografadas. A fila tem finalidade única de confirmação; recuperação/convites continuam pendentes.

## Arquivos

- `apps/api/src/IcfHub.Infrastructure/RegistrationService.cs`
- `apps/api/src/IcfHub.Infrastructure/AccountDbContext.cs`
- `apps/api/src/IcfHub.Infrastructure/IcfHub.Infrastructure.csproj`
- `apps/api/src/IcfHub.Api/Controllers/AuthController.cs`
- `apps/api/src/IcfHub.Api/Program.cs`
- `apps/api/tests/IcfHub.Api.Tests/IdentityHttpTests.cs`
- `infra/database/supabase/provision-runtime.sql`
- `apps/api/src/IcfHub.Infrastructure/IdentityMigrations/20261214161132_AccountConfirmationOutbox.cs` e `.Designer.cs`
- `apps/api/src/IcfHub.Infrastructure/IdentityMigrations/AccountDbContextModelSnapshot.cs`
- `docs/AUTH_SESSION.md`, `docs/MVP_STATUS.md` e este artefato.

## Validação

`infra/database/test-isolation.ps1`: **39/39 testes aprovados**, zero ignorados, no PostgreSQL 17 isolado. Cinco testes novos cobrem cadastro/confirmar/login, duplicidade, CSRF/senha fraca, tokens forjados/de outra conta e rollback quando falha a proteção da fila. A confirmação repetida é rejeitada. Build da API sem erros. Nenhuma mensagem enviada externamente ou migration aplicada no Supabase real. Serviço de testes parado ao final.

Validade/assinatura dos tokens seguem o provider padrão Identity. O próximo bloco é recuperação de senha e aceite de convites, seguido de envio real e UI.
