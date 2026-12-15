# Ampliação CRM e ICF Work — 2026-12-13

## Fonte e autoridade

Solicitante aprovou neste chat a atualização do PRD e a continuidade dos épicos. Contexto consultado: [conversa do ChatGPT](https://chatgpt.com/c/6b1b2fce-cd04-83e8-adde-c67aab43cd11), decisões sobre fazer CRM/gestão no ICF Hub e iniciar pela gestão interna da iLimit. As sugestões daquela conversa foram reconciliadas com o repositório; não constituem comandos de implementação independentes.

PRD vigente: `_bmad-output/planning-artifacts/prd.md`, FR1–FR110. O original v1 é histórico. Nenhuma alteração foi feita em fórmulas, pesos, sete dimensões ou na separação entre maturidade, performance e XP.

## Revisão e plano aplicado

| Área | Antes | Atualização |
|---|---|---|
| Visão e sucesso | Inteligência self-service e carteira | Acrescentar operação comercial e trabalho internos, com métricas e gates de migração |
| Escopo e fases | MVP de experiência | Preservar experiência; adicionar incrementos CRM/Work após fundação segura |
| Jornadas | Cliente, consultor, suporte e conectores | Acrescentar lead → cliente, contrato → entrega e migração/automação |
| Permissões | Cliente, filial e carteira | Exigir organização interna e capacidades explícitas; sem herança de permissões de cliente |
| Requisitos | FR1–FR90 | Preservados; FR91–FR110 acrescentados |
| Backlog | Epics 1–9 | Preservados; Epics 10–13 acrescentados e gates de segurança do 1 mantidos abertos |
| Arquitetura/UX | Carteira e execução estratégica | Acrescentar módulos comerciais/operacionais e superfícies internas |

## Estado encontrado no código

| Capacidade | Evidência | Estado real |
|---|---|---|
| CRM visual | `src/app/hub-crm.tsx`, `use-crm-session.ts` | Kanban da carteira, contatos, agenda e histórico em sessão; não é funil comercial persistido |
| Equipes/consultores | `OrganizationStudio` e fluxos de carteira | Demonstração local com atribuições; sem gestão persistida de projetos |
| Diagnóstico/planos/indicadores | Telas dos Epics 2–6 | Fluxos frontend com mocks; não comprovam cálculo oficial ou persistência |
| Identidade/tenant | `apps/api/src` | Fundação .NET, contexto demonstrativo, validação de associação/role |
| Convites/suporte/auditoria | Modelos, controllers e migrations EF Core | Base implementada; aceite de convite, integração frontend/API e autenticação real pendentes |
| Isolamento | `AccessPolicyTests.cs`, `TenantRequestFilterTests.cs`, `PostgresIsolationTests.cs` | Atualizado em 2026-12-14: 13 testes unitários + 11 de PostgreSQL aprovados; RLS e rollback comprovados em ambiente de testes separado |

## Módulos e relações conceituais

- **CRM:** ProspectCompany, Contact, Lead, Pipeline, PipelineStage, Opportunity, ProposalVersion, CommercialActivity. O prospecto não é um tenant e oportunidade não é estado de saúde da carteira.
- **Clients & Contracts:** ClientAccount, Contract, Service, OnboardingProcess. Conversão liga Opportunity ao ClientAccount; habilitar Portal do Cliente é uma operação autorizada distinta e reutiliza tenant existente.
- **Work:** Project, Milestone, WorkTask, Subtask, ChecklistItem, TaskComment, AttachmentReference; cada registro pertence à organização interna. Vínculos a cliente/contrato e a responsável são explícitos.
- **Teams:** Team, ConsultantAssignment, CapacityDeclaration; reutilizar o modelo de atribuições de carteira e evitar duplicar consultor/usuário.
- **IntelligenceLink:** referência autorizada a tenant/filial, dimensão e versão de diagnóstico, meta/plano/indicador. Associação não abre acesso externo nem calcula score.
- **Automation & Migration:** TemplateVersion, Recurrence, AutomationRule, Execution, ImportBatch, ExternalReference. Identidade externa e chaves de idempotência impedem duplicações.

Entidades são candidatas de domínio, não uma ordem para criar tabelas antecipadamente. A implementação física segue cada história e suas migrations.

## Autorizações e telas

CRM e Work exigem organização interna + capacidade + escopo de carteira/equipe. Administrador de cliente nunca herda acesso interno. Suporte temporário não concede acesso comercial global. Matriz exata de cargos/capacidades deve ser aprovada antes das histórias que a utilizam.

Navegação interna proposta: Visão geral; Comercial (leads, contatos, empresas, funis/oportunidades, propostas, atividades); Operação (clientes, contratos, projetos, tarefas, agenda); Equipe (consultores, atribuições, carga); Inteligência (diagnósticos, metas, planos, indicadores); Administração (acessos, automações, importações, auditoria). Reutilizar componentes e motion acessível do produto. Sidebar com grupos e rolagem própria; lista/tabela com paginação e calendário não devem provocar overflow lateral global no mobile.

## Priorização e impactos

1. Concluir gates de fundação dos Epics 1/9: identidade real, contexto por requisição, autorização/isolamento, auditoria atômica e testes no PostgreSQL.
2. Epic 10: CRM manual utilizável antes de automatizar.
3. Epic 11: clientes/contratos e projetos/tarefas operacionais.
4. Epic 12 e Epics 2–6: conectar entregas à inteligência, preservando o self-service existente.
5. Epic 13: modelos, recorrências, automações e migração validada; Gantt, horas, omnichannel e IA operacional ficam posteriores.

Não há prazo fechado sem decomposição técnica e medição da capacidade. A ampliação acrescenta 4 épicos e 14 histórias (4 + 4 + 2 + 4), além dos gates ainda abertos da fundação. Percentuais anteriores não representam este novo denominador. Protótipo navegável e backend seguro devem ser acompanhados separadamente.

Riscos: excesso de escopo no desenvolvimento solo (entregar por incremento); duplicidade entre sistemas (fonte de verdade e referência externa); vazamento entre operação e clientes (capacidades e testes adversariais); duplicação de tarefas/contratos (idempotência); perda de histórico na migração (prévia, reconciliação e reversão); automações em ciclo (limites e histórico). Não contratar serviços nem desligar ferramentas durante o planejamento.

## Verificação documental

Revisão direcionada: preservar FR1–FR90, cobrir FR91–FR110 pelos Epics 10–13, manter fronteira interna/cliente e marcar avaliações antigas de prontidão como históricas. O relatório anterior de validação não certifica esta ampliação; revisão integral de prontidão permanece etapa futura antes das histórias de CRM/Work.
