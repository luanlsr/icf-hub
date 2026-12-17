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
| 1 — acesso e estrutura | 45–55% | Concluir identidade, cadastro/confirmação/recuperação, convites, configurações persistidas e interface conectada |
| 2 — dados e integrações | 20–30% | Importação e métricas persistidas, Kommo/Reportei autorizados e jobs reais |
| 3 — diagnóstico | 25–35% | Persistência, metodologia oficial, versionamento e processamento validado |
| 4 — indicadores e prioridades | 25–35% | Indicadores reais, critérios aprovados, consultas e recomendações explicáveis |
| 5 — execução e metas | 25–35% | Metas/planos/evidências persistidos, notificações e histórico real |
| 6 — operação consultiva | 20–30% | Carteira/atribuições/capacidade e apoio persistidos, permissões e revisões |
| 7 — gamificação e planos | 15–25% | Eventos idempotentes e regras de XP aprovadas, limites reais por plano; cobrança automática não presumida |
| 8 — IA | Fora do MVP inicial | Prévia visual existente; serviço real posterior e condicionado a fontes/permissões/aprovações |
| 9 — governança | 20–30% | Auditoria consultável, políticas aprovadas, retenção, solicitações e operação/recuperação |
| 10 — CRM comercial | 5–15% | Domínio de leads/funis/oportunidades/propostas e conversão; o kanban atual é da carteira |
| 11 — ICF Work | 5–15% | Contratos/projetos/tarefas/subtarefas, calendário e equipes em dados persistidos |
| 12 — execução e inteligência | 0–10% | Vínculos autorizados e rastreáveis entre tarefas e diagnóstico/metas/indicadores |
| 13 — automação/transição | 0–5% | Modelos/recorrências, migração reconciliada e aceites; automação avançada fica pós-MVP |

## Ordem de continuidade

1. Fechar fundação de identidade, acessos e estrutura; ligar o frontend ao primeiro fluxo persistido.
2. Entregar CRM comercial manual e operação interna por incrementos.
3. Persistir e integrar o fluxo cliente de dados, diagnóstico, metas e execução.
4. Concluir notificações, governança, migração mínima, testes E2E, deploy e piloto.

Login, sessão, cadastro, confirmação, recuperação e convites foram implementados no backend. Em 2026-12-16, a interface opt-in passou a conectar as telas de conta, o aceite de convite por link e a consulta de empresa e filiais à API, além de manter a gestão de convites, membros e suporte temporário. A suíte completa passou com 51 testes no PostgreSQL de testes. Ainda faltam envio externo de e-mails, validação da jornada em staging, revisão final da matriz de permissões e demais fluxos de estrutura. A faixa estimada acima permanece como referência para o escopo ampliado. Uma data de entrega depende da capacidade semanal, da metodologia e dos mapeamentos comerciais.

O modo conectado também ganhou rotas próprias para Management e Portal do Cliente, com vínculos avaliados separadamente no servidor. A migration `BusinessDomain` criou 118 tabelas de domínio com RLS forçada. A suíte passou com 53 testes no PostgreSQL isolado, incluindo a separação dos ambientes. Ainda faltam aplicação em staging Supabase e operações persistidas dos módulos de negócio. Consulte [domínio e ambientes](DOMINIO_E_AMBIENTES.md).
