# PRD --- ICF Intelligence

**Versão:** 1.0 \| **Data:** 02/12/2026 \| **Status:** Documento-base
para MVP e continuidade no Codex

## 1. Objetivo e regras de leitura

Este documento consolida a visão de produto, decisões de negócio,
requisitos, arquitetura recomendada, processos e plano de execução do
ICF Intelligence. Será a fonte central de referência para sócios,
produto, design, engenharia e Codex.

Os itens estão classificados implicitamente em: - **Decisão:** escolha
já estabelecida na conversa. - **Recomendação:** proposta que precisa de
validação dos sócios. - **Pendente:** questão ainda não respondida; não
deve ser presumida pelo Codex.

O produto deve ser desenvolvido incrementalmente. Este PRD não autoriza
implementar todos os módulos de uma só vez.

## 2. Resumo executivo

O ICF Intelligence será uma plataforma SaaS multi-tenant e
multissegmento de inteligência e evolução empresarial. Conectará fontes
de dados já utilizadas pelas empresas, organizará indicadores, avaliará
a gestão por sete dimensões, identificará gargalos e transformará
diagnósticos em prioridades, metas e planos de ação acompanháveis.

Terá dois ambientes no mesmo produto: 1. **ICF Management:** gestão
interna da consultoria, carteira, clientes, consultores, gestores,
onboarding, saúde da carteira, entregas, contratos e performance. 2.
**ICF Client:** ambiente de cada empresa cliente, com visão executiva,
sete dimensões, diagnósticos, indicadores, metas, planos de ação,
gamificação e ICF Coach.

O posicionamento escolhido é **central de inteligência que integra
sistemas existentes**, não substituto imediato de CRM, ERP ou
plataformas de marketing. Reportei e Kommo são integrações prioritárias.
A arquitetura deve permitir conectores adicionais.

O diferencial é fechar o ciclo: **Conectar → Entender → Diagnosticar →
Priorizar → Executar → Medir → Evoluir.**

## 3. Decisões de produto já tomadas

  -----------------------------------------------------------------------
  Tema                                Decisão
  ----------------------------------- -----------------------------------
  Modelo                              Central de inteligência integrada a
                                      sistemas existentes

  Estrutura                           Um produto, dois ambientes: ICF
                                      Management e ICF Client

  Arquitetura                         SaaS multi-tenant

  Mercado                             Multissegmento desde a primeira
                                      versão

  Dimensões                           Posicionamento, Marketing, Tráfego,
                                      Comercial, Operação, Dados e
                                      Inteligência

  Visual                              Premium, com alternância entre tema
                                      claro e escuro

  Referência visual                   Dashboards enviados: navy/azul
                                      profundo, cards, gráficos, acentos
                                      âmbar/laranja e status semafóricos

  Integrações prioritárias            Reportei e Kommo

  Integração técnica                  API/webhooks para ingestão
                                      persistente; MCP como camada
                                      complementar para ferramentas de IA

  Gamificação                         Inspirada no Duolingo, adaptada à
                                      gestão empresarial

  Metodologia                         Núcleo universal com configurações
                                      por segmento

  Estratégia                          Começar como central de
                                      inteligência, mantendo
                                      extensibilidade futura
  -----------------------------------------------------------------------

### Recomendações técnicas ainda sujeitas a aprovação

-   Monólito modular no MVP, sem microserviços prematuros.
-   React/Next.js + TypeScript no frontend; NestJS + TypeScript no
    backend.
-   PostgreSQL; Redis e filas para jobs; storage compatível com S3.
-   Isolamento de tenant por autorização no backend e Row Level Security
    (RLS).
-   Separar maturidade ICF, performance empresarial e XP.
-   Incluir gamificação básica no MVP; deixar ranking avançado e
    benefícios externos para depois.
-   Usar dados manuais/CSV como fallback quando uma integração não
    estiver disponível.
-   Diagnósticos e recomendações devem ser explicáveis e não afirmar
    causalidade sem evidências.

## 4. Problema, oportunidade e proposta de valor

### Problemas

-   Dados distribuídos entre CRM, anúncios, relatórios, planilhas e ERP.
-   Falta de visão integrada de aquisição, vendas e operação.
-   Indicadores sem contexto, fórmula, origem ou responsável.
-   Dificuldade para identificar o gargalo prioritário.
-   Planos de ação sem acompanhamento.
-   Consultoria dependente de consolidação manual.
-   Falta de visão antecipada sobre clientes em risco.

### Proposta de valor

-   **Cliente:** entender a saúde do negócio, visualizar gargalos, saber
    o que fazer primeiro e acompanhar a evolução com evidências.
-   **ICF:** gerir a carteira, acompanhar consultores, padronizar
    diagnósticos, identificar riscos e oportunidades e reduzir trabalho
    manual.

### Não objetivos do MVP

-   Substituir CRM, ERP, financeiro ou plataformas de anúncios.
-   Criar um construtor completo de automações.
-   Construir data warehouse complexo.
-   Criar benchmark público identificável entre empresas.
-   Marketplace de recompensas.
-   IA autônoma com ações externas irreversíveis.
-   Aplicativo mobile nativo antes de validar a experiência web
    responsiva.
-   Dezenas de integrações antes de validar Reportei e Kommo.

## 5. Personas, papéis e permissões

### Internos do ICF

-   **Superadmin:** administração global, tenants, configurações,
    auditoria e suporte.
-   **Diretor:** visão consolidada, carteira, equipe, contratos,
    resultados e performance.
-   **Gestor ICF:** carteira/equipe sob sua responsabilidade,
    distribuição de clientes, saúde, entregas e alertas.
-   **Consultor ICF:** clientes atribuídos, diagnósticos, reuniões,
    recomendações e planos de ação.
-   **Especialista por dimensão (futuro):** acesso restrito às dimensões
    autorizadas.

### Empresa cliente

-   **Proprietário/admin:** visão ampla da empresa e unidades, usuários,
    integrações, metas e planos.
-   **Gestor cliente:** setores, equipes, metas e indicadores
    autorizados.
-   **Colaborador:** missões e tarefas atribuídas, evidências e jornada
    individual.

### Regras obrigatórias

-   Consultor acessa somente clientes atribuídos ou explicitamente
    autorizados.
-   Tenant cliente não acessa dados de outro tenant.
-   Proprietário administra usuários da própria empresa.
-   Superadmin tem acesso privilegiado auditável.
-   Acesso de suporte deve ser temporário, justificado e registrado.
-   Permissões são verificadas no backend; ocultar um botão no frontend
    não é controle de segurança.
-   Separar dados da organização ICF dos dados pertencentes a tenants
    clientes.

## 6. Arquitetura de informação

### ICF Management

1.  Visão executiva ICF
2.  Carteira de clientes
3.  Saúde da carteira
4.  Clientes / visão 360°
5.  Gestores e consultores
6.  Onboarding
7.  Diagnósticos
8.  Planos de ação e entregas
9.  Metas e performance
10. Alertas e oportunidades
11. Reuniões e agenda
12. Contratos/relacionamento (mínimo ou fase posterior)
13. Integrações
14. Relatórios
15. Administração e auditoria

### ICF Client

1.  Visão executiva
2.  Diagnóstico ICF
3.  Posicionamento
4.  Marketing
5.  Tráfego
6.  Comercial
7.  Operação
8.  Dados
9.  Inteligência
10. Metas e projeções
11. Planos de ação
12. Jornada de evolução
13. Missões e conquistas
14. ICF Coach
15. Integrações
16. Usuários e configurações

A navegação é contextual ao papel. Nem todo perfil verá todos os
módulos.

## 7. As sete dimensões

Cada dimensão deve possuir objetivo, perguntas de diagnóstico,
indicadores, fontes, critérios de maturidade, alertas, recomendações,
metas, planos de ação, histórico e responsáveis. Pesos e critérios
finais ainda precisam ser validados pelos sócios e especialistas.

### 7.1 Posicionamento

Mercado, segmento, ICP, personas, proposta de valor, diferenciais,
concorrentes, preço, coerência entre oferta e comunicação. Evidências:
documentos, pesquisas, catálogo, análise de concorrentes e materiais
comerciais.

### 7.2 Marketing

Planejamento, calendário editorial, conteúdo, canais, campanhas,
orçamento, consistência, geração de demanda, relacionamento, retenção e
mensuração.

### 7.3 Tráfego

Investimento, impressões, alcance, frequência, CPM, cliques, CTR, CPC,
leads, CPL, conversões, ROAS e CAC atribuído quando houver dados
suficientes. Fontes prioritárias: Reportei e, futuramente, plataformas
diretamente.

### 7.4 Comercial

Origem e qualificação de leads, MQL/SQL quando aplicável, funis, etapas,
velocidade de atendimento, follow-up, reuniões, conversão por etapa,
vendas ganhas/perdidas, ticket médio, ciclo, motivos de perda e
desempenho por responsável. Fonte prioritária: Kommo, sem limitar outros
CRMs.

### 7.5 Operação

Processos, papéis, capacidade, produtividade, prazos, SLAs, qualidade,
retrabalho, tarefas, dependência de pessoas-chave, atendimento e
pós-venda. No MVP aceitar diagnóstico qualitativo e dados manuais.

### 7.6 Dados

Indicadores definidos, fontes, qualidade, completude, atualização,
consistência, responsáveis, histórico, governança e rastreabilidade.

### 7.7 Inteligência

Rotina de análise, reuniões de performance, metas, previsões,
identificação de gargalos, priorização, experimentação, acompanhamento
de planos e decisões baseadas em evidências.

## 8. Diagnóstico e maturidade ICF

### Fluxo

1.  Criar/selecionar empresa, segmento e unidades.
2.  Definir responsável.
3.  Coletar respostas qualitativas.
4.  Conectar/importar dados disponíveis.
5.  Registrar evidências e fontes.
6.  Calcular score por dimensão conforme versão da metodologia.
7.  Sinalizar dados ausentes e confiança insuficiente.
8.  Gerar relatório.
9.  Permitir revisão do consultor.
10. Apresentar ao cliente.
11. Criar plano priorizado.
12. Agendar reavaliação.

### Regras

-   Escala visual 0--100 pode ser usada, mas fórmula, pesos, perguntas e
    faixas dependem de aprovação.
-   Registrar versão da metodologia, data de referência, evidências,
    confiança e justificativa.
-   Não produzir precisão falsa quando faltarem dados.
-   Exibir "dados insuficientes" quando necessário.
-   Manter separados: maturidade ICF (práticas/capacidades), performance
    empresarial (resultados) e XP (engajamento/execução).

### Relatório

Resumo executivo, score geral e por dimensão, critérios, pontos fortes,
lacunas, dados ausentes, riscos, oportunidades, evidências,
recomendações, plano de ação e comparação histórica.

## 9. Visão executiva do cliente

Deve responder: como está a empresa, onde está o gargalo, o que mudou,
qual a prioridade e o que fazer agora.

Componentes: - maturidade ICF e saúde geral; - evolução no período; -
resumo das sete dimensões; - KPIs relevantes ao segmento; - alertas; -
metas e projeções; - progresso dos planos; - últimas conquistas; -
recomendação principal.

Filtros: período, unidade, dimensão, canal e responsável conforme
permissão. Evitar excesso de cards; detalhamento fica nas dimensões.
Exibir origem, período e última atualização dos dados.

## 10. ICF Management --- operação da consultoria

### Dashboard executivo

Indicadores propostos: - clientes ativos, novos, em onboarding e
encerrados; - MRR, receita contratada e ticket médio, se houver fonte
confiável; - churn e inadimplência, se aplicável; - saúde da carteira e
clientes sem dados; - evolução média; - diagnósticos pendentes; - planos
atrasados; - carga/capacidade dos consultores; - pipeline comercial do
ICF, se houver fonte.

### Saúde da carteira

Categorias iniciais: Excelente, Bom, Atenção, Risco, Onboarding e Sem
dados. Regras configuráveis e transparentes. Saúde da carteira não é o
mesmo que maturidade: uma empresa madura pode estar com resultado em
queda e uma empresa imatura pode estar financeiramente saudável.

Filtros: consultor, gestor, segmento, unidade, saúde, dimensão e última
atualização.

### Visão 360° do cliente

Cadastro, segmento, unidades, contrato/status, responsável ICF,
usuários, saúde, maturidade, evolução, integrações, dimensões,
diagnósticos, planos, XP, reuniões/notas, alertas e histórico.

### Gestão de consultores

Atribuições, carga de carteira, tarefas, reuniões, diagnósticos,
evolução, clientes em risco, planos acompanhados e SLAs. Comparações
devem considerar complexidade e tamanho das carteiras.

### Onboarding

Cliente criado → responsável designado → convite → cadastro de
segmento/unidades → diagnóstico inicial → integrações → validação de
dados → reunião → plano inicial → onboarding concluído.

## 11. Central de integrações: Reportei e Kommo

### Princípios

-   Conexão pertence a tenant e, quando aplicável, unidade.
-   Credenciais nunca aparecem no frontend; tokens criptografados em
    repouso.
-   Registrar escopos, titularidade, validade, última sincronização e
    estado.
-   Tratar rate limits, paginação, falhas, retries e renovação.
-   Sincronização idempotente.
-   Preservar origem, timestamps e períodos.
-   Exibir status, última execução, erros e dados recebidos.
-   Permitir sincronização manual autorizada e reprocessamento.
-   Não assumir equivalência entre conceitos dos fornecedores.

### Reportei

Prioridade: projetos, empresas, integrações, métricas de
campanhas/canais, relatórios e períodos. Antes de implementar, validar
documentação atual, autenticação, escopos, limites, estrutura de
projetos, permissões de clientes, webhooks e termos.

Modelos a suportar: conta central ICF com projetos por cliente; ou conta
individual do cliente, quando permitido. A decisão operacional está
pendente.

### Kommo

Prioridade: leads, contatos, empresas, pipelines, etapas, responsáveis,
tarefas, mudanças de status, ganhos/perdas e timestamps. Validar OAuth,
escopos, endpoints, paginação, webhooks, limites, renovação de tokens e
restrições por plano.

Modelos: conta central ICF, contas individuais de clientes ou ambos.
Decisão pendente.

### API, webhooks, jobs e MCP

-   API REST: ingestão estruturada primária.
-   Webhooks: eventos de alteração, quando disponíveis.
-   Jobs agendados: reconciliação e atualização incremental.
-   MCP: ferramentas controladas para IA, não substituto da
    persistência.
-   CSV/manual: fallback.

### Pipeline de dados

Autorização → descoberta → sincronização inicial → persistência bruta →
normalização → cálculo de métricas → atualização de dashboards →
registro de status/erros → reconciliação.

### Modelo canônico

Entidades candidatas: MarketingCampaign, AdAccount, TrafficMetric, Lead,
Contact, Pipeline, PipelineStage, Opportunity, Activity, Sale e
RevenueMetric. Cada registro deve preservar tenant, unidade, fornecedor,
ID externo, período, atualização na origem, ingestão e referência do
payload.

## 12. Gamificação --- Jornada de Evolução

### Objetivo

Estimular execução consistente sem infantilizar a gestão.

### Componentes

XP, níveis, missões, desafios semanais, conquistas/medalhas, sequência
de evolução, metas coletivas e ranking opcional.

### Regras obrigatórias

-   XP não é score de maturidade.
-   Atividade simples pode gerar XP após validação.
-   Resultado importante exige evidência, integração ou aprovação.
-   Eventos de XP idempotentes, auditáveis e corrigíveis.
-   Ranking opcional e sujeito à privacidade.
-   Não punir ausência diária; priorizar consistência semanal.
-   Recompensas externas e marketplace ficam fora do MVP, salvo
    aprovação.

### Exemplos ilustrativos

  Evento                             XP exemplo
  -------------------------------- ------------
  Completar diagnóstico                     100
  Cadastrar indicador com fonte              30
  Configurar integração                      50
  Documentar processo validado               80
  Atingir meta validada                     150
  Corrigir gargalo com evidência            200
  Manter rotina de indicadores               40

Níveis ilustrativos: Iniciante (0--499), Organizada (500--1.499),
Estruturada (1.500--3.499), Estratégica (3.500--6.999), Alta Performance
(7.000+). Faixas e nomes devem ser testados e aprovados; não representam
maturidade científica.

### Missões

Podem nascer do diagnóstico, consultor, gestor ou ICF Coach. Campos:
título, descrição, dimensão, prioridade, responsável, prazo, etapas,
critério de conclusão, evidência, XP, status e origem.

Estados: sugerida, disponível, aceita, em andamento, aguardando
validação, concluída, vencida e cancelada.

## 13. ICF Coach e IA

Capacidades: resumir saúde, explicar variações, identificar hipóteses de
gargalo, sugerir prioridades, elaborar planos, responder perguntas sobre
dimensões, comparar períodos e consultar fontes integradas.

Guardrails: - indicar fontes, período e limitações; - distinguir fato,
hipótese e recomendação; - não inventar dados nem causalidade; - não
executar ações externas sem autorização; - exigir confirmação para
operações que alterem dados ou enviem comunicações; - respeitar tenant e
permissões; - registrar ferramentas e ações relevantes; - revisão humana
em diagnósticos importantes.

MCP pode expor ferramentas específicas, por exemplo:
`get_company_overview`, `get_dimension_metrics`, `get_diagnostic`,
`list_priority_alerts`, `get_action_plan` e `suggest_action_plan`. Não
dar acesso irrestrito ao banco.

## 14. Design system e UX

Direção: **Enterprise Intelligence**, premium, moderna, confiável e
informativa.

Paleta inicial: \| Token \| Cor \| Uso \| \|---\|---\|---\| \| Navy 950
\| #091426 \| Fundo escuro \| \| Navy 900 \| #10213A \| Cards/painéis \|
\| Amber \| #F59E0B \| Destaques/ações \| \| Green \| #22C58B \|
Positivo \| \| Red \| #EF6464 \| Risco \| \| Slate \| #64748B \|
Secundário \|

Tema claro deve usar superfícies claras e alto contraste, preservando
tokens semânticos.

Componentes: sidebar, cabeçalho com empresa/unidade, filtros, KPI cards,
gráficos, tabelas, status, timeline, missões, progresso, alertas e
drawers.

Regras: tema por usuário; responsividade; estados vazios orientativos;
skeletons; erros compreensíveis; acessibilidade; não depender apenas de
cor; exibir período, unidade e última atualização.

## 15. Requisitos funcionais do MVP

### Fundação

-   FR-001 autenticação e logout;
-   FR-002 recuperação de acesso;
-   FR-003 organização ICF;
-   FR-004 criar/editar/suspender tenants;
-   FR-005 convite e gestão de usuários;
-   FR-006 papéis e permissões;
-   FR-007 isolamento entre tenants;
-   FR-008 auditoria de eventos sensíveis.

### ICF Management

-   FR-009 dashboard da carteira;
-   FR-010 lista e filtros de clientes;
-   FR-011 atribuição de gestores/consultores;
-   FR-012 saúde da carteira por regras;
-   FR-013 visão 360°;
-   FR-014 onboarding;
-   FR-015 tarefas internas básicas.

### ICF Client

-   FR-016 visão executiva;
-   FR-017 estrutura das sete dimensões;
-   FR-018 questionário e diagnóstico;
-   FR-019 histórico;
-   FR-020 metas básicas;
-   FR-021 planos de ação;
-   FR-022 alertas relevantes.

### Integrações

-   FR-023 central de integrações;
-   FR-024 Reportei funcional após prova técnica;
-   FR-025 Kommo funcional após prova técnica;
-   FR-026 jobs, logs, erros e última sincronização;
-   FR-027 CSV/manual como fallback;
-   FR-028 origem e período dos indicadores.

### Gamificação e inteligência

-   FR-029 XP;
-   FR-030 níveis;
-   FR-031 missões;
-   FR-032 evidências;
-   FR-033 conquistas;
-   FR-034 histórico;
-   FR-035 alertas determinísticos;
-   FR-036 recomendações por regras;
-   FR-037 ICF Coach básico, com dados autorizados e fontes.

## 16. Escopo recomendado do MVP

### Incluir

1.  Autenticação, usuários e multi-tenancy seguro.
2.  ICF Management básico: carteira, atribuição, saúde e onboarding.
3.  ICF Client: dashboard e sete dimensões.
4.  Diagnóstico inicial com questionário configurável.
5.  Score transparente e versionado.
6.  Plano de ação com responsáveis e prazos.
7.  Integração inicial Reportei e Kommo.
8.  Sincronização agendada e status.
9.  Indicadores padronizados essenciais.
10. CSV/manual como fallback.
11. Gamificação básica: XP, missões e conquistas.
12. Alertas determinísticos.
13. Tema claro/escuro.
14. Auditoria básica e dados de demonstração.

### Adiar

ERP/CRM próprio, financeiro completo, marketplace, ranking público, app
nativo, automações complexas, benchmark público, previsões avançadas,
agente autônomo e dezenas de conectores.

### Ciclo de sucesso do MVP

Consultor cadastra cliente → atribui responsável → convida empresa →
conecta fonte ou importa dados → executa diagnóstico → identifica
prioridades → cria plano → acompanha execução → mede evolução no
Management e no Client.

## 17. Requisitos não funcionais

### Segurança

HTTPS; hash seguro de senhas; tokens criptografados; segredos fora do
código; RBAC; autorização backend; RLS; proteção contra IDOR; rate
limiting; validação; logs sem segredos; backup e restauração testados.

### LGPD

Documentar finalidade/base legal, minimização, retenção, descarte,
solicitações dos titulares, operadores/subprocessadores,
compartilhamentos e acesso interno. Validar termos dos fornecedores.

### Desempenho e escala

Paginação, índices por tenant/período, agregações, cache quando
necessário, jobs fora de requests, retries com backoff, idempotência e
observabilidade. Definir SLO/SLA após piloto; não prometer
disponibilidade sem medição.

### Observabilidade

Logs estruturados, métricas, rastreamento de jobs, alertas de falha,
monitoramento de integrações e correlação segura por tenant.

## 18. Arquitetura técnica recomendada

### Estilo

Monólito modular no MVP, com fronteiras de domínio claras. Evitar
microserviços prematuros.

### Stack sugerida

  Camada        Tecnologia
  ------------- -----------------------------------------
  Frontend      React + Next.js + TypeScript
  Backend       NestJS + TypeScript
  Banco         PostgreSQL
  ORM           Prisma ou Drizzle, após avaliação
  Cache/filas   Redis + BullMQ
  Gráficos      Apache ECharts ou equivalente
  Arquivos      Storage compatível com S3
  Infra         Docker; cloud/VPS conforme requisitos
  IA            API de LLM atrás de camada de abstração

A stack final depende do repositório e da experiência da equipe.

### Domínios

Identity & Access; Organizations & Tenants; Client Portfolio; Business
Units; ICF Methodology; Diagnostics; Metrics & Data; Integrations;
Action Plans; Gamification; Alerts & Rules; AI Assistant; Meetings &
Notes; Audit & Compliance; Reporting.

### Multi-tenancy

Banco/schema compartilhado inicialmente, `tenant_id` nas entidades de
cliente e RLS. Contexto tenant resolvido e validado no servidor; nunca
confiar cegamente no tenant_id do browser. Jobs carregam contexto
explícito. Testes tentam acessar tenant alheio. Dados globais ICF têm
políticas distintas. Acesso interno é explícito e auditável.

### Dados e processamento

Separar payload bruto, entidades normalizadas, métricas calculadas,
snapshots e diagnósticos versionados. Jobs para sincronização
inicial/incremental, webhooks, reconciliação, cálculo, relatórios e
notificações. Jobs rastreáveis, idempotentes e reprocessáveis.

## 19. Modelo de dados candidato

-   **Organização/acesso:** organizations, tenants, business_units,
    users, memberships, roles, permissions, role_permissions,
    user_assignments, sessions.
-   **Operação ICF:** consultants, client_assignments,
    onboarding_processes, onboarding_steps, meetings, meeting_notes,
    internal_tasks.
-   **Metodologia:** segments, methodology_versions, dimensions,
    diagnostic_templates, diagnostic_questions, diagnostic_options,
    diagnostics, diagnostic_answers, diagnostic_evidence,
    dimension_scores, recommendations.
-   **Dados/integrações:** integrations, integration_credentials,
    integration_accounts, sync_jobs, webhook_events, raw_events,
    source_entities, metrics, metric_definitions, metric_snapshots.
-   **Execução:** goals, goal_progress, action_plans, action_items,
    action_evidence, alerts, alert_rules.
-   **Gamificação:** xp_rules, xp_events, levels, achievements,
    user_achievements, missions, mission_assignments, mission_progress,
    streaks, leaderboards (futuro).
-   **Plataforma:** audit_logs, notifications, files, feature_flags,
    system_settings.

É um mapa conceitual, não uma ordem para criar todas as tabelas
imediatamente. O modelo físico deve seguir os fluxos aprovados.

## 20. Processos ponta a ponta

### Novo cliente

Criar tenant → escolher segmento/unidades → atribuir gestor/consultor →
convidar administrador → ativar conta → onboarding → conectar/importar
fontes → diagnóstico inicial → revisão → apresentar resultado → plano
inicial.

### Diagnóstico periódico

Agendar/iniciar → responder questionário → atualizar dados → calcular
score versionado → identificar lacunas/alertas → revisão do consultor →
comparar histórico → atualizar plano.

### Alerta

Regra/evento → deduplicação e severidade → associar tenant/dimensão →
notificar responsável → analisar → gerar missão/plano → registrar
evidência → resolver e manter histórico.

### Missão

Criar por regra/consultor/gestor → atribuir → aceitar → executar →
anexar evidência/verificar resultado → validar se necessário → conceder
XP idempotente → desbloquear conquista → registrar histórico.

### Integração

Autorizar → guardar credencial → descobrir contas/projetos → sincronizar
→ persistir bruto → normalizar → calcular métricas → atualizar dashboard
→ registrar status → reconciliar.

### Risco da carteira

Analisar saúde, evolução, entregas e uso → classificar → priorizar no
dashboard do gestor → intervenção → plano → acompanhar e reclassificar.

## 21. Métricas de sucesso

### Adoção

Empresas ativadas; onboarding concluído; usuários ativos por tenant;
frequência; integrações ativas; diagnósticos concluídos.

### Valor

Diagnósticos; planos criados; taxa de conclusão; tempo até primeira
ação; evolução por dimensão; redução de clientes sem dados; alertas
resolvidos; clientes com evolução comprovada.

### Operação ICF

Clientes por consultor; carga de trabalho; tempo de onboarding; entregas
no prazo; clientes em risco; tempo de resolução; evolução da carteira;
retenção/churn quando confiável.

### Saúde técnica

Sucesso de sincronizações; latência; falhas por integração; jobs
pendentes; erros por tenant; incidentes; tempo de resposta e
disponibilidade.

Metas numéricas devem ser estabelecidas após piloto e baseline.

## 22. Critérios de aceite do MVP

-   ICF cria empresa e atribui responsáveis.
-   Cliente acessa somente seu tenant.
-   Testes comprovam isolamento entre tenants.
-   Cliente responde diagnóstico.
-   Resultado mostra critérios e suficiência de dados.
-   Consultor revisa diagnóstico.
-   Plano de ação é criado e acompanhado.
-   Reportei e Kommo têm ao menos um fluxo funcional autorizado, ou
    fallback documentado.
-   Sincronização mostra última execução e erros.
-   Indicadores mostram origem e período.
-   XP é concedido sem duplicidade.
-   Missões podem ser atribuídas e concluídas.
-   Management acompanha carteira.
-   Client acompanha a própria empresa.
-   Tema claro/escuro funciona.
-   Auditoria cobre operações sensíveis.
-   Backup/restauração testados.
-   Fluxos críticos têm testes automatizados.
-   Documentação de implantação e operação existe.

## 23. Roadmap

### Fase 0 --- Descoberta

Validar metodologia, modelos de contas externas, equipe, segmentos
piloto, indicadores mínimos, APIs, hospedagem, autenticação e LGPD.

### Fase 1 --- Fundação

Repositório, CI, autenticação, organizations, tenants, memberships,
RBAC, RLS, testes de isolamento e ambientes.

### Fase 2 --- ICF Management

Dashboard, carteira, cadastro, atribuição, saúde, onboarding e visão
360° básica.

### Fase 3 --- ICF Client e metodologia

Dashboard, segmento, dimensões, questionários, diagnóstico, histórico e
plano de ação.

### Fase 4 --- Integrações

Framework de conectores, credenciais, filas, logs, retries, Reportei,
Kommo, normalização e CSV.

### Fase 5 --- Engajamento

XP, regras, missões, conquistas, níveis, alertas e notificações básicas.

### Fase 6 --- Piloto

Grupo pequeno de empresas de segmentos diferentes; validar onboarding,
dados, diagnósticos, adoção e UX.

### Fase 7 --- ICF Coach

Contexto, ferramentas seguras, evidências, recomendações, confirmação
humana e auditoria.

## 24. Riscos e mitigação

  Risco                       Mitigação
  --------------------------- --------------------------------------
  Escopo excessivo            MVP e critérios de corte
  Metodologia não validada    Versionar e testar com consultores
  Dados inconsistentes        Modelo canônico e proveniência
  Limites de API              Prova técnica antecipada e CSV
  Vazamento multi-tenant      RLS, backend e testes adversariais
  Dependência de fornecedor   Adaptadores e domínio interno
  Gamificação manipulável     Evidência, validação e idempotência
  IA incorreta                Explicabilidade e revisão humana
  Baixa adesão                Onboarding e missões relevantes
  Sobrecarga de consultores   Capacidade e priorização
  Indicador sem contexto      Fórmula, origem e período explícitos

## 25. Questões pendentes dos sócios

1.  Reportei: conta central com projetos, contas individuais ou ambos?
2.  Kommo: conta ICF, contas de clientes ou ambos?
3.  Estrutura real da equipe: diretores, gestores, consultores e
    especialistas?
4.  Quais segmentos entram no piloto?
5.  Existe metodologia ICF atual, questionários, pesos, critérios,
    faixas ou relatórios?
6.  Quais indicadores são obrigatórios por dimensão?
7.  Quem aprova diagnósticos e recomendações?
8.  Quais dados da operação interna do ICF serão armazenados?
9.  Contratos e financeiro entram no MVP ou serão acompanhados
    externamente?
10. Qual hospedagem e orçamento disponíveis?
11. Qual provedor de autenticação?
12. Qual nível de gamificação no lançamento?
13. Pontuação individual, coletiva ou ambas?
14. Haverá benefícios associados às conquistas?
15. Quais integrações adicionais são prioritárias?

## 26. Orientações para continuidade no Codex

### Primeira atividade

1.  Ler o PRD integralmente.
2.  Inspecionar repositório antes de alterar arquivos.
3.  Identificar stack, estrutura, dependências e estado atual.
4.  Não sobrescrever código sem entender sua função.
5.  Criar `docs/architecture/decisions.md`.
6.  Criar `docs/product/open-questions.md`.
7.  Criar plano por épicos e tarefas.
8.  Propor arquitetura de pastas e modelo de dados.
9.  Apresentar riscos e dúvidas antes de mudanças estruturais.

### Ordem sugerida

-   Sprint 0: inspeção, setup, CI, convenções e documentação.
-   Sprint 1: autenticação, multi-tenancy, RBAC, RLS e testes.
-   Sprint 2: carteira, clientes, unidades, atribuições e onboarding.
-   Sprint 3: ambiente cliente, dimensões, diagnóstico e planos.
-   Sprint 4: modelo canônico, framework de conectores, Reportei e
    Kommo.
-   Sprint 5: XP, missões, conquistas e alertas.

### Regras para o Codex

-   Não inventar endpoints ou capacidades de API.
-   Consultar documentação oficial atual.
-   Não colocar segredos no código, logs ou frontend.
-   Não usar dados reais de clientes em fixtures.
-   Criar migrations versionadas.
-   Testar permissões e isolamento.
-   Não misturar score ICF, performance e XP.
-   Não hardcodar critérios metodológicos ainda pendentes.
-   Não dar acesso irrestrito ao banco para IA.
-   Integração só está concluída após fluxo real autorizado,
    sincronização e tratamento de falhas.
-   Implementar loading, vazio, sucesso e erro.
-   Atualizar documentação por épico.
-   Ao final de cada etapa, listar arquivos alterados, decisões, testes,
    limitações e próximo passo.

### Prompt inicial para o Codex

> Estamos desenvolvendo o ICF Intelligence. Leia integralmente
> `docs/product/PRD-ICF-Intelligence.md`. Antes de programar, inspecione
> o repositório e identifique stack, estrutura, estado atual e decisões
> já implementadas.
>
> O produto é SaaS multi-tenant e multissegmento, com ICF Management
> para a consultoria e ICF Client para cada empresa. O MVP é uma central
> de inteligência que integra Reportei e Kommo, sem substituir CRM ou
> ERP. APIs/webhooks abastecem dados persistentes; MCP é complementar
> para ferramentas de IA.
>
> Não implemente todo o PRD de uma vez. Primeiro apresente diagnóstico
> do repositório, arquitetura compatível, modelo de dados inicial, plano
> por épicos, riscos e perguntas pendentes. Não invente endpoints nem
> presuma respostas marcadas como pendentes. Priorize isolamento
> multi-tenant, autorização no backend, RLS e testes desde a fundação.
> Aguarde aprovação antes de mudanças estruturais extensas.

## 27. Glossário

  Termo               Definição
  ------------------- --------------------------------------------------------------
  ICF Management      Ambiente interno da consultoria
  ICF Client          Ambiente da empresa cliente
  Tenant              Empresa cliente isolada logicamente
  Organização ICF     Organização proprietária da consultoria
  Dimensão            Uma das sete áreas de avaliação
  Diagnóstico         Avaliação estruturada de gestão
  Maturidade ICF      Avaliação de práticas e capacidades
  Performance         Resultados observados
  XP                  Pontos de experiência
  Missão              Ação/desafio com critério de conclusão
  Saúde da carteira   Classificação de acompanhamento pelo ICF
  ICF Coach           Assistente contextual de IA
  Proveniência        Origem e histórico de um dado
  MCP                 Protocolo para disponibilizar ferramentas/contexto a modelos
  RLS                 Segurança por linha no banco

## 28. Encerramento

O ICF Intelligence deve nascer como plataforma de inteligência e
evolução empresarial, com uma visão interna robusta para a consultoria e
uma experiência clara para cada cliente.

O MVP bem-sucedido não será o que possui mais telas. Será o que conecta
dados, produz diagnóstico confiável, revela uma prioridade, orienta uma
ação e demonstra se houve evolução.

**Conectar → Entender → Diagnosticar → Priorizar → Executar → Medir →
Evoluir.**

A metodologia ICF, os pesos, as regras de pontuação, os modelos de
contas externas, a estrutura real da equipe e as integrações precisam
ser validados antes de virarem regras definitivas de implementação.
