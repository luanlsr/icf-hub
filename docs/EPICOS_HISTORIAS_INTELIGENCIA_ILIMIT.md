# Épicos e histórias — inteligência comercial iLimit

**Escopo:** decomposição das pendências do [plano de inteligência comercial](PLANO_INTELIGENCIA_COMERCIAL_ILIMIT.md), alinhada ao PRD vigente, à arquitetura e às decisões registradas. Os épicos 1–13 existentes são preservados. Este recorte acrescenta os épicos 14–19 e não declara as partes planejadas como implementadas.

**Estado atual:** funil, importação mensal CSV, metas M1/M2, estimativa de leads e gargalo preliminar estão disponíveis na demonstração local. As novas histórias começam onde esse trabalho termina. Nenhuma história deste documento autoriza dados reais, conector ativo, fórmula oficial, pontuação ICF ou publicação para cliente sem os gates indicados.

## Sequência e dependências

1. **Épico 14 — Medir ações e reportar evolução:** pode começar em JSON/mock; base para o relatório semanal.
2. **Épico 15 — Preparar e conduzir o piloto:** preparação pode usar dados fictícios; execução real aguarda isolamento, autorização da loja e aprovação do formato.
3. **Épico 16 — Validar conexões e contingência:** iniciar provas técnicas com dados sintéticos; qualquer conexão real aguarda aprovação de fonte, escopo e segurança.
4. **Épico 17 — Governar o Manual ICF:** descoberta e modelagem conceitual; pontuação e publicação aguardam Manual oficial aprovado.
5. **Épico 18 — Completar a experiência comercial do cliente:** estados de UI podem avançar com mocks; limiares e alertas aguardam definições e dados confiáveis.
6. **Épico 19 — Completar operação e oferta:** inventário e prévias demonstrativas; ativação de Coach, XP oficial, planos, preço ou cobrança depende de regras e aprovação.

## Épico 14: Medir o resultado das ações e emitir relatório semanal

**Valor:** fechar o ciclo entre funil, meta, prioridade, execução e resultado, mantendo período, fonte e limitações visíveis.
**Dependências:** Épicos 2, 4 e 5; linha de base comercial já registrada no Plano demonstrativo.

### História 14.1: Registrar medição posterior da ação

Como responsável por uma ação comercial, quero registrar uma medição posterior para acompanhar o indicador que motivou a ação.

**Aceite:**

- Dada uma ação com linha de base comercial, quando registro resultado, informo valor, unidade, período observado, data e fonte.
- O formulário valida número e unidade, aceita zero como resultado válido e distingue ausência de medição.
- A medição fica ligada à mesma unidade, período e indicador da linha de base; incompatibilidades são sinalizadas e não são comparadas silenciosamente.
- Se não houver medição, a ação pode ser marcada como pendente de medição sem inventar resultado.
- No modo atual, persistência continua no JSON local e a interface identifica o registro como demonstração.

### História 14.2: Comparar linha de base e resultado observado

Como gestor, quero comparar o antes e depois de uma ação para avaliar a mudança observada.

**Aceite:**

- Dada uma linha de base e uma medição comparável, a tela mostra ambos os valores, períodos, fonte e diferença na unidade adequada.
- Para taxa, a diferença é apresentada em pontos percentuais quando a unidade e a definição forem compatíveis.
- Se indicador, unidade, escopo ou janela diferirem, a tela apresenta os registros lado a lado e explica por que não calculou uma diferença.
- A interface descreve mudança observada e não atribui causalidade à ação.
- Histórico preserva medições anteriores e identifica quem registrou cada medição na persistência disponível.

**Implementação demonstrativa — 2026-12-22:** linha de base vinculada à ação, registro estruturado com mês/valor/fonte e histórico local concluídos. Comparação mensal posterior exibe mudança em unidades ou pontos percentuais; janela sem formato mensal e mês que não sucede a base são sinalizados. `npm.cmd run build` passou. A demonstração continua sem teste de interação de navegador nesta entrega.

### História 14.3: Consolidar relatório semanal revisável

Como consultor iLimit, quero preparar um relatório semanal com funil, metas, qualidade da base e ações para revisar com a loja.

**Aceite:**

- O relatório reúne período, unidade, fonte, data de atualização, cobertura, funil, M1/M2, distância das metas, gargalo disponível, ação, responsável, prazo e resultado medido ou pendente.
- A sequência de análise é volume, qualidade e conversão; se um estágio necessário estiver sem base suficiente, o relatório solicita o dado e não publica uma conclusão para esse estágio.
- Números incompletos, estimados e simulados são rotulados; o relatório não os mistura com dados medidos.
- O usuário pode revisar e editar o texto antes de marcar como pronto; gerar o relatório não o envia para fora do sistema.
- A versão demonstrativa usa exclusivamente fixtures fictícias.

**Implementação demonstrativa — 2026-12-22:** relatório semanal comercial adicionado à área Relatórios com filtros de semana, mês e unidade; resume cobertura, origem/atualização, volumes do funil, M1/M2, leitura preliminar, ações e estado de medição. O texto pode ser editado e salvo como rascunho ou marcado como pronto para revisão no JSON local. Mudança nos dados invalida o estado pronto e pede nova revisão. O relatório identifica explicitamente que o funil mock atual tem granularidade mensal e não é enviado automaticamente. `npm.cmd run build` passou; interação de navegador não foi verificada nesta entrega.

## Épico 15: Preparar e conduzir o piloto de quatro semanas

**Valor:** validar utilidade, qualidade de dados e rotina de decisão com uma empresa autorizada, sem tratar uma candidata como piloto confirmado.
**Dependências:** Épicos 1, 2, 14 e 16; gates de homologação descritos em `docs/PLANO_INTELIGENCIA_COMERCIAL_ILIMIT.md`.

### História 15.1: Registrar critérios e candidatura do piloto

Como responsável de produto iLimit, quero comparar candidatas e registrar a decisão para selecionar um piloto viável.

**Aceite:**

- A ficha registra responsável, unidades candidatas, disponibilidade de vendas datadas, vínculo a lead, histórico recuperável, exportação possível e conferência semanal.
- RD é apresentada apenas como candidata citada no documento, sem estado de seleção automática.
- A decisão registra aprovador, data, justificativa, restrições de escopo e pendências.
- Sem responsável, autorização de compartilhamento ou dados mínimos para a pergunta de conversão, o piloto permanece bloqueado ou tem seu recorte explicitamente reduzido.
- No mock, os exemplos são fictícios e não representam clientes reais.

**Implementação demonstrativa — 2026-12-22:** área Piloto iLimit adicionada somente ao Management. Registra candidata, responsável, unidades, condições de dados/rotina, autorização e recorte completo ou reduzido. A seleção fica bloqueada até cumprir os critérios; recorte reduzido exige aprovador e justificativa. A escolha salva no navegador não inicia as quatro semanas. RD não é pré-selecionada. `npm.cmd run build` passou.

### História 15.2: Definir o contrato de dados e reconciliar a carga inicial

Como responsável pelos dados do piloto, quero mapear e conferir a exportação antes de usá-la no relatório.

**Aceite:**

- Um mapeamento documenta campos, tipos, período, unidade, origem, chave de deduplicação e campos ausentes, sem fixar campos de produção antes da aprovação da iLimit.
- A prévia mostra válidos, rejeitados, ambiguidades e cobertura por etapa antes da confirmação.
- A conferência registra totais da fonte e da Hub, discrepâncias e decisão do responsável.
- Repetir o arquivo não duplica registros; rejeitar ou descartar o lote não altera o conjunto publicado.
- A história de produção exige autorização, tenant/filial validados no servidor, auditoria e teste de isolamento antes da entrada de dados reais.

**Implementação demonstrativa — 2026-12-22:** o contrato `funnel-csv-v1` explicita o modelo mensal/unidade e suas colunas. A prévia soma valores válidos por etapa e compara com as chaves existentes no Hub; diferenças só aparecem quando a correspondência cobre todas as linhas válidas. Confirmação e descarte exigem responsável e observação/justificativa, mantêm histórico local do lote e o descarte não altera os dados publicados. Lotes com erros não podem ser confirmados. `npm.cmd run build` passou; os caminhos mock não substituem os gates de segurança para dados reais.

### História 15.3: Acompanhar as quatro semanas do piloto

Como equipe iLimit e responsável da loja, queremos registrar as quatro revisões semanais e as decisões para avaliar a experiência.

**Aceite:**

- Cada semana registra participantes/responsáveis, período conferido, diferenças encontradas, hipótese, ação, medida esperada e decisão seguinte.
- A semana 1 estabelece fonte, cobertura e linha de base; semanas 2 e 3 acompanham ação e recortes comparáveis; semana 4 reconcilia e registra aceite ou motivo de encerramento.
- Falha de fonte ou reunião não é tratada como sucesso; o estado fica pendente e o motivo é registrado.
- O encerramento inclui decisão sobre continuar, ajustar ou parar, com responsável e justificativa.
- A execução real depende de piloto confirmado e autorização explícita da loja.

**Implementação demonstrativa — 2026-12-23:** Piloto iLimit permite acompanhar quatro semanas em JSON local com reunião, participantes, fonte/cobertura, período, discrepâncias, hipótese, ação, medida esperada e resultado. Validações variam por semana; reunião perdida exige motivo, semanas intermediárias exigem plano de ação e a semana 4 requer reconciliação e decisão. O ciclo só é apresentado como concluído após as quatro revisões e decisão final; isso não inicia piloto real.

## Épico 16: Validar conexões e oferecer caminhos de contingência

**Valor:** determinar como os dados chegam quando há acesso a sistemas e quando a loja só consegue fornecer exportações.
**Dependências:** histórias de catálogo e reconciliação do Épico 15; perguntas de fonte e acesso em `docs/PERGUNTAS_BLOQUEANTES.md`.

### História 16.1: Documentar prova técnica e autorização por fonte

Como responsável técnico iLimit, quero registrar capacidades e limites da fonte antes de propor uma conexão.

**Aceite:**

- A prova documenta entidade disponível, campos, histórico, paginação/limites, frequência, cancelamentos, relação lead-venda, permissões, revogação e resultado de reconciliação.
- A decisão separa conta central iLimit de conta do cliente e registra quem autoriza e opera cada modo.
- A UI de demonstração não guarda credenciais nem afirma que uma integração está conectada.
- A escolha e a ordem de fornecedores ficam pendentes quando não houver prova e decisão aprovadas.
- Qualquer prova real exige autorização do titular e credencial mantida fora do frontend, código e logs.

**Implementação demonstrativa — 2026-12-22:** em Piloto iLimit é possível registrar, sem credenciais, categoria da fonte, conta central/cliente, operador, autorizador pendente, campos, histórico, paginação/limites, leitura, revogação e reconciliação com fixtures. Cada registro é rotulado como prova sintética; salvar não ativa conexão nem aprova acesso real. `npm.cmd run build` passou.

### História 16.2: Propor caminho de vendas/CRM

Como equipe iLimit, quero avaliar uma fonte de vendas e CRM para obter eventos necessários ao funil.

**Aceite:**

- A prova indica se a fonte cobre lead, etapas, venda, data, unidade, origem, cancelamento e chave de vínculo, sem declarar cobertura inexistente.
- Resultados são comparados com a exportação original e registram lacunas e intervalo histórico.
- Falha, revogação e reprocessamento preservam o último resultado aceito e impedem duplicação.
- A especificação segue bloqueada para implementação real até a decisão da iLimit sobre fornecedor, conta central/individual e escopos.

### História 16.3: Avaliar fontes de mídia após vendas/CRM

Como analista iLimit, quero avaliar dados de mídia e campanhas depois de esclarecer o funil de vendas.

**Aceite:**

- A avaliação registra campanha/canal, investimento, período, unidade e possibilidade de cruzamento com as vendas.
- Custos derivados só são apresentados quando entradas, fórmula e janela forem aprovadas e identificadas; nenhum cálculo novo é presumido nesta história.
- Dados sem chave comparável permanecem em contexto separado e não são atribuídos a uma venda.
- A história real fica bloqueada até aprovação de fontes, acesso, métricas e critério de atribuição.

### História 16.4: Usar exportação padronizada quando não houver acesso

Como responsável da loja sem acesso concedido à integração, quero entregar um arquivo padronizado com retorno claro sobre a qualidade.

**Aceite:**

- O modelo e instruções identificam campos aprovados, formatos de data/número, unidade, período e responsável por exportar.
- A prévia informa linhas aceitas/rejeitadas, cobertura, duplicatas e campos ausentes antes de aplicar.
- O usuário recebe instrução para corrigir e reenviar rejeições sem acesso ao registro de outra empresa ou filial.
- Importação e consulta conectadas respeitam autorização server-side, auditoria e isolamento.
- O fluxo mock não inclui nomes ou dados de clientes reais.

## Épico 17: Governar o Manual ICF e o diagnóstico

**Valor:** alinhar a leitura comercial às regras oficiais do método e tornar evidências e limitações revisáveis.
**Dependências:** entrega do Manual oficial e aprovação da iLimit; segurança e revisão dos Epics 3, 4, 6 e 9.

### História 17.1: Registrar a versão oficial do Manual e matriz de correspondência

Como responsável metodológico, quero registrar a versão e relacionar dimensões, domínios e capacidades para revisar cobertura sem perder origem.

**Aceite:**

- A ficha mantém documento/origem, versão, data, aprovador e estado de vigência.
- A matriz pode representar as sete dimensões visíveis, nove domínios e 37 capacidades alegados pela diretriz, incluindo Financeiro, Pessoas e Governança, sem impor relações não aprovadas.
- Divergências, sobreposições e itens sem mapeamento são apresentados para revisão, sem publicação como regra oficial.
- Scores e cálculos atuais de demonstração continuam identificados como ilustrativos e não são convertidos em pontuação metodológica.

**Implementação demonstrativa — 2026-12-23:** a área Manual ICF do Management registra origem, versão, data, aprovador, estado e observações em JSON local. Cada rascunho contém slots para sete dimensões, nove domínios e 37 capacidades sem relações pré-preenchidas; Financeiro, Pessoas e Governança aparecem como nomes citados, com seis domínios pendentes de confirmação. A equipe pode editar nomes e relações e anotar divergências. Aprovação fica identificada como registro mock e não valida método, altera scores ou publica diagnóstico.

### História 17.2: Modelar avaliação com evidência e contraprova

Como auditor autorizado, quero registrar evidências e contraprovas para justificar uma avaliação.

**Aceite:**

- A avaliação permite associar pergunta/capacidade versionada, evidência, contraprova, fonte, período, responsável e comentário de revisão.
- Campos como Existe/Funciona/Produz, Integridade, Robustez, Fronteiras e Maçã Baixa só são aplicados após definição aprovada no Manual.
- Evidência ausente, conflito e insuficiência ficam explícitos e não geram resultado presumido.
- Alterar uma versão não modifica diagnósticos já publicados; vínculos preservam a versão revisada.

### História 17.3: Revisar e publicar diagnóstico autorizado

Como revisor iLimit, quero revisar diagnóstico e prioridade na mesma versão antes de disponibilizá-los ao cliente.

**Aceite:**

- A revisão registra revisor, data, versão, justificativa, evidências examinadas e estado de aprovação/rejeição.
- Diagnóstico e prioridade publicados referenciam a mesma versão e recorte de dados.
- Conteúdo interno não aparece no Portal sem permissão de compartilhamento explícita.
- Maturidade ICF, performance empresarial e XP permanecem separados.
- A história fica bloqueada para cálculo/publicação até validação formal do Manual e da matriz de autorização.

## Épico 18: Completar leitura comercial e experiência do Portal

**Valor:** facilitar que a loja encontre metas, qualidade da base e próxima ação e saiba quando o sistema ainda não pode concluir.
**Dependências:** dados comparáveis dos Epics 2/14; critérios aprovados quando a UI apresentar alerta como regra de negócio.

### História 18.1: Simplificar navegação e linguagem do cliente

Como usuário do Portal, quero encontrar Início, Diagnóstico, Plano, Dados e Conta com nomes compreensíveis.

**Aceite:**

- Os destinos existentes ficam agrupados nesses cinco rótulos ou em equivalentes aprovados pela iLimit.
- Teclado, foco, links, voltar/avançar e layout responsivo continuam funcionais.
- O Portal e o iLimit Management preservam shells e rotas próprios.
- Rótulos internos são sinalizados para validação quando a nomenclatura de negócio não estiver confirmada.

**Implementação demonstrativa — 2026-12-22:** navegação do Portal reorganizada em Início, Diagnóstico, Plano, Dados e Conta. Destinos existentes foram mantidos; o grupo atual abre automaticamente, os demais podem ser expandidos e o acesso rápido mobile mostra Início, Diagnóstico e Plano. Os rótulos ainda aguardam validação de produto/iLimit.

### História 18.2: Exibir contexto, cobertura e atualização dos indicadores

Como gestor da loja, quero ver de onde vem cada indicador e se os dados cobrem o período analisado.

**Aceite:**

- Funil, metas, conversão, leads necessários e tendência exibem unidade, período, origem, última atualização e cobertura aplicáveis.
- Zero, ausência, estimativa, amostra parcial e falha de fonte possuem estados distintos.
- Indicadores só são comparados quando janela e escopo são compatíveis; vendas de balcão e vendas atribuídas são identificáveis separadamente quando o catálogo permitir.
- CPL, custo por venda, ticket e outros indicadores só aparecem com fórmula e fonte aprovadas.

**Implementação demonstrativa — 2026-12-22:** funil e metas M1/M2 mostram escopo, mês, cobertura por unidade, arquivo de origem quando importado e horário da atualização; JSON fictício e registros sem origem são identificados. A Visão geral e a área de Metas reutilizam a mesma apresentação. A granularidade atual permanece mensal e as estimativas continuam sinalizadas como fictícias.

### História 18.3: Apresentar alertas explicáveis com dados suficientes

Como gestor, quero receber avisos de atenção com o motivo e o dado que os sustenta.

**Aceite:**

- Um aviso mostra métrica, período, origem, cobertura, motivo e próximo passo.
- Fonte desatualizada ou cobertura insuficiente gera aviso de qualidade de dados, não conclusão comercial.
- Gatilhos de conversão baixa, lead sem resposta, risco de meta e estagnação só são ativados após critério aprovado pela iLimit.
- Enquanto critérios não forem aprovados, os exemplos ficam em simulação visual e não são apresentados como alertas oficiais.

### História 18.4: Completar indicadores de atendimento, vendedor e produto

Como gestor da loja, quero analisar atendimento e desempenho de produtos quando os dados necessários estiverem disponíveis.

**Aceite:**

- Atendimento, tempo de primeira resposta, follow-up, perdas, objeções, vendedor, margem, desconto, estoque e mix são exibidos somente quando presentes no catálogo e na fonte.
- Cada indicador declara definição, unidade, período, granularidade e fonte aprovados.
- O que não puder ser calculado aparece como indisponível com razão; não é inferido a partir de dados não equivalentes.
- Nenhum ranking expõe pessoa ou loja fora do escopo autorizado.

## Épico 19: Completar governança de Coach, XP e oferta

**Valor:** concluir as frentes complementares das diretrizes com fontes claras, decisão humana e regras comerciais aprovadas.
**Dependências:** Manual e métricas aprovados; decisões comerciais, privacidade e autorização do PRD/Épicos 1, 7, 8 e 9.

### História 19.1: Vincular contexto autorizado ao Coach

Como usuário autorizado, quero que o Coach consulte somente dados que posso acessar e explique a origem das sugestões.

**Aceite:**

- Cada sugestão informa fontes, períodos, limitações e dados indisponíveis.
- Contexto respeita tenant, filial, role e finalidade validados no servidor.
- Recomendações com impacto exigem revisão humana antes de virar meta, plano, mensagem ou alteração de dados.
- Falta de evidência resulta em pedido de complemento, sem inventar conclusão.
- Até existir modelo e serviço aprovados, exemplos permanecem locais e simulados.

### História 19.2: Relacionar XP a execução verificada

Como usuário, quero acompanhar XP associado a eventos elegíveis para entender o reconhecimento da execução.

**Aceite:**

- Eventos elegíveis, valores, limites e reversões são definidos e aprovados antes de aplicação oficial.
- Repetir o mesmo evento não duplica XP; origem e histórico ficam visíveis.
- XP não altera maturidade ICF nem performance empresarial.
- Sem regra aprovada, a interface usa apenas exemplos declarados como demonstrativos.

### História 19.3: Registrar decisão de oferta e limites

Como responsável comercial iLimit, quero aprovar público, recursos, preço e limites antes de comunicar ou cobrar.

**Aceite:**

- A decisão registra aprovadores, público, recursos por plano, limites, preço, data de vigência e condições.
- Hipóteses de mercado permanecem identificadas como hipótese até aprovação.
- Interface de upgrade/cobrança não promete nem ativa condições sem decisão vigente e mecanismo aprovado.
- Expansão comercial independente é separada da validação do produto com clientes atuais.

### História 19.4: Liberar piloto ou lançamento após gates

Como responsável de produto, quero verificar gates operacionais antes de habilitar usuários externos.

**Aceite:**

- Checklist registra ambiente homologado, conta runtime, autorização, isolamento/RLS, auditoria, retenção, restauração, suporte, reconciliação e responsável por incidentes.
- Cada gate tem evidência, dono e estado; pendências bloqueantes impedem marcar pronto.
- Um piloto usa escopo, unidades e duração autorizados e não habilita outros tenants por consequência.
- A decisão de lançamento registra aceite ou rejeição e não é acionada automaticamente por completar a checklist.

**Implementação demonstrativa — 2026-12-23:** checklist de prontidão no Management registra dono, evidência e estado dos dez gates de homologação, runtime, autorização, isolamento/RLS, auditoria, retenção, restauração, suporte, reconciliação e incidentes. Aprovação é bloqueada se qualquer gate não estiver completo com dono e evidência; rejeição ou devolução pode ser registrada com responsável e justificativa. A decisão não habilita usuários nem inicia piloto ou lançamento.

## Itens para decisão da iLimit

Estas decisões são entradas do backlog, não histórias de implementação disfarçadas:

- Confirmar cliente piloto e autorização de compartilhamento; RD é apenas candidata.
- Aprovar CSV no piloto ou exigir conector; escolher fonte e modelo de acesso (central iLimit ou conta do cliente).
- Aprovar catálogo e definições de atribuição, histórico, coorte, conversão, cancelamentos e vendas sem lead.
- Definir limiares/confiança para gargalo e alertas, e perguntas para qualidade de lead.
- Entregar e aprovar Manual ICF, matriz 7/9/37, critérios e papéis de revisão/publicação.
- Definir campos, frequência e responsável pelo relatório semanal.
- Decidir escopo do Coach, XP, produtos, planos, preço e limites.

