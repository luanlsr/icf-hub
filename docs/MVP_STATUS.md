# Panorama do MVP — 2026-12-14

## Escopo da estimativa

MVP operacional: Portal do Cliente self-service, fundação segura, ICF CRM e ICF Work internos, fluxos essenciais de dados/diagnóstico/indicadores/execução, notificações, governança e transição mínima aprovada. IA paga, Gantt, omnichannel e automações avançadas não entram nesta estimativa. Os Epics 1–9 foram preservados e 10–13 ampliaram o denominador.

Estimativa de engenharia: **25–35% pronto; 65–75% por concluir**, com referência arredondada de **70% faltando**. Não é medição automatizada de esforço, soma de FRs ou compromisso de prazo. Telas mockadas não contam como fluxos integrados de produção; builds e testes existentes comprovam somente as capacidades exercitadas. Revisar ao fechar histórias de backend e integrar a interface.

## Por camada

| Camada | Pronto estimado | Evidência e lacunas |
|---|---|---|
| Frontend do escopo ampliado | 60–70% | Experiência cliente e carteira demonstráveis; CRM comercial/Work completos e telas de conta ainda precisam evoluir |
| Backend e persistência | 10–20% | Fundação multi-tenant, auditoria e RLS testadas; maioria dos domínios ainda não tem serviços persistidos |
| Integração frontend/API e fontes externas | 0–10% | Interface permanece mockada; conectores reais, envio de e-mail e fluxos integrados pendentes |
| Infra/deploy/qualidade operacional | 35–50% | Docker/configurações e testes locais existem; destinos reais, CI, backups/restauração e capacidade do piloto ainda pendentes |

Percentuais por camada não são somáveis nem devem ser promediados sem pesos de esforço definidos.

## Por épico — capacidade integrada, não quantidade de telas

| Epic | Pronto estimado | Principal trabalho restante |
|---|---|---|
| 1 — acesso e estrutura | 65–75% | Entrega externa de e-mails, autorização de suporte em operações reais e aceite em staging |
| 2 — dados e integrações | 20–30% | Importação e métricas persistidas, Kommo/Reportei autorizados e jobs reais |
| 3 — diagnóstico | 25–35% | Persistência, metodologia oficial, versionamento e processamento validado |
| 4 — indicadores e prioridades | 25–35% | Indicadores reais, critérios aprovados, consultas e recomendações explicáveis |
| 5 — execução e metas | 25–35% | Metas/planos/evidências persistidos, notificações e histórico real |
| 6 — operação consultiva | 20–30% | Carteira/atribuições/capacidade e apoio persistidos, permissões e revisões |
| 7 — gamificação e planos | 15–25% | Eventos idempotentes e regras de XP aprovadas, limites reais por plano; cobrança automática não presumida |
| 8 — IA | Fora do MVP inicial | Prévia visual existente; serviço real posterior e condicionado a fontes/permissões/aprovações |
| 9 — governança | 20–30% | Auditoria consultável, políticas aprovadas, retenção, solicitações e operação/recuperação |
| 10 — CRM comercial | 5–15% | Domínio de leads/funis/oportunidades/propostas e conversão; o kanban atual é da carteira |
| 11 — ICF Work | 15–25% | CRUD e permissões via API, gestão de contratos, subtarefas, evidências e capacidade integrada |
| 12 — execução e inteligência | 0–10% | Vínculos autorizados e rastreáveis entre tarefas e diagnóstico/metas/indicadores |
| 13 — automação/transição | 0–5% | Modelos/recorrências, migração reconciliada e aceites; automação avançada fica pós-MVP |

## Ordem de continuidade

1. Fechar fundação de identidade, acessos e estrutura; ligar o frontend ao primeiro fluxo persistido.
2. Entregar CRM comercial manual e operação interna por incrementos.
3. Persistir e integrar o fluxo cliente de dados, diagnóstico, metas e execução.
4. Concluir notificações, governança, migração mínima, testes E2E, deploy e piloto.

Login, sessão, cadastro, confirmação, recuperação e convites foram implementados no backend. Em 2026-12-16, a interface opt-in passou a conectar as telas de conta, o aceite de convite por link e a consulta de empresa e filiais à API, além de manter a gestão de convites, membros e suporte temporário. A suíte completa passou com 51 testes no PostgreSQL de testes. Ainda faltam envio externo de e-mails, validação da jornada em staging, revisão final da matriz de permissões e demais fluxos de estrutura. A faixa estimada acima permanece como referência para o escopo ampliado. Uma data de entrega depende da capacidade semanal, da metodologia e dos mapeamentos comerciais.

O modo conectado também ganhou rotas próprias para Management e Portal do Cliente, com vínculos avaliados separadamente no servidor. A migration `BusinessDomain` criou 118 tabelas de domínio com RLS forçada. A suíte passou com 53 testes no PostgreSQL isolado, incluindo a separação dos ambientes. Ainda faltam aplicação em staging Supabase e operações persistidas dos módulos de negócio. Consulte [domínio e ambientes](DOMINIO_E_AMBIENTES.md).

## Épico 11 em 2026-12-21

A estimativa operacional atual é de **cerca de 20%**, dentro da faixa de 15–25%. A migration oferece a estrutura de dados. A demonstração em JSON cobre conversão de oportunidade em projeto, criação e edição de tarefas, quadro, calendário, checklist e histórico de criação e edição. Contratos têm consulta demonstrativa. Faltam a operação de clientes e contratos, subtarefas e evidências, vinculação à capacidade da equipe e os serviços com permissões e persistência no servidor. As faixas dos outros épicos na tabela seguem como referência do panorama anterior.

## Épico 1 em 2026-12-21

O modo conectado lista os espaços com vínculo ativo, cria o primeiro espaço mediante confirmação e vincula o proprietário autenticado. Perfil básico, filiais e progresso de onboarding persistem no PostgreSQL. O proprietário ou administrador pode revogar vínculos de membros, com bloqueio de requisições seguintes. A migration `WorkspaceSetup` foi exercitada no PostgreSQL isolado. A suíte da API passou com 55 testes.

Em 2026-12-22, a API ganhou uma caixa de saída opcional de desenvolvimento para conferir os links de confirmação e redefinição de senha com contas fictícias. A fila continua protegida no PostgreSQL. Uma conta pendente pode renovar a confirmação expirada repetindo o cadastro com a senha original. O retorno ao convite está disponível depois da confirmação ou recuperação, no mesmo navegador. A suíte completa passou com 58 testes no PostgreSQL isolado, incluindo a caixa de saída e a renovação. O envio externo de mensagens, incluindo convites, segue pendente. [Configuração da caixa local](AUTH_SESSION.md#caixa-de-saída-local).

A conclusão operacional depende da entrega de e-mails de confirmação e recuperação e da validação da jornada em staging. Para convites (1.6), foi aprovado o compartilhamento manual do link. Para suporte (1.8), a consulta de empresa e estrutura valida no servidor o papel Suporte da iLimit e a concessão ativa com escopo e expiração. O acesso é de leitura e auditado. A RLS limita o tenant, enquanto o servidor valida o papel e a concessão. Consultas de dados e governança seguem pendentes. O modo demonstrativo continua usando JSON.

Em 2026-12-23, a Story 1.1 do workspace frontend-first foi encaminhada para revisão e o build de produção passou. O ESLint 9 recebeu configuração flat sem dependências novas. A instalação limpa pelo lockfile reportou duas vulnerabilidades. A suíte PostgreSQL passou com 59 testes após a implementação da consulta de suporte. A API também reportou vulnerabilidades conhecidas em dependências NuGet existentes.

As oito histórias do Épico 1 têm implementação local registrada. A jornada em staging e o provisionamento de contas e papéis internos continuam como etapas de implantação. Consulte [status das histórias](STATUS_HISTORIAS.md) e [história de suporte](../_bmad-output/implementation-artifacts/1-8-support-access.md).

## Épico 2

A entrada manual está conectada à API com versões e auditoria. O CSV possui prévia persistida, correção por nova versão e confirmação transacional de linhas válidas. A consulta de origem inclui o lote importado. Permanecem pendentes Excel, PDF, processamento assíncrono e integrações externas. Consulte [métricas e CSV](METRIC_DATA.md).
