# Story 1.8 — Conceder acesso temporário de suporte

Status: review

## Entrega

O administrador da empresa cria e revoga concessões com justificativa, escopo e expiração. A consulta de suporte verifica no servidor a associação ativa à iLimit, o papel Suporte e uma concessão válida para a empresa e o escopo. O acesso é somente de leitura. A consulta registra o usuário e a concessão na auditoria.

O Management oferece uma consulta por identificador de empresa para os escopos empresa e estrutura. A consulta de empresa inclui suas filiais. Dados e governança ainda não possuem operações de suporte disponíveis. Os endpoints normais da empresa continuam exigindo associação própria.

## Segurança e limites

A decisão de produto exige papel Suporte da iLimit e concessão ativa com escopo e expiração. Como escolha inicial de menor privilégio, a consulta implementada é somente de leitura. O código reconhece `Support` e `Suporte` como códigos de papel interno. A organização e o vínculo precisam ser provisionados no catálogo interno.

A RLS existente limita as linhas ao tenant da transação. O servidor valida o papel, a concessão e o escopo na ação específica. As políticas de banco ainda não aplicam diretamente o papel e o escopo da concessão. Não há liberação de escrita nem acesso aos módulos sem consulta implementada.

## Validação

A suíte PostgreSQL passou com 59 testes, incluindo acesso permitido, ausência de concessão, escopo maior que o concedido, usuário externo, vínculo suspenso, revogação, expiração, tenant diferente e registro de auditoria. A compilação da API e a verificação TypeScript passaram. O lint frontend passou com 24 avisos e zero erros. A compilação reportou vulnerabilidades conhecidas em dependências NuGet existentes.

## Arquivos

- `apps/api/src/IcfHub.Api/SupportReadAttribute.cs`
- `apps/api/src/IcfHub.Api/Controllers/SupportReadController.cs`
- `apps/api/src/IcfHub.Api/TenantRequestFilter.cs`
- `apps/api/tests/IcfHub.Api.Tests/SupportReadHttpTests.cs`
- `src/lib/access-api.ts`
- `src/app/hub-account-management.tsx`
