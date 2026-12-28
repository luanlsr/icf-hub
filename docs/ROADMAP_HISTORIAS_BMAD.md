# Roadmap BMAD — histórias e metas de entrega

**Estado:** proposta de planejamento, não compromisso de calendário.  
**Base:** 19 épicos e 82 histórias existentes nos documentos do backlog.  
**Regra de execução atual:** frontend navegável e dados simulados; nenhuma integração real ou dado de cliente até fechar as decisões e gates de segurança.

## Correção do inventário

O inventário dos épicos 1–13 tem **61 histórias**. Os épicos novos 14–19 acrescentam **21 histórias**. Total: **82 histórias**. O número 47 citado antes representa o inventário histórico dos épicos 1–9, antes de somar as 14 histórias dos épicos 10–13.

As histórias existentes dos épicos 1–13 estão em [`epics.md`](../_bmad-output/planning-artifacts/epics.md). As histórias 14–19 estão em [`EPICOS_HISTORIAS_INTELIGENCIA_ILIMIT.md`](EPICOS_HISTORIAS_INTELIGENCIA_ILIMIT.md). Este roadmap as ordena e propõe metas; não duplica requisitos.

## Metas de entrega propostas

| Marco | Janela provisória | Meta verificável | Escopo principal | Gate para avançar |
|---|---|---|---|---|
| M0 — Fechar ciclo no mock | Semanas 1–2 após T0 | Uma ação do funil permite registrar medição posterior; baseline e resultado comparáveis aparecem com fonte, janela e diferença; ausência de medida fica explícita. | 14.1–14.2 | Casos de taxa, contagem, zero, ausência e escopos incompatíveis revisados. |
| M1 — Relatório e contexto | Semanas 3–4 após T0 | Relatório semanal de exemplo reúne funil, M1/M2, cobertura, gargalo, ação e estado da medição; linguagem informa limites sem alegar causalidade. | 14.3, 18.1–18.2 | Revisão do conteúdo e rótulos mock com produto/iLimit. |
| M2 — Pacote de piloto simulado | Semanas 5–6 após T0 | Critérios da candidata, contrato de dados fictício, fluxo de prévia/reconciliação e rotina de quatro semanas estão demonstráveis. | 15.1–15.2, 16.1, 16.4 | Decidir se CSV atende ao piloto e escolher uma candidata. Nenhuma importação real antes dos gates. |
| M3 — Fundação de piloto | 6–10 semanas, condicionais | Fluxos de acesso, tenant/filial, autorização, auditoria, homologação e recuperação têm evidência; piloto pode ser autorizado com recorte definido. | Concluir 1 e 9; completar gates 15.2, 19.4 | Aprovação de segurança, privacidade, responsável da loja e autorização de compartilhamento. Se faltar um gate, o prazo desloca. |
| M4 — Piloto e decisão de conexão | Quatro semanas após M3 | Quatro revisões semanais registradas, números reconciliados, resultado/limitações documentados e decisão de continuar/ajustar/parar registrada. | 15.3; 16.2 ou 16.3 somente se a fonte for aprovada | Aceite da loja e da iLimit. CSV pode ser o caminho se aprovado; conector não é pré-requisito presumido. |
| M5 — Método e operação integrada | Após aprovação do Manual; estimativa a refinar | Matriz versionada, evidências, revisão e publicação autorizada; operação interna vinculada à inteligência sem expor conteúdo interno. | 3, 6, 11, 12, 17 | Receber e aprovar Manual oficial, papéis de revisão e matriz de autorização. |
| M6 — Escala funcional e lançamento | Após M4/M5; estimativa a refinar | CRM/Work, migração, Coach, XP e oferta passam por critérios próprios e checklist antes de ativação comercial. | 7, 8, 10, 13, 16.2–16.3, 18.3–18.4, 19.1–19.4 | Aprovar fontes, regras, preço/limites e evidências operacionais. |

**T0** é a data de kickoff ainda não definida. As janelas são alvos em semanas corridas para dar sequência ao trabalho, com atividades mock e decisões da iLimit em paralelo. M3–M6 não são datas prometidas. A estimativa precisa ser revisada quando soubermos equipe, dedicação e capacidade de homologação.

**Progresso dos marcos — 2026-12-23:** 14.1–14.3, 15.1–15.3, 16.1, 17.1, 18.1–18.2 e 19.4 implementadas na demonstração local. A área Manual ICF registra versões e matriz editável sem relações presumidas; não altera scores. O Management avalia candidatas sem iniciar piloto, registra provas sintéticas e acompanha quatro semanas; mantém também checklist de prontidão com evidência, dono e decisão bloqueada por pendências. A importação reconcilia decisões de lote, a navegação do Portal usa cinco grupos e funil/metas mostram fonte e cobertura. Build de produção passou; interação no navegador ainda não validada.

## Ordem por épico

| Épico | Histórias no backlog | Prioridade | Objetivo/saída | Dependência ou bloqueio |
|---|---|---|---|---|
| 1 — Acesso seguro | 1.1–1.8 | P0, gate | Completar conta, convite, onboarding, escopo e suporte autorizado. | Integração e validação em homologação antes do piloto. |
| 2 — Dados confiáveis | 2.1–2.7 | P0 | Manter entrada mock/importação, origem, período e estados confiáveis; depois habilitar fonte aprovada. | Fonte, campos e acesso ainda dependem de decisão. |
| 3 — Diagnóstico ICF | 3.1–3.5 | P2, bloqueado em método | Questionário e diagnóstico explicável, versionado e revisável. | Manual oficial, perguntas, pontuação e evidências aprovados. |
| 4 — Prioridades | 4.1–4.4 | P0 | Indicadores, filtros, prioridade explicável e suporte contextual. | Limiares e confiança oficiais ainda não aprovados. |
| 5 — Metas e execução | 5.1–5.5 | P0 | Metas e planos acompanháveis com evidências e alertas. | Regras oficiais para indicadores e alertas; mock pode avançar. |
| 6 — Carteira e apoio | 6.1–6.5 | P2 | Carteira, atribuição, revisão e pedidos de apoio internos. | Papéis e matriz de autorização. |
| 7 — XP e planos | 7.1–7.4 | P3 | Gamificação e planos consistentes com regras aprovadas. | XP, catálogo, preço e limites pendentes. |
| 8 — IA aprovada | 8.1–8.3 | P3 | Análise contextual com fontes e aprovação humana. | Fontes autorizadas, modelo e governança. |
| 9 — Privacidade e trilha | 9.1–9.6 | P0, gate | Solicitações, retenção, auditoria e incidentes operáveis. | Política, escopos e validação operacional. |
| 10 — CRM iLimit | 10.1–10.4 | P2 | CRM interno persistido com conversão controlada. | 1/9 e capacidades internas aprovadas. |
| 11 — Clientes e Work | 11.1–11.4 | P2 | Contratos cadastrais, projetos, tarefas e entregas internas. | 1/9; vínculo de conteúdo ao cliente exige autorização. |
| 12 — Operação ↔ ICF | 12.1–12.2 | P2 | Vínculos autorizados entre entregas e inteligência ICF. | 11.2–11.4 e capacidades dos épicos 3–5. |
| 13 — Automação/migração | 13.1–13.4 | P3 | Modelos, automações e transição reconciliada. | CRM/Work manuais utilizáveis; fonte por entidade definida. |
| 14 — Medir e reportar | 14.1–14.3 | P0, próximo | Fechar ciclo antes/depois e relatório semanal mock revisável. | Comparabilidade do indicador; sem alegar causalidade. |
| 15 — Piloto | 15.1–15.3 | P1, gate | Preparar seleção, carga inicial e quatro semanas de acompanhamento. | Autorização, segurança e decisão CSV/conector. |
| 16 — Fontes e contingência | 16.1–16.4 | P1 | Provas técnicas e exportação padrão sem acesso. | Escolha de fornecedor, acesso e escopos aprovados para produção. |
| 17 — Manual ICF | 17.1–17.3 | P2, bloqueado em método | Versionar matriz, registrar evidências e revisar/publicar. | Manual e regras oficiais. |
| 18 — Portal comercial | 18.1–18.4 | P0/P2 | Navegação, contexto de dados, alertas e indicadores disponíveis. | Alertas e métricas derivadas dependem de definições aprovadas. |
| 19 — Coach, XP e oferta | 19.1–19.4 | P3, gate | Contexto autorizado, eventos XP, decisão comercial e checklist. | Aprovação de dados, regras e oferta; gates de 1/9. |

## Fluxo de desenvolvimento das histórias

1. Confirmar dependências e decisões abertas no épico antes de declarar uma história `ready-for-dev`.
2. Selecionar uma história de cada vez e aplicar BMAD Create Story com o ID, critérios de aceite, contexto do repositório, pontos de integração, tarefas, validação e referências.
3. Implementar primeiro histórias mock que não dependem de regra pendente. Registrar resultados de validação e ajustar a próxima história com o aprendizado.
4. Mover estado no `sprint-status.yaml` só com evidência: `in-progress` ao iniciar, `review` ao concluir a implementação e `done` após revisão/aceite. O backlog atual não inclui um `sprint-status.yaml` inicializado.
5. Reestimar a cada sprint de duas semanas; histórias bloqueadas por decisão não entram como compromisso de entrega.

## Decisões necessárias para datas comprometidas

- Data real de início (T0), dias úteis disponíveis e feriados a considerar.
- Pessoas e dedicação por função (produto, frontend, backend, QA/segurança e operação iLimit).
- Tamanho e duração de sprint; proposta inicial é duas semanas.
- Quem responde às decisões do Manual, catálogo, acesso, piloto, preço/limites e critérios de alertas, e em que data.

