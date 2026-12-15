---
stepsCompleted:
  - 1
  - 2
  - 3
  - 4
  - 5
  - 6
  - 7
  - 8
inputDocuments:
  - 'E:/Projetos 2027/1 - ICF Hub/_bmad-output/planning-artifacts/prd.md'
  - 'E:/Projetos 2027/1 - ICF Hub/_bmad-output/planning-artifacts/prd-validation-report.md'
  - 'E:/Projetos 2027/1 - ICF Hub/_bmad-output/planning-artifacts/ux-design-specification.md'
  - 'E:/Projetos 2027/1 - ICF Hub/_bmad-output/planning-artifacts/ux-design-directions.html'
  - 'E:/Projetos 2027/1 - ICF Hub/docs/DECISIONS.md'
  - 'E:/Projetos 2027/1 - ICF Hub/docs/IDENTIDADE_E_ESCOPO.md'
  - 'E:/Projetos 2027/1 - ICF Hub/docs/PERGUNTAS_BLOQUEANTES.md'
  - 'E:/Projetos 2027/1 - ICF Hub/docs/PRD_original_v1.md'
workflowType: 'architecture'
project_name: '1 - ICF Hub'
user_name: 'Luanr'
date: '2026-12-09'
lastStep: 8
status: 'complete'
completedAt: '2026-12-09'
---

# Architecture Decision Document

_This document builds collaboratively through step-by-step discovery. Sections are appended as we work through each architectural decision together._

## Project Context Analysis

### Extensão CRM e ICF Work — 2026-12-13

O PRD ampliado preserva a stack aprovada (.NET/EF Core/PostgreSQL, Next.js e Python para análise/IA) e o monólito modular. Acrescentar fronteiras **CRM**, **ClientsContracts**, **Work**, **Teams**, **AutomationMigration**, conforme o modelo conceitual em `docs/CRM_WORK_PLANO.md`. Nenhum microserviço ou broker é exigido por essa ampliação.

Registros internos pertencem à organização iLimit. ProspectCompany/Lead/Opportunity não equivalem a Tenant; estado de oportunidade não equivale à saúde da carteira. Vínculo de projeto/contrato a tenant de cliente exige autorização distinta. A permissão interna combina organização, capacidade e atribuição; habilitação de módulo não substitui autorização. Preparar habilitação por organização para expansão futura, sem liberar CRM/Work aos clientes agora.

Conversão de oportunidade, materialização de modelos, recorrência, importações e automações exigem transações, idempotência, controle de concorrência e auditoria. Adaptadores Kommo/ClickUp preservam referências externas e mapeamento por lote; Reportei permanece fonte de indicadores. A fonte de verdade por entidade será definida antes da sincronização. Anexos usam storage abstraído e autorização no download; sem provedor presumido.

As validações de arquitetura abaixo pertencem ao escopo anterior. Esta extensão precisa de gates de autorização interna e testes de isolamento de referências entre organizações, além da fundação ainda em andamento. Modelos e migrations serão implementados por história, não todos de uma vez.

### Requirements Overview

**Functional Requirements:**

O PRD possui 90 FRs em dez grupos principais: identidade e acesso; tenants, organizações e filiais; onboarding; metodologia e diagnósticos ICF; dados e integrações; indicadores e recomendações; metas e planos; operação iLimit; gamificação e IA; assinaturas, privacidade e auditoria.

Arquiteturalmente, isso exige dois shells de produto, múltiplos papéis, escopo por tenant e filial, processamento assíncrono, histórico versionado, integrações externas e separação entre dados brutos, dados normalizados e resultados derivados.

**Non-Functional Requirements:**

Os NFRs determinantes são isolamento multi-tenant, autorização server-side, RLS, auditoria, LGPD, proveniência de dados, idempotência, reprocessamento, observabilidade, backups, restauração, performance, acessibilidade e capacidade de evolução horizontal.

As metas atuais incluem ações comuns até 2 segundos no p95 sob a carga do piloto, dashboards processados até 3 segundos no p95, diagnóstico do piloto em até 5 minutos, 50 sessões simultâneas como baseline, RPO de 24 horas, RTO de 8 horas e objetivo operacional interno de 99,5% de disponibilidade mensal.

### Scale & Complexity

- **Complexidade:** alta.
- **Domínio técnico:** SaaS B2B full-stack, analytics e integrações.
- **Tempo real:** não obrigatório no MVP; estados de processamento e notificações são suficientes.
- **Multi-tenancy:** estrutural desde a fundação.
- **Integrações:** Kommo e Reportei no MVP, isoladas por adaptadores.
- **Dados:** fontes brutas, entidades normalizadas, métricas, diagnósticos versionados, evidências e histórico.
- **UX:** onboarding, dashboards, filtros, importação, diagnóstico, planos, gamificação e estados completos.
- **Mobile:** responsividade agora e aplicativo dedicado depois.

**Componentes arquiteturais iniciais estimados:** web app e shells; identity/access; tenants; filiais; metodologia ICF; diagnósticos; métricas; importações; integrações; planos/metas; notificações; gamificação; iLimit Management; auditoria/compliance; jobs; relatórios; abstração futura para IA.

### Technical Constraints & Dependencies

- Backend .NET, conforme decisão atual do produto.
- Frontend Next.js + TypeScript.
- PostgreSQL inicial, com acesso abstraído por portas e adaptadores.
- Entity Framework Core com injeção de dependências e migrations separadas e organizadas.
- Python separado para análise de dados e IA.
- Monólito modular no MVP.
- Docker para desenvolvimento e ambientes reproduzíveis.
- Jobs internos antes de broker dedicado.
- Nenhuma fórmula, peso, score ou regra metodológica pendente será inventada.
- Nenhum dado real de cliente será usado em fixtures ou demonstrações.
- O PRD histórico contém recomendações antigas de NestJS; a decisão atual .NET prevalece.

### Cross-Cutting Concerns Identified

- autorização por tenant, filial, role e escopo;
- RLS e testes de isolamento;
- auditoria de operações sensíveis;
- proveniência, período e versão dos dados;
- versionamento da metodologia ICF;
- idempotência e reprocessamento de jobs;
- dados insuficientes e diagnósticos parciais;
- observabilidade por requisição, job, tenant e integração;
- notificações e falhas;
- LGPD, retenção e exclusão;
- acessibilidade e responsividade;
- separação entre maturidade, performance e XP;
- abstração de provedores externos;
- evolução futura para IA, mobile e escala horizontal.

## Architecture Decision Records

### Starter and Repository Shape

- Não será adotado um starter full-stack único. Cada camada usará o starter oficial ou convencional mais adequado.
- O workspace será organizado como monorepo lógico:
  - `apps/web`: Next.js + TypeScript;
  - `apps/api`: ASP.NET Core + C#;
  - `apps/analytics-worker`: Python para análise e IA;
  - `packages/contracts`: contratos compartilhados e schemas;
  - `packages/design-tokens`: tokens visuais;
  - `infra/database`: migrations e scripts de banco;
  - `infra/docker`: composição dos ambientes.
- O MVP será um monólito modular no backend, com o worker Python separado por processo e contrato explícito.
- Não haverá microserviços, Aspire ou broker dedicado no primeiro deploy.

### Data Architecture

- PostgreSQL será o banco inicial. O acesso ao banco será abstraído por interfaces/portas para preservar a possibilidade de troca futura.
- Entity Framework Core será o ORM, com `DbContext` registrado por injeção de dependência.
- As migrations ficarão em projeto separado e organizadas por módulo/domínio, sem misturar evolução estrutural com regras de aplicação.
- Entidades de domínio não dependerão diretamente de tipos específicos do PostgreSQL.
- Toda entidade de negócio com escopo empresarial deverá carregar o contexto de tenant; filiais serão um escopo adicional quando aplicável.
- RLS será uma camada complementar ao controle de acesso server-side, nunca seu substituto.
- Índices deverão priorizar tenant, filial, período e chaves de consulta comprovadas.
- Dados brutos, dados normalizados, métricas, diagnósticos e evidências serão mantidos como camadas distintas e versionáveis.
- Redis não será introduzido sem uma necessidade concreta de cache, lock ou coordenação.

### Authentication and Security

- O MVP usará ASP.NET Core Identity para contas, credenciais, recuperação de acesso e confirmação de e-mail.
- A sessão web usará cookie seguro, `HttpOnly`, `Secure` e `SameSite` apropriado ao deployment.
- Autorização será server-side, baseada em políticas, roles, tenant, filial e escopo de recurso.
- O tenant nunca será confiado a partir de um identificador enviado livremente pelo navegador; o backend resolverá e validará o contexto.
- O acesso padrão será negado e as permissões seguirão menor privilégio.
- Serão previstos auditoria de ações sensíveis, rate limiting, proteção CSRF, expiração/revogação de sessão e rastreamento de acessos.
- A autenticação ficará atrás de uma abstração para permitir OIDC/tokens e aplicativo mobile futuramente, sem acoplar o domínio ao mecanismo atual.

### API and Communication

- A comunicação pública será REST JSON, com contrato versionado e documentação OpenAPI.
- Erros seguirão `ProblemDetails`; requisições terão `CorrelationId` e logs estruturados.
- Paginação, filtros, ordenação e idempotência serão padrões compartilhados da API.
- Jobs internos cuidarão de importações, processamento de dados, notificações e tarefas demoradas.
- O worker Python será acessado por contrato versionado, inicialmente via HTTP interno ou execução controlada de jobs.
- GraphQL, WebSockets e broker de mensagens ficam fora do MVP até existir necessidade mensurável.

### Frontend Architecture

- Next.js + TypeScript + App Router será a base do frontend.
- Server Components serão o padrão; Client Components serão usados apenas em interações que exigirem estado no navegador.
- Tailwind CSS e componentes acessíveis serão alinhados à direção visual Graphite.
- React Hook Form e Zod serão usados onde formulários e validações complexas justificarem a dependência.
- O estado global será mínimo; filtros e paginação deverão ser representáveis na URL quando fizer sentido.
- A camada de acesso à API ficará isolada da UI e aceitará adaptadores/mock server durante o desenvolvimento do frontend.
- Portal da Empresa e iLimit Management terão shells e densidades visuais distintas, preservando a mesma base de componentes.
- Maturidade, performance e XP permanecerão modelos e visualizações separados.

### Infrastructure and Deployment

- Docker e Docker Compose serão usados para desenvolvimento local e ambientes reproduzíveis.
- O primeiro deployment será simples, com web, API e worker em containers, PostgreSQL preferencialmente gerenciado e armazenamento de arquivos compatível com S3.
- Desenvolvimento, homologação e produção serão ambientes separados.
- Secrets serão fornecidos pelo ambiente/secret manager, nunca versionados.
- CI/CD executará build, lint, testes e migrations controladas antes do deployment.
- Haverá logs estruturados, métricas básicas, monitoramento de erros, backups automáticos e procedimento de restauração validado.
- A evolução para broker, múltiplos workers, réplicas e infraestrutura cloud avançada será guiada por métricas de volume, latência, falhas e quantidade de clientes.

### Decision Summary

O ICF Hub começa como uma plataforma web B2B em monólito modular, com Next.js no frontend, ASP.NET Core no backend, PostgreSQL como persistência inicial, EF Core com migrations separadas, Python isolado para análise/IA e Docker para execução. A arquitetura prioriza isolamento multi-tenant, autorização no servidor, baixo custo operacional e contratos que permitam evolução para mobile, IA e escala horizontal sem reescrever o domínio.

## Implementation Patterns & Consistency Rules

### Critical Conflict Points Identified

Foram identificadas oito áreas de conflito potencial entre agentes: nomenclatura, organização de módulos, formato de API, datas e campos JSON, eventos e jobs, tratamento de erros, estados de carregamento e regras de isolamento.

### Naming Patterns

- Banco de dados: `snake_case`, tabelas no plural e chaves estrangeiras no formato `{entity}_id`.
- Índices: `ix_{table}_{columns}`.
- API REST: recursos no plural e versionados, por exemplo `/api/v1/diagnostics/{id}`.
- JSON público: `camelCase`.
- C#: tipos e métodos em `PascalCase`; variáveis e parâmetros em `camelCase`.
- TypeScript: componentes em `PascalCase.tsx`, hooks em `useSomething.ts` e funções em `camelCase`.
- Python: módulos e funções em `snake_case`; classes em `PascalCase`.

### Structure Patterns

O backend será organizado por módulo/domínio, com camadas `Domain`, `Application`, `Infrastructure` e `Api`. O frontend será organizado por feature, com áreas como `onboarding`, `diagnostics`, `metrics`, `goals` e `gamification`. Contratos compartilhados ficarão isolados de componentes visuais e detalhes de persistência.

Testes .NET serão separados em `Unit`, `Integration` e `Architecture`; testes Python ficarão em `tests/`; testes de UI poderão ser co-localizados ou agrupados por feature. Testes de isolamento multi-tenant serão obrigatórios antes de dados reais.

### Format Patterns

Respostas de sucesso usarão envelope consistente com `data` e `meta`. Coleções incluirão `pagination`. Erros seguirão `ProblemDetails`, com `type`, `title`, `status`, `detail`, `errors` quando aplicável e `requestId`.

- Datas e horários serão ISO 8601 em UTC.
- Booleanos serão `true`/`false`.
- `null` será usado somente quando representar ausência semântica.
- Stack traces nunca serão retornados ao cliente.
- Status HTTP serão consistentes com a operação.
- Operações repetíveis deverão suportar idempotência quando houver risco de duplicação.

### Communication Patterns

Eventos internos seguirão `{context}.{entity}.{action}`, como `diagnostics.completed` e `imports.failed`. Payloads conterão `eventId`, `eventType`, `occurredAt`, `tenantId`, `version` e `data`.

Jobs deverão ser idempotentes, rastreáveis, reprocessáveis, seguros contra duplicidade e associados a tenant e correlation ID. O estado de servidor será separado do estado local da interface; estado global só será introduzido quando compartilhado por várias áreas.

### Process Patterns

- Exceções do backend serão tratadas por middleware centralizado.
- Logs técnicos não serão expostos diretamente ao usuário.
- Mensagens de erro serão compreensíveis e, quando possível, recuperáveis.
- O frontend terá estados explícitos de carregamento, vazio, erro, sucesso e dados insuficientes.
- Retry automático ficará restrito a falhas transitórias e operações seguras.
- Filtros relevantes serão preservados na URL.
- Mutations deverão invalidar ou atualizar explicitamente o cache relacionado.

### Enforcement Guidelines

Todos os agentes deverão respeitar contratos existentes, manter o isolamento de tenant, adicionar testes para regras críticas e não inventar fórmulas, pesos, endpoints ou permissões. Mudanças incompatíveis deverão atualizar o contrato e registrar a decisão arquitetural correspondente.

Lint, testes, validações de arquitetura e revisão de isolamento serão os mecanismos de enforcement. Violações ou exceções deverão ser registradas no documento de decisão ou na especificação da história correspondente.

### Good Examples and Anti-Patterns

Bom: `GET /api/v1/diagnostics/{id}` valida o tenant no servidor, retorna `ProblemDetails` em falha e inclui `requestId`.

Bom: job de importação usa uma chave idempotente, registra progresso e pode ser reprocessado sem duplicar dados.

Anti-pattern: aceitar `tenantId` do navegador sem verificar a associação do usuário.

Anti-pattern: misturar score de maturidade, performance e XP no mesmo campo ou componente.

Anti-pattern: criar uma nova convenção de nomes ou envelope de resposta em um módulo isolado.

## Project Structure & Boundaries

### Complete Project Directory Structure

```text
icf-hub/
├── README.md
├── AGENTS.md
├── docker-compose.yml
├── .env.example
├── .gitignore
├── package.json
├── pnpm-workspace.yaml
├── apps/
│   ├── web/
│   │   ├── src/app/(auth)/
│   │   ├── src/app/(portal)/
│   │   ├── src/app/management/
│   │   ├── src/app/onboarding/
│   │   ├── src/features/{onboarding,diagnostics,metrics,goals,gamification,notifications,management}/
│   │   ├── src/components/{ui,charts,forms,layout}/
│   │   ├── src/lib/{api-client,auth,query-client,validation}/
│   │   ├── src/contracts/
│   │   ├── public/
│   │   └── tests/
│   ├── api/
│   │   ├── src/IcfHub.Api/
│   │   ├── src/IcfHub.Application/
│   │   ├── src/IcfHub.Domain/
│   │   ├── src/IcfHub.Infrastructure/
│   │   ├── src/IcfHub.Contracts/
│   │   └── tests/{IcfHub.UnitTests,IcfHub.IntegrationTests,IcfHub.ArchitectureTests}/
│   └── analytics-worker/
│       ├── src/{ingestion,analysis,ai,contracts,infrastructure}/
│       └── tests/
├── packages/{contracts,design-tokens,shared-docs}/
├── infra/
│   ├── docker/
│   ├── database/{migrations,seeds}/
│   ├── ci/
│   └── observability/
├── docs/{architecture,api,security,lgpd,runbooks}/
└── .github/workflows/{ci,deploy}.yml
```

### Architectural Boundaries

**Frontend boundary:** navegação, apresentação, validação de experiência, formulários, filtros, gráficos e estados visuais. Não decide autorização, tenant, regras metodológicas oficiais ou persistência direta.

**Backend boundary:** autenticação, autorização, tenant/filial, regras de negócio, persistência, auditoria, REST, jobs, integrações e planos.

**Python boundary:** análise de dados, processamento estatístico, IA e tarefas analíticas demoradas. Não decide permissões ou contexto de tenant.

**Database boundary:** acesso exclusivamente por infraestrutura/adaptadores do backend; módulos não consultam tabelas de outros módulos diretamente sem contrato definido.

### Requirements to Structure Mapping

- Identidade e acesso → `Identity` e `src/app/(auth)`.
- Tenants, empresas e filiais → `Tenancy`.
- Onboarding → feature `onboarding` e módulo `Onboarding`.
- Diagnósticos ICF → `diagnostics` e `Diagnostics`.
- Métricas e indicadores → `metrics`, `Metrics` e `Analytics`.
- Metas e planos → `goals` e `Goals`.
- Gamificação → `gamification` e `Gamification`.
- Notificações → `notifications` e `Notifications`.
- Operação iLimit → `management` e shell de gestão.
- Kommo/Reportei → `Integrations`, por adaptadores.
- Auditoria e LGPD → `Audit` e `Privacy`.
- IA e análise → `apps/analytics-worker`.
- Migrations → `infra/database`.

### Integration Points

O fluxo principal será: usuário → Next.js → REST/OpenAPI → ASP.NET Core → validação de identidade, tenant e regras → persistência/jobs → worker Python → resultado versionado → API → interface.

Integrações externas ficarão atrás de adaptadores em `Integrations/{Provider}` e deverão possuir contrato interno, tratamento de falhas, logs, idempotência, testes com dados simulados e credenciais fora do repositório.

### File Organization Patterns

- Configurações ficam nos arquivos raiz da aplicação e em `.env.example`.
- Código backend segue módulos e camadas; frontend segue features; worker segue capacidades analíticas.
- Testes .NET são separados em unitários, integração e arquitetura; testes Python ficam em `tests/`; testes de UI podem ficar co-localizados por feature.
- Assets estáticos ficam em `apps/web/public`; arquivos de empresa ficam em storage externo, nunca no repositório.

### Development Workflow Integration

`docker-compose.yml` fornece o ambiente local. CI executa lint, build, testes, validação de contratos e testes de isolamento. Migrations são aplicadas por processo controlado. Deploy pode separar web, API e worker conforme as métricas justificarem.

## Architecture Validation Results

### Coherence Validation ✅

As decisões são compatíveis: Next.js consome a API REST .NET; ASP.NET Core centraliza autenticação, autorização e regras de negócio; EF Core mantém a persistência desacoplada; PostgreSQL suporta multi-tenancy e RLS; Python permanece isolado para análise/IA; e Docker permite execução reproduzível.

### Requirements Coverage Validation ✅

Os grupos de identidade, tenants, onboarding, diagnósticos, métricas, metas, gamificação, notificações, gestão iLimit, integrações, auditoria, LGPD, análise de dados e IA possuem módulos ou limites arquiteturais definidos.

Os requisitos não funcionais de isolamento, autorização server-side, auditoria, idempotência, reprocessamento, observabilidade, backups, acessibilidade, performance e escala horizontal estão contemplados por decisões, padrões ou estrutura.

### Implementation Readiness Validation ✅

- Decisões tecnológicas, limites e integração estão documentados.
- Padrões de nomenclatura, API, erros, jobs, estados e testes estão definidos.
- A árvore de projeto e o mapeamento de requisitos são específicos o suficiente para orientar agentes.
- A separação entre maturidade, performance e XP foi preservada.

### Gap Analysis Results

**Importantes, mas não bloqueantes:**

1. Detalhar retenção e exclusão LGPD.
2. Confirmar provedor de hospedagem inicial.
3. Escolher os provedores de e-mail e SMS.
4. Detalhar o contrato entre API .NET e worker Python.
5. Definir os limiares operacionais para broker, réplicas e novos workers.
6. Formalizar as regras metodológicas ICF quando forem disponibilizadas, sem inventá-las na implementação.

### Architecture Completeness Checklist

- [x] Contexto, escala e complexidade analisados.
- [x] Restrições técnicas e preocupações transversais identificadas.
- [x] Stack e decisões críticas documentadas.
- [x] Padrões de implementação definidos.
- [x] Estrutura de projeto e limites estabelecidos.
- [x] Integrações e fluxo de dados mapeados.
- [x] Requisitos funcionais e não funcionais cobertos.
- [x] Lacunas futuras registradas.

### Architecture Readiness Assessment

**Overall Status:** READY FOR IMPLEMENTATION

**Confidence Level:** High para iniciar o MVP estrutural e o frontend navegável.

**Key Strengths:** baixo custo inicial, fronteiras claras, multi-tenancy desde a fundação, Python desacoplado, evolução para mobile/IA, separação de modelos de resultado e padrões consistentes para agentes.

**Areas for Future Enhancement:** retenção LGPD detalhada, provedores operacionais, contrato analítico, thresholds de escala e regras completas da metodologia ICF.

### Implementation Handoff

Os agentes devem seguir as decisões, padrões, limites e estrutura deste documento. Qualquer exceção deve ser registrada antes da implementação e acompanhada de testes.

**First Implementation Priority:** criar o workspace e os projetos base, configurar Docker, estruturar o frontend com dados simulados, criar contratos iniciais e somente depois iniciar persistência real após testes de isolamento.
