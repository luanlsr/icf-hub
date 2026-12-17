# Banco do ICF Hub

As migrations do módulo de acesso ficam em `apps/api/src/IcfHub.Infrastructure/Migrations` e são geradas pelo EF Core. O banco inicial é PostgreSQL. O contexto de tenant deve ser resolvido pelo backend antes da consulta.

A identidade possui contexto e histórico próprios: `AccountDbContext`, migrations em `IdentityMigrations` e tabelas no schema `identity`. Especificar `--context AppDbContext` ou `--context AccountDbContext` nos comandos EF. Aplicar ambos antes de provisionar os grants; não expor o schema `identity` na Data API Supabase. Hashes e credenciais ficam separados de `public.users`, que continua com RLS de perfil de domínio.

As políticas RLS são aplicadas pela migration `20261214152332_TenantIsolation`. Elas complementam a autorização no servidor e não substituem roles, associação ativa ou escopos de filial.

O filtro MVC `TenantRequestFilter` valida identidade, abre a transação e define tenant candidato/usuário com `set_config(..., true)` parametrizado. A seguir valida a associação ativa antes da ação, dentro da mesma transação. Tenant do header não concede autorização. Sucesso confirma alterações/auditoria juntas; erro ou exceção descarta a transação. No bootstrap, `AccessService` gera o UUID da empresa e o repositório define esse contexto antes da gravação. O cadastro de usuário existente é reutilizado.

Os arquivos `rls/001-tenant-policies.sql` e `rls/002-business-domain.sql` ficam embutidos no assembly. O primeiro protege as nove tabelas originais de acesso. O segundo força RLS nos schemas do domínio e permite à API consultar apenas a associação interna ativa do usuário e o papel e a organização correspondentes. Novas mudanças de política exigem nova migration. Veja [domínio e ambientes](../../docs/DOMINIO_E_AMBIENTES.md).

## Contas de banco e execução da API

Migrations usam conta administrativa separada; a API exige `ConnectionStrings__IcfHub` configurada explicitamente. `PostgresRequestDataScope` rejeita contas SUPERUSER/BYPASSRLS ou proprietárias da tabela de tenants. O usuário do Compose principal é administrativo e não deve ser usado pela API.

Provisionar a conta runtime com senha por canal seguro (sem versioná-la), `NOSUPERUSER NOBYPASSRLS`, acesso ao banco/schema e SELECT/INSERT/UPDATE/DELETE somente nas tabelas de domínio. Conceder SELECT/INSERT em `audit_entries`, sem UPDATE/DELETE/TRUNCATE nem permissões de alteração de schema. Não herdar a role de migrations. A implantação e as credenciais de produção ainda não foram provisionadas.

## Testes reproduzíveis

Pré-requisitos: Docker ativo, SDK .NET 10 e dependências restauradas (`dotnet restore IcfHub.slnx --configfile NuGet.Config`). Da raiz:

```powershell
& ./infra/database/test-isolation.ps1
```

O script inicia PostgreSQL 17 na porta local 25439, executa toda a suíte com `ICFHUB_TEST_POSTGRES` e para apenas esse serviço ao final, preservando os dados fictícios. Use `-KeepRunning` para inspecionar. O projeto Compose é `icfhub-security-tests`; não toca no serviço de outro projeto na porta 5432. Senhas do Compose de testes são descartáveis e exclusivas do ambiente local.

Sem `ICFHUB_TEST_POSTGRES`, os testes PostgreSQL são explicitamente ignorados; o job de integração deve sempre executar o script ou definir essa variável. A fixture rejeita bancos com nome diferente de `icfhub_security_tests` e aplica as migrations antes de testar. O teste usa conta runtime distinta, sem privilégios administrativos; não é um teste executado como superusuário.

Em 2026-12-14 foram exercitados: RLS nas nove tabelas, contexto ausente, leitura/escrita cruzada, FK composta por tenant, associação no filtro real, bootstrap/reuso de identidade, commit de auditoria, rollback após falha de auditoria, reutilização da mesma conexão e bloqueio de exclusão de auditoria. A suíte não certifica autenticação de produção ou isolamento dos módulos CRM/Work ainda não implementados.

Referências: [RLS no PostgreSQL 17](https://www.postgresql.org/docs/17/ddl-rowsecurity.html) e [configuração local à transação](https://www.postgresql.org/docs/17/functions-admin.html#FUNCTIONS-ADMIN-SET).
