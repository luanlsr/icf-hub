# Dívida técnica do MVP

## Diagnóstico provisório — mvp-coverage-v1

O Épico 3 está concluído no escopo provisório do MVP. Permanecem pendentes a aprovação do conteúdo e da correspondência oficial das sete dimensões, os critérios de suficiência, os anexos físicos e a política de retenção.

Por decisão do produto, o MVP disponibiliza uma leitura de cobertura enquanto a metodologia oficial aguarda aprovação.

- Sem perguntas ou sem respostas na dimensão, o estado é ausente.
- Com respostas ou evidências obrigatórias pendentes, o estado é parcial.
- Com todas as respostas e evidências obrigatórias atuais, o estado é coberto.
- Evidências substituídas ou vinculadas a uma resposta anterior não contam.
- A saída contém contagens e orientações de preenchimento. Não calcula maturidade, performance ou XP.
- O consolidado soma as contagens e permanece parcial quando há dimensão sem cobertura.

O processamento exige questionário concluído, usa a versão publicada do catálogo e registra a versão da regra. A fila permite nova tentativa após falha e revalida a autorização do solicitante.

### Substituição necessária

- Aprovar perguntas, critérios, pesos, fórmula, agregação e critérios de revisão com a iLimit.
- Implementar nova versão da regra sem sobrescrever resultados anteriores.
- Validar o novo cálculo com casos de referência aprovados e testar comparabilidade entre versões.
- Validar a matriz de revisão com a iLimit. O MVP permite revisão por gestor da empresa, usando a autorização existente.
- Definir o fluxo de correção e publicação oficial. As revisões atuais registram decisões sobre resultados imutáveis e não publicam dados externamente.
- Manter maturidade, performance e XP separados. A cobertura atual não representa nota metodológica.

## Prioridade provisória — 4.3

- `mvp-completeness-v1` aponta a primeira resposta ou evidência pendente na ordem do questionário.
- `mvp-human-selection-v1` registra a dimensão escolhida pelo gestor, com justificativa, autor, período e resultado de origem. Exige resultado concluído e dimensão com cobertura registrada.
- Cobertura indica preenchimento. O gestor avalia a relevância da prioridade. A regra não calcula impacto, urgência ou desempenho.
- Sem seleção válida, o sistema informa a insuficiência da base para priorização de negócio.
- Validar critérios de impacto, urgência, suficiência e autorização com a iLimit. Substituir a regra por versão aprovada preservando as decisões anteriores.

## Recomendações e apoio — 4.4

- As recomendações são orientações genéricas de planejamento vinculadas à prioridade selecionada pelo gestor.
- Cada versão da prioridade permite uma solicitação de apoio e um plano em rascunho. Repetir a operação retorna o registro existente.
- Validar recomendações, permissões e fluxo de atendimento com a iLimit. A solicitação fica registrada no banco, sem envio externo ou distribuição automática à equipe.
- Evoluir o plano e a gestão do atendimento nas histórias seguintes.

## Metas do diagnóstico — 5.1

- A meta inicial é qualitativa, com título, dimensão e período informado pelo gestor.
- O vínculo à prioridade é opcional quando a meta parte diretamente de uma dimensão.
- Indicadores-alvo, valores e regras de medição serão definidos nas histórias de acompanhamento e validados com a iLimit.

## Execução de ações — 5.3

- Estados e exigência de evidência textual são regras provisórias do MVP. Validar transições, reabertura e tipos de evidência com a iLimit.
- O progresso representa a contagem de ações concluídas. Não mede maturidade, performance ou XP.
- Anexos de evidência e notificações confiáveis permanecem para evolução posterior.

## Riscos de prazo — 5.4

- A regra `mvp-schedule-v1` sinaliza atraso após o prazo e risco para ações não iniciadas com vencimento em até três dias.
- Validar a janela, critérios de progresso suficiente e tratamento de ações em andamento com a iLimit. A regra atual é calculada na consulta e não modifica metas ou estados.

## Acompanhamento e carteira — 5.5 e 6

- Notificações usam caixa interna. A entrega pendente é processada ao abrir a caixa; falhas permitem nova tentativa. Canais externos e processamento em segundo plano seguem pendentes.
- Papéis internos provisórios de gestão usam Manager, Administrator, Admin e Gestor. Consultores usam Consultant ou Consultor e precisam de atribuição ativa. Validar a matriz com a iLimit.
- O vínculo à carteira exige autorização de um administrador da empresa. Organização, papéis e consultores precisam de provisionamento administrativo.
- A administração da empresa pode revogar o vínculo imediatamente. A reativação exige revisão administrativa.
- Saúde é avaliação humana registrada. Evolução compara os dois últimos rótulos informados. Ausência de histórico e estado de integração permanecem explícitos.
- Capacidade é limite declarado. Entregas contam registros consultivos. Validar critérios e transições de atendimento com a iLimit.

## Gamificação e contratos — Épico 7

- A regra técnica disponível usa conclusão de ação com evidência. Pontos e conquista opcional exigem publicação explícita pela governança. Nenhum valor é pré-cadastrado.
- XP é separado de maturidade e performance. Não há concessão retroativa automática.
- Recursos técnicos disponíveis para configuração são gamificação, diagnósticos, planos de ação, importações e apoio consultivo. Limites são contagens acumuladas de criação, exceto planos ativos. Validar essa interpretação comercial com a iLimit.
- Sem contrato ativo, os fluxos existentes continuam disponíveis. Após aprovação, recursos omitidos do contrato ficam indisponíveis para novas operações.
- Valores, preços, catálogo oficial e regras de contratação seguem pendentes de aprovação comercial. Pedidos de serviço registram a decisão sem cobrança automática.

## Coach governado — Épico 8

- O contrato local `coverage-summary-v1` resume a cobertura do diagnóstico e usa prioridade escolhida por uma pessoa. Não calcula confiança estatística, maturidade ou performance.
- O recurso exige contrato ativo e administrador autorizado. A fila revalida acesso e contrato antes do processamento. Cada proposta exige decisão humana registrada.
- A aplicação é idempotente por proposta. Tarefas exigem plano ativo do mesmo diagnóstico. Diagnósticos e planos são criados em rascunho e notificações são internas.
- Provedor externo, política de retenção, avaliação de qualidade e autorização para transferência de dados dependem de aprovação da iLimit. Nenhum provedor externo está conectado. Validar o contrato provisório antes de uso em produção.

## Privacidade e governança — Épico 9

- O fluxo conectado cobre exportação e correção de nome de filial e redação ou exclusão de cópias exportadas. A solicitação registra finalidade e base legal informada. Um segundo administrador revisa a operação.
- As políticas `unit-export` e `unit-owner` são publicadas explicitamente pelo administrador. Cópias expiradas são descartadas manualmente ou pelo processo horário. O responsável da filial exige solicitação aprovada e prazo expirado desde a última alteração. Nenhum prazo é predefinido. Validar política, papéis e bases legais com a iLimit antes de uso real.
- Exclusão e anonimização de dados originais em outros módulos exigem inventário de dependências, regras de retenção e tratamento de obrigações legais. Permanecem pendentes.
- Incidentes são registrados e acompanhados manualmente. Negativas de membros são persistidas e exibidas no painel. Tentativas externas ficam nos logs do servidor. Notificações externas e resposta automatizada permanecem pendentes.
- A auditoria consulta eventos minimizados por empresa. Revisar política de acesso, retenção e proteção operacional antes da produção.

## CRM interno — Épico 10

- Capacidades `crm.read`, `crm.write`, `crm.manage` e `crm.convert` exigem concessão explícita por administrador iLimit. O escopo atual é a organização; segmentação comercial por carteira aguarda matriz aprovada.
- Responsáveis são inicialmente o operador que cria o registro. Reatribuição a outros profissionais aguarda definição de escopo e elegibilidade.
- Anexos aceitam PDF de até 2 MB com verificação de extensão e assinatura básica. Antivírus, quarentena e política de retenção exigem validação antes de produção.
- A conversão cria ou reutiliza cadastros internos sem criar um tenant automaticamente. O vínculo a um tenant existente usa convite temporário direcionado e confirmação do administrador do cliente. Compartilhamento é manual. A operação impede vínculos duplicados.
- A taxa de conversão usa a coorte de leads criados no intervalo e conta cada lead com oportunidade ganha uma vez, até a consulta. O filtro de funil desabilita essa taxa.
# ICF Work — Épico 11

- Capacidades provisórias `work.read`, `work.write`, `work.share` e `work.all` são concedidas por papel na governança de capacidades do Management. Validar a matriz definitiva com a iLimit.
- Sem `work.all`, projetos e tarefas exigem atribuição ativa ao consultor. A revogação interrompe novas consultas. Administração de equipes, serviços e cadastros internos exige `work.all` e escrita.
- Estados de projeto, tarefa e contrato são rótulos provisórios. Validar transições e regras contratuais com a iLimit.
- PDFs internos têm limite de 2 MB e verificação básica de assinatura. Antivírus, quarentena e política de retenção de anexos seguem pendentes.
- Compartilhamento publica texto confirmado para o ambiente vinculado. Anexos internos permanecem privados. A capacidade declarada é acompanhada na carteira do Management.
- Não há sincronização com ClickUp, cobrança ou assinatura eletrônica. Migração e automações pertencem ao Épico 13.

# Inteligência e transição operacional — Épicos 12 e 13

- Vínculos preservam modelo, revisão disponível e unidade. Indicadores e tarefas são observações independentes, sem atribuição causal, alteração de maturidade ou XP.
- Recorrências são diárias e atribuem tarefas ao executor do modelo. Frequências adicionais e responsáveis específicos dependem de validação com a iLimit.
- A automação provisória responde à conclusão de tarefa e cria uma tarefa interna. Mensagens externas exigem provedor e autorização próprios.
- Importações Kommo/ClickUp usam CSV aprovado e referências internas explícitas para etapas e responsáveis. Conectores diretos, mapeamentos reais e sincronização contínua dependem de autorização.
- A transição exige aceite registrado e retorno transacional testado. A retirada de ferramentas exige decisão humana após validação dos seis tipos de registro com a equipe.

## Governança e leitura comercial — Épicos 16 a 19

- As decisões de conexão exigem evidência e aprovação da iLimit. O fluxo registra decisões e contingência, sem conectar fornecedores.
- Avaliações registram evidência, contraprova ou justificativa de ausência. O Manual ICF e a matriz de autorização ainda precisam de validação oficial.
- Alertas usam regras explicitamente cadastradas e aprovadas. Faltam o catálogo oficial e os contratos de dados individuais por vendedor e produto.
- O Coach usa contexto de diagnóstico com revisão humana. Novas fontes exigem autorização específica.
- XP exige revisão de execução e regra publicada com limite mensal ou indicação explícita de ausência de limite. Validar a política com a iLimit.
- Ofertas têm aprovação e vigência registradas. Preços e limites reais exigem aprovação comercial. Não há cobrança integrada.
- A 18.4 registra observações por vendedor e produto com código pseudonimizado e filial obrigatória. A cobertura completa exige cadastro de referência e regras aprovadas. Alertas individuais e cálculos derivados permanecem desativados.
- Revisões anteriores à vinculação de evidências e prioridade precisam de nova aprovação para publicação. Decisões de mídia devem ser reavaliadas quando a decisão de vendas mudar.

