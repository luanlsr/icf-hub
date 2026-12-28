---
stepsCompleted:
  - 1
  - 2
  - 3
  - 4
inputDocuments:
  - 'E:/Projetos 2027/1 - ICF Hub/_bmad-output/planning-artifacts/prd.md'
  - 'E:/Projetos 2027/1 - ICF Hub/_bmad-output/planning-artifacts/prd-validation-report.md'
  - 'E:/Projetos 2027/1 - ICF Hub/_bmad-output/planning-artifacts/architecture.md'
  - 'E:/Projetos 2027/1 - ICF Hub/_bmad-output/planning-artifacts/ux-design-specification.md'
  - 'E:/Projetos 2027/1 - ICF Hub/_bmad-output/planning-artifacts/ux-design-directions.html'
  - 'E:/Projetos 2027/1 - ICF Hub/docs/DECISIONS.md'
  - 'E:/Projetos 2027/1 - ICF Hub/docs/IDENTIDADE_E_ESCOPO.md'
  - 'E:/Projetos 2027/1 - ICF Hub/docs/PERGUNTAS_BLOQUEANTES.md'
  - 'E:/Projetos 2027/1 - ICF Hub/docs/PRD_original_v1.md'
  - 'E:/Projetos 2027/1 - ICF Hub/docs/Painel de Gestão Estratégica ICF Hub.webp'
  - 'E:/Projetos 2027/1 - ICF Hub/docs/Dashboard ICF Hub em Português.webp'
  - 'E:/Projetos 2027/1 - ICF Hub/docs/Da Estratégia ao Crescimento Sustentável.webp'
workflowType: 'epics-and-stories'
project_name: '1 - ICF Hub'
user_name: 'Luanr'
date: '2026-12-09'
status: 'complete'
completedAt: '2026-12-09'
---

# 1 - ICF Hub - Epic Breakdown

## Overview

Este documento contém o inventário validado de requisitos para decomposição em épicos e histórias. A criação dos épicos será feita na próxima etapa, mantendo o princípio de entregar valor incremental para a empresa cliente e para a operação iLimit.

## Requirements Inventory

### Functional Requirements

#### Identidade, organizações e acesso

- FR1: Usuários podem criar e acessar uma conta de empresa.
- FR2: O sistema pode manter a iLimit como organização gestora global.
- FR3: O sistema pode manter cada empresa cliente em um tenant isolado.
- FR4: Administradores podem cadastrar, editar e organizar filiais dentro do tenant.
- FR5: Usuários podem receber acesso a uma ou mais filiais conforme sua role.
- FR6: Administradores podem convidar, suspender e remover usuários.
- FR7: O sistema aplica permissões considerando role, tenant, filial e escopo da ação.
- FR8: Usuários podem acessar somente os dados autorizados para seu contexto.
- FR9: O sistema suporta acesso temporário de suporte com justificativa, prazo e auditoria.

#### Onboarding e estrutura empresarial

- FR10: Empresas podem concluir um onboarding guiado.
- FR11: Empresas podem cadastrar informações básicas, produtos, funcionários e filiais.
- FR12: Empresas podem configurar seu segmento e características operacionais.
- FR13: O sistema orienta o usuário sobre dados necessários para iniciar o diagnóstico.
- FR14: Empresas podem revisar e atualizar sua estrutura organizacional.
- FR15: A matriz pode visualizar dados consolidados de suas filiais.
- FR16: Usuários autorizados podem filtrar dados por filial, conjunto de filiais ou visão consolidada.

#### Metodologia e diagnóstico ICF

- FR17: Empresas podem responder um questionário padrão de avaliação.
- FR18: O sistema suporta as sete dimensões ICF.
- FR19: A metodologia pode ser configurada e versionada.
- FR20: O sistema pode aplicar critérios específicos por segmento quando aprovados.
- FR21: O sistema pode registrar respostas, evidências, fontes, períodos e responsáveis.
- FR22: O sistema pode gerar diagnóstico por dimensão e visão consolidada.
- FR23: O diagnóstico apresenta critérios utilizados e limitações dos dados.
- FR24: O sistema identifica quando os dados são insuficientes para uma conclusão.
- FR25: Empresas podem acompanhar histórico e evolução de diagnósticos.
- FR26: Consultores autorizados podem revisar diagnósticos.
- FR27: O sistema registra revisões, justificativas e responsáveis.
- FR28: O sistema mantém separados maturidade ICF, performance empresarial e XP.

#### Dados, métricas e integrações

- FR29: Empresas podem inserir dados e métricas manualmente.
- FR30: Empresas podem importar dados por CSV, Excel, PDF e planilhas aprovadas.
- FR31: O sistema valida arquivos e informa erros de importação.
- FR32: Usuários podem corrigir e reenviar dados rejeitados.
- FR33: O sistema preserva origem, período, atualização e histórico dos dados.
- FR34: Empresas podem conectar contas Kommo.
- FR35: Empresas podem conectar contas Reportei.
- FR36: O sistema suporta conexões por conta central da iLimit ou conta individual do cliente.
- FR37: Usuários autorizados podem acompanhar status, escopos, última execução e erros das integrações.
- FR38: O sistema pode reprocessar sincronizações sem duplicar dados.
- FR39: O sistema preserva o último dado válido quando uma sincronização falha.
- FR40: O sistema pode registrar dados de navegação necessários para segurança, auditoria e operação, conforme finalidade aprovada.

#### Indicadores, prioridades e recomendações

- FR41: Usuários podem visualizar indicadores associados às dimensões ICF.
- FR42: O sistema pode apresentar evolução dos indicadores por período.
- FR43: Usuários podem filtrar resultados por empresa, filial, dimensão, período e responsável.
- FR44: O sistema pode identificar prioridades de melhoria com base nos dados disponíveis.
- FR45: O sistema pode explicar a origem e a justificativa de uma prioridade.
- FR46: O sistema pode apresentar recomendações associadas a prioridades.
- FR47: Recomendações podem indicar quando é necessário complementar dados.
- FR48: Usuários podem solicitar apoio de um consultor a partir de uma prioridade ou diagnóstico.

#### Metas, planos de ação e execução

- FR49: Usuários podem criar metas relacionadas ao diagnóstico.
- FR50: Usuários podem criar planos de ação.
- FR51: Planos podem conter ações, responsáveis, prazos, prioridade e dimensão ICF.
- FR52: Usuários podem atualizar o andamento das ações.
- FR53: Colaboradores podem executar tarefas atribuídas e registrar evidências.
- FR54: O sistema pode identificar ações atrasadas ou em risco.
- FR55: Usuários podem acompanhar o progresso de metas e planos.
- FR56: O sistema pode vincular resultados, evidências e evolução aos planos de ação.
- FR57: O sistema pode enviar notificações sobre tarefas, prazos, diagnósticos e prioridades.
- FR58: O sistema registra estado, entrega e falha das notificações.

#### Operação iLimit e apoio consultivo

- FR59: A iLimit pode visualizar sua carteira de empresas.
- FR60: Gestores iLimit podem acompanhar saúde, evolução e pendências da carteira.
- FR61: Gestores podem atribuir empresas a consultores.
- FR62: Consultores podem acompanhar empresas atribuídas.
- FR63: Consultores podem revisar diagnósticos quando autorizados.
- FR64: Consultores podem comentar prioridades e planos.
- FR65: A iLimit pode acompanhar carga, capacidade e entregas dos consultores.
- FR66: Clientes podem solicitar contratação ou apoio consultivo dentro do sistema.
- FR67: Administradores podem acompanhar solicitações de apoio e seus estados.

#### Gamificação, planos e IA

- FR68: O sistema pode registrar XP separado de maturidade e performance.
- FR69: Usuários podem receber missões relacionadas a planos e ações.
- FR70: O sistema pode registrar conquistas e progresso de execução.
- FR71: O sistema pode oferecer recursos de IA em plano superior.
- FR72: A IA pode analisar dados autorizados e gerar recomendações contextualizadas.
- FR73: A IA pode sugerir diagnósticos, planos, metas, tarefas e notificações.
- FR74: Usuários autorizados devem aprovar ações relevantes geradas pela IA.
- FR75: O sistema encaminha o usuário para um consultor quando houver dados insuficientes ou baixa confiança.
- FR76: O sistema registra fontes, limitações, aprovações e ações realizadas pela IA.

#### Assinaturas e governança de produto

- FR77: O sistema pode oferecer um plano principal de assinatura.
- FR78: O sistema pode oferecer um plano superior com recursos de IA.
- FR79: O sistema pode controlar acesso a funcionalidades conforme o plano contratado.
- FR80: Usuários podem consultar funcionalidades e limites do próprio plano.
- FR81: A iLimit pode administrar configurações de planos e recursos.
- FR82: O sistema pode registrar solicitações de upgrade e contratação de serviços.

#### Privacidade, auditoria e controle de dados

- FR83: Usuários autorizados podem solicitar exportação de dados.
- FR84: Usuários autorizados podem solicitar correção, anonimização ou exclusão.
- FR85: O sistema pode registrar finalidade, base legal e status de aprovação de operações de dados.
- FR86: O sistema registra quem realizou cada operação sensível, quando, em qual tenant e em qual contexto.
- FR87: O sistema pode aplicar políticas de retenção e descarte.
- FR88: O sistema pode classificar dados conforme sensibilidade.
- FR89: O sistema pode registrar incidentes de segurança e acesso indevido.
- FR90: Administradores podem consultar trilhas de auditoria conforme sua permissão.

### NonFunctional Requirements

#### Performance

- NFR1: Ações comuns devem atingir até 2 segundos no p95 sob a carga prevista do piloto.
- NFR2: Dashboards com dados processados devem carregar em até 3 segundos no p95.
- NFR3: Importações, sincronizações e diagnósticos devem ser assíncronos.
- NFR4: O sistema deve informar progresso, estado e falhas de processamento.
- NFR5: O diagnóstico do piloto deve concluir em até 5 minutos após os dados necessários estarem disponíveis.
- NFR6: O tempo real do diagnóstico deve ser recalibrado após o baseline do piloto.

#### Security

- NFR7: Todo tráfego deve usar conexão segura.
- NFR8: Dados sensíveis devem ser protegidos em repouso e em trânsito.
- NFR9: Segredos de integração não podem aparecer no frontend, código ou logs.
- NFR10: Operações devem validar tenant, filial, role e escopo no backend.
- NFR11: O sistema deve aplicar menor privilégio e isolamento entre tenants.
- NFR12: Demonstrações não podem conter clientes reais.
- NFR13: Operações sensíveis devem gerar auditoria.
- NFR14: Logs devem evitar dados pessoais e empresariais desnecessários.
- NFR15: O sistema deve suportar exportação, correção, anonimização e exclusão conforme políticas aprovadas.
- NFR16: Devem existir testes de segurança, autorização e isolamento antes do piloto.

#### Scalability

- NFR17: O MVP deve suportar 2 a 5 empresas piloto e 2 consultores.
- NFR18: Deve haver teste de capacidade com pelo menos 50 sessões simultâneas antes do piloto.
- NFR19: O backend deve escalar horizontalmente sem reescrever o núcleo do domínio.
- NFR20: Processamentos pesados devem poder migrar para workers separados.
- NFR21: O sistema deve registrar métricas de uso, volume e capacidade.
- NFR22: Milhares de clientes ficam como etapa posterior, sem exigir infraestrutura distribuída no primeiro deploy.

#### Accessibility

- NFR23: Fluxos principais devem buscar WCAG 2.2 AA.
- NFR24: A navegação principal deve funcionar por teclado.
- NFR25: Textos, controles e estados devem possuir contraste adequado.
- NFR26: Informação não pode depender apenas de cor.
- NFR27: Formulários devem apresentar labels, erros e instruções compreensíveis.
- NFR28: Componentes essenciais devem ser compatíveis com tecnologias assistivas.
- NFR29: A experiência responsiva deve funcionar em diferentes tamanhos de tela.

#### Integration

- NFR30: Kommo e Reportei devem tratar autenticação, limites, paginação, falhas e reprocessamento.
- NFR31: Sincronizações devem ser idempotentes.
- NFR32: Integrações devem registrar origem, período, estado, última execução, erro e volume processado.
- NFR33: Falhas externas não devem corromper ou apagar o último dado válido.
- NFR34: Usuários autorizados devem conseguir reprocessar sincronizações.
- NFR35: A consistência pode ser eventual se o estado ficar explícito para o usuário.

#### Reliability and Recovery

- NFR36: Objetivo operacional interno de disponibilidade mensal é 99,5%.
- NFR37: Backups automáticos devem ser executados diariamente.
- NFR38: O objetivo inicial é RPO de até 24 horas e RTO de até 8 horas.
- NFR39: A restauração deve ser testada antes do piloto.
- NFR40: Falhas de jobs, notificações e integrações devem ser detectáveis e reprocessáveis.
- NFR41: O sistema deve manter histórico suficiente para investigar incidentes.

#### Observability and Operations

- NFR42: Logs estruturados devem registrar contexto técnico sem expor dados desnecessários.
- NFR43: Operações relevantes devem correlacionar requisição, job, tenant e resultado.
- NFR44: Métricas devem cobrir performance, erros, integrações, notificações, jobs e capacidade.
- NFR45: O sistema deve alertar falhas críticas de sincronização, backup, autorização ou processamento.
- NFR46: O custo de infraestrutura e armazenamento deve ser acompanhado desde o piloto.

### Additional Requirements

#### Arquitetura e implementação

- Usar monólito modular no MVP, com Next.js + TypeScript, ASP.NET Core + C#, PostgreSQL, EF Core e worker Python separado.
- Usar DI, ports/adapters, migrations separadas por módulo e acesso ao banco abstraído.
- Usar REST JSON versionado, OpenAPI, `ProblemDetails`, `CorrelationId`, idempotência e jobs reprocessáveis.
- Usar Docker/Compose, ambientes separados, secrets fora do código, CI/CD, backups e observabilidade básica.
- Validar multi-tenancy, RLS, autorização server-side e testes de isolamento antes de dados reais.
- Não inventar fórmulas, pesos, scores, endpoints ou permissões metodológicas.

#### Produto e UX

- Self-service é a experiência principal; consultor e IA são apoio opcional.
- Portal do Cliente e iLimit Management terão shells distintos, com direção visual Graphite.
- Onboarding deve mostrar progresso, próximo passo e retomada.
- A prioridade principal deve explicar origem, período, limitações e próximo passo.
- Estados vazio, carregando, erro, parcial, sem permissão e sucesso devem ser explícitos.
- O produto deve funcionar responsivamente a partir de 375px, com acessibilidade WCAG 2.2 AA como objetivo.
- Maturidade ICF, performance empresarial e XP devem permanecer separados.
- Não usar dados reais de clientes em mocks ou demonstrações.

#### Escopo e evolução

- MVP de experiência: onboarding, questionário, sete dimensões, dados manuais/importados, Kommo, Reportei, dashboards, diagnóstico, prioridades, planos, notificações, gamificação inicial e apoio consultivo por botão.
- Relatórios avançados, IA paga, SMS/WhatsApp, automações avançadas, mobile dedicado, broker e escala distribuída ficam pós-MVP.
- O plano básico deve ser útil sem IA; ações geradas por IA exigirão aprovação humana.
- Integrações devem ser adaptadores e suportar conta central iLimit ou conta individual do cliente.

### FR Coverage Map

FR1–FR16: Epic 1 - Entrar e configurar o espaço da empresa com segurança.
FR17–FR28: Epic 3 - Concluir um diagnóstico ICF explicável.
FR29–FR40: Epic 2 - Reunir dados confiáveis da empresa.
FR41–FR48: Epic 4 - Entender prioridades e decidir o próximo passo.
FR49–FR58: Epic 5 - Transformar prioridades em execução e evolução.
FR59–FR67: Epic 6 - Acompanhar a carteira e acionar apoio iLimit.
FR68–FR70: Epic 7 - Manter consistência com gamificação e planos.
FR71–FR76: Epic 8 - Acelerar decisões com IA aprovada.
FR77–FR82: Epic 7 - Manter consistência com gamificação e planos.
FR83–FR90: Epic 9 - Controlar privacidade, governança e rastreabilidade.
FR91–FR97: Epic 10 - Operar o CRM comercial interno.
FR98–FR103, FR106: Epic 11 - Gerir clientes, contratos e trabalho interno.
FR104: Epic 12 - Conectar operação à inteligência ICF.
FR105, FR107–FR108: Epic 13 - Automatizar e migrar a operação com controle.
FR109–FR110: Transversais aos Epics 10–13, com dependência da fundação dos Epics 1 e 9.

## Epic List

**Backlog complementar das diretrizes iLimit:** os épicos 14–19, com histórias e critérios de aceite focados em inteligência comercial, medição, piloto, conexões, Manual ICF e lançamento, estão em [`docs/EPICOS_HISTORIAS_INTELIGENCIA_ILIMIT.md`](../../docs/EPICOS_HISTORIAS_INTELIGENCIA_ILIMIT.md). Eles preservam os épicos 1–13 e registram separadamente itens que dependem de decisão da iLimit.

**Planejamento de execução:** o inventário completo contém 61 histórias nos épicos 1–13 e 21 nos épicos 14–19. Prioridades, marcos, dependências e janelas provisórias estão em [`docs/ROADMAP_HISTORIAS_BMAD.md`](../../docs/ROADMAP_HISTORIAS_BMAD.md).

**Ordem atual de execução:** fundação e gates de governança (1/9) → CRM (10) → operação (11) → inteligência integrada (2–6/12) → automações e transição (13). Os Epics 7/8 seguem evoluções próprias. Os números preservam referências anteriores, não impõem ordem numérica de implementação.

### Epic 1: Entrar e configurar o espaço da empresa com segurança

A empresa cria sua conta, configura organização, filiais, usuários e permissões, concluindo o onboarding inicial.
**FRs covered:** FR1–FR16.

### Epic 2: Reunir dados confiáveis da empresa

A empresa insere dados manualmente, importa arquivos, conecta Kommo/Reportei e acompanha erros, status, origem e reprocessamento.
**FRs covered:** FR29–FR40.

### Epic 3: Concluir um diagnóstico ICF explicável

A empresa responde o questionário, percorre as sete dimensões e recebe diagnóstico versionado, com evidências, limitações, histórico e revisão autorizada.
**FRs covered:** FR17–FR28.

### Epic 4: Entender prioridades e decidir o próximo passo

O usuário visualiza indicadores, evolução, filtros, prioridades, justificativas, recomendações e opção de solicitar apoio.
**FRs covered:** FR41–FR48.

### Epic 5: Transformar prioridades em execução e evolução

O usuário cria metas e planos, define responsáveis e prazos, executa tarefas, registra evidências e acompanha resultados e notificações.
**FRs covered:** FR49–FR58.

### Epic 6: Acompanhar a carteira e acionar apoio iLimit

A iLimit gerencia empresas, consultores, carteira, saúde, capacidade, revisões, comentários e solicitações de apoio.
**FRs covered:** FR59–FR67.

### Epic 7: Manter consistência com gamificação e planos

O usuário acompanha XP, missões e conquistas, enquanto a plataforma controla planos, limites, upgrades e contratação de serviços.
**FRs covered:** FR68–FR70, FR77–FR82.

### Epic 8: Acelerar decisões com IA aprovada

Usuários de plano superior recebem análises, recomendações e sugestões de diagnósticos, metas, planos e tarefas, com aprovação humana quando necessário.
**FRs covered:** FR71–FR76.

### Epic 9: Controlar privacidade, governança e rastreabilidade

Usuários autorizados gerenciam exportação, correção, anonimização, exclusão, retenção, classificação, incidentes e trilhas de auditoria.
**FRs covered:** FR83–FR90.

### Epic 10: Operar o CRM comercial interno

Leads, contatos, funis, oportunidades, propostas, atividades e conversão em clientes.
**FRs covered:** FR91–FR97, FR109–FR110.

### Epic 11: Gerir clientes, contratos e trabalho interno

Clientes, contratos cadastrais, projetos, tarefas/subtarefas, evidências, agenda e equipes.
**FRs covered:** FR98–FR103, FR106, FR109–FR110.

### Epic 12: Conectar operação à inteligência ICF

Vínculos autorizados entre entregas e diagnósticos, dimensões, metas, planos e indicadores.
**FRs covered:** FR104, FR109–FR110.

### Epic 13: Automatizar e migrar a operação com controle

Modelos, recorrências, regras e transição validada de Kommo/ClickUp.
**FRs covered:** FR105, FR107–FR110.

## Epic 1: Entrar e configurar o espaço da empresa com segurança

**Atualização de execução — 2026-12-13:** a fundação deste épico existe, mas ele permanece **em andamento**. Build e testes unitários não comprovam autenticação real, RLS ou isolamento em PostgreSQL. Concluir esses gates antes do piloto com dados de clientes. A ampliação CRM/Work não autoriza roles globais presumidas.

**Avanço — 2026-12-14:** incremento 1.9 validou contexto transacional, bootstrap, RLS, pooling e rollback de auditoria em PostgreSQL 17 isolado (24 testes: 13 unitários + 11 de integração). Migration TenantIsolation aplicada só no banco de testes. Epic 1 continua em andamento por autenticação real, aceite de convite, fluxos pendentes e integração frontend/API; não há certificação de produção.

Permitir que uma empresa crie seu ambiente isolado, configure sua estrutura e conduza o onboarding inicial com permissões seguras.

### Story 1.1: Inicializar o workspace do ICF Hub

**FRs/NFRs relacionados:** requisitos adicionais de arquitetura; NFR19, NFR20, NFR22.

As a equipe de desenvolvimento,
I want iniciar o workspace web, API, worker e contratos conforme a arquitetura aprovada,
So that as próximas capacidades possam ser implementadas em uma base consistente e reproduzível.

**Acceptance Criteria:**

**Given** que o repositório está vazio ou em estado inicial de greenfield  
**When** o workspace é inicializado  
**Then** existem os projetos `apps/web`, `apps/api`, `apps/analytics-worker` e `packages/contracts`  
**And** a estrutura segue a arquitetura e os padrões documentados.

**Given** que o workspace precisa ser executado localmente  
**When** a equipe inicia o ambiente com Docker Compose  
**Then** os serviços base possuem configuração reproduzível  
**And** nenhum segredo ou dado real de cliente é incluído.

**Given** que a base precisa ser validada  
**When** a verificação inicial é executada  
**Then** lint, build e testes mínimos passam  
**And** contratos, limites de projeto e convenções ficam documentados.

### Story 1.2: Criar conta e acessar o sistema

**FRs relacionados:** FR1.

As a proprietário ou gestor de uma empresa,
I want criar minha conta e acessar o ICF Hub com segurança,
So that eu possa iniciar a configuração da minha empresa.

**Acceptance Criteria:**

**Given** que o usuário informa dados válidos de cadastro  
**When** confirma a criação da conta  
**Then** o sistema cria a identidade do usuário e inicia uma sessão segura  
**And** não cria uma empresa duplicada sem confirmação explícita.

**Given** que o usuário informa dados inválidos ou já utilizados  
**When** tenta concluir o cadastro  
**Then** o sistema informa o problema sem expor dados sensíveis  
**And** orienta como corrigir ou recuperar o acesso.

**Given** que o usuário está autenticado  
**When** acessa um recurso protegido  
**Then** o backend valida a sessão e retorna acesso somente se autorizado.

### Story 1.3: Criar o espaço isolado da empresa

**FRs relacionados:** FR2, FR3, FR8.

As a proprietário ou gestor,
I want criar o espaço da minha empresa,
So that meus dados fiquem separados de outras empresas.

**Acceptance Criteria:**

**Given** que o usuário autenticado ainda não possui uma empresa configurada  
**When** informa os dados básicos da organização  
**Then** o sistema cria um tenant único para a empresa  
**And** associa o usuário como administrador inicial.

**Given** que uma empresa já existe  
**When** outro usuário tenta acessar seus dados sem associação válida  
**Then** o backend bloqueia o acesso  
**And** registra a tentativa conforme a política de auditoria.

**Given** que um registro pertence a um tenant  
**When** uma consulta ou alteração é executada  
**Then** o backend valida o tenant no servidor  
**And** não confia apenas em identificadores enviados pelo navegador.

### Story 1.4: Configurar dados básicos e segmento

**FRs relacionados:** FR11, FR12, FR13, FR14.

As a administrador da empresa,
I want cadastrar informações básicas e segmento da empresa,
So that o sistema consiga orientar o diagnóstico inicial.

**Acceptance Criteria:**

**Given** que o administrador está no onboarding  
**When** informa nome, segmento e características operacionais  
**Then** o sistema valida os campos obrigatórios  
**And** salva o progresso sem exigir informações ainda indisponíveis.

**Given** que existem campos opcionais não preenchidos  
**When** o usuário tenta avançar  
**Then** o sistema permite continuar  
**And** identifica quais dados poderão ser complementados depois.

**Given** que o usuário não tem permissão de administrador  
**When** tenta alterar a configuração da empresa  
**Then** o backend retorna `403`  
**And** a interface não oferece a ação de alteração.

### Story 1.5: Configurar filiais e visão da matriz

**FRs relacionados:** FR4, FR15, FR16.

As a administrador da empresa,
I want cadastrar e organizar filiais,
So that eu possa acompanhar cada unidade e também a visão consolidada.

**Acceptance Criteria:**

**Given** que o administrador informa uma filial válida  
**When** salva o cadastro  
**Then** o sistema cria a filial dentro do tenant correto  
**And** mantém seu histórico de criação e alteração.

**Given** que existem duas ou mais filiais  
**When** um usuário autorizado escolhe a visão consolidada  
**Then** o sistema apresenta os dados agregados permitidos  
**And** deixa claro que a visão reúne mais de uma unidade.

**Given** que o usuário possui acesso a apenas algumas filiais  
**When** consulta a empresa  
**Then** visualiza somente as filiais autorizadas  
**And** não consegue obter dados das demais por alteração de filtros ou URL.

### Story 1.6: Convidar usuários e atribuir escopos

**FRs relacionados:** FR5, FR6, FR7, FR8.

As a administrador da empresa,
I want convidar usuários e atribuir roles e filiais,
So that cada pessoa tenha somente o acesso necessário.

**Acceptance Criteria:**

**Given** que o administrador informa um e-mail válido e uma role permitida  
**When** envia o convite  
**Then** o sistema registra o convite com tenant, role, filiais e validade  
**And** envia a notificação correspondente.

**Given** que o convidado aceita o convite  
**When** conclui seu acesso  
**Then** recebe somente as permissões e filiais definidas no convite.

**Given** que o administrador suspende ou remove um usuário  
**When** a alteração é confirmada  
**Then** novas requisições do usuário são bloqueadas  
**And** a operação é registrada na auditoria.

**Given** que uma role não pode administrar usuários  
**When** tenta convidar, alterar ou remover alguém  
**Then** o backend rejeita a operação.

### Story 1.7: Concluir onboarding com progresso e retomada

**FRs relacionados:** FR10, FR13.

As a proprietário ou gestor,
I want seguir um onboarding guiado e retomável,
So that eu saiba o que já completei e qual é o próximo passo.

**Acceptance Criteria:**

**Given** que o usuário inicia o onboarding  
**When** conclui uma etapa  
**Then** o sistema registra o progresso  
**And** apresenta a próxima etapa recomendada.

**Given** que o usuário abandona o fluxo antes do fim  
**When** retorna ao sistema  
**Then** encontra o ponto de retomada  
**And** não precisa repetir dados já salvos.

**Given** que faltam dados necessários para o diagnóstico  
**When** o usuário conclui o onboarding inicial  
**Then** o sistema lista as pendências  
**And** explica por que cada dado é necessário.

**Given** que o usuário acessa o onboarding em tela pequena  
**When** navega pelas etapas  
**Then** o fluxo permanece utilizável sem rolagem horizontal  
**And** os controles principais são acessíveis por teclado e toque.

### Story 1.8: Conceder acesso temporário de suporte

**FRs relacionados:** FR9.

As a administrador autorizado,
I want conceder acesso temporário e justificado ao suporte iLimit,
So that um problema possa ser investigado sem conceder acesso permanente.

**Acceptance Criteria:**

**Given** que o administrador possui permissão para conceder suporte  
**When** informa justificativa, escopo e prazo  
**Then** o sistema cria um acesso temporário limitado  
**And** registra quem concedeu, para qual tenant e por qual motivo.

**Given** que o prazo do acesso expira  
**When** o suporte tenta acessar a empresa  
**Then** o backend bloqueia o acesso automaticamente.

**Given** que o suporte executa uma ação durante o período autorizado  
**When** a operação é concluída  
**Then** a auditoria registra usuário, tenant, contexto, horário e ação realizada.

## Epic 2: Reunir dados confiáveis da empresa

Permitir que a empresa informe, importe e sincronize dados com transparência, histórico e possibilidade de correção ou reprocessamento.

### Story 2.1: Inserir dados e métricas manualmente

**FRs relacionados:** FR29, FR33.

As a gestor da empresa,
I want inserir dados e métricas manualmente,
So that eu consiga iniciar a análise mesmo sem integrações.

**Acceptance Criteria:**

**Given** que o usuário possui permissão para inserir dados  
**When** informa uma métrica, período, unidade e fonte  
**Then** o sistema valida os campos obrigatórios  
**And** registra tenant, filial, responsável, origem e data de atualização.

**Given** que o usuário informa um valor inválido ou incompleto  
**When** tenta salvar  
**Then** o sistema informa o erro no campo correspondente  
**And** não grava um registro inconsistente.

**Given** que uma métrica já existe para a mesma combinação de escopo e período  
**When** o usuário envia uma nova versão  
**Then** o sistema evita duplicação silenciosa  
**And** mantém o histórico da alteração.

### Story 2.2: Importar arquivos empresariais

**FRs relacionados:** FR30, FR33.

As a gestor da empresa,
I want importar CSV, Excel, PDF e planilhas aprovadas,
So that eu possa utilizar dados já existentes na empresa.

**Acceptance Criteria:**

**Given** que o usuário seleciona um formato suportado  
**When** envia o arquivo  
**Then** o sistema registra a importação e inicia o processamento assíncrono  
**And** informa o estado inicial do processamento.

**Given** que o arquivo contém dados válidos  
**When** o processamento termina  
**Then** o sistema disponibiliza os registros importados  
**And** preserva a origem, o período e a versão do arquivo.

**Given** que o arquivo não é suportado ou excede os limites permitidos  
**When** o usuário tenta enviá-lo  
**Then** o sistema rejeita o arquivo com uma mensagem compreensível  
**And** informa como corrigir o problema.

### Story 2.3: Corrigir e reenviar dados rejeitados

**FRs relacionados:** FR31, FR32, FR38.

As a gestor da empresa,
I want visualizar erros de importação e reenviar os dados corrigidos,
So that eu possa completar a base sem repetir todo o processo.

**Acceptance Criteria:**

**Given** que uma importação possui registros rejeitados  
**When** o usuário consulta o resultado  
**Then** o sistema mostra arquivo, linha ou campo afetado e motivo da rejeição  
**And** separa registros aceitos dos rejeitados.

**Given** que o usuário corrige o arquivo  
**When** realiza um novo envio  
**Then** o sistema processa somente a nova versão identificada  
**And** não duplica registros já aceitos.

**Given** que a importação ainda está em processamento  
**When** o usuário acessa a tela  
**Then** o sistema mostra progresso ou estado conhecido  
**And** não apresenta o resultado como concluído antes da confirmação.

### Story 2.4: Conectar uma conta Kommo

**FRs relacionados:** FR34, FR36.

As a administrador autorizado,
I want conectar uma conta Kommo,
So that os dados autorizados possam ser sincronizados com o ICF Hub.

**Acceptance Criteria:**

**Given** que o administrador inicia a conexão  
**When** autoriza os escopos exigidos  
**Then** o sistema registra a conexão vinculada ao tenant e, quando aplicável, à filial  
**And** não expõe credenciais no frontend ou logs.

**Given** que a autorização é recusada ou falha  
**When** o fluxo termina  
**Then** o sistema registra o estado da conexão  
**And** orienta o usuário sobre a próxima ação.

**Given** que existem modelos de conta central iLimit e conta individual  
**When** o administrador escolhe o modelo permitido  
**Then** o sistema mantém a titularidade e o escopo da conexão claramente registrados.

### Story 2.5: Conectar uma conta Reportei

**FRs relacionados:** FR35, FR36.

As a administrador autorizado,
I want conectar uma conta Reportei,
So that os dados autorizados de marketing e desempenho possam ser analisados.

**Acceptance Criteria:**

**Given** que o administrador inicia a conexão Reportei  
**When** conclui a autorização  
**Then** o sistema registra tenant, titularidade, escopos e configuração da conexão  
**And** mantém as credenciais protegidas.

**Given** que a conta não possui os acessos necessários  
**When** o sistema valida a conexão  
**Then** informa quais permissões estão ausentes  
**And** não inicia uma sincronização incompleta como se fosse válida.

**Given** que a conexão está ativa  
**When** uma sincronização é agendada ou iniciada  
**Then** o sistema cria uma execução rastreável  
**And** informa o estado ao usuário autorizado.

### Story 2.6: Acompanhar sincronizações e reprocessar falhas

**FRs relacionados:** FR37, FR38, FR39.

As a administrador autorizado,
I want acompanhar e reprocessar sincronizações,
So that eu possa recuperar falhas sem perder o último dado válido.

**Acceptance Criteria:**

**Given** que uma sincronização foi executada  
**When** o usuário consulta seu histórico  
**Then** visualiza origem, período, volume, início, fim, estado e erro quando houver.

**Given** que uma sincronização falha  
**When** o sistema registra a falha  
**Then** preserva o último dado válido  
**And** não apaga nem substitui dados válidos automaticamente.

**Given** que o usuário tem permissão de reprocessamento  
**When** solicita nova tentativa  
**Then** o sistema cria um processamento idempotente  
**And** evita duplicação de dados.

**Given** que o usuário não possui a permissão necessária  
**When** tenta reprocessar  
**Then** o backend bloqueia a operação  
**And** a interface informa que o acesso não está disponível.

### Story 2.7: Consultar origem e histórico dos dados

**FRs relacionados:** FR33, FR40.

As a usuário autorizado,
I want consultar origem, período, atualização e histórico dos dados,
So that eu possa avaliar a confiabilidade das informações usadas pelo sistema.

**Acceptance Criteria:**

**Given** que um dado foi inserido, importado ou sincronizado  
**When** o usuário consulta seus detalhes  
**Then** o sistema mostra fonte, período de referência, data de atualização e responsável  
**And** identifica se o dado está atual, histórico, parcial ou inválido.

**Given** que um dado foi alterado  
**When** o usuário consulta seu histórico  
**Then** visualiza as versões anteriores permitidas  
**And** identifica quem realizou a alteração.

**Given** que dados de navegação são coletados para segurança ou auditoria  
**When** a coleta ocorre  
**Then** o sistema registra somente a finalidade aprovada  
**And** aplica as políticas de acesso, retenção e proteção correspondentes.

## Epic 3: Concluir um diagnóstico ICF explicável

Permitir que a empresa responda o questionário, percorra as sete dimensões e receba um diagnóstico versionado, transparente e revisável.

### Story 3.1: Responder o questionário padrão

**FRs relacionados:** FR17, FR19.

As a proprietário ou gestor da empresa,
I want responder o questionário padrão de avaliação,
So that eu possa iniciar meu diagnóstico mesmo sem integrações.

**Acceptance Criteria:**

**Given** que o usuário iniciou um diagnóstico autorizado  
**When** responde uma pergunta e avança  
**Then** o sistema salva a resposta e o progresso  
**And** permite retomar sem perder respostas anteriores.

**Given** que uma resposta obrigatória está ausente  
**When** o usuário tenta concluir a etapa  
**Then** o sistema identifica a pendência  
**And** explica o que precisa ser informado.

**Given** que o questionário possui versão definida  
**When** o usuário inicia a avaliação  
**Then** o sistema associa a versão à resposta  
**And** não altera respostas históricas silenciosamente.

### Story 3.2: Organizar as sete dimensões ICF

**FRs relacionados:** FR18, FR20.

As a usuário da empresa,
I want visualizar e navegar pelas sete dimensões ICF,
So that eu compreenda a avaliação por áreas da empresa.

**Acceptance Criteria:**

**Given** que o diagnóstico está disponível  
**When** o usuário acessa a visão por dimensões  
**Then** encontra as sete dimensões identificadas de forma consistente  
**And** cada dimensão possui seu próprio estado.

**Given** que uma dimensão ainda não possui dados suficientes  
**When** o usuário a consulta  
**Then** o sistema apresenta o estado de insuficiência  
**And** indica como complementar os dados.

**Given** que o usuário possui acesso apenas a determinadas filiais  
**When** navega pelas dimensões  
**Then** os resultados respeitam seu escopo autorizado.

### Story 3.3: Registrar evidências e contexto do diagnóstico

**FRs relacionados:** FR21.

As a usuário autorizado,
I want registrar evidências, fontes, períodos e responsáveis,
So that o diagnóstico tenha contexto verificável.

**Acceptance Criteria:**

**Given** que uma resposta ou resultado necessita de evidência  
**When** o usuário adiciona fonte, período ou responsável  
**Then** o sistema vincula esses dados ao registro correto  
**And** preserva sua origem.

**Given** que uma evidência foi alterada  
**When** a alteração é salva  
**Then** o sistema mantém o histórico permitido  
**And** registra o responsável pela mudança.

### Story 3.4: Gerar diagnóstico por dimensão e consolidado

**FRs relacionados:** FR22, FR23, FR24.

As a proprietário ou gestor,
I want gerar o diagnóstico da empresa,
So that eu consiga entender sua situação atual.

**Acceptance Criteria:**

**Given** que os dados necessários estão disponíveis  
**When** o usuário solicita o processamento  
**Then** o sistema cria um processamento assíncrono  
**And** informa estado, progresso e falhas.

**Given** que o processamento termina  
**When** o usuário abre o resultado  
**Then** visualiza resultados por dimensão e visão consolidada  
**And** identifica a versão e o período analisado.

**Given** que os dados são insuficientes  
**When** o processamento avalia a dimensão  
**Then** o sistema não apresenta falsa precisão  
**And** informa a limitação e o próximo passo.

### Story 3.5: Revisar e versionar diagnósticos

**FRs relacionados:** FR19, FR25, FR26, FR27, FR28.

As a consultor autorizado ou administrador,
I want revisar e versionar um diagnóstico,
So that alterações e justificativas sejam rastreáveis.

**Acceptance Criteria:**

**Given** que o usuário possui permissão de revisão  
**When** registra uma revisão com justificativa  
**Then** o sistema cria uma nova versão ou registro de revisão  
**And** mantém autor, data e motivo.

**Given** que o usuário não possui permissão de revisão  
**When** tenta alterar o diagnóstico  
**Then** o backend rejeita a operação.

**Given** que o usuário consulta o histórico  
**When** seleciona uma versão anterior  
**Then** o sistema apresenta o resultado correspondente  
**And** mantém separados maturidade ICF, performance e XP.

## Epic 4: Entender prioridades e decidir o próximo passo

Transformar resultados e indicadores em uma prioridade clara, explicável e acionável.

### Story 4.1: Visualizar indicadores e evolução

**FRs relacionados:** FR41, FR42.

As a usuário autorizado,
I want visualizar indicadores por dimensão e período,
So that eu possa entender o comportamento da empresa.

**Acceptance Criteria:**

**Given** que existem indicadores processados  
**When** o usuário acessa o dashboard  
**Then** visualiza indicadores associados às dimensões ICF  
**And** vê período, origem e data de atualização.

**Given** que existem dados de mais de um período  
**When** o usuário seleciona a evolução  
**Then** o sistema apresenta a comparação temporal disponível  
**And** identifica lacunas ou mudanças de fonte.

**Given** que não há dados suficientes para uma série  
**When** o usuário consulta o gráfico  
**Then** o sistema apresenta estado parcial ou vazio orientado.

### Story 4.2: Filtrar resultados por contexto

**FRs relacionados:** FR43.

As a usuário autorizado,
I want filtrar resultados por empresa, filial, dimensão, período e responsável,
So that eu possa analisar o contexto relevante.

**Acceptance Criteria:**

**Given** que o usuário possui acesso a múltiplos escopos  
**When** aplica um filtro permitido  
**Then** os indicadores e resultados são atualizados  
**And** o contexto selecionado permanece visível.

**Given** que o usuário não possui acesso a uma filial  
**When** tenta selecioná-la por URL ou parâmetro  
**Then** o backend ignora ou bloqueia o escopo não autorizado.

**Given** que o usuário retorna à tela filtrada  
**When** a navegação é retomada  
**Then** os filtros relevantes podem ser restaurados pela URL.

### Story 4.3: Apresentar uma prioridade explicável

**FRs relacionados:** FR44, FR45, FR47.

As a proprietário ou gestor,
I want entender qual prioridade devo tratar primeiro,
So that eu possa agir com foco.

**Acceptance Criteria:**

**Given** que o sistema possui dados suficientes para identificar uma prioridade  
**When** o usuário acessa o resumo  
**Then** encontra uma prioridade principal  
**And** vê sua origem, período, contexto e justificativa.

**Given** que a prioridade depende de dados incompletos  
**When** o usuário consulta a explicação  
**Then** o sistema informa a limitação  
**And** oferece a ação para complementar dados.

**Given** que não existe base suficiente para priorização  
**When** o usuário acessa o resultado  
**Then** o sistema comunica que não há conclusão confiável  
**And** não inventa score ou recomendação definitiva.

### Story 4.4: Consultar recomendações e solicitar apoio

**FRs relacionados:** FR46, FR48.

As a usuário da empresa,
I want receber recomendações associadas à prioridade e solicitar ajuda,
So that eu saiba como avançar mesmo quando precisar de apoio.

**Acceptance Criteria:**

**Given** que existe uma prioridade válida  
**When** o usuário abre seus detalhes  
**Then** visualiza recomendações relacionadas  
**And** consegue iniciar um plano ou complementar dados.

**Given** que o usuário deseja apoio especializado  
**When** aciona o botão de consultoria  
**Then** o sistema registra a solicitação com tenant, contexto e prioridade  
**And** apresenta o estado inicial da solicitação.

**Given** que a prioridade pertence a outra empresa  
**When** uma requisição manipulada tenta acessá-la  
**Then** o backend bloqueia o acesso.

## Epic 5: Transformar prioridades em execução e evolução

Converter prioridades em metas, planos e tarefas acompanháveis, com notificações e evidências.

### Story 5.1: Criar metas relacionadas ao diagnóstico

**FRs relacionados:** FR49.

As a gestor da empresa,
I want criar uma meta relacionada a uma prioridade ou dimensão,
So that eu possa definir o resultado que desejo alcançar.

**Acceptance Criteria:**

**Given** que o usuário possui permissão de gestão  
**When** informa meta, escopo, período e dimensão  
**Then** o sistema valida e salva a meta  
**And** mantém a relação com o diagnóstico ou prioridade.

**Given** que os dados necessários estão ausentes  
**When** o usuário tenta salvar a meta  
**Then** o sistema informa a pendência  
**And** não cria uma meta incompleta sem indicação clara.

### Story 5.2: Criar plano de ação com responsáveis e prazos

**FRs relacionados:** FR50, FR51.

As a gestor da empresa,
I want criar um plano de ação,
So that a prioridade tenha ações executáveis.

**Acceptance Criteria:**

**Given** que uma prioridade ou meta está disponível  
**When** o usuário cria ações, responsáveis, prazos e prioridade  
**Then** o sistema salva o plano  
**And** relaciona cada ação à dimensão ICF quando aplicável.

**Given** que o responsável não possui acesso ao escopo da ação  
**When** o usuário tenta atribuí-lo  
**Then** o sistema rejeita a atribuição  
**And** informa o motivo.

### Story 5.3: Executar tarefas e registrar evidências

**FRs relacionados:** FR52, FR53, FR56.

As a colaborador responsável,
I want atualizar tarefas e registrar evidências,
So that o plano reflita o trabalho realizado.

**Acceptance Criteria:**

**Given** que uma tarefa foi atribuída ao colaborador  
**When** ele atualiza o status e adiciona evidência  
**Then** o sistema registra usuário, data e conteúdo permitido  
**And** atualiza o progresso do plano.

**Given** que o usuário não é responsável nem possui permissão de gestão  
**When** tenta alterar a tarefa  
**Then** o backend bloqueia a alteração.

### Story 5.4: Identificar riscos e atrasos

**FRs relacionados:** FR54.

As a gestor da empresa,
I want identificar ações atrasadas ou em risco,
So that eu possa corrigir o plano antes de perder o resultado.

**Acceptance Criteria:**

**Given** que uma ação ultrapassa seu prazo  
**When** o sistema atualiza seu estado  
**Then** marca a ação como atrasada  
**And** informa responsável e contexto.

**Given** que uma ação se aproxima do prazo sem progresso suficiente  
**When** a regra aplicável é atendida  
**Then** o sistema sinaliza risco  
**And** não altera a meta silenciosamente.

### Story 5.5: Acompanhar progresso e notificações

**FRs relacionados:** FR55, FR57, FR58.

As a usuário autorizado,
I want acompanhar metas, planos e notificações,
So that eu saiba o que mudou e qual ação está pendente.

**Acceptance Criteria:**

**Given** que existem metas e ações ativas  
**When** o usuário acessa o acompanhamento  
**Then** visualiza progresso, estado, responsável, prazo e evidências.

**Given** que ocorre um evento notificável  
**When** a notificação é criada  
**Then** o sistema registra estado de criação, entrega e falha  
**And** direciona o usuário para a ação correspondente.

**Given** que uma notificação falha  
**When** o sistema identifica a falha  
**Then** mantém o erro rastreável  
**And** permite reprocessamento conforme a política definida.

## Epic 6: Acompanhar a carteira e acionar apoio iLimit

Dar à iLimit uma visão operacional da carteira, dos consultores e das solicitações de apoio, respeitando escopo e auditoria.

### Story 6.1: Visualizar carteira de empresas

**FRs relacionados:** FR59, FR60.

As a gestor iLimit,
I want visualizar minha carteira de empresas,
So that eu possa acompanhar saúde, evolução e pendências.

**Acceptance Criteria:**

**Given** que o gestor possui escopo de carteira  
**When** acessa a visão de empresas  
**Then** visualiza somente os tenants permitidos  
**And** pode filtrar por estado, evolução e pendência.

**Given** que uma empresa possui dados insuficientes ou falha de integração  
**When** aparece na carteira  
**Then** o estado é apresentado de forma explícita  
**And** não é confundido com um resultado de baixa performance.

### Story 6.2: Atribuir empresas a consultores

**FRs relacionados:** FR61, FR62.

As a gestor iLimit,
I want atribuir empresas a consultores,
So that o apoio tenha responsável claro.

**Acceptance Criteria:**

**Given** que o gestor possui permissão de atribuição  
**When** seleciona empresa e consultor  
**Then** o sistema registra a atribuição e seu escopo  
**And** o consultor passa a visualizar a empresa autorizada.

**Given** que o gestor não possui a empresa ou consultor em seu escopo  
**When** tenta atribuir  
**Then** o backend bloqueia a operação.

### Story 6.3: Revisar diagnósticos e comentar planos

**FRs relacionados:** FR63, FR64.

As a consultor iLimit autorizado,
I want revisar diagnósticos e comentar prioridades ou planos,
So that eu possa apoiar o cliente sem assumir o fluxo básico.

**Acceptance Criteria:**

**Given** que o consultor está atribuído à empresa  
**When** registra revisão ou comentário  
**Then** o sistema salva autor, data, contexto e conteúdo  
**And** mantém o histórico consultável.

**Given** que o consultor não está autorizado para a empresa  
**When** tenta acessar o diagnóstico  
**Then** o backend retorna acesso negado.

### Story 6.4: Acompanhar capacidade e entregas consultivas

**FRs relacionados:** FR65.

As a gestor iLimit,
I want acompanhar carga, capacidade e entregas dos consultores,
So that eu possa distribuir o apoio com visibilidade.

**Acceptance Criteria:**

**Given** que existem atribuições e solicitações registradas  
**When** o gestor acessa a visão operacional  
**Then** visualiza volume, estados e pendências por consultor  
**And** os dados respeitam o escopo administrativo.

**Given** que não há dados suficientes para uma conclusão operacional  
**When** o gestor consulta a visão  
**Then** o sistema identifica a insuficiência  
**And** não apresenta capacidade estimada como fato.

### Story 6.5: Gerenciar solicitações de apoio

**FRs relacionados:** FR66, FR67.

As a administrador iLimit,
I want acompanhar solicitações de apoio e seus estados,
So that o cliente receba retorno sobre a solicitação.

**Acceptance Criteria:**

**Given** que um cliente solicita apoio  
**When** a solicitação é criada  
**Then** o sistema registra empresa, contexto, prioridade e estado inicial  
**And** notifica a equipe responsável.

**Given** que um gestor atualiza o estado da solicitação  
**When** confirma a alteração  
**Then** o cliente visualiza o novo estado permitido  
**And** a mudança fica auditável.

## Epic 7: Manter consistência com gamificação e planos

Reforçar a continuidade da execução sem misturar XP com maturidade ou performance, enquanto o produto controla planos e limites.

### Story 7.1: Registrar XP, missões e conquistas

**FRs relacionados:** FR68, FR69, FR70.

As a usuário da empresa,
I want acompanhar XP, missões e conquistas,
So that eu mantenha consistência na execução das ações.

**Acceptance Criteria:**

**Given** que o usuário conclui uma ação elegível  
**When** a conclusão é confirmada  
**Then** o sistema registra o progresso de XP ou missão conforme regra aprovada  
**And** mantém a origem do evento.

**Given** que a ação ainda não possui evidência ou conclusão válida  
**When** o usuário tenta obter progresso  
**Then** o sistema não registra uma conquista indevida.

**Given** que o usuário consulta seu painel  
**When** visualiza gamificação  
**Then** XP aparece separado de maturidade ICF e performance empresarial.

### Story 7.2: Consultar plano e limites contratados

**FRs relacionados:** FR77, FR78, FR79, FR80.

As a administrador da empresa,
I want consultar funcionalidades e limites do meu plano,
So that eu saiba quais recursos estão disponíveis.

**Acceptance Criteria:**

**Given** que o tenant possui um plano ativo  
**When** o administrador consulta a assinatura  
**Then** visualiza funcionalidades, limites e estado do plano.

**Given** que uma funcionalidade não está disponível no plano  
**When** o usuário tenta acessá-la  
**Then** o sistema informa a restrição  
**And** oferece o caminho de upgrade quando aplicável.

### Story 7.3: Solicitar upgrade ou apoio contratado

**FRs relacionados:** FR82.

As a administrador da empresa,
I want solicitar upgrade ou contratação de serviço,
So that eu possa ampliar os recursos disponíveis.

**Acceptance Criteria:**

**Given** que o usuário pode solicitar alteração de plano  
**When** envia a solicitação  
**Then** o sistema registra o pedido, tenant, plano desejado e estado  
**And** informa que a solicitação foi recebida.

**Given** que a iLimit atualiza o estado do pedido  
**When** confirma a alteração  
**Then** o sistema aplica as permissões correspondentes somente após a confirmação autorizada.

### Story 7.4: Administrar planos e recursos

**FRs relacionados:** FR81.

As a administrador iLimit,
I want administrar configurações de planos e recursos,
So that o produto possa controlar acesso sem alterar regras de negócio indevidamente.

**Acceptance Criteria:**

**Given** que o administrador iLimit possui permissão de governança  
**When** altera um recurso de plano  
**Then** o sistema registra a configuração e seu histórico  
**And** não modifica dados históricos do cliente.

**Given** que uma configuração é inválida ou conflitante  
**When** tenta publicá-la  
**Then** o sistema bloqueia a alteração  
**And** informa a inconsistência.

## Epic 8: Acelerar decisões com IA aprovada

Disponibilizar análise e automação de IA somente para planos elegíveis, com dados autorizados, limitações explícitas e aprovação humana.

### Story 8.1: Habilitar recursos de IA por plano

**FRs relacionados:** FR71.

As a administrador da empresa,
I want utilizar recursos de IA quando meu plano permitir,
So that eu possa obter análises contextualizadas adicionais.

**Acceptance Criteria:**

**Given** que o tenant possui plano elegível  
**When** o usuário autorizado acessa a área de IA  
**Then** os recursos disponíveis são apresentados  
**And** o sistema valida tenant, role e escopo.

**Given** que o plano não é elegível  
**When** o usuário tenta utilizar IA  
**Then** o acesso é bloqueado  
**And** a interface explica o requisito do plano.

### Story 8.2: Gerar análise contextualizada com fontes

**FRs relacionados:** FR72, FR76.

As a usuário autorizado,
I want solicitar uma análise de IA baseada nos dados da empresa,
So that eu receba uma interpretação adicional para apoiar decisões.

**Acceptance Criteria:**

**Given** que os dados estão autorizados e possuem contexto suficiente  
**When** o usuário solicita a análise  
**Then** o worker processa a solicitação por contrato versionado  
**And** registra fontes, período, limitações e versão do resultado.

**Given** que os dados são insuficientes ou a confiança é baixa  
**When** a análise termina  
**Then** o sistema informa a limitação  
**And** recomenda complementar dados ou contatar um consultor.

### Story 8.3: Sugerir ações com aprovação humana

**FRs relacionados:** FR73, FR74, FR75.

As a usuário autorizado,
I want revisar sugestões de diagnóstico, metas, planos, tarefas ou notificações,
So that ações geradas por IA não sejam aplicadas sem controle.

**Acceptance Criteria:**

**Given** que a IA gerou uma sugestão elegível  
**When** o usuário abre a sugestão  
**Then** visualiza conteúdo, fontes, limitações e impacto esperado  
**And** pode aprovar, rejeitar ou solicitar revisão.

**Given** que uma ação relevante exige aprovação  
**When** o usuário não aprova  
**Then** o sistema não cria ou altera o recurso de destino.

**Given** que a sugestão foi aprovada  
**When** a aplicação é concluída  
**Then** o sistema registra aprovador, data, conteúdo aplicado e resultado.

## Epic 9: Controlar privacidade, governança e rastreabilidade

Permitir que a empresa e a iLimit controlem dados pessoais e empresariais com finalidade, retenção, auditoria e resposta a incidentes.

### Story 9.1: Solicitar exportação e correção de dados

**FRs relacionados:** FR83.

As a usuário autorizado,
I want solicitar exportação ou correção dos dados,
So that eu possa exercer os direitos aplicáveis sobre as informações.

**Acceptance Criteria:**

**Given** que o usuário possui permissão para solicitar a operação  
**When** informa escopo e justificativa  
**Then** o sistema registra a solicitação, finalidade, base legal e estado  
**And** encaminha para aprovação quando necessário.

**Given** que a solicitação é aprovada  
**When** o processamento termina  
**Then** o sistema disponibiliza o resultado de forma protegida  
**And** registra a conclusão.

### Story 9.2: Solicitar anonimização e exclusão

**FRs relacionados:** FR84.

As a usuário autorizado,
I want solicitar anonimização ou exclusão de dados,
So that informações possam ser tratadas conforme a política aprovada.

**Acceptance Criteria:**

**Given** que existe uma solicitação válida  
**When** ela passa pelo fluxo de aprovação  
**Then** o sistema aplica a operação conforme a política de retenção  
**And** preserva somente os registros necessários para obrigação legal ou auditoria permitida.

**Given** que a operação não pode ser executada integralmente  
**When** o sistema identifica a restrição  
**Then** informa o motivo e o escopo preservado  
**And** registra a decisão.

### Story 9.3: Classificar dados e aplicar retenção

**FRs relacionados:** FR87, FR88.

As a administrador de privacidade,
I want classificar dados e aplicar políticas de retenção,
So that o armazenamento e descarte sigam o risco e a finalidade aprovados.

**Acceptance Criteria:**

**Given** que um tipo de dado foi cadastrado  
**When** o administrador define sensibilidade, finalidade e retenção  
**Then** o sistema registra a política aplicável  
**And** restringe alterações a roles autorizadas.

**Given** que um dado alcança o fim da retenção  
**When** a rotina de descarte é executada  
**Then** o sistema aplica a ação prevista  
**And** registra o resultado sem expor conteúdo desnecessário.

### Story 9.4: Consultar trilhas de auditoria

**FRs relacionados:** FR86, FR90.

As a administrador autorizado,
I want consultar trilhas de auditoria,
So that eu possa investigar operações e acessos sensíveis.

**Acceptance Criteria:**

**Given** que uma operação sensível foi executada  
**When** o administrador consulta a trilha  
**Then** visualiza usuário, tenant, contexto, horário, ação e resultado permitido  
**And** não consegue alterar o registro de auditoria.

**Given** que o usuário não possui permissão de auditoria  
**When** tenta consultar a trilha  
**Then** o backend bloqueia o acesso.

### Story 9.5: Registrar incidentes e acessos indevidos

**FRs relacionados:** FR89.

As a administrador de segurança,
I want registrar e acompanhar incidentes de segurança,
So that acessos indevidos e falhas tenham tratamento rastreável.

**Acceptance Criteria:**

**Given** que um incidente foi identificado  
**When** o responsável registra o evento  
**Then** o sistema armazena contexto, severidade, tenant afetado e estado  
**And** evita registrar dados sensíveis sem necessidade.

**Given** que uma tentativa de acesso indevido é detectada  
**When** o evento é processado  
**Then** o sistema registra a ocorrência conforme a política  
**And** pode alertar os responsáveis autorizados.

### Story 9.6: Gerenciar aprovação de operações de privacidade

**FRs relacionados:** FR85.

As a responsável autorizado por privacidade,
I want aprovar ou rejeitar operações sensíveis,
So that o tratamento de dados siga uma governança verificável.

**Acceptance Criteria:**

**Given** que existe uma operação aguardando aprovação  
**When** o responsável revisa finalidade, base legal e escopo  
**Then** pode aprovar ou rejeitar com justificativa  
**And** o sistema registra a decisão.

**Given** que uma operação foi rejeitada  
**When** o solicitante consulta o estado  
**Then** visualiza a decisão permitida e o motivo informado  
**And** a operação não é executada.

## Epic 10: Operar o CRM comercial interno

**FRs:** FR91–FR97, FR109–FR110. **Estado:** planejado; o kanban demonstrativo atual usa carteira, não um domínio comercial persistido. **Dependência:** identidade interna, capacidades aprovadas e isolamento dos Epics 1/9.

### Story 10.1: Cadastrar leads, contatos e empresas prospectadas

Como usuário comercial autorizado, quero organizar prospectos e seus contatos sem criar um tenant de cliente.

**Aceite:** ao salvar dados válidos, registrar origem e responsável, vincular contatos e manter histórico; sinalizar possíveis duplicidades para revisão sem mesclar automaticamente. Usuário cliente ou interno sem capacidade recebe bloqueio no servidor. Lista permite busca, filtros e paginação; erros preservam o preenchimento. **FRs:** FR91, FR109–FR110.

### Story 10.2: Configurar funis e negociar oportunidades

Como gestor comercial autorizado, quero funis com etapas configuráveis e oportunidades rastreáveis.

**Aceite:** criar/ordenar etapas preserva o histórico; alterar oportunidade registra responsável, etapa anterior/nova e horário. Negócio possui valor/moeda informados, previsão e vínculo a prospecto; encerramento registra ganho/perda e motivo aplicável. Etapa removida em uso exige mapeamento confirmado. Controles de carteira e organização se aplicam à API. **FRs:** FR92–FR93, FR109–FR110.

### Story 10.3: Registrar propostas e próximos contatos

Como comercial autorizado, quero registrar propostas, interações e atividades de acompanhamento.

**Aceite:** versões anteriores de proposta permanecem consultáveis; atividade possui responsável, prazo, contexto e conclusão. Agenda exibe somente registros permitidos. Anexo exige validação de tipo/tamanho e acesso autorizado. Salvar proposta não envia mensagem externa automaticamente. **FRs:** FR94–FR95, FR106, FR110.

### Story 10.4: Converter negócio e acompanhar resultados comerciais

Como usuário autorizado, quero converter um ganho em cliente e acompanhar o funil.

**Aceite:** prévia mostra cliente/contrato/onboarding a criar ou reutilizar; confirmação repetida mantém o mesmo vínculo, sem duplicar tenant. Falha preserva consistência e permite nova tentativa. Painéis mostram contagens e valores por período, responsável e funil, com regra de contagem/moeda e estado sem dados. **FRs:** FR96–FR98, FR97, FR110.

## Epic 11: Gerir clientes, contratos e trabalho interno

**FRs:** FR98–FR103, FR106, FR109–FR110. **Estado:** planejado; há demonstrações parciais de carteira/equipes/ações. **Dependências:** fundação segura; 10.4 para conversão automática, mantendo cadastro manual permitido.

### Story 11.1: Manter clientes e contratos cadastrais

Como gestor interno, quero consultar serviços, contratos, documentos e histórico por cliente.

**Aceite:** criação/edição valida dados obrigatórios, registra datas/estados e histórico; vínculo ao tenant exige autorização explícita. Contrato cadastral não pressupõe cobrança ou assinatura eletrônica. Consulta do cliente externo não expõe informações comerciais internas. **FRs:** FR98, FR109–FR110.

### Story 11.2: Planejar projetos e entregas

Como gestor autorizado, quero projetos por cliente/contrato com marcos e responsáveis.

**Aceite:** registrar etapas, marcos, entregas e prazos; validar vínculo autorizado e responsáveis ativos. Alterações mantêm histórico e rejeitam atualização concorrente sem sobrescrever silenciosamente. Projetos podem existir sem diagnóstico, preparando vínculo posterior. **FRs:** FR99, FR110.

### Story 11.3: Executar tarefas em lista, Kanban e calendário

Como integrante da equipe, quero atualizar tarefas, subtarefas e checklists em qualquer visualização.

**Aceite:** as três visões compartilham identidade, filtros e estado; mudança de status/prazo registra ator e horário. Tarefas exibem responsáveis, prioridade e prazo; erro reverte atualização otimista e preserva edição. Mover no Kanban possui alternativa por teclado/toque. Conclusão não altera scores automaticamente. **FRs:** FR100–FR101, FR106, FR110.

### Story 11.4: Acompanhar evidências, equipes e capacidade

Como gestor, quero evidências e visão de entregas por equipe/consultor.

**Aceite:** comentários/anexos têm autor e histórico; conteúdo começa interno e compartilhamento exige capacidade explícita. Visão de carga distingue capacidade informada de dado ausente, filtra equipe/carteira e mostra atrasos sem inventar horas ou pesos. Revogação de atribuição bloqueia novos acessos. **FRs:** FR102–FR103, FR109–FR110.

## Epic 12: Conectar operação à inteligência ICF

**FRs:** FR104, FR109–FR110; reutiliza FR17–FR28, FR41–FR58. **Estado:** planejado. **Dependências:** 11.2–11.4 e capacidades correspondentes dos Epics 3–5.

### Story 12.1: Vincular execução a diagnóstico, dimensões e planos

Como consultor autorizado, quero associar entregas à prioridade do cliente.

**Aceite:** selecionar somente diagnósticos, dimensões, metas e planos autorizados; preservar versão e escopo do vínculo. Conteúdo interno não fica visível ao cliente por simples associação. Remover vínculo mantém trilha. **FRs:** FR104, FR109–FR110.

### Story 12.2: Acompanhar evidências e resultados associados

Como gestor, quero observar execução e indicadores no mesmo contexto.

**Aceite:** painel mostra período, origem e limitações; distingue tarefa concluída de evolução de indicador e de maturidade/XP. Ausência de dados aparece explicitamente; não atribuir causalidade automática nem inventar fórmulas. **FRs:** FR104, FR28, FR33, FR56.

## Epic 13: Automatizar e migrar a operação com controle

**FRs:** FR105, FR107–FR110. **Estado:** planejado. **Dependências:** fluxos manuais de CRM/Work utilizáveis; modelos de contas externas e mapeamentos aprovados antes de conectores reais.

### Story 13.1: Reutilizar modelos e recorrências

Como gestor autorizado, quero criar projetos/tarefas a partir de modelos versionados.

**Aceite:** prévia lista itens e responsáveis antes de materializar; instâncias mantêm versão de origem. Recorrência registra fuso e datas; repetição do processamento não duplica ocorrência. Pausar regra evita ocorrências futuras sem apagar histórico. **FRs:** FR105, FR110.

### Story 13.2: Executar automações aprovadas

Como administrador interno, quero gatilhos e ações limitados às capacidades concedidas.

**Aceite:** regra tem evento, condições, ações permitidas, aprovação e estado; execução registra resultado/correlação e falhas. Repetir evento não duplica efeitos e ciclos são interrompidos. Desativação impede futuras execuções. Mensagens externas exigem provedor e autorização específicos. **FRs:** FR107, FR109–FR110.

### Story 13.3: Importar e reconciliar Kommo/ClickUp

Como administrador autorizado, quero migrar registros com prévia e rastreabilidade.

**Aceite:** upload/conector aprovado gera lote com mapeamento de campos, etapas e responsáveis; prévia mostra válidos, rejeitados e duplicidades. Confirmação preserva referências externas e reprocessamento é idempotente. Reconciliação compara totais por entidade; reversão explica dependências e não remove alterações posteriores silenciosamente. **FRs:** FR108, FR109–FR110.

### Story 13.4: Concluir transição operacional

Como gestor iLimit, quero validar a operação antes de retirar ferramentas anteriores.

**Aceite:** registrar fonte de verdade por entidade, aceite da equipe e prova de retorno; validação inclui clientes/contatos, oportunidades, tarefas, responsáveis, documentos e histórico definidos no lote. Falhas mantêm ferramenta de origem disponível. Nenhum desligamento ocorre automaticamente. **FRs:** FR108, FR110.

## Final Validation

**Validade:** a validação abaixo refere-se ao escopo anterior de FR1–FR90. A ampliação de 2026-12-13 exige revisão de prontidão dos Epics 10–13; não considerar as novas histórias implementadas ou integralmente validadas por este relatório histórico.

### Requirements Coverage

- 90 de 90 requisitos funcionais estão inventariados e mapeados para épicos e histórias.
- 46 requisitos não funcionais estão inventariados e considerados nas histórias, critérios de aceite ou requisitos adicionais.
- Não há placeholders pendentes.

### Story Readiness

- 47 histórias foram criadas.
- Todas possuem usuário, capacidade, benefício e critérios de aceite testáveis.
- Cada história possui referência aos requisitos funcionais relacionados, exceto a história inicial de workspace, que cobre requisitos arquiteturais e NFRs.
- Histórias foram dimensionadas para implementação incremental por um agente de desenvolvimento.
- Nenhuma história depende de uma história futura dentro do próprio épico.

### Architecture Compliance

- A primeira história inicializa o workspace conforme a arquitetura aprovada.
- Não há história para criar todas as entidades antecipadamente; persistência deve ser criada somente quando necessária à história.
- Multi-tenancy, autorização server-side, menor privilégio, auditoria e isolamento aparecem nos critérios aplicáveis.
- O frontend permanece preparado para dados simulados e o backend real deve iniciar somente com testes de isolamento.
- Não foram inventadas fórmulas, pesos, scores ou regras metodológicas.

### Delivery Readiness

**Status:** READY FOR DEVELOPMENT

**Próximo foco:** iniciar pela Story 1.1, validando o workspace, Docker, contratos, build, lint e testes mínimos antes de avançar para autenticação e tenant.

