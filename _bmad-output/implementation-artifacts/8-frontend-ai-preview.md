# Épico 8 — Experiência simulada de IA

Data: 2026-12-11. Escopo: frontend demonstrativo, sem modelo, worker ou serviço externo conectado.

## Entrega por história

- **8.1 — Elegibilidade:** entrada ICF Coach no portal do cliente. O recurso consulta a versão vigente da assinatura, não o catálogo. Plano sem IA mostra o requisito e leva ao fluxo de solicitação de alteração. Solicitar upgrade não habilita a prévia; a aprovação do plano segue o fluxo do épico 7. Criação, reprocessamento e aplicação também verificam a elegibilidade local. Perda da elegibilidade durante processamento gera falha rastreável.
- **8.2 — Contexto e fontes:** empresa, dimensão, mês, escopo e objetivo, com seleção explícita de fontes fictícias. Indicadores e ciclos processados são filtrados por empresa, dimensão, período e unidade. O escopo consolidado não soma filiais. A solicitação registra autorização demonstrativa, plano/versão, contrato interno de prévia versionado e cópia das fontes. Revisões do indicador e do parecer possuem identidade própria. Atualizações posteriores não reescrevem uma prévia já solicitada.
- **Processamento:** fila e processamento locais simulados, resultado, falha e reprocessamento com histórico de tentativas. O resultado organiza fatos registrados nas fontes e explicita limitações; não calcula score, confiança estatística, prioridade oficial ou previsão financeira. Sem fontes selecionadas, não há rascunhos; o usuário pode complementar os dados ou pedir apoio com o contexto preenchido. Avisos internos de conclusão/falha abrem a prévia específica.
- **8.3 — Revisão e aplicação:** rascunhos de meta, ação para o plano, aviso interno e nota qualitativa de diagnóstico. O usuário escolhe alvo, unidade, direção, responsável, prazo e meta relacionada quando aplicável. Revisar ou rejeitar não cria o recurso. Aprovação exige conteúdo válido, justificativa e confirmação. A sugestão aplicada deixa de ser editável e registra aprovador demonstrativo, data, conteúdo aplicado, fontes e resultado. Falha simulada ocorre antes da criação e permite nova tentativa. A mesma sugestão encerrada não é aplicada novamente.
- **Origem no destino:** metas, ações e avisos exibem a origem revisada no ICF Coach. Notas qualitativas aparecem no histórico em seção própria, sem alterar questionários, ciclos oficiais ou scores. Ações permanecem pendentes e não recebem evidência ou conclusão automática. Metas relacionadas precisam corresponder ao período, dimensão e escopo da análise.

## Validação

- TypeScript sem erros.
- Chrome: plano bloqueado, pedido sem ativação, plano aprovado, contexto insuficiente e encaminhamento consultivo.
- Chrome: seleção de fonte, falha/reprocessamento, duas tentativas preservadas, indicador alterado de 40 para 99 sem modificar a prévia anterior.
- Chrome: rejeição sem recurso, revisão com rascunho preservado ao navegar, campos obrigatórios, meta aplicada, tarefa com meta e origem, falha de aplicação sem criação, nota separada dos scores, aviso interno único e foco na análise correta.
- Modelos: separação por empresa/período/escopo/dimensão, identidade de revisão, fonte copiada, ausência de fontes, rascunhos sem valores-alvo presumidos e validação dos quatro tipos. Ciclos de diagnóstico só entram como fonte após processamento; evidências e revisão são preservadas.
- Desktop e 320 px: contexto, resultado e formulários de revisão; inspeção visual e movimento reduzido. Progresso e formulários seguem as orientações consultadas do Modern Web Guidance.
- Build de produção concluído com sucesso: página principal de 65 kB e 168 kB de JavaScript no primeiro carregamento. O aviso preexistente do SWC nativo do Windows permanece; o Next concluiu a compilação com a alternativa disponível no ambiente.

## Limitações

Este fluxo é uma prévia determinística local: não interpreta linguagem natural, não usa LLM, não executa Python nem envia dados a terceiros. O identificador de contrato é apenas um formato interno de demonstração, sem endpoint ou integração fabricada. Os rascunhos são organizacionais, não recomendações metodológicas ou financeiras definitivas.

Não há login, RBAC, autorização no servidor, RLS, fila durável, aplicação transacional nem garantia de idempotência entre sessões. As verificações locais e os testes de filtragem não demonstram segurança multi-tenant real. Backend e testes de isolamento continuam obrigatórios antes de dados de clientes.

As confirmações usam ator demonstrativo; autorização real, modelo/worker, confiança, política de dados e retenção dependem de implementação e decisões posteriores. Dados, fontes copiadas e auditoria são apagados ao recarregar. Notificações são internas e simuladas. As notas de diagnóstico não produzem maturidade nem XP; criar uma ação por sugestão não a conclui.

## Arquivos

Novos: `src/lib/ai-preview.ts`, `src/app/use-ai-preview.ts`, `src/app/hub-ai-coach.tsx`, `src/app/hub-ai-coach.css`, `src/app/hub-ai-origin.tsx` e este registro.

Alterados: `src/app/page.tsx`, `src/app/hub-navigation.tsx`, `src/app/hub-notifications.tsx`, `src/app/use-notification-delivery.ts`, `src/lib/mock.ts`, `src/app/hub-goals.tsx`, `src/app/hub-action-plan.tsx`, `src/app/hub-insights.tsx`, `src/app/hub-subscriptions.tsx` e `README.md`.

Próximo passo: épico 9 — privacidade, governança e rastreabilidade no frontend, após confirmação do usuário. Login e página de vendas permanecem adiados.
