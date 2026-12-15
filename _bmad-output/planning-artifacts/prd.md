---
stepsCompleted:
  - step-01-init
  - step-02-discovery
  - step-02b-vision
  - step-02c-executive-summary
  - step-03-success
  - step-04-journeys
  - step-05-domain
  - step-06-innovation
  - step-07-project-type
  - step-08-scoping
  - step-09-functional
  - step-10-nonfunctional
  - step-11-polish
  - step-12-complete
  - step-e-01-discovery
  - step-e-02-review
  - step-e-03-edit
inputDocuments:
  - "E:/Projetos 2027/1 - ICF Hub/docs/DECISIONS.md"
  - "E:/Projetos 2027/1 - ICF Hub/docs/IDENTIDADE_E_ESCOPO.md"
  - "E:/Projetos 2027/1 - ICF Hub/docs/PERGUNTAS_BLOQUEANTES.md"
  - "E:/Projetos 2027/1 - ICF Hub/docs/PRD_original_v1.md"
  - "C:/Users/luanr/Downloads/ICF_Hub_Proposta_Questionario_iLimit_Custos.docx"
  - "E:/Projetos 2027/1 - ICF Hub/docs/Painel de Gestão Estratégica ICF Hub.webp"
  - "E:/Projetos 2027/1 - ICF Hub/docs/Dashboard ICF Hub em Português.webp"
  - "E:/Projetos 2027/1 - ICF Hub/docs/Da Estratégia ao Crescimento Sustentável.webp"
documentCounts:
  productBriefs: 0
  research: 0
  brainstorming: 0
  projectDocs: 4
  additionalDocuments: 4
workflowType: 'prd'
workflow: 'edit'
lastEdited: '2026-12-13'
editHistory:
  - date: '2026-12-13'
    changes: 'Ampliação aprovada: CRM e gestão de trabalho internos da iLimit, transição de Kommo/ClickUp e preservação do Portal do Cliente.'
visualReferences:
  - "E:/Projetos 2027/1 - ICF Hub/docs/Painel de Gestão Estratégica ICF Hub.webp"
  - "E:/Projetos 2027/1 - ICF Hub/docs/Dashboard ICF Hub em Português.webp"
  - "E:/Projetos 2027/1 - ICF Hub/docs/Da Estratégia ao Crescimento Sustentável.webp"
classification:
  projectType: saas_b2b
  domain: business_intelligence_and_management_consulting
  complexity: high
  projectContext: greenfield
---

# Product Requirements Document - 1 - ICF Hub

**Author:** Luanr
**Date:** 2026-12-03

## Executive Summary

O ICF Hub será uma plataforma SaaS B2B de gestão e inteligência empresarial para múltiplos nichos. O produto será organizado em dois ambientes complementares: o **iLimit Management**, voltado à operação da consultoria, gestão da carteira, consultores, diagnósticos, planos e resultados; e o **Portal do Cliente**, voltado à visão executiva, diagnóstico, sete dimensões ICF, metas, indicadores, integrações e execução da própria empresa.

Atualização de escopo aprovada em 2026-12-13: o iLimit Management também será o ambiente comercial e operacional da iLimit, com **ICF CRM** para leads e negociações e **ICF Work** para projetos e tarefas. O objetivo é substituir gradualmente o uso interno de Kommo e ClickUp, após validar paridade dos fluxos essenciais e migração. Esses módulos serão exclusivos da equipe interna na primeira versão; o Portal do Cliente preserva o uso self-service da inteligência ICF. ICF continua sendo a metodologia; iLimit é a gestora.

O problema central é que muitas empresas possuem dados, sistemas e atividades dispersos, mas não conseguem identificar com clareza seu principal ponto de melhoria nem transformar análise em execução. O ICF Hub deverá funcionar como uma central de inteligência empresarial: reunir dados autorizados, apresentar resultados de forma transparente e visual, apontar prioridades e orientar ações acompanháveis.

A experiência principal deverá responder rapidamente:

- como está a empresa;
- o que mudou;
- qual dimensão ou processo precisa de atenção;
- por que essa prioridade foi identificada;
- o que deve ser feito;
- quem é responsável;
- como acompanhar a evolução.

A visão do produto é permitir que empresas não se conformem com limites pré-definidos pelo mercado. Cada empresa deverá identificar seus pontos mais fracos, agir sobre eles e evoluir continuamente por meio de uma abordagem inspirada no Kaizen e na metodologia ICF.

### What Makes This Special

O ICF Hub não será apenas um dashboard. Seu diferencial será conectar dados empresariais à metodologia ICF e transformar análise em decisões e ações simples, priorizadas e explicáveis.

No **iLimit Management**, a plataforma deverá oferecer uma visão consolidada da operação: saúde da carteira, evolução dos clientes, diagnósticos pendentes, planos de ação, capacidade dos consultores, relatórios e desempenho por dimensão.

No **Portal do Cliente**, o proprietário ou gestor deverá conseguir compreender a situação da empresa, acompanhar as sete dimensões, inserir dados e métricas, revisar metas e executar planos de ação sem depender integralmente de uma consultoria. O consultor continuará sendo um apoio especializado e poderá atuar quando necessário, mas o sistema será o principal veículo para aplicar e escalar a inteligência ICF.

A referência visual estabelece uma experiência premium de inteligência empresarial, com dashboards densos porém legíveis, navegação por contexto, gráficos de evolução, indicadores de prioridade, estados claros e responsividade. Esses elementos representam a direção do produto; não significam que todas as telas, integrações ou módulos estarão no MVP inicial.

A ideia de “iLimitado” representa evolução contínua, sem um teto de desempenho previamente aceito. A plataforma deverá incentivar decisões baseadas em dados, transparência dos critérios e melhoria progressiva, mantendo separados maturidade ICF, performance empresarial e XP.

## Project Classification

- **Tipo:** SaaS B2B web-first, multi-tenant
- **Domínio:** gestão e inteligência empresarial multissegmento
- **Complexidade:** alta, devido a multi-tenancy, permissões, LGPD, metodologia, integrações e análise de dados
- **Contexto:** greenfield
- **Direção técnica inicial:** Next.js + TypeScript, ASP.NET Core + C#, PostgreSQL, EF Core e Python para análise/IA
- **Arquitetura inicial:** monólito modular, com desacoplamento para evolução futura
- **Visão de experiência:** iLimit Management e Portal do Cliente, com adaptação futura para mobile

## Success Criteria

### User Success

O usuário deverá conseguir concluir o fluxo principal sem depender de um consultor:

1. cadastrar a empresa, produtos, funcionários, filiais e demais dados relevantes;
2. concluir um onboarding guiado;
3. responder o questionário padrão ou importar dados;
4. conectar Kommo e Reportei quando aplicável;
5. visualizar o diagnóstico e as sete dimensões ICF;
6. identificar uma prioridade personalizada em poucos minutos após o processamento dos dados;
7. receber passos claros, responsáveis e prazos;
8. acompanhar o resultado e a evolução das ações;
9. receber notificações relevantes;
10. utilizar gamificação para estimular continuidade.

O usuário deverá sentir que o sistema entende sua empresa e transforma dados em ações concretas. O consultor será apoio opcional, e não uma dependência obrigatória.

### Business Success

No primeiro piloto:

- participarão de 2 a 5 empresas;
- participarão 2 consultores;
- o produto deverá demonstrar utilidade para empresas de diferentes perfis;
- haverá evidências de melhoria percebida e, quando possível, indicadores de receita, lucro ou eficiência com origem e período registrados;
- a iLimit validará o modelo de assinatura, contratos e apoio consultivo.

As métricas de tempo, adoção e impacto financeiro deverão ser medidas durante o piloto, pois ainda não existe baseline confiável.

A visão comercial de longo prazo é superar 1.000 clientes e alcançar 7.000 assinaturas pagantes de R$ 249, equivalente a aproximadamente R$ 1.743.000 de receita bruta mensal. Essa meta pertence à visão de crescimento, não ao critério de aceite do MVP.

### Technical Success

- Nenhum cliente consegue acessar dados de outro tenant.
- Dados pessoais e empresariais são tratados conforme LGPD e políticas aprovadas.
- Operações sensíveis possuem auditoria.
- Backup e restauração são testados.
- O sistema preserva origem, período, atualização e limitações dos indicadores.
- Kommo e Reportei possuem conexão autorizada, sincronização, status, erros e última execução.
- Notificações são entregues com registro de estado e falha.
- O diagnóstico informa quando os dados são insuficientes.
- O sistema mantém separados maturidade ICF, performance empresarial e XP.
- O backend suporta evolução horizontal sem reescrever o núcleo do domínio.
- Testes comprovam autorização, isolamento entre tenants e fluxos críticos.

### Measurable Outcomes

Para a operação interna, medir leads com responsável e próximo contato, negócios por etapa, ganhos/perdidos com motivo, tempo por etapa, conversão em clientes, entregas no prazo, atrasos, carga informada dos consultores e tempo de onboarding. Cada painel informa período, filtros, origem e regra de contagem; metas serão definidas após baseline. A retirada de Kommo/ClickUp exige reconciliação dos registros migrados, validação da equipe e plano de retorno testado.

Durante o piloto, medir:

- tempo de onboarding;
- tempo até o primeiro diagnóstico;
- tempo até a primeira prioridade compreendida;
- percentual de empresas que concluem o fluxo sem consultor;
- percentual de planos de ação iniciados e concluídos;
- uso recorrente do sistema;
- taxa de sucesso das sincronizações;
- taxa de entrega de notificações;
- incidentes de segurança ou perda de dados;
- percepção de utilidade pelos clientes;
- evolução dos indicadores empresariais com comparação por período.

O primeiro ciclo deverá estabelecer o baseline antes de fixar metas numéricas definitivas.

## Product Scope

### MVP - Minimum Viable Product

- onboarding guiado;
- cadastro self-service da empresa;
- questionário padrão de avaliação;
- fluxo completo aprovado da metodologia ICF;
- suporte às sete dimensões;
- entrada manual e importação de dados;
- integrações prioritárias com Kommo e Reportei;
- dashboards executivos inspirados nas referências visuais;
- diagnóstico explicável;
- prioridades e recomendações;
- planos de ação;
- metas e acompanhamento;
- notificações;
- gamificação inicial;
- suporte opcional de consultores;
- multi-tenancy seguro;
- autorização no backend;
- auditoria, backup, restauração e testes de isolamento.

O MVP interno acrescenta CRM com leads, contatos, empresas prospectadas, funis, oportunidades, propostas e atividades; gestão de clientes e contratos cadastrais; projetos, tarefas, subtarefas, checklists, lista/Kanban/calendário, comentários, anexos e equipes. Esses fluxos são entregues em incrementos, depois da fundação segura, sem exigir equivalência completa a ClickUp ou Kommo no primeiro lançamento. Contratos aqui são registros e documentos, sem assinatura eletrônica ou cobrança automática implícita.

O motor de IA não será obrigatório para o uso básico, mas a arquitetura deverá deixar preparado um plano superior com recursos de IA.

### Growth Features (Post-MVP)

- motor de IA pago;
- documentação personalizada por empresa;
- geração e armazenamento de documentos de importação;
- novas integrações;
- maior automação de análise;
- gamificação avançada;
- expansão de capacidade conforme volume de clientes e dados;
- relatórios de capacidade e gatilhos para escalabilidade;
- implantação em AWS ou outra infraestrutura adequada;
- experiência mobile dedicada.
- modelos reutilizáveis, recorrências e automações comerciais/operacionais controladas;
- dependências avançadas, Gantt, apontamento de horas e planejamento de capacidade;
- comunicação omnichannel e IA operacional, mediante aprovação específica de integrações.

### Vision (Future)

- múltiplos conectores e fontes de dados;
- ICF Coach com recomendações contextualizadas;
- aplicativos mobile;
- automações avançadas;
- ecossistema de serviços e notificações;
- inteligência preditiva;
- evolução contínua da plataforma sem limite fixo de funcionalidades.

## Project Scoping & Phased Development

### MVP Strategy & Philosophy

**MVP Approach:** MVP de experiência.

A ampliação adiciona um MVP interno de operação. A sequência de execução passa a ser: fundação segura (Epic 1 e governança necessária do Epic 9), CRM (Epic 10), operação e ICF Work (Epic 11), conexão com inteligência (Epics 2–6 e 12), automações e migração assistida (Epic 13). Os Epics 7–8 preservam sua evolução planejada. Telas mockadas existentes não equivalem a funcionalidades persistidas ou prontas para produção.

O primeiro objetivo será provar que uma empresa consegue usar o ICF Hub de forma self-service, concluir o onboarding, responder ou importar dados, compreender seus dashboards e executar o fluxo completo das sete dimensões ICF.

A plataforma deverá incluir a fundação segura de SaaS B2B, mas evitar complexidade operacional que não seja necessária para validar a experiência.

**Resource Requirements:**

- 1 desenvolvedor responsável pela implementação;
- 2 consultores iLimit para validação;
- 2 a 5 empresas piloto;
- participação dos responsáveis da iLimit na validação da metodologia e dos critérios de aceite.

### MVP Feature Set — Phase 1

#### Core User Journeys Supported

- empresa cria e configura seu ambiente;
- empresa conclui onboarding guiado;
- empresa responde questionário ou importa dados;
- empresa conecta Kommo e Reportei;
- empresa visualiza diagnóstico das sete dimensões;
- sistema apresenta prioridades e recomendações;
- empresa cria e acompanha planos de ação;
- empresa recebe notificações por e-mail;
- empresa usa gamificação inicial;
- empresa solicita apoio de consultor por meio de um botão;
- consultores revisam diagnósticos quando autorizados;
- iLimit acompanha carteira e operação;
- sistema trata dados insuficientes, falhas e reprocessamento.

#### Must-Have Capabilities

- self-service;
- onboarding orientativo;
- iLimit Management básico;
- CRM e ICF Work internos por incrementos, conforme os critérios de corte abaixo;
- Portal do Cliente;
- estrutura completa das sete dimensões ICF;
- questionário padrão;
- entrada manual, CSV, Excel, PDF e planilhas aprovadas;
- integração funcional com Kommo;
- integração funcional com Reportei;
- dashboards inspirados nas referências visuais;
- diagnóstico explicável;
- metas e planos de ação;
- notificações por e-mail;
- gamificação inicial;
- botão para solicitar consultoria;
- multi-tenancy;
- filiais e visão consolidada da matriz;
- roles e menor privilégio;
- LGPD, auditoria e isolamento de dados;
- backup, restauração e testes de segurança;
- arquitetura preparada para Python, IA, mobile e escalabilidade.

**Fora do primeiro MVP:** relatórios avançados.

#### Critérios de corte e impacto de entrega

| Incremento | Aceite mínimo | Fora deste incremento |
|---|---|---|
| Fundação | Identidade, organização interna, tenants, autorização, auditoria e isolamento comprovado | Uso de dados reais antes dos testes de isolamento |
| CRM interno | Lead → atividade/proposta → ganho/perdido → cliente, com histórico e filtros | Conversas omnichannel, scoring automático e campanhas |
| Operação interna | Cliente/contrato → projeto → tarefa/subtarefa → evidência e entrega; lista, Kanban e calendário | Gantt, dependências avançadas e horas |
| Inteligência integrada | Atividade vinculada a diagnóstico, dimensão, meta/plano e indicador autorizado | Fórmulas metodológicas ou causalidade presumidas |
| Automação e transição | Modelos, recorrência, eventos auditados; importação reconciliada e reversível | Desligamento automático das ferramentas externas |

O escopo acrescenta quatro épicos e amplia o caminho até o MVP operacional. Não há estimativa confiável em dias nem percentual consolidado após esta alteração. Reestimar por histórias concluídas e capacidade medida do desenvolvedor; concluir e validar um incremento antes do seguinte. O risco principal é manter dois sistemas em paralelo: cada entidade importada terá origem, identificador externo e uma fonte de verdade definida antes da sincronização.

### Post-MVP Features — Phase 2

- relatórios avançados;
- motor de IA em plano superior;
- recomendações e planos gerados automaticamente com aprovação;
- documentação personalizada por empresa;
- geração de documentos de importação;
- SMS e WhatsApp;
- novas integrações;
- gamificação avançada;
- contratação e gestão completa de consultoria;
- jobs e mensageria mais robustos;
- métricas de capacidade e escalabilidade;
- melhorias de performance e expansão horizontal.

### Phase 3 — Expansion

- aplicação mobile dedicada;
- ICF Coach avançado;
- inteligência preditiva;
- automações externas autorizadas;
- novos módulos financeiros e operacionais;
- novos segmentos e configurações metodológicas;
- expansão para milhares de clientes;
- infraestrutura distribuída e múltiplos serviços quando justificado.

### Risk Mitigation Strategy

**Technical Risks**

- priorizar monólito modular;
- manter PostgreSQL único no início;
- usar jobs internos antes de broker;
- implementar Kommo e Reportei com adaptadores isolados;
- testar isolamento de tenants desde a primeira versão;
- manter relatórios avançados fora do MVP.

**Market Risks**

- testar se empresas conseguem operar sem consultor;
- medir clareza do onboarding e dashboards;
- validar se as prioridades são compreendidas;
- acompanhar evolução dos indicadores sem prometer causalidade;
- registrar quando o usuário abandona ou solicita ajuda.

**Resource Risks**

- limitar o piloto a 2–5 empresas;
- validar metodologia antes de automatizar regras;
- manter IA, mobile e relatórios avançados fora da primeira entrega;
- usar consultores como validadores, não como operadores obrigatórios;
- estabelecer baseline antes de definir metas numéricas.

## User Journeys

### 1. Proprietário ou gestor cliente — jornada principal

A empresa entra no ICF Hub sem depender de uma consultoria para começar. O proprietário ou gestor cadastra a organização, produtos, funcionários, filiais e demais informações disponíveis. Quando ainda não possui integrações, responde ao questionário padrão e recebe orientação sobre quais dados complementar.

Após o processamento, o sistema apresenta uma visão personalizada da empresa, suas sete dimensões ICF, evolução, pontos fortes e principal prioridade. Em vez de apenas mostrar números, explica o que precisa ser feito, quem pode executar, qual o prazo e como acompanhar o resultado.

O gestor cria ou aceita um plano de ação, acompanha o progresso e recebe notificações. A gamificação reforça a continuidade sem substituir os indicadores de maturidade e performance. Quando necessário, ele solicita apoio de um consultor ou de um plano superior com recursos de IA.

**Requisitos revelados:** onboarding guiado, cadastro self-service, questionário, dashboards, diagnóstico, recomendações, planos, notificações, gamificação, suporte opcional e upgrade para IA.

### 2. Proprietário ou gestor cliente — dados insuficientes ou falha de importação

A empresa tenta conectar uma fonte ou importar um arquivo, mas os dados estão incompletos, inconsistentes ou em formato não suportado. O sistema não apresenta uma precisão falsa. Mostra o que foi recebido, o que está faltando, a origem, o período e o impacto da insuficiência.

O usuário pode corrigir o arquivo, tentar novamente, preencher os dados manualmente ou continuar com um diagnóstico parcial claramente identificado. A plataforma registra a falha e evita duplicidade ou corrupção dos dados.

**Requisitos revelados:** validação de arquivos, status de importação, mensagens compreensíveis, dados insuficientes, reprocessamento, idempotência, histórico e fallback manual/CSV.

### 3. Administrador cliente — usuários, unidades e integrações

Inicialmente, o proprietário ou gestor poderá acumular a função de administrador. Conforme a empresa cresce, ele poderá separar responsabilidades, criar usuários, associar unidades e atribuir roles com o menor privilégio necessário.

O administrador autoriza integrações, controla quem pode visualizar ou alterar dados e acompanha o estado das conexões. Colaboradores poderão executar tarefas e registrar evidências, mas não editar indicadores e metas no primeiro momento.

**Requisitos revelados:** roles, permissões por tenant e unidade, convite de usuários, menor privilégio, separação futura entre proprietário e administrador, controle de integrações e evolução de permissões.

### 4. Consultor iLimit — apoio especializado opcional

O consultor acompanha uma carteira de empresas, identifica clientes que precisam de ajuda e entra no processo quando autorizado. Ele pode revisar um diagnóstico, comentar prioridades, sugerir ajustes e acompanhar planos, mas não é necessário para que a empresa utilize o fluxo básico.

A revisão do consultor deve ficar registrada, com responsável, data, justificativa e alterações realizadas. O consultor só acessa empresas atribuídas ou explicitamente autorizadas.

**Requisitos revelados:** atribuição de carteira, acesso por role e escopo, revisão de diagnósticos, comentários, histórico, apoio consultivo opcional e autorização auditável.

### 5. Gestor, administrador ou suporte iLimit — operação segura

A equipe iLimit acompanha a carteira, evolução, saúde dos clientes, diagnósticos, planos e capacidade dos consultores. Quando houver um problema, o suporte poderá investigar apenas se possuir uma role permitida e dentro do escopo autorizado.

Acesso temporário ou privilegiado deverá exigir justificativa, ser limitado ao necessário e gerar registro de auditoria. O suporte não deverá ter acesso irrestrito por padrão.

**Requisitos revelados:** visão de carteira, filtros, saúde, capacidade, auditoria, roles administrativas, suporte temporário, justificativa e menor privilégio.

### 6. Sistema de integração — sincronização e recuperação

Um job autorizado conecta-se ao Kommo, Reportei ou outra fonte. O sistema registra a execução, origem, período, resultado e quantidade de dados recebidos. Em caso de falha, informa o estado, preserva o último dado válido, registra o erro e permite reprocessamento seguro.

A sincronização não deve bloquear o uso normal da plataforma nem permitir que uma empresa veja dados de outra.

**Requisitos revelados:** jobs, sincronização incremental, logs, retries, idempotência, status, última execução, isolamento por tenant, tratamento de falhas e monitoramento.

### 7. Equipe comercial iLimit — lead até cliente

Um usuário interno autorizado cadastra um lead e seus contatos, associa empresa prospectada, origem, responsável e próximo contato. Cria uma oportunidade em um funil configurado, registra atividades, propostas versionadas e negociações. Ao marcar como ganho, confirma a conversão, reutiliza ou cria o cadastro do cliente e vincula contrato/onboarding sem duplicar tenant. Negócios perdidos mantêm motivo e histórico. Uma empresa prospectada não exige criar imediatamente um tenant do Portal do Cliente.

**Requisitos revelados:** FR91–FR97, FR104, FR107–FR110. Repetir uma conversão deve devolver o vínculo já criado, sem duplicar cliente, contrato ou projeto.

### 8. Equipe operacional iLimit — contrato até entrega

O gestor associa cliente, contrato cadastral, consultor e projeto. Organiza marcos, tarefas, subtarefas, checklists, responsáveis, prioridades e prazos, alternando lista, Kanban e calendário sobre os mesmos registros. Consultores registram comentários e evidências; alterações permanecem no histórico. O gestor acompanha atrasos e carga informada. Quando autorizado, relaciona a entrega a diagnóstico, dimensão, meta ou plano do cliente, mantendo conteúdo interno separado do que o cliente pode visualizar.

**Requisitos revelados:** FR98–FR106, FR109–FR110. Concluir uma tarefa não altera automaticamente maturidade, performance ou XP.

### 9. Administrador iLimit — migração e automação

O administrador revisa um lote importado do Kommo ou ClickUp, mapeia campos, etapas e responsáveis e visualiza duplicidades e rejeições antes de confirmar. A operação mantém referências externas, totais reconciliados e possibilidade de reprocessar ou reverter o lote conforme dependências. Regras de automação aprovadas geram atividades/notificações com histórico, prevenção de repetição e falhas visíveis. As ferramentas anteriores permanecem disponíveis até o aceite da transição.

**Requisitos revelados:** FR107–FR110, FR33, FR37–FR39, FR86–FR90.

### Journey Requirements Summary

As jornadas indicam que o produto precisa priorizar:

- self-service como experiência principal;
- onboarding progressivo e orientativo;
- separação clara entre cliente, consultor, suporte e sistema;
- roles com menor privilégio;
- dados insuficientes e falhas como estados normais;
- diagnósticos explicáveis e revisáveis;
- integrações assíncronas e reprocessáveis;
- auditoria em operações sensíveis;
- consultoria e IA como camadas de apoio, não como dependência do fluxo básico.

## Domain-Specific Requirements

### Compliance e LGPD

- A responsabilidade sobre os dados será dividida entre iLimit e cada empresa cliente, com papéis formalizados.
- Serão tratados dados básicos de identificação, dados de navegação e dados empresariais, incluindo informações financeiras, comerciais e estratégicas.
- IP, sessão, dispositivo e localização serão considerados dados potencialmente pessoais e deverão ter finalidade, base legal, retenção e acesso definidos.
- O sistema deverá permitir, conforme aplicável, acesso, correção, exportação, anonimização e exclusão de dados.
- A coleta deverá seguir minimização: registrar somente o necessário para segurança, auditoria, suporte e operação.
- Dados deverão ser classificados por sensibilidade e protegidos conforme o risco.
- O prazo de retenção deverá atender obrigações legais, usando armazenamento de menor custo compatível com recuperação e auditoria.
- Dados antigos, logs e arquivos poderão usar camadas de armazenamento de menor custo, respeitando a política de retenção.
- Operações relacionadas a dados pessoais, acesso privilegiado, exportação, exclusão, uso secundário ou alteração de finalidade deverão passar pelo fluxo de aprovação de privacidade/LGPD definido pela iLimit e pelo cliente.

### Restrições técnicas

- Roles com menor privilégio possível.
- Autorização no backend e contexto de tenant obrigatório.
- RLS e testes contra acesso cruzado entre empresas.
- Auditoria de quem fez o quê, quando, em qual tenant e por qual canal.
- Logs sem exposição desnecessária de dados sensíveis.
- Criptografia em trânsito e em repouso quando aplicável.
- Segredos de integrações fora do código e do frontend.
- Backups, restauração, retenção e descarte testados.
- Localização, dispositivo e IP coletados somente quando houver finalidade aprovada.

### Integrações

- Kommo e Reportei são integrações prioritárias do MVP.
- Cada conexão deverá pertencer ao tenant correto.
- Sincronizações deverão registrar origem, período, última execução, status, erros e volume processado.
- Falhas deverão ser reprocessáveis sem duplicar dados.
- Tokens e credenciais não poderão aparecer no frontend, logs ou relatórios.

### Riscos e mitigação

- **Coleta excessiva:** minimização e revisão periódica dos campos.
- **Retenção cara:** políticas de ciclo de vida e armazenamento por camadas.
- **Acesso privilegiado abusivo:** roles específicas, prazo, justificativa e auditoria.
- **Vazamento entre tenants:** autorização no servidor, RLS e testes de isolamento.
- **Uso indevido de dados de navegação:** finalidade explícita e acesso restrito.
- **Exposição de dados financeiros ou estratégicos:** classificação, criptografia e menor privilégio.

## Innovation & Novel Patterns

### Detected Innovation Areas

1. **Self-service orientado por metodologia** — A empresa poderá executar o fluxo ICF sozinha, sem depender de um consultor para iniciar ou concluir o processo.
2. **Dados transformados em execução** — O produto não apenas exibirá indicadores. Ele deverá interpretar o fluxo empresarial, apontar prioridades e transformar a análise em metas, tarefas, planos, notificações e acompanhamento.
3. **Aplicação multissegmento da inteligência ICF** — A estrutura deverá atender diferentes nichos empresariais, preservando um núcleo metodológico comum e permitindo adaptações futuras.
4. **Gamificação aplicada à gestão** — Missões, progresso e conquistas deverão incentivar execução e melhoria contínua, sem misturar XP com maturidade ou performance.
5. **Agente de IA com aprovação humana** — Em um plano superior, a IA poderá criar diagnósticos auxiliares, planos, metas, tarefas e notificações automaticamente, mas somente após aprovação configurada. Quando os dados forem insuficientes ou a confiança for baixa, o sistema deverá recomendar contato com um consultor.

### Market Context & Competitive Landscape

Não devemos afirmar que nenhuma solução semelhante existe antes de realizar uma pesquisa competitiva específica. A hipótese de diferenciação está na experiência integrada:

**dados empresariais → inteligência ICF → prioridade → plano → execução → evolução**

O diferencial deverá ser validado contra dashboards, ferramentas de gestão, plataformas de indicadores, softwares de consultoria e soluções de IA para negócios.

### Validation Approach

No piloto de 2 a 5 empresas:

- registrar o estado inicial da empresa;
- acompanhar avanço no fluxo ICF;
- medir conclusão de onboarding, diagnóstico e planos;
- observar se as prioridades são compreendidas;
- comparar evolução dos indicadores por período;
- registrar quando a empresa consegue agir sem consultor;
- avaliar se a gamificação aumenta a continuidade;
- validar se a IA gera recomendações úteis após aprovação;
- acompanhar situações de dados insuficientes e encaminhamento para consultor.

A validação deverá demonstrar evolução observável nos dados, sem afirmar causalidade quando houver outras variáveis envolvidas.

### Risk Mitigation

- **Dados insuficientes:** mostrar limitações, pedir complementação e encaminhar ao consultor.
- **IA com baixa confiança:** bloquear execução automática e exigir aprovação humana.
- **Automação inadequada:** manter revisão, histórico, reversão e auditoria.
- **Gamificação superficial:** vincular missões a ações reais e evidências.
- **Excesso de generalização entre nichos:** versionar configurações por segmento.
- **Promessa de diferenciação não comprovada:** realizar pesquisa competitiva antes do posicionamento definitivo.

## SaaS B2B Specific Requirements

### Project-Type Overview

O ICF Hub será um SaaS B2B multi-tenant para gestão e inteligência empresarial. A iLimit será a organização gestora global, enquanto cada empresa cliente terá um tenant isolado. O produto terá dois ambientes principais: iLimit Management e Portal do Cliente.

O cliente poderá operar o sistema de forma self-service, contratar apoio consultivo dentro da plataforma e, em um plano superior, utilizar recursos de IA.

### Tenant Model

- CRM e ICF Work pertencem ao espaço organizacional interno da iLimit, com autorização explícita no servidor; uma associação de cliente nunca concede acesso interno.
- Referenciar um tenant de cliente a partir de um projeto interno não concede acesso aos seus dados. A autorização de carteira/atribuição continua obrigatória.
- A habilitação dos módulos por organização será separada das permissões e preparada para expansão futura, mantendo-os indisponíveis às empresas clientes nesta versão.

- A iLimit será uma organização global administradora.
- Cada empresa cliente será um tenant isolado.
- Filiais e unidades ficarão dentro do tenant da empresa.
- Usuários poderão ter acesso a uma ou mais filiais conforme sua role.
- O cliente poderá filtrar dados por filial, todas as filiais ou filtros específicos.
- A matriz terá visão consolidada de todas as filiais.
- Métricas, diagnósticos, metas e planos deverão preservar o escopo da filial e permitir agregação global.
- Dados não poderão atravessar tenants.
- Migração entre estruturas de filiais deverá preservar histórico, origem e auditoria.

### RBAC Matrix

Roles iniciais:

- **Superadmin iLimit:** administração global, tenants, configurações e auditoria.
- **Diretor iLimit:** visão consolidada, carteira, equipe e resultados.
- **Gestor iLimit:** carteira e equipe sob sua responsabilidade.
- **Consultor iLimit:** empresas atribuídas, diagnósticos, revisões e planos.
- **Proprietário/admin cliente:** empresa, filiais, usuários, integrações, metas e planos.
- **Gestor cliente:** setores, equipes, metas e indicadores autorizados.
- **Colaborador cliente:** tarefas, missões, evidências e execução atribuída.
- **Suporte temporário:** acesso restrito, autorizado, justificado, limitado e auditado.

As permissões deverão ser verificadas no backend. A role, o tenant, a filial e o escopo da ação deverão ser considerados em cada operação.

No CRM e ICF Work, verificar separadamente capacidades de visualizar, cadastrar, editar, atribuir, mover etapa/status, converter, exportar, configurar funis, administrar regras e importar lotes. Não presumir que uma role de cliente equivale a uma role interna. A matriz definitiva de cargos e capacidades depende da validação da iLimit (questão aberta); até lá, negar capacidades não explicitamente concedidas.

### Subscription Tiers

#### Plano principal, referência de R$ 249

- onboarding;
- cadastro da empresa e filiais;
- questionário e diagnóstico ICF;
- dashboards e sete dimensões;
- metas e planos de ação;
- notificações;
- gamificação inicial;
- entrada manual, CSV, Excel, PDF e planilhas;
- integrações Kommo e Reportei conforme modelo contratado;
- contratação de apoio consultivo dentro do sistema.

#### Plano superior de IA

- análise contextualizada;
- recomendações automáticas;
- criação de planos, metas, tarefas e notificações;
- geração ou adaptação de documentos de importação;
- aprovação humana antes de alterações ou ações relevantes;
- encaminhamento para consultor quando houver dados insuficientes ou baixa confiança.

O preço final, limites e diferenciação entre planos ainda deverão ser validados comercialmente.

### Integration List

MVP:

- Kommo;
- Reportei;
- preenchimento manual;
- CSV;
- Excel;
- PDF;
- planilhas e formatos adicionais aprovados.

Modelos de conexão:

- conta central da iLimit com projetos ou estruturas por cliente;
- conta individual do cliente;
- suporte aos dois modelos quando permitido.

Cada conexão deverá registrar tenant, filial quando aplicável, titularidade, escopos, última sincronização, estado, erros e origem dos dados.

### Compliance Requirements

- LGPD aplicada desde a fundação.
- Responsabilidades divididas entre iLimit e empresas clientes.
- Roles e menor privilégio.
- Auditoria de operações sensíveis.
- Exportação, correção, anonimização e exclusão.
- Retenção conforme prazo legal e política aprovada.
- Criptografia e proteção de credenciais.
- Isolamento entre tenants e filiais.
- Dados de navegação coletados apenas com finalidade aprovada.
- Acesso de suporte temporário, justificado e rastreável.

### Technical Architecture Considerations

- Frontend Next.js + TypeScript.
- Backend ASP.NET Core + C#.
- PostgreSQL inicial com EF Core.
- Migrations separadas e organizadas por provedor.
- Monólito modular com DI, ports/adapters e fronteiras de domínio.
- Python separado para análise e IA.
- API preparada para futura aplicação mobile.
- Docker para desenvolvimento e ambientes reproduzíveis.
- Jobs internos antes de adotar broker de mensagens.
- Adaptadores isolados para integrações.
- Capacidade de escalar horizontalmente quando volume de clientes e dados justificar.

### Implementation Considerations

- Não implementar todas as roles e funcionalidades avançadas de uma vez sem validar o piloto.
- Manter o plano básico útil sem IA.
- Tratar filiais como parte do modelo desde o início, mesmo que o primeiro piloto use poucas unidades.
- Definir limites de plano sem bloquear a evolução futura.
- Registrar decisões de conta central e contas individuais para Kommo e Reportei.
- Manter requisitos de disponibilidade e suporte como pendentes até definição operacional.

## Functional Requirements

### Identidade, organizações e acesso

- FR1: Usuários podem criar e acessar uma conta de empresa.
- FR2: O sistema pode manter a iLimit como organização gestora global.
- FR3: O sistema pode manter cada empresa cliente em um tenant isolado.
- FR4: Administradores podem cadastrar, editar e organizar filiais dentro do tenant.
- FR5: Usuários podem receber acesso a uma ou mais filiais conforme sua role.
- FR6: Administradores podem convidar, suspender e remover usuários.
- FR7: O sistema aplica permissões considerando role, tenant, filial e escopo da ação.
- FR8: Usuários podem acessar somente os dados autorizados para seu contexto.
- FR9: O sistema suporta acesso temporário de suporte com justificativa, prazo e auditoria.

### Onboarding e estrutura empresarial

- FR10: Empresas podem concluir um onboarding guiado.
- FR11: Empresas podem cadastrar informações básicas, produtos, funcionários e filiais.
- FR12: Empresas podem configurar seu segmento e características operacionais.
- FR13: O sistema orienta o usuário sobre dados necessários para iniciar o diagnóstico.
- FR14: Empresas podem revisar e atualizar sua estrutura organizacional.
- FR15: A matriz pode visualizar dados consolidados de suas filiais.
- FR16: Usuários autorizados podem filtrar dados por filial, conjunto de filiais ou visão consolidada.

### Metodologia e diagnóstico ICF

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

### Dados, métricas e integrações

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

### Indicadores, prioridades e recomendações

- FR41: Usuários podem visualizar indicadores associados às dimensões ICF.
- FR42: O sistema pode apresentar evolução dos indicadores por período.
- FR43: Usuários podem filtrar resultados por empresa, filial, dimensão, período e responsável.
- FR44: O sistema pode identificar prioridades de melhoria com base nos dados disponíveis.
- FR45: O sistema pode explicar a origem e a justificativa de uma prioridade.
- FR46: O sistema pode apresentar recomendações associadas a prioridades.
- FR47: Recomendações podem indicar quando é necessário complementar dados.
- FR48: Usuários podem solicitar apoio de um consultor a partir de uma prioridade ou diagnóstico.

### Metas, planos de ação e execução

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

### Operação iLimit e apoio consultivo

- FR59: A iLimit pode visualizar sua carteira de empresas.
- FR60: Gestores iLimit podem acompanhar saúde, evolução e pendências da carteira.
- FR61: Gestores podem atribuir empresas a consultores.
- FR62: Consultores podem acompanhar empresas atribuídas.
- FR63: Consultores podem revisar diagnósticos quando autorizados.
- FR64: Consultores podem comentar prioridades e planos.
- FR65: A iLimit pode acompanhar carga, capacidade e entregas dos consultores.
- FR66: Clientes podem solicitar contratação ou apoio consultivo dentro do sistema.
- FR67: Administradores podem acompanhar solicitações de apoio e seus estados.

### Gamificação, planos e IA

- FR68: O sistema pode registrar XP separado de maturidade e performance.
- FR69: Usuários podem receber missões relacionadas a planos e ações.
- FR70: O sistema pode registrar conquistas e progresso de execução.
- FR71: O sistema pode oferecer recursos de IA em plano superior.
- FR72: A IA pode analisar dados autorizados e gerar recomendações contextualizadas.
- FR73: A IA pode sugerir diagnósticos, planos, metas, tarefas e notificações.
- FR74: Usuários autorizados devem aprovar ações relevantes geradas pela IA.
- FR75: O sistema encaminha o usuário para um consultor quando houver dados insuficientes ou baixa confiança.
- FR76: O sistema registra fontes, limitações, aprovações e ações realizadas pela IA.

### Assinaturas e governança de produto

- FR77: O sistema pode oferecer um plano principal de assinatura.
- FR78: O sistema pode oferecer um plano superior com recursos de IA.
- FR79: O sistema pode controlar acesso a funcionalidades conforme o plano contratado.
- FR80: Usuários podem consultar funcionalidades e limites do próprio plano.
- FR81: A iLimit pode administrar configurações de planos e recursos.
- FR82: O sistema pode registrar solicitações de upgrade e contratação de serviços.

### Privacidade, auditoria e controle de dados

- FR83: Usuários autorizados podem solicitar exportação de dados.
- FR84: Usuários autorizados podem solicitar correção, anonimização ou exclusão.
- FR85: O sistema pode registrar finalidade, base legal e status de aprovação de operações de dados.
- FR86: O sistema registra quem realizou cada operação sensível, quando, em qual tenant e em qual contexto.
- FR87: O sistema pode aplicar políticas de retenção e descarte.
- FR88: O sistema pode classificar dados conforme sensibilidade.
- FR89: O sistema pode registrar incidentes de segurança e acesso indevido.
- FR90: Administradores podem consultar trilhas de auditoria conforme sua permissão.

### ICF CRM — comercial interno da iLimit

- FR91: Usuários internos autorizados cadastram leads, contatos e empresas prospectadas com origem, responsável e histórico, sem exigir tenant de cliente.
- FR92: Administradores internos configuram funis e etapas comerciais com ordem e estados de encerramento, preservando o histórico de mudanças.
- FR93: Usuários internos autorizados gerenciam oportunidades com funil, etapa, contatos, responsável, valor/moeda informados e previsão de fechamento; registram ganhos, perdas e motivo.
- FR94: A equipe registra interações, reuniões, atividades e próximo contato por lead/oportunidade, com responsável, prazo e conclusão.
- FR95: A equipe mantém propostas versionadas, valores, documentos e estado da negociação; envio externo ou assinatura depende de integração aprovada.
- FR96: Usuários autorizados convertem oportunidade ganha em cliente e vínculo contratual/onboarding mediante confirmação, reutilizando vínculos existentes e impedindo duplicação em reprocessamentos.
- FR97: Painéis comerciais apresentam contagens, valores e evolução por período, funil, etapa e responsável; regras de contagem, origem e moeda ficam explícitas, sem ponderação presumida.

### ICF Work — operação interna da iLimit

- FR98: A equipe autorizada mantém cadastro de clientes, contratos, serviços, documentos, datas e estados, associados ao histórico comercial e onboarding.
- FR99: Gestores internos criam projetos por cliente/contrato, com responsáveis, etapas, marcos e entregas.
- FR100: A equipe gerencia tarefas, subtarefas e checklists com estado, responsáveis, prioridade e prazo, vinculados a projeto e cliente quando aplicável.
- FR101: Lista, Kanban e calendário exibem e alteram os mesmos registros, respeitando filtros, permissões e histórico.
- FR102: A equipe registra comentários, anexos, evidências e alterações de atividades, distinguindo conteúdo interno de conteúdo explicitamente compartilhado com o cliente.
- FR103: Gestores consultam carteira, atribuições, tarefas atrasadas, entregas e carga informada por equipe/consultor, sem pressupor horas ou capacidade não cadastradas.
- FR104: Usuários autorizados vinculam tarefas/projetos internos a diagnósticos, dimensões, metas, planos e indicadores autorizados; conclusão de tarefa não altera automaticamente score, performance ou XP.
- FR105: Usuários autorizados mantêm modelos versionados de projetos/tarefas e recorrências com fuso, datas, estado e histórico; materialização repetida não duplica ocorrências.
- FR106: A agenda consolida reuniões, atividades comerciais e entregas autorizadas, preservando responsável, contexto e prazo.

### Automações, transição e disponibilidade interna

- FR107: Administradores internos configuram gatilhos, condições e ações permitidas para atividades, onboarding e notificações, com aprovação, ativação/desativação, prevenção de ciclos, idempotência e histórico de falha/reprocessamento.
- FR108: Administradores importam dados de Kommo e ClickUp por arquivo ou conector aprovado com mapeamento, prévia, validação, rejeições, referências externas, reconciliação e reversão controlada por lote; nenhuma fonte é desligada automaticamente.
- FR109: CRM e ICF Work são exclusivos da organização interna da iLimit na primeira versão, com autorização no servidor e isolamento de clientes mesmo em acesso por URL/API direta.
- FR110: Operações comerciais e operacionais sensíveis registram ator, organização, contexto, recurso, horário e alterações necessárias, respeitando minimização e permissões de consulta.

## Non-Functional Requirements

### Performance

- Ações comuns, como abrir telas, salvar dados e atualizar tarefas, devem atingir até **2 segundos no percentil 95** sob a carga prevista do piloto.
- Dashboards com dados já processados devem carregar em até **3 segundos no percentil 95**.
- Importações, sincronizações e diagnósticos devem executar de forma assíncrona, sem bloquear o uso da plataforma.
- O sistema deve informar progresso, estado e falhas de processamento.
- Para o volume do piloto, o diagnóstico deverá ser concluído em até **5 minutos** após todos os dados necessários estarem disponíveis.
- O tempo real do diagnóstico deverá ser recalibrado após o baseline do piloto.

### Security

- Todo tráfego deverá usar conexão segura.
- Dados sensíveis deverão ser protegidos em repouso e em trânsito.
- Segredos de integração não poderão aparecer no frontend, código ou logs.
- Todas as operações deverão validar tenant, filial, role e escopo no backend.
- O sistema deverá aplicar menor privilégio e políticas de isolamento entre tenants.
- Dados de demonstração não poderão conter clientes reais.
- Operações sensíveis deverão gerar auditoria.
- Logs deverão evitar dados pessoais e empresariais desnecessários.
- O sistema deverá suportar exportação, correção, anonimização e exclusão conforme políticas aprovadas.
- O sistema deverá permitir testes de segurança, autorização e isolamento antes do piloto.

### Scalability

- O MVP deverá suportar inicialmente 2 a 5 empresas piloto, 2 consultores e os usuários correspondentes.
- Antes do piloto, deverá ser realizado um teste de capacidade com pelo menos **50 sessões simultâneas** como referência inicial.
- O backend deverá poder escalar horizontalmente sem reescrever o núcleo do domínio.
- Processamentos pesados deverão poder ser movidos para workers separados.
- O sistema deverá registrar métricas de uso, volume e capacidade para indicar quando ampliar infraestrutura.
- O crescimento para milhares de clientes deverá ser tratado como etapa posterior, sem exigir infraestrutura distribuída no primeiro deploy.

### Accessibility

- Os fluxos principais deverão buscar conformidade com **WCAG 2.2 nível AA**.
- A navegação principal deverá funcionar por teclado.
- Textos, controles e estados deverão possuir contraste adequado.
- A informação não poderá depender apenas de cor.
- Formulários deverão apresentar labels, erros e instruções compreensíveis.
- Componentes essenciais deverão ser compatíveis com tecnologias assistivas.
- A experiência responsiva deverá funcionar em diferentes tamanhos de tela.

### Integration

- Kommo e Reportei deverão possuir tratamento de autenticação, limites, paginação, falhas e reprocessamento.
- Sincronizações deverão ser idempotentes.
- O sistema deverá registrar origem, período, estado, última execução, erro e volume processado.
- Falhas externas não deverão corromper ou apagar automaticamente o último dado válido.
- Usuários autorizados deverão conseguir reprocessar uma sincronização.
- A consistência poderá ser eventual durante importações e análises, desde que o estado seja explícito para o usuário.

### Reliability and Recovery

- O MVP deverá ter como objetivo operacional interno **99,5% de disponibilidade mensal**, sem promessa comercial inicial.
- Backups automáticos deverão ser executados diariamente.
- O objetivo inicial de recuperação deverá ser **RPO de até 24 horas** e **RTO de até 8 horas**.
- A restauração deverá ser testada antes do piloto.
- Falhas de jobs, notificações e integrações deverão ser detectáveis e reprocessáveis.
- O sistema deverá manter histórico suficiente para investigar incidentes.

### Observability and Operations

- Logs estruturados deverão registrar contexto técnico sem expor dados desnecessários.
- Operações relevantes deverão possuir correlação entre requisição, job, tenant e resultado.
- Métricas deverão cobrir performance, erros, integrações, notificações, jobs e capacidade.
- O sistema deverá alertar falhas críticas de sincronização, backup, autorização ou processamento.
- O custo de infraestrutura e armazenamento deverá ser acompanhado desde o piloto.

### Internal CRM and Work Quality Gates

- Testes devem bloquear acesso de usuário cliente ao CRM/Work, acesso interno fora da atribuição e associação de registros entre organizações sem autorização.
- Testes de conversão, recorrência e importação devem repetir a mesma requisição/lote e comprovar ausência de duplicação.
- Painéis comerciais/operacionais seguem as metas de desempenho do piloto e usam paginação/filtros; volumes de carga devem ser documentados antes da medição.
- Importações e automações exibem estados, erros e correlação; nenhuma transição externa ocorre antes de reconciliação e aceite registrado da equipe.

