# Epic 1 — Fundação de backend e acesso

**Status: em andamento.** Este artefato registra incrementos técnicos, não fechamento do épico para produção. Percentuais anteriores foram estimativas e deixam de valer após a ampliação de escopo CRM/Work.

## Entregue

- Solução .NET em `IcfHub.slnx` com separação Domain, Application, Infrastructure, Api e testes.
- Modelo inicial para empresa (`Tenant`), usuário, associação/role, filial e escopo de filial.
- Serviço de aplicação com validação de associação ativa, role administrativa e acesso por unidade.
- Endpoints versionados:
  - `POST /api/v1/tenants`
  - `GET /api/v1/tenants/{tenantId}`
  - `GET /api/v1/tenants/{tenantId}/units`
  - `GET/POST /api/v1/tenants/{tenantId}/access/invitations`
  - `POST/DELETE /api/v1/tenants/{tenantId}/access/support-grants`
  - `POST /api/v1/tenants/{tenantId}/access/members/{userId}/suspend`
  - `POST /api/v1/tenants/{tenantId}/access/members/{userId}/activate`
- `AppDbContext` com mapeamento EF Core para PostgreSQL e migration `InitialAccess`.
- Migration `AccessInvitationsAndSupport` para convites, escopos de convite e concessões temporárias de suporte.
- Migration `AuditEntries` para registrar ações administrativas com contexto de requisição.
- Migration `TenantIsolation`: RLS forçada nas nove tabelas, identidade restrita ao próprio usuário e FKs de escopo com tenant explícito; aplicada no banco isolado de testes.
- Auditoria aplicada à criação de empresa, convites, concessão/revogação de suporte e suspensão/ativação de membros.
- `docker-compose.yml` para PostgreSQL local.
- Script controlado de RLS em `infra/database/rls/001-tenant-policies.sql`.
- Contexto por requisição com associação ativa validada no servidor; tenant de header não concede autorização.
- Transação da ação agrupa alterações e auditoria; `set_config` parametrizado usa escopo local à transação.
- Testes de autorização/transação: 13 unitários e 11 de integração PostgreSQL, todos aprovados.
- Conta runtime sem SUPERUSER/BYPASSRLS/ownership obrigatória; API exige conexão explícita em `ConnectionStrings__IcfHub`.
- Incremento Identity/sessão: schema próprio, login de conta confirmada, sessão, logout, cookies seguros, CSRF, lockout e rate limiting. Ver `1-2-identity-session.md`.
- Cadastro/confirmação e recuperação de senha com fila protegida; reset invalida tokens usados e sessões anteriores. Ver incrementos `16-registration-confirmation.md` e `17-password-recovery.md`. Envio externo/UI continuam pendentes.

## Limitações intencionais do MVP

- ASP.NET Core Identity está ligado ao backend; claims da sessão alimentam o contexto atual. O fallback `X-Demo-User-Id` permanece somente no desenvolvimento e não autentica nas rotas de conta. Cadastro/confirmação/recuperação, UI, chaves/proxy/origem e auditoria de autenticação ainda precisam ser concluídos para produção.
- Contexto, RLS, bootstrap e rollback foram comprovados em PostgreSQL 17 de testes. Provisionamento da conta runtime e aplicação em ambiente de implantação ainda pendentes; não houve alteração do banco de outro projeto ou de produção.
- O aceite e a revogação de convite foram implementados com identidade verificada, escopos, expiração, idempotência e auditoria transacional. A UI já integra opcionalmente listagem/criação/revogação de convites; gestão real de membros, UI de sessão conectada e envio externo ainda precisam ser concluídos. Ver `18-invitation-acceptance.md`.
- A consulta administrativa da auditoria e as políticas de retenção/anonimização LGPD ainda serão definidas junto da governança de dados.
- OpenAPI automático do template foi removido temporariamente por dependências vulneráveis; a documentação será reintroduzida com uma versão segura e validada.

## Validação

- `dotnet build apps/api/src/IcfHub.Api/IcfHub.Api.csproj`: sucesso, 0 erros e 0 avisos.
- Suíte em 2026-12-14 com `ICFHUB_TEST_POSTGRES`: 24/24 aprovados, zero ignorados; API e camadas recompiladas sem erros. PostgreSQL isolado na porta 25439 e conta runtime separada da conta de migrations.
- Execução reproduzível: `infra/database/test-isolation.ps1`. Dados de teste fictícios e conta local exclusiva; serviço de outro projeto na porta 5432 preservado.
- `npm.cmd run build`: sucesso; o ambiente registrou apenas o fallback conhecido do binário SWC local do Windows.
- Atualização 2026-12-14, incremento Identity: 34/34 testes, zero ignorados; 9 testes HTTP novos validaram sessão, CSRF, lockout, rate limit e acesso de tenant após login. A imagem Docker anterior não foi recertificada com esse incremento.
- Atualização posterior, recuperação: 43/43 testes aprovados, zero ignorados; inclui cadastro/confirmação, reset e revogação por security stamp. Sem publicação ou envio real de mensagens.
- Incremento de aceite: 51/51 testes aprovados, zero ignorados; concorrência e rollback no PostgreSQL comprovados. Sem alteração de conta ou banco remoto.
