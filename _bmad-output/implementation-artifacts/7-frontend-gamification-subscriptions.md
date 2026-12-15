# Épico 7 — Gamificação e planos no frontend

Data: 2026-12-11. Escopo: experiência demonstrativa, com dados fictícios e estado em memória.

## Entrega por história

- **7.1 — Missões e conquistas:** removidos XP, nível e progressos fixos da interface. Missões refletem registros da sessão: ciclo processado, indicador com origem/período, ação concluída com evidência textual e plano integralmente concluído com evidências. Conquistas mantêm origem, estado, versão da regra e histórico. Uma mesma origem não gera registros repetidos. Reabrir a ação suspende a conquista e sua pontuação ativa; concluir novamente revalida o registro original. O brasão do plano é suspenso se o conjunto de ações deixa de atender ao critério. Não há punição por ausência diária.
- **Pontuação:** inicialmente sem valores definidos. A gestão pode publicar pontos inteiros não negativos por tipo de conquista, com justificativa e confirmação de uso demonstrativo. A pontuação é capturada no primeiro registro de cada origem. Novas configurações não recalculam conquistas anteriores, inclusive registros sem pontuação. Não foram adotadas faixas de nível nem fórmulas ICF a partir dos exemplos do PRD. XP, maturidade, performance e progresso de execução permanecem separados.
- **7.2 — Assinatura:** visão do plano vigente com versão, preço demonstrativo, recursos, unidades/registros em uso, limites informados e histórico. Limites começam como não definidos, sem presumir consumo ilimitado. O plano Essencial preserva o preço de exemplo já existente de R$ 249; a opção com IA começa sob consulta. A consulta de elegibilidade explica quando IA não está incluída; quando incluída, informa que a experiência analítica depende da etapa seguinte.
- **7.3 — Pedidos:** solicitar alteração de plano ou apoio consultivo contratado, com empresa, contexto, estado e histórico. Pedidos repetidos da mesma opção/versão em aberto são rejeitados. A gestão pode analisar, aprovar ou recusar com justificativa; aprovação exige confirmação explícita. O pedido guarda a versão escolhida. Somente a aprovação aplica essa versão à assinatura demonstrativa, após verificar compatibilidade dos limites com o uso atual. Aprovar serviço consultivo não troca o plano. Pedidos encerrados não são reaplicados. Avisos internos abrem o pedido específico com foco.
- **7.4 — Catálogo:** publicação de versões com nome, preço, limites, elegibilidade de IA, justificativa, autor e data. O fluxo principal permanece incluído nas duas opções deste MVP. Valores inválidos, nomes duplicados, limites negativos e conflitos com utilização são rejeitados. Publicar catálogo preserva assinaturas e pedidos históricos; adotar outra versão depende de novo pedido revisado.

## Validação

- TypeScript sem erros.
- Chrome: estado inicial sem XP presumido, pontuação inválida rejeitada, ausência de conquista sem evidência, origem única, suspensão/revalidação, preservação da pontuação após mudança de regra e pontuação nova aplicada a outra origem.
- Chrome: pedido sem ativação automática, duplicatas, confirmação de aprovação, pedido em análise, catálogo alterado sem reescrever o pedido, adoção da versão solicitada, conflitos de limite rejeitados, nova versão aplicada após revisão, serviço sem troca de plano e foco por aviso.
- Modelo: elegibilidade, idempotência, suspensão/revalidação, plano completo, revisão de indicador sem nova concessão, contexto de empresa, versões e limites.
- Desktop e 320 px: missões, assinatura, pedidos e configuração de XP; movimento reduzido, formulários escuros e campos legíveis. Inspeção visual corrigiu um textarea que estava com estilo nativo. Formulários e progresso seguem Modern Web Guidance.
- Build de produção concluído com sucesso: página principal de 57,2 kB, com 160 kB de JavaScript no primeiro carregamento. Permanece o aviso preexistente do SWC nativo do Windows; o Next concluiu a compilação com a alternativa disponível no ambiente.

## Limitações

Os critérios e as configurações publicados na tela são da demonstração; não constituem homologação da metodologia, política oficial de XP ou condições comerciais. Os valores do PRD identificados como ilustrativos não foram transformados em pontuação automática. Não há IA executando análises nesta etapa.

Não há cobrança, pagamento, contratação, autenticação ou autorização reais. As confirmações da gestão operam somente sobre o estado local. A aplicação real de permissões, limites de consumo, regras de concessão e isolamento de empresas exige backend, validação no servidor e testes de segurança. Os limites numéricos são exibidos e verificados na configuração/adoção; não são uma barreira de consumo no servidor.

Dados e auditoria são perdidos ao recarregar. Avisos permanecem internos e simulados. O plano da sessão é o conjunto atual de ações do exemplo; múltiplos planos independentes e políticas comerciais adicionais dependem da evolução do domínio. Privacidade completa fica para governança; o botão sobre dados leva ao apoio existente.

## Arquivos

Novos: `src/lib/gamification.ts`, `src/lib/subscriptions.ts`, `src/app/use-gamification.ts`, `src/app/use-subscriptions.ts`, `src/app/hub-gamification.tsx`, `src/app/hub-subscriptions.tsx`, `src/app/hub-membership.css` e este registro.

Alterados: `src/app/page.tsx`, `src/app/hub-rewards.tsx`, `src/app/hub-dashboard.tsx`, `src/app/hub-execution-progress.tsx`, `src/app/hub-navigation.tsx`, `src/app/hub-notifications.tsx` e `README.md`.

Próximo passo: épico 8 — experiência de IA aprovada, ainda em frontend simulado, após confirmação do usuário. Login e página de vendas permanecem adiados.
