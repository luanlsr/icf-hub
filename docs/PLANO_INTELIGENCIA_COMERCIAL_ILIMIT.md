# Plano de implementação da inteligência comercial do ICF Hub

**Proposta para validação da iLimit.** A primeira entrega deve permitir que o lojista abra o Hub, acompanhe o caminho do lead à venda, identifique um gargalo provável e saia com uma ação para a semana. O piloto recomendado é de quatro semanas, com a RD como candidata condicionada à disponibilidade de dados e à confirmação da iLimit.

## Diretrizes e ponto de partida

- **ICF Hub o que falta para ser o sistema de inteligência do cliente.** Prioriza funil, conversão atual e histórica, dados conectados e meta traduzida em leads antes de testar com cliente real. Também descreve atendimento, margem, estoque, evidências e leitura do gargalo em três etapas.
- **ICF Hub tudo o que falta.** Admite o piloto com planilha padronizada e coloca o gargalo provável e uma ação entre as entregas iniciais. Propõe a RD, quatro semanas de piloto e revisão por João. Também amplia o escopo para experiência, Manual do Auditor, modelo comercial e proteção de dados.
- **Proposta para conciliar as duas diretrizes.** Exigir dados rastreáveis e reconciliados antes do piloto. Aceitar exportações ou planilha padronizada nessa fase se a iLimit aprovar. Se a iLimit exigir conexão automática já no primeiro teste, antecipar a primeira integração e condicionar o início do piloto à prova técnica.
- **O que já existe.** A fundação de identidade, empresa, filiais e isolamento foi exercitada em PostgreSQL local. O CRM já tem domínio interno, enquanto o kanban demonstrativo é da carteira. Metas, ações, evidências e diagnóstico têm interfaces reaproveitáveis. A entrada de indicadores e metas usa mês na interface atual, e a importação demonstrativa tem prévia local limitada a 300 linhas. O funil do cliente, a consolidação histórica e as sincronizações operacionais precisam ser implementados. [Status do MVP](MVP_STATUS.md) · [Plano de CRM e ICF Work](CRM_WORK_PLANO.md)

## Ordem de implementação

| Entrega | O que implementar | Critério de aceite |
| --- | --- | --- |
| 1. Contrato de dados e preparação | Selecionar piloto e loja inicial. Definir glossário, fontes oficiais por indicador, período, vínculos entre fontes, histórico disponível e responsáveis. Preparar JSON sintético e modelo de planilha. Em paralelo, preparar homologação do Épico 1 e testar o escopo de quem importará e consultará dados. | A iLimit aprova o glossário e a origem de cada número. Um lote fictício cobre venda atribuída, balcão, cancelamento, duplicata e dados ausentes. |
| 2. Ingestão e funil | Persistir entrada manual e importação de planilha padronizada com prévia, validação, correção e reprocessamento. Construir a Visão geral com funil, volumes, passagens, perdas, comparação com período anterior e filtros por loja, canal e campanha quando disponíveis. | Reimportar o mesmo lote mantém os totais. Cada número mostra fonte, cobertura e atualização. Uma loja fica isolada das demais conforme escopo autorizado. |
| 3. Histórico, metas e ação | Trazer os 6 a 12 meses disponíveis, mostrar conversão por coorte e comparação histórica, metas M1/M2 de vendas e faturamento, distância, projeção de fechamento e leads necessários. Mostrar gargalo provável e encaminhar uma ação ao plano existente. | O painel reconcilia com os relatórios de origem e reproduz cálculos conhecidos em dados fictícios. Ausência de base, vínculo ou histórico impede que o painel apresente conclusões precisas demais. |
| 4. Piloto assistido | Rodar quatro semanas, com relatório semanal, causa provável, uma ação com dono e prazo, medição antes/depois, revisão iLimit e ajustes de navegação e linguagem. Validar uma parte do diagnóstico com evidências. | Números conferidos com a loja, diferenças explicadas e lojista capaz de dizer onde trava e qual é a próxima ação. As ações têm linha de base, responsável, prazo e resultado ou situação de medição. |
| 5. Conexões operacionais e lançamento | Provar e ativar conectores na ordem sugerida de vendas e CRM, depois mídia. Automatizar o relatório após validar sua rotina manual. Concluir aderência ao Manual, Financeiro, Pessoas e Governança, permissões, privacidade e planos comerciais. | Sincronização e reprocessamento reconciliados em paralelo com as ferramentas atuais por quatro semanas antes de avaliar substituição. Operação de produção e critérios de publicação aprovados. |
| 6. Aprofundamento | Atendimento por vendedor, metas individuais, margem, estoque, mix, desconto, Instagram, alertas automatizados, simulador, Coach e XP ligado à melhora de indicadores. | Cada recurso tem fonte, escopo, responsável, evidência e critérios próprios. Coach cita dados da Hub, pede o que falta e submete recomendações de maior impacto à revisão iLimit. |

### Primeiro incremento para desenvolvimento

1. Definir o catálogo e as colunas da planilha para leads, movimentações, vendas, metas e mídia. Criar amostra sintética com os casos de aceite.
2. Modelar registros e serviços de importação, reconciliação, histórico e consultas. Reutilizar empresas, filiais e escopos. Aplicar migrations via fluxo existente e validar RLS, autorização no servidor e isolamento antes de qualquer dado real.
3. Montar o funil na Visão geral em modo JSON. Integrar à leitura persistida atrás do modo conectado após validar a API e a transformação dos dados.
4. Implementar cartões de conversão e metas. Ligar o gargalo provável a uma única ação existente com evidência, responsável, prazo, indicador e linha de base.
5. Repassar a jornada em homologação com dados fictícios, incluindo convite da conta, importação, conferência do painel, registro de ação e comparação antes/depois.

## Funil e taxa de conversão

**Visão geral.** Exibir investimento como contexto de aquisição, seguido de **lead recebido → atendido → qualificado → proposta ou negociação → venda**. Exibir volume, passagem para a próxima etapa e comparação com período equivalente. Agrupar conversas e eventos repetidos pelo lead conforme a deduplicação aprovada. Tratar mudanças de etapa como histórico. A fila de leads sem resposta, tempo de primeira resposta, follow-ups, perdas e objeções apoia a análise comercial. Disponibilizar vendedor por último, conforme a versão consolidada, e registrar conhecimento da loja, confiança, poder de compra e intenção como sinais de qualidade a validar.

| Indicador | Definição de trabalho para validar com a iLimit |
| --- | --- |
| Conversão do lead à venda | Acompanhar leads pela data em que entraram. Contar leads únicos com ao menos uma venda elegível vinculada divididos pelos leads elegíveis da mesma coorte. Exibir vendas atribuídas e vendas de balcão em contagens separadas. |
| Histórico | Importar 6 a 12 meses quando disponíveis. Exibir as bases de cálculo, o período e a cobertura. Propor comparar coortes com tempo equivalente para converter e consolidar o histórico pelos totais da base elegível. Aprovar a janela de maturação com a iLimit. |
| Meta e leads necessários | Usar a meta atribuível a leads e a conversão histórica comparável. Validar arredondamento, meta total versus saldo, regra de projeção e como a meta será repartida entre vendas atribuíveis e balcão. Mostrar distância da meta em unidades e percentual. |
| CPL e custo de mídia por venda | Dividir gasto pelos leads ou pelas vendas atribuídas à mídia no escopo comparável. A versão consolidada distingue custo de mídia por venda de CAC completo, que também considera custos comerciais. |
| Atendimento e vendas | Propor percentual sem atendimento, tempo de primeira resposta, follow-ups, leads por venda e ticket médio. Usar datas de venda para faturamento e fechamento do mês, e coortes para a leitura de conversão. |

Os documentos propõem definições diferentes para o denominador temporal da conversão. Esta proposta adota a coorte de entrada descrita no documento consolidado. As definições de lead novo e único, lead qualificado, venda paga e não cancelada, atribuição, conversões tardias, faturamento, devolução e origem ainda exigem validação. Sem correspondência confiável entre lead e venda, apresentar a cobertura e dados agregados ou estimados. Denominador ausente ou zero deve aparecer como base insuficiente, mantendo zero para um resultado efetivamente medido.

## Conexão e caminhos para clientes sem acesso

| Situação | Como alimentar a Hub | O que dá para medir |
| --- | --- | --- |
| Cliente autoriza CRM e vendas | Prova técnica com Kommo e Mercado Phone ou outro sistema da loja. Identificar conta, estabelecimento, campos exportáveis e identificadores de pedido e lead. Conectar mídia depois, por Meta direto ou Reportei após confirmar escopo e disponibilidade. | Funil, conversão histórica e atribuição na cobertura que os registros permitirem. |
| Cliente tem sistema, mas a iLimit não tem acesso | O dono autoriza um administrador da loja a compartilhar apenas os campos necessários. Usar exportação emitida pela loja, envio no portal ou relatório agregado acordado até obter integração. | Conversão individual se a exportação preservar o vínculo autorizado. Com agregados, volumes e tendências da cobertura disponível. |
| Cliente tem CRM ou mídia, mas não tem acesso a vendas | Importar CRM e/ou mídia com autorização. Solicitar totais de vendas validados e, se disponível, identificador de pedido e vínculo com lead em arquivo da loja. | Etapas e custo de aquisição disponíveis. Conversão final ou custo por venda só com base atribuível suficiente. |
| Cliente não tem CRM ou perdeu acesso à conta | Começar com planilha padronizada diária/semanal e registro mínimo de origem, etapa, data e venda. Se a ligação começar agora, formar histórico a partir da primeira coleta. | Números informados com evidência e cobertura. Estimativas identificadas. Fornecer visão parcial quando o histórico não existe. |
| Cliente não autoriza compartilhamento | Trabalhar com totais agregados explicitamente autorizados ou usar dados fictícios na demonstração. | Somente indicadores sustentados pelo que foi autorizado. |

**Fluxo técnico.** Fonte ou planilha → prévia em lote → validação → normalização → conciliação → métricas → relatório. Registrar origem e identificador externo, loja, período, data da coleta, última atualização, falhas e cobertura. Usar a venda registrada no sistema da loja como candidata a fonte oficial de vendas e o CRM como fonte de etapas. A conciliação deve usar identificador estável ou regra aprovada. Itens ambíguos vão para revisão. Repetir um lote ou sincronização não pode duplicar vendas. A primeira carga histórica precisa de prévia, reconciliação e possibilidade de descarte/reprocessamento antes da publicação.

**Acesso e operação.** O dono da loja autoriza a fonte e confirma de quais unidades os dados podem sair. A iLimit designa quem acompanha a ingestão e quem confere o relatório. Cada conector depende de uma prova técnica sobre acesso, exportação, frequência, histórico, cancelamentos e revogação. Usar acesso somente de leitura quando a fonte oferecer, credenciais no servidor e trilha de auditoria. Importar apenas os campos necessários e definir acesso, retenção e descarte antes do uso com cliente. Em caso de falha, mostrar a última atualização e permitir o envio da planilha de contingência. [Decisões do projeto](DECISIONS.md) · [Questões em aberto](PERGUNTAS_BLOQUEANTES.md)

## Piloto recomendado

**RD como primeira candidata**, conforme o documento consolidado. Selecionar uma loja inicial ou outra candidata com responsável ativo, autorização de compartilhamento, vendas com data e origem, etapas do funil recuperáveis e capacidade de conferir os números semanalmente. Pedir uma amostra mínima de relatórios para verificar campos e vínculo entre vendas e leads. Com histórico incompleto, explicitar o que pode ser medido e obter aceite da iLimit para o recorte. Se a falta de vínculo inviabilizar a validação de conversão, escolher outra loja para o piloto principal.

| Semana | Rotina |
| --- | --- |
| 1 | Conferir fonte, saldo de registros, qualidade do histórico e linha de base. Entregar o primeiro relatório com uma ação. |
| 2 | Medir execução da ação, revisar dúvidas do lojista, corrigir mapeamentos e validar a sequência volume → qualidade → conversão. |
| 3 | Comparar períodos equivalentes, coletar evidências para o diagnóstico e revisar hipóteses com o consultor. |
| 4 | Reconciliar totais com os originais, registrar resultados das ações, colher aceite do lojista e decidir o próximo cliente e a próxima conexão. |

**Relatório semanal.** Números com fonte, atualização e cobertura, meta e ritmo, gargalo provável, hipótese a investigar e uma ação com responsável, prazo e medida. Comparar a linha de base com o resultado observado, identificando mudanças de período ou campanhas. Seguir o diagrama da iLimit na ordem volume, qualidade e conversão. Triar falta de demanda, de qualificação ou de conversão conforme evidência. Se uma etapa estiver sem dados, pedir o insumo antes de publicar uma conclusão. Quando as três estiverem no patamar aprovado, sugerir manutenção e planejamento de criativos conforme o playbook.

## Método ICF, produto e comercial

- **Manual do Auditor.** Obter a versão oficial antes de implementar pontuação. Propor uma matriz de 7 dimensões para a leitura do cliente, 9 domínios e 37 capacidades do Manual, com Financeiro, Pessoas e Governança visíveis. Usar os vínculos sugeridos no documento para rastreabilidade de origem (A5), qualidade de entrada (A4), eficiência da aquisição (A6), fluxo (C5) e eficiência da conversão (C6). Validar exemplos recentes, prova e contraprova, Existe/Funciona/Produz, confiança separada, Integridade, Robustez, Fronteiras, gargalo dominante e Maçã Baixa. Publicar o diagnóstico e a prioridade a partir da mesma versão revisada. Preservar a separação entre maturidade, performance e XP.
- **Experiência.** Colocar funil, meta, gargalo, confiança e ação prioritária antes do mix de produtos. Propor menu com Início, Diagnóstico, Plano, Dados e Conta. Revisar termos internos, unificar a contagem de atrasos e testar o gráfico de dimensões perto de 1.100 px. Alertas para conversão abaixo da média, leads sem resposta, meta em risco, estagnação e fonte desatualizada dependem de critérios aprovados e dados confiáveis.
- **Operação comercial.** Validar o produto com clientes atuais antes da oferta independente. A iLimit decide preço, recursos, limites e público-alvo. Os preços e números de mercado citados na ata são hipóteses de planejamento. Não ativar cobrança, prometer limites ou substituir Reportei e Planilha Matriz sem decisão comercial e evidência de reconciliação.
- **Management e Portal.** O Épico 10 suporta o CRM comercial interno da iLimit. O funil de desempenho de cada loja pertence ao Portal do Cliente e envolve principalmente os Épicos 2, 4 e 5. Reaproveitar conceitos quando aplicáveis e preservar o escopo entre as duas visões. Épico 1 cobre acesso e isolamento. Épicos 3 e 6 cobrem Manual, evidências e revisão consultiva. Épico 7 cobre planos e XP, Épico 8 cobre Coach, Épico 9 cobre governança, e Épico 11 apoia a execução interna de ações e entregas. [Épicos do projeto](../_bmad-output/planning-artifacts/epics.md)

## Decisões para a iLimit

| Quem é indicado nos documentos | Decisão ou insumo |
| --- | --- |
| João | Confirmar a RD ou outra candidata, aprovar planilha no piloto ou exigir conector, validar definições comerciais e aprovar a apresentação do Manual. Preço e limites podem seguir enquanto o piloto roda. |
| Beatriz | Fechar catálogo de indicadores e fontes, confirmar os campos do histórico, desenhar a rotina do relatório com responsável, prazo, conferência e resposta a falhas. |
| Loja piloto e responsável iLimit | Autorizar as fontes e as unidades, indicar a pessoa que exporta, confirmar o histórico, combinar os dados permitidos e reconciliar os números semanalmente. |
| Responsáveis a designar | Validar o Manual e a matriz de autorização. Engenharia implementa primeiro o contrato, a massa fictícia e a jornada de funil. Em homologação, validar isolamento, conta, convite, qualidade de dados e ponta a ponta antes de ativar o cliente. |

## Backlog de implementação e correção

Decomposição rastreável das pendências em histórias de usuário e critérios de aceite: [Épicos e histórias de inteligência comercial](EPICOS_HISTORIAS_INTELIGENCIA_ILIMIT.md). O arquivo preserva os Épicos 1–13 e acrescenta 14–19 para este recorte.

**Primeiro incremento no modo demonstrativo.** A Visão geral inclui o funil fictício por unidade e período, com investimento, volumes, passagem entre etapas e comparação com o mês anterior. O ranking de produtos fica abaixo desse panorama. A prévia de atrasos informa o total e abre o Plano filtrado. O gráfico orbital oferece uma disposição em grade quando o painel fica estreito. A ingestão, a atribuição com dados reais e a jornada no modo conectado continuam no backlog.

### 1. Correções imediatas no Portal demonstrativo

| Tarefa | Ponto de partida no código | Correção e aceite |
| --- | --- | --- |
| Lista de atrasos | [Visão geral](../src/app/hub-dashboard.tsx) e [regras de prazo](../src/app/hub-action-deadlines.ts) | A Visão geral limita a lista a duas ações mesmo quando há mais. Compartilhar a regra e o recorte do Plano. Se houver prévia, informar o total e oferecer **Ver todas**. Com três ações atrasadas, o total e o destino devem mostrar três. |
| Gráfico de dimensões | [Gráfico por dimensão](../src/app/hub-dimension-activity.tsx), [gráficos](../src/app/hub-charts.tsx) e seus estilos | Reproduzir o corte de “Tráfego” relatado pela iLimit. Corrigir o componente que apresentar o problema e validar perto de 1.100 px, em telas menores e com zoom. Etiquetas e valores precisam continuar legíveis. |
| Menu e linguagem | [Navegação](../src/app/hub-navigation.tsx) e [Portal conectado](../src/app/hub-account.tsx) | Agrupar os destinos do cliente em Início, Diagnóstico, Plano, Dados e Conta. Revisar nomes com a iLimit, manter navegação por teclado e testar links existentes. Verificar que Management e Portal seguem rotas e permissões próprias. |
| Coerência do diagnóstico atual | [Resultados](../src/app/hub-diagnostic-results.tsx), [Prioridades](../src/app/hub-priorities.tsx) e Visão geral | Identificar de onde vêm nota, confiança e estado. Usar o mesmo recorte e a mesma versão de diagnóstico nas superfícies. Se a base for insuficiente, todas devem refletir esse estado. Revisar com a iLimit a sobreposição entre Marketing e Tráfego na etapa do Manual. |

As correções acima podem começar com dados fictícios. A verificação visual do corte e a contradição específica apontada nos documentos ainda precisam ser reproduzidas no ambiente atual.

### 2. Dados comerciais e primeiro funil

| Tarefa | Ponto de partida no código | Correção e aceite |
| --- | --- | --- |
| Catálogo fixo e planilha | [Área de dados](../src/app/hub-data-workspace.tsx), [importação](../src/app/hub-import-workspace.tsx) e [modelo de dados](../src/lib/data-workspace.ts) | Catalogar chaves estáveis, unidade, periodicidade, fonte e campos obrigatórios. Preparar exemplo fictício diário e semanal. Manter leitura dos períodos mensais existentes. Conferir separadamente os formatos que hoje aparecem na interface e os que efetivamente fornecem dados estruturados. |
| Ingestão e reconciliação | Infraestrutura da API e modelos atuais de empresa e filial | Modelar lote, referência externa, evento de etapa, venda, origem, falha e cobertura. Implementar prévia, erros por linha, aprovação, deduplicação e reprocessamento. Validar arquivo repetido, eventos fora de ordem, venda cancelada, origem ausente e registro de outra filial. |
| Funil do cliente | Visão geral e [entrada conectada do Portal](../src/app/cliente/page.tsx) | Entregar a leitura em JSON fictício. Depois, usar a mesma interface com os dados autorizados da API. A área conectada hoje passa pela conta e pela empresa, portanto precisa receber explicitamente a nova jornada. Abrir com funil, meta, gargalo e ação. Colocar o ranking de produtos abaixo. |
| Conversão e metas | [Metas](../src/app/hub-goals.tsx), área de dados e Visão geral | Calcular volumes, passagem entre etapas, coortes, histórico e cobertura. Validar M1/M2, distância da meta, projeção e leads necessários conforme o catálogo aprovado. Exibir base, período e fonte das métricas. Baixa cobertura, vendas tardias e vendas de balcão precisam de tratamento visível. |
| Gargalo, plano e relatório | [Prioridades](../src/app/hub-priorities.tsx), [Plano](../src/app/hub-action-plan.tsx) e [Evidências](../src/app/hub-action-evidence.tsx) | Aplicar volume → qualidade → conversão com critérios aprovados, evidência e nível de confiança. Gerar uma ação revisável com dono, prazo, indicador e linha de base. Registrar resultado ou pendência de medição. Usar o mesmo recorte no relatório semanal e na tela. |

### 3. Homologação e piloto

- Validar a conta de teste, convites, navegação por filial, autorização de quem importa, revogação e trilha de auditoria. No PostgreSQL de homologação, verificar o isolamento antes de importar informações do piloto. Manter a demonstração em JSON.
- Homologar a planilha com dados fictícios, reconciliar o primeiro lote autorizado com a loja escolhida e conferir o relatório manualmente. Se o piloto exigir integração automática, validar a primeira fonte antes da entrada de dados reais.
- Rodar as quatro semanas com uma reunião de conferência por semana. Registrar discrepâncias, hipóteses, ação escolhida, resultado observado e decisão da loja. Definir com a iLimit quem revisa, quem aprova a publicação e como agir quando a fonte falha.

### 4. Conectores, Manual e consolidação comercial

| Tarefa | Entrega e validação |
| --- | --- |
| Conectores e contingência | Reaproveitar a [tela de conexões](../src/app/hub-integration-workspace.tsx) quando útil. Provar vendas e CRM, depois mídia. Validar histórico, falhas, reprocessamento e revogação. Ter caminhos de exportação pela loja, planilha e agregados autorizados. Manter coexistência com as fontes atuais até reconciliação e aceite. |
| Manual e operação consultiva | Versionar a matriz de domínios e capacidades, perguntas, exemplos, prova e contraprova, pontuação e confiança após validação do Manual oficial. Incluir Financeiro, Pessoas e Governança. Validar níveis de revisão e publicação pela iLimit e impedir exposição de conteúdo interno no Portal. |
| Atendimento e produtos | Acrescentar vendedor, loja, tempo de resposta, follow-ups, perdas, qualidade, metas individuais e capacidade conforme disponibilidade. Evoluir margem, mix, estoque e desconto após mapear o sistema de vendas. Acrescentar Instagram conforme escopo aprovado. |
| Alertas, simulador e Coach | Validar gatilhos com dados históricos. Mostrar premissas do simulador. Integrar o [Coach](../src/app/hub-ai-coach.tsx) aos dados permitidos com fonte, revisão humana nas recomendações de maior impacto e estado de evidência insuficiente. |
| XP, planos e oferta | Revisar [gamificação](../src/app/hub-gamification.tsx) e [planos](../src/app/hub-subscriptions.tsx). Validar regras de XP e eventos idempotentes, preservando as medidas de maturidade e performance. Preços, limites, cobrança e diferenciação dos planos dependem de decisão comercial. |
| CRM interno e ICF Work | Usar o [domínio comercial](../apps/api/src/IcfHub.Domain/CommercialModel.cs) no Management para prospecção, oportunidade e conversão da própria iLimit. Manter projetos e tarefas internos vinculados a dados do cliente só quando autorizados. O funil do lojista usa as fontes e permissões da empresa. |

### Cuidados de verificação por entrega

| Camada | Evidência para fechar |
| --- | --- |
| Interface | Comparar Visão geral, Metas, Plano e Prioridades no mesmo recorte. Conferir teclado, telas estreitas, largura próxima de 1.100 px, e estados vazio, estimado e desatualizado. |
| Regras de dados | Registrar valores esperados para casos sintéticos. Cobrir duplicata, cancelamento, mudança de etapa, data de entrada do lead versus data da venda, zero e ausência de dados. Reimportação preserva resultados e rastreabilidade. |
| Segurança | Testar escopo de empresa, loja e papel em consulta, importação, exportação, publicação e revogação. Verificar autorizações no servidor e RLS no ambiente descartável. |
| Operação | Comparar relatório da loja e números da Hub, ensaiar falha de fonte e reprocessamento, registrar o aceite do responsável e estabelecer o caminho de retorno para alterações de integração e migração. |

**Sequência proposta de abertura.** Corrigir atrasos e reproduzir os problemas visuais enquanto a iLimit valida a loja e o catálogo. Preparar em seguida a planilha, os dados fictícios e o funil na Visão geral. Liberar o piloto após validar a importação, o histórico, a leitura do gargalo e o isolamento em homologação. Revisão do Manual e provas de conexão podem correr em paralelo após receber os respectivos insumos.

## Acompanhamento das diretrizes da iLimit

| Diretriz dos documentos | Entregue até aqui | Falta implementar ou validar |
| --- | --- | --- |
| Funil do lead à venda | Visão geral com cinco etapas, investimento, passagem entre etapas, filtros por unidade e mês e comparação com cobertura equivalente. | Dados reais e eventos de etapa. Filtros por canal, campanha e, numa fase posterior, vendedor. |
| Conversão atual e histórica | Conversão calculada sobre os totais fictícios do mês de entrada e comparação com o mês anterior. | Reconciliar 6 a 12 meses reais, determinar vínculo lead–venda, janela de maturação, cancelamentos e vendas de balcão. Validar as definições com a iLimit. |
| Indicadores, dados e contingência | Catálogo inicial do funil, contrato CSV mensal, prévia com validação e reconciliação de totais, decisão com responsável, histórico de lote aceito/descartado e origem local. | Registros diários e semanais, versão persistida na API, reconciliação com fonte autorizada, origem da venda, histórico de correções e distinção entre estimativa e número medido. Expandir o catálogo após aprovar CPL, custo de mídia por venda, leads por venda, ticket e demais métricas. |
| Metas M1/M2 e leads necessários | Metas fictícias editáveis por unidade e mês, ligadas às vendas do CSV. A Visão geral e a aba Metas mostram diferença em vendas e percentual, leads para a meta inteira e leads adicionais estimados para o saldo. | Validar a atribuição e a janela histórica com a iLimit antes do piloto. Implementar metas de faturamento, projeção de fechamento, simulador e consultas persistidas no modo conectado. |
| Gargalo, ação e valor entregue | A Visão geral faz uma leitura preliminar de volume, qualificação e conversão com os dados fictícios. Sugere ação revisável no Plano com responsável, prazo e linha de base. O Plano aceita medição posterior mensal estruturada por valor e fonte, preserva o histórico local e compara a mudança observada. Relatório semanal editável reúne funil, M1/M2, cobertura, gargalo, ação e medição, e volta a rascunho quando a base muda. | Aprovar a regra, o critério de confiança e as perguntas de qualidade com a iLimit. O CSV atual é mensal; falta fonte semanal/dados reais e aprovação do conteúdo antes de uso no piloto. Comparação não atribui causalidade à ação. |
| Piloto e clientes sem acesso | A planilha fictícia exercita a entrada sem conector. O Management tem uma avaliação mock de candidatas com critérios de acesso, unidade, responsável, histórico e recorte; seleção não inicia o piloto. | Confirmar RD ou outra loja, autorizar compartilhamento, obter uma amostra de exportação, sentar com o lojista semanalmente e concluir as quatro semanas com aceite e conciliação. |
| Conexões e convivência | Piloto iLimit permite registrar prova sintética por categoria de fonte, modelo de conta, campos, histórico, limites, leitura, revogação e reconciliação de fixtures, sem guardar credenciais ou ativar conexão. | Validar tecnicamente fontes reais de vendas/CRM e depois mídia/Instagram. Definir autorização, leitura e revogação, automatizar atualização e conciliar Reportei e Planilha Matriz antes de decidir sobre substituição. |
| Manual do Auditor e governança do diagnóstico | Questionário, evidência e revisão têm interfaces demonstrativas. | Validar o Manual oficial, as 7 dimensões em relação aos 9 domínios e 37 capacidades, Financeiro/Pessoas/Governança, prova e contraprova, nota, confiança, Integridade/Robustez/Fronteiras e Maçã Baixa. Corrigir a divergência entre nota exibida e confiança da prioridade. |
| Experiência do lojista | Funil abre a Visão geral, ranking foi deslocado, atrasos mostram o total e o gráfico tem layout estreito. | Simplificar menu e linguagem, polir a abertura com meta, confiança e próxima ação e revisar a consistência do diagnóstico entre telas. |
| Atendimento, margem, estoque e mix | Ranking de produtos demonstrativo. | Indicadores por loja e vendedor, primeira resposta, follow-ups, qualidade, perdas e objeções, além de margem, desconto, estoque e mix com fonte real. |
| Alertas, Coach e XP | Áreas demonstrativas de acompanhamento, Coach e gamificação. | Alertas com base e limiares aprovados, Coach com fonte e revisão iLimit, e XP ligado à melhoria registrada. Manter XP separado de maturidade e performance. |
| Preço, segurança e lançamento | Base local de identidade, empresas, filiais e testes de isolamento. | Definir planos, preços e limites, corrigir pendências operacionais de acesso, aprovar retenção e escopos e validar homologação e operação do piloto antes do lançamento. |

**Regra da demonstração para metas.** M1 e M2 são alvos positivos de vendas atribuídas a leads. A M2 deve ser igual ou maior que a M1. O saldo desconta as vendas já registradas no mês e na unidade. No consolidado, exigir alvo e medição de todas as unidades do recorte para exibir um saldo. Os leads estimados usam a razão entre vendas e leads somados nos meses anteriores com cobertura equivalente, com arredondamento para cima. A estimativa adicional usa o saldo de vendas e desconsidera leads ainda em aberto. Sem base histórica positiva, a interface preserva a indicação de meta atingida e sinaliza a indisponibilidade das demais estimativas.

**Leitura preliminar da demonstração.** Primeiro comparar o volume com os leads estimados para a M1 quando ela ainda está em aberto. Em seguida comparar a proporção de qualificados entre atendidos e a conversão com a mesma base histórica das metas. Exibir a primeira etapa abaixo da referência, a métrica usada e uma ação para revisão, ou indicar qual dado está em falta. A linha de base é guardada com a ação quando ela é salva no Plano.
