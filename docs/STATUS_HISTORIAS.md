# Status das histórias do ICF Hub

**Atualizado em:** 2026-12-23  
**Fonte:** histórias dos Épicos 1–13 em [`epics.md`](../_bmad-output/planning-artifacts/epics.md), histórias 14–19 em [`EPICOS_HISTORIAS_INTELIGENCIA_ILIMIT.md`](EPICOS_HISTORIAS_INTELIGENCIA_ILIMIT.md), e panorama em [`MVP_STATUS.md`](MVP_STATUS.md).

## Como ler

- `[x]` Implementação registrada e build de produção aprovado. Pode se referir a fluxo local/de teste; a nota explicita os gates de produção ainda existentes.
- `[ ]` História ainda não está fechada. A nota `parcial/mock` indica que há interface ou fluxo demonstrativo, mas critérios de integração, segurança, operação ou regra de negócio continuam pendentes.
- Histórias 1–13 não recebem marca de concluída sem evidência de fechamento por história. O panorama estima avanço parcial de vários desses épicos, mas não declara seus critérios completos.

## Épico 1 — Entrar e configurar o espaço da empresa com segurança

- [x] **1.1** Inicializar o workspace do ICF Hub — fronteiras frontend-first documentadas, ESLint 9 configurado, lint passou com 0 erros e build passou. Ver [história BMAD 1.1](../_bmad-output/implementation-artifacts/1-1-initialize-workspace.md).
- [x] **1.2** Criar conta e acessar o sistema — cadastro, confirmação, recuperação, login e sessão conectados exercitados localmente; envio externo de mensagens e staging pendentes.
- [x] **1.3** Criar o espaço isolado da empresa — criação do primeiro tenant, membership do proprietário e RLS validados no PostgreSQL de teste; aplicação em ambiente de implantação pendente.
- [x] **1.4** Configurar dados básicos e segmento — formulário conectado à API salva configuração e progresso; staging pendente.
- [x] **1.5** Configurar filiais e visão da matriz — API consulta e mantém unidades com filtragem por acesso; homologação em ambiente de implantação pendente.
- [x] **1.6** Convidar usuários e atribuir escopos — API valida role, filial, validade, aceite idempotente e revogação; Portal conectado cria convite e copia link para compartilhamento manual, conforme decisão de 2026-12-23. E-mail externo não é requisito desta história. A matriz geral de roles segue pendente para demais módulos. Ver [convites e associação](INVITATION_ACCESS.md) e [história BMAD 1.6](../_bmad-output/implementation-artifacts/18-invitation-acceptance.md).
- [x] **1.7** Concluir onboarding com progresso e retomada — fluxo responsivo demonstrativo e progresso de configuração conectado à API; staging pendente.
- [x] **1.8** Conceder acesso temporário de suporte — consulta de leitura para empresa e estrutura verifica papel Suporte da iLimit, concessão ativa, escopo e expiração no servidor, com auditoria e isolamento de tenant. Dados e governança ainda não têm consultas de suporte. Ver [história BMAD 1.8](../_bmad-output/implementation-artifacts/1-8-support-access.md).

## Épico 2 — Reunir dados confiáveis da empresa

**Execução adiada por decisão do solicitante.** Retomar após os incrementos do épico 3. Permanecem PDF, conectores Kommo/Reportei, sincronizações e proveniência das fontes externas. Os checkboxes preservam a conclusão efetiva de cada história.

- [x] **2.1** Inserir dados e métricas manualmente — modo conectado grava versões com origem, período, filial e responsável autenticado. API valida acesso e conflito de versão, com auditoria e RLS. Dimensão é um rótulo declarado, sem cálculo metodológico.
- [ ] **2.2** Importar arquivos empresariais — CSV e XLSX com validação e aplicação assíncronas em fila persistida, com retomada. PDF pendente de contrato de extração.
- [ ] **2.3** Corrigir e reenviar dados rejeitados — CSV e XLSX identificam linha e motivo, vinculam versões corrigidas e preservam valores já aceitos. PDF pendente.
- [ ] **2.4** Conectar uma conta Kommo — bloqueada por fornecedor, conta e autorização.
- [ ] **2.5** Conectar uma conta Reportei — bloqueada por fornecedor, conta e autorização.
- [ ] **2.6** Acompanhar sincronizações e reprocessar falhas — parcial/mock: estados e falhas simulados; jobs e reprocessamento reais pendentes.
- [ ] **2.7** Consultar origem e histórico dos dados — versões, responsável, lote, linha e hash disponíveis para entrada manual, CSV e XLSX conforme aplicável. Sincronizações e estados das fontes externas seguem pendentes.

## Épico 3 — Concluir um diagnóstico ICF explicável

- [x] **3.1** Responder o questionário padrão — MVP provisório com rascunhos, retomada, revisão e evidências obrigatórias conectados. O conteúdo oficial aguarda aprovação do Manual ICF.
- [x] **3.2** Organizar as sete dimensões ICF — MVP com navegação por versão, estados de preenchimento e evidências pendentes. Correspondência oficial e critérios de suficiência aguardam o Manual ICF.
- [x] **3.3** Registrar evidências e contexto do diagnóstico — MVP com evidências textuais, fonte, período, responsável e revisões vinculadas. Anexos e governança de retenção seguem pendentes.
- [x] **3.4** Gerar diagnóstico por dimensão e consolidado — cobertura provisória por dimensão e consolidada implementada; cálculo metodológico oficial pendente. Ver [dívida técnica](TECHNICAL_DEBT_MVP.md).
- [x] **3.5** Revisar e versionar diagnósticos — revisão provisória conectada, justificativa e histórico imutável; matriz oficial e publicação permanecem como dívida técnica.

## Épico 4 — Entender prioridades e decidir o próximo passo

- [x] **4.1** Visualizar indicadores e evolução — Portal conectado apresenta séries autorizadas por indicador e filial, período, origem, atualização e versões. Sinaliza lacunas, sobreposições e mudanças de origem. Ver [história BMAD](../_bmad-output/implementation-artifacts/4-1-metric-evolution.md).
- [x] **4.2** Filtrar resultados por contexto — Portal conectado filtra os indicadores autorizados da empresa por filial, dimensão, responsável e período. Contexto restaurável por URL. Ver [história BMAD](../_bmad-output/implementation-artifacts/4-2-metric-filters.md).
- [x] **4.3** Apresentar uma prioridade explicável — pendências orientadas e seleção humana provisória por dimensão com cobertura, justificativa e histórico. Critérios oficiais seguem como dívida técnica. Ver [história BMAD](../_bmad-output/implementation-artifacts/4-3-explainable-priority.md).
- [x] **4.4** Consultar recomendações e solicitar apoio — MVP conectado à prioridade selecionada, com solicitação persistida e criação de plano em rascunho. Recomendações provisórias. Ver [história BMAD](../_bmad-output/implementation-artifacts/4-4-guidance-support.md).

## Épico 5 — Transformar prioridades em execução e evolução

- [x] **5.1** Criar metas relacionadas ao diagnóstico — metas qualitativas conectadas com dimensão, período, escopo e vínculo opcional à versão da prioridade. Ver [história BMAD](../_bmad-output/implementation-artifacts/5-1-diagnostic-goals.md).
- [x] **5.2** Criar plano de ação com responsáveis e prazos — planos conectados ao diagnóstico ou meta, com ações por dimensão, responsáveis autorizados, prazos e prioridade informada. Ver [história BMAD](../_bmad-output/implementation-artifacts/5-2-action-plans.md).
- [x] **5.3** Executar tarefas e registrar evidências — execução conectada com evidência textual, autorização, histórico e auditoria. Ver [história BMAD](../_bmad-output/implementation-artifacts/5-3-action-execution.md).
- [x] **5.4** Identificar riscos e atrasos — sinalização conectada por prazo e estado, com regra provisória identificada. Ver [história BMAD](../_bmad-output/implementation-artifacts/5-4-action-risks.md).
- [x] **5.5** Acompanhar progresso e notificações — progresso por ações e metas vinculadas, caixa interna persistida, entrega e leitura rastreáveis. Ver [história BMAD](../_bmad-output/implementation-artifacts/5-5-progress-notifications.md).

## Épico 6 — Acompanhar a carteira e acionar apoio iLimit

- [x] **6.1** Visualizar carteira de empresas — carteira autorizada, avaliações informadas, evolução e pendências. Ver [história BMAD](../_bmad-output/implementation-artifacts/6-1-portfolio.md).
- [x] **6.2** Atribuir empresas a consultores — atribuição persistida com escopo, justificativa e histórico. Ver [história BMAD](../_bmad-output/implementation-artifacts/6-2-assignments.md).
- [x] **6.3** Revisar diagnósticos e comentar planos — consulta autorizada e registros consultivos com autoria e contexto. Ver [história BMAD](../_bmad-output/implementation-artifacts/6-3-consultative-review.md).
- [x] **6.4** Acompanhar capacidade e entregas consultivas — carga por consultor, limites declarados e pendências. Ver [história BMAD](../_bmad-output/implementation-artifacts/6-4-consultant-capacity.md).
- [x] **6.5** Gerenciar solicitações de apoio — fila compartilhada, transições auditadas e retorno ao cliente. Ver [história BMAD](../_bmad-output/implementation-artifacts/6-5-support-management.md).

## Épico 7 — Manter consistência com gamificação e planos

- [x] **7.1** Registrar XP, missões e conquistas — conclusão com evidência gera evento idempotente quando existe regra publicada. Ver [história BMAD](../_bmad-output/implementation-artifacts/7-1-engagement.md).
- [x] **7.2** Consultar plano e limites contratados — consulta de versões e recursos com bloqueio de novas operações conforme contrato. Ver [história BMAD](../_bmad-output/implementation-artifacts/7-2-subscriptions.md).
- [x] **7.3** Solicitar upgrade ou apoio contratado — pedidos persistidos e aprovação administrativa auditada. Ver [história BMAD](../_bmad-output/implementation-artifacts/7-3-subscription-requests.md).
- [x] **7.4** Administrar planos e recursos — publicação de versões imutáveis, regras e histórico por governança. Ver [história BMAD](../_bmad-output/implementation-artifacts/7-4-catalog-governance.md).

## Épico 8 — Acelerar decisões com IA aprovada

- [x] **8.1** Habilitar recursos de IA por plano — recurso `ai_coach` exige contrato ativo e acesso administrativo. Processamento local provisório. [História](../_bmad-output/implementation-artifacts/8-1-coach-entitlements.md)
- [x] **8.2** Gerar análise contextualizada com fontes — resumo local versionado de cobertura, com período, origem e limitações. [História](../_bmad-output/implementation-artifacts/8-2-coach-sources.md)
- [x] **8.3** Sugerir ações com aprovação humana — revisão auditada e aplicação idempotente em meta, diagnóstico, plano, tarefa ou notificação interna. [História](../_bmad-output/implementation-artifacts/8-3-coach-approval.md)

## Épico 9 — Controlar privacidade, governança e rastreabilidade

- [x] **9.1** Solicitar exportação e correção de dados — fluxo conectado MVP para filiais, com finalidade, base informada e revisão independente.
- [x] **9.2** Solicitar anonimização e exclusão — MVP cobre cópias exportadas e o campo responsável da filial mediante revisão independente e política específica para o campo original. Demais dados aguardam inventário e políticas.
- [x] **9.3** Classificar dados e aplicar retenção — políticas versionadas para cópias e responsável da filial; descarte de cópias manual ou horário. Tratamento do responsável exige solicitação aprovada e prazo expirado. Demais classes pendentes.
- [x] **9.4** Consultar trilhas de auditoria — consulta administrativa isolada por empresa, somente leitura e com registro da consulta.
- [x] **9.5** Registrar incidentes e acessos indevidos — incidentes acompanhados manualmente e negativas de membros persistidas com alerta no painel. Tentativas externas permanecem nos logs do servidor; notificações externas pendentes.
- [x] **9.6** Gerenciar aprovação de operações de privacidade — revisão por outro administrador, justificativa e bloqueio de execução sem aprovação.

## Épico 10 — Operar o CRM comercial interno

- [x] **10.1** Cadastrar leads, contatos e empresas prospectadas — cadastro conectado, busca, paginação, origem, responsável e sinalização de duplicidades.
- [x] **10.2** Configurar funis e negociar oportunidades — etapas ordenáveis, retirada com mapeamento confirmado, atualização e histórico de movimentação.
- [x] **10.3** Registrar propostas e próximos contatos — versões, PDF limitado e protegido, agenda e conclusão sem envio externo.
- [x] **10.4** Converter negócio e acompanhar resultados comerciais — conversão idempotente, relatório por período, responsável, funil e moeda e vínculo consentido a tenant existente por convite temporário direcionado.

## Épico 11 — Gerir clientes, contratos e trabalho interno
 
- [x] **11.1** Manter clientes e contratos cadastrais — cadastro conectado de clientes internos, serviços, contratos, documentos e histórico. Vínculo ao tenant usa consentimento da 10.4.
- [x] **11.2** Planejar projetos e entregas — projetos, equipes, responsáveis, marcos e prazos persistidos; edição com revisão e conflito.
- [x] **11.3** Executar tarefas em lista, Kanban e calendário — visões conectadas a tarefas, subtarefas, checklist e histórico, com edição por formulário.
- [x] **11.4** Acompanhar evidências, equipes e capacidade — comentários, PDFs internos, compartilhamento confirmado e revogável, equipes e carteira com atribuição ativa. Capacidade declarada no Management.

## Épico 12 — Conectar operação à inteligência ICF

- [x] **12.1** Vincular execução a diagnóstico, dimensões e planos — vínculo interno autorizado, versionado e revogável. [História](../_bmad-output/implementation-artifacts/12-1-work-intelligence-links.md).
- [x] **12.2** Acompanhar evidências e resultados associados — painel por período, origem e versão, com limites explícitos. [História](../_bmad-output/implementation-artifacts/12-2-work-results.md).

## Épico 13 — Automatizar e migrar a operação com controle

- [x] **13.1** Reutilizar modelos e recorrências — modelos versionados, prévia e recorrência diária com pausa. [História](../_bmad-output/implementation-artifacts/13-1-work-blueprints.md).
- [x] **13.2** Executar automações aprovadas — regras internas aprovadas, deduplicação e histórico de execução. [História](../_bmad-output/implementation-artifacts/13-2-work-automation.md).
- [x] **13.3** Importar e reconciliar Kommo/ClickUp — CSV autorizado com mapeamento, prévia, referências e reversão protegida. Conectores diretos aguardam autorização. [História](../_bmad-output/implementation-artifacts/13-3-work-import.md).
- [ ] **13.4** Concluir transição operacional — controles e teste de retorno implementados. Aceite da equipe com lotes reais autorizados permanece pendente. [História](../_bmad-output/implementation-artifacts/13-4-work-transition.md).

## Épico 14 — Medir o resultado das ações e emitir relatório semanal

- [x] **14.1** Registrar medição posterior da ação — implementada no mock local.
- [x] **14.2** Comparar linha de base e resultado observado — comparação mensal implementada, sem alegar causalidade.
- [x] **14.3** Consolidar relatório semanal revisável — relatório local editável, sem envio externo.

## Épico 15 — Preparar e conduzir o piloto de quatro semanas

- [x] **15.1** Registrar critérios e candidatura do piloto — seleção demonstrativa; não inicia piloto real.
- [x] **15.2** Definir o contrato de dados e reconciliar a carga inicial — importação CSV e reconciliação demonstrativas.
- [x] **15.3** Acompanhar as quatro semanas do piloto — acompanhamento demonstrativo; não usa cliente real.

## Épico 16 — Validar conexões e oferecer caminhos de contingência

- [x] **16.1** Documentar prova técnica e autorização por fonte — registro de prova sintética, sem credencial ou conexão.
- [ ] **16.2** Propor caminho de vendas/CRM — registro e aprovação de decisões implementados; faltam fornecedor, acesso e escopos reais da iLimit.
- [ ] **16.3** Avaliar fontes de mídia após vendas/CRM — decisão de mídia vinculada à versão de vendas, com aviso de reavaliação quando alterada; faltam evidências e aprovação reais.
- [x] **16.4** Usar exportação padronizada quando não houver acesso — fluxo demonstrativo CSV; uso real aguarda gates de segurança.

## Épico 17 — Governar o Manual ICF e o diagnóstico

- [x] **17.1** Registrar a versão oficial do Manual e matriz de correspondência — estrutura mock editável; método oficial não validado.
- [ ] **17.2** Modelar avaliação com evidência e contraprova — registros implementados; falta validar os critérios com o Manual oficial.
- [ ] **17.3** Revisar e publicar diagnóstico autorizado — aprovação vinculada às evidências e à prioridade revisadas; alterações exigem nova revisão. Falta a matriz oficial de autorização.

## Épico 18 — Completar leitura comercial e experiência do Portal

- [x] **18.1** Simplificar navegação e linguagem do cliente — navegação mock reorganizada; rótulos aguardam validação.
- [x] **18.2** Exibir contexto, cobertura e atualização dos indicadores — origem/cobertura contextualizadas no mock.
- [x] **18.3** Apresentar alertas explicáveis com dados suficientes — regras configuráveis aprovadas por gestor e cobertura obrigatória; critérios oficiais ainda não cadastrados.
- [ ] **18.4** Completar indicadores de atendimento, vendedor e produto — registros individuais versionados por filial, origem e período implementados e testados. Faltam definições e cadastro de referência aprovados para cobertura completa.

## Épico 19 — Completar governança de Coach, XP e oferta

- [x] **19.1** Vincular contexto autorizado ao Coach — contexto de diagnóstico restrito ao gestor, validado por execução e período, com revisão humana.
- [x] **19.2** Relacionar XP a execução verificada — revisão explícita, regras publicadas, limites e reversão idempotente implementados.
- [x] **19.3** Registrar decisão de oferta e limites — catálogo com aprovação administrativa, vigência e consulta implementado; sem cobrança.
- [x] **19.4** Liberar piloto ou lançamento após gates — checklist e decisão mock; não habilita produto.

## Resumo

- **70 histórias** têm implementação registrada e estão marcadas `[x]`, incluindo escopos locais provisórios.
- **12 histórias** permanecem `[ ]`; algumas têm implementação técnica e aguardam aceite ou dependências externas.
- Os checkboxes dos Épicos 14–19 indicam conclusão do escopo demonstrativo descrito, não aceite de produção.
- O build de produção mais recente passou com aviso de fallback do SWC nativo do Windows. Interação de navegador não foi verificada.

## Validação dos Épicos 12 e 13

- Suíte .NET com PostgreSQL isolado aprovada com 78 testes.
- Build Next.js de produção, TypeScript e lint dos arquivos alterados aprovados. O build mantém avisos de lint em telas existentes.
- A API ainda reporta avisos de vulnerabilidade em dependências NuGet existentes. Revisar antes da implantação.
- A história 13.4 aguarda aceite da equipe com lotes reais autorizados. Os controles locais de retorno e registro estão implementados.

## Validação dos Épicos 16 a 19

- A vinculação de decisões de conexão e revisões de diagnóstico foi validada com 78 testes .NET/PostgreSQL, incluindo nova aprovação após mudança de evidência ou prioridade. TypeScript e lint dos arquivos alterados passaram.

- A granularidade individual da 18.4 foi validada na suíte local. A leitura respeita as filiais autorizadas e os registros usam identificadores pseudonimizados. Alertas individuais aguardam critérios de cobertura aprovados.
- TypeScript, lint dos arquivos alterados e sete testes de indicadores passaram.

- Suíte .NET com PostgreSQL isolado aprovada com 78 testes, sem ignorados. Uma execução anterior teve timeout na captura de e-mail e outra revelou dependência de estado no teste de conexões, corrigida na preparação do teste.
- Build Next.js de produção, TypeScript, lint dos arquivos alterados e seis testes de indicadores aprovados. O build mantém avisos de lint em telas existentes.
- Permanecem avisos NuGet de vulnerabilidade, incluindo gravidade alta em System.Security.Cryptography.Pkcs. Revisar antes da implantação.
- A validação foi local. A navegação em navegador e a aplicação das migrations em ambiente remoto não foram verificadas.
