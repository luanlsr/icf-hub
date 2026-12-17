# Hospedagem — Vercel, Railway e Supabase

## Composição preparada

| Componente | Destino | Configuração local |
|---|---|---|
| Next.js/TypeScript | Vercel | `vercel.json`, raiz do repositório |
| API ASP.NET Core/.NET 10 | Railway | `railway.json`, `apps/api/Dockerfile`, raiz do repositório |
| PostgreSQL | Supabase | Migrations EF Core e `infra/database/supabase/provision-runtime.sql` |

O Railway também hospeda Next.js, caso se escolha concentrar frontend/API nele. A composição acima preserva o pedido inicial de frontend Vercel e banco Supabase; não há migração de backend para Node.js. Não foi criado nenhum recurso externo nem publicado qualquer serviço nesta etapa.

## Estado do produto antes da publicação

O frontend tem um modo demonstrativo com dados fictícios e um modo conectado para conta e acessos. A API ASP.NET Core Identity atende cadastro, confirmação, recuperação, login, sessão e logout. O modo conectado consome essas rotas, permite aceitar convites e consultar a empresa e as filiais autorizadas. A entrega externa de e-mails e a validação da jornada conectada em staging continuam pendentes. Em Production, rotas de negócio exigem identidade e associação válida.

Supabase é usado como PostgreSQL gerenciado. Acesso de negócio continua pela API .NET; não enviar SQL, connection string, senha, chave administrativa ou `service_role` ao navegador. Não foi escolhida uma substituição de ASP.NET Core Identity por Supabase Auth.

## 1. Preparar o Supabase

Usar um projeto dedicado ao ICF Hub. As migrations mantêm o acesso existente em `public`, a sessão em `identity` e o domínio em `hub_management`, `hub_client` e `hub_catalog`. Manter esses quatro schemas privados fora da Data API. Revisar conflitos de nomes no destino antes da aplicação. O script de runtime preserva os schemas nativos de Auth e Storage. Consulte [domínio e ambientes](DOMINIO_E_AMBIENTES.md).

Obter a conexão no painel **Connect** do projeto real. Para a API persistente Railway, usar conexão direta quando a rede permitir, ou pooler em modo **session** (porta indicada pelo painel, normalmente 5432). A conta no pooler compartilhado tem formato `icfhub_runtime.<PROJECT_REF>`; copiar host e referência do projeto, sem presumir a região. Usar TLS com verificação de certificado (`SSL Mode=VerifyFull`); se necessário, instalar o certificado raiz fornecido pelo Supabase. `Maximum Pool Size=10` é um valor inicial de configuração por instância, a recalibrar pelo limite real do plano. Manter `Max Auto Prepare=0` ao usar pooler.

Para migrations, usar uma conexão administrativa separada, direta ou pooler **session**. Não executar migrations via modo transaction e não compartilhar a conta administrativa com a API.

```powershell
# Configurar o segredo fora do Git, no ambiente de release:
# ConnectionStrings__IcfHubMigrations = conexão administrativa obtida no Supabase
& ./.dotnet-tools/dotnet-ef.exe database update `
  --context AppDbContext `
  --project apps/api/src/IcfHub.Infrastructure/IcfHub.Infrastructure.csproj `
  --startup-project apps/api/src/IcfHub.Api/IcfHub.Api.csproj

& ./.dotnet-tools/dotnet-ef.exe database update `
  --context AccountDbContext `
  --project apps/api/src/IcfHub.Infrastructure/IcfHub.Infrastructure.csproj `
  --startup-project apps/api/src/IcfHub.Api/IcfHub.Api.csproj
```

As ferramentas locais devem estar instaladas/restauradas. A factory exige `ConnectionStrings__IcfHubMigrations`, sem fallback para o banco local. O Docker da API não aplica migrations na inicialização; executá-las uma vez por release, com revisão e backup do destino.

Depois das migrations, executar `infra/database/supabase/provision-runtime.sql` com a conta administrativa. O script é repetível e cria `icfhub_runtime` **NOLOGIN**, sem senha e sem privilégios administrativos. Concede CRUD às tabelas de acesso originais, INSERT/SELECT à auditoria e SELECT às tabelas de vínculo interno necessárias para abrir o Management. As demais tabelas de negócio exigem políticas e grants junto com a implementação dos módulos. As migrations e o provisionamento removem os grants diretos das roles da Data API nas tabelas do ICF Hub.

Depois de `InitialIdentity`, o mesmo script concede acesso às sete tabelas de Identity e suas sequências no schema privado `identity`. Esse store global guarda credenciais; não adicioná-lo aos schemas expostos pela Data API Supabase. `public.users` continua sendo o perfil de domínio com RLS, distinto de `identity.AspNetUsers` e `auth.users`.

Definir a senha por canal administrativo seguro e habilitar LOGIN antes de usar a conta. Não guardar a senha no SQL versionado ou enviar pelo chat. Configurar apenas a connection string runtime no Railway. A API rejeita SUPERUSER/BYPASSRLS e a conta proprietária de tenants.

## 2. Serviço .NET no Railway

Conectar o repositório ao Railway, manter **Root Directory = raiz** e usar `railway.json`. O build necessita da raiz porque referencia os quatro projetos .NET e o SQL de RLS fora de `apps/api`.

- Builder: Dockerfile, `apps/api/Dockerfile`.
- Variáveis: `ASPNETCORE_ENVIRONMENT=Production`, `Cors__AllowedOrigins` com a origem HTTPS exata da Vercel e `ConnectionStrings__IcfHub` conforme `infra/deploy/railway.env.example`.
- `PORT` é fornecida pelo Railway; a API escuta em `0.0.0.0` nessa porta. O container usa 8080 como padrão fora da plataforma.
- `/health/live` confirma somente que o processo HTTP iniciou. O Railway usa `/health/ready`, que verifica a conectividade do banco sem consultar dados de tenant; ele não certifica RLS ou autenticação.
- O Railway termina TLS na borda. O container recebe HTTP interno; redirecionamento HTTPS permanece apenas em Development para evitar loops no proxy.
- O container executa sem root e não contém credenciais de banco.
- O build Docker usa `IncludeEfDesignTime=false` para excluir ferramentas de migrations e suas dependências do runtime. O tooling local permanece disponível; alertas das versões design-time devem ser resolvidos na manutenção dessas ferramentas.

Gerar domínio HTTPS no Railway para o serviço quando publicar. Não configurar uma origem de frontend fictícia: a conexão frontend/API e a política CORS serão ativadas com o domínio real e o fluxo de autenticação escolhido.

Para a sessão web, configurar `DataProtection__KeyPath` em volume persistente com permissão para o UID do container; sem persistência, um reinício pode invalidar cookies. Múltiplas instâncias precisam compartilhar as mesmas chaves e nome da aplicação. Nunca versionar ou expor essas chaves.

Cookies `Secure` e CSRF exigem HTTPS reconhecido pela API. Antes de disponibilizar o login atrás do Railway, configurar e validar os proxies confiáveis/forwarded headers. Para Vercel/Railway em domínios diferentes, usar gateway de mesma origem ou domínios do mesmo site com política CORS explícita; cookies Lax/Strict não habilitam autenticação cross-site automaticamente. A API agora rejeita produção sem `Cors__AllowedOrigins` e nunca usa `AllowAnyOrigin` com credenciais. Ainda falta validar o domínio real, proxies confiáveis e o fluxo de autenticação em staging.

## 3. Frontend na Vercel

Importar o repositório, escolher Next.js, raiz do projeto e Node.js 22.x. `vercel.json` define `npm ci`/`npm run build` e impede cache persistente do arquivo `/sw.js`. Preservar o lockfile npm. Não definir `output: export` nem adicionar rewrites de SPA, pois o projeto usa App Router e pode evoluir com rotas server-side.

O modo padrão é demonstrativo. Para testar a jornada de acesso conectada, configure as variáveis descritas em [Identidade e sessão web](AUTH_SESSION.md#interface-conectada). Use HTTPS e valide a origem do frontend no CORS da API. Para as políticas SameSite da sessão e do antiforgery, use origens no mesmo site ou um proxy de mesma origem. Mantenha senhas e chaves administrativas no ambiente da API.

## Verificação local e sequência

```powershell
npm run build
& ./infra/database/test-isolation.ps1
docker build -f apps/api/Dockerfile -t icfhub-api:deploy-check .
```

Antes da publicação: concluir a identidade de produção e aceite de convite; configurar os destinos reais, aplicar migrations revisadas, provisionar runtime e conectar a interface. Para publicar somente a demonstração, basta a Vercel; não é necessário provisionar banco/API para mostrar os mocks.

O ambiente Supabase real ainda não foi testado; a suíte local usa PostgreSQL 17 e valida RLS/roles/transações e o SQL de provisionamento, sem certificar disponibilidade, plano, TLS ou limites do projeto remoto.

Validação local desta preparação: 25 testes aprovados e zero ignorados, build Next.js aprovado, Docker de produção construído sem avisos de auditoria no runtime final e smoke test HTTP 200/401 aprovado, com execução sem root e porta dinâmica. Nenhum destino remoto foi modificado.

## Fontes consultadas em 2026-12-14

- [ASP.NET Core no Railway](https://railway.com/guides/aspnet-core).
- [Configuração Railway por arquivo](https://docs.railway.com/config-as-code/reference).
- [Conexões diretas e poolers Supabase](https://supabase.com/docs/guides/database/connecting-to-postgres).
- [Node.js na Vercel](https://vercel.com/docs/functions/runtimes/node-js/node-js-versions).
