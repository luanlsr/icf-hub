# Épico 6 — Carteira e apoio da iLimit no frontend

Data: 2026-12-11. Escopo: interface navegável com dados fictícios e estado em memória.

## Entrega por história

- **6.1 — Carteira:** busca e filtros combináveis por acompanhamento, consultor, segmento, histórico e pendência. Os filtros são preservados ao abrir uma empresa e retornar. Cada cartão distingue ausência de indicadores, ciclos processados, revisão/complementação, processamento, falha de diagnóstico, sincronização com falha, apoio aberto e ações atrasadas. A comparação histórica exige períodos distintos no mesmo escopo e versão do questionário; não é calculada evolução de score. Última movimentação considera indicadores, diagnósticos, pareceres, metas, ações, comentários, atribuições e atendimentos da empresa. Uma recuperação bem-sucedida de sincronização substitui o sinal da falha anterior na mesma fonte e unidade.
- **6.2 — Atribuições:** troca de consultor com justificativa, empresa, escopo de acompanhamento, autor e data. Histórico consultável e aviso interno com atalho para a empresa. O estado inicial dos exemplos não recebe auditoria retroativa fictícia.
- **6.3 — Apoio consultivo:** perfil mostra ciclos salvos e abre o histórico com contexto da empresa. Revisões continuam versionadas. Comentários em metas e ações preservam autor, data e alvo, e aparecem como leitura no portal do cliente. Empresas sem registros mostram estados vazios próprios.
- **6.4 — Consultores:** nova entrada no menu da gestão, com volume de empresas, apoios abertos, apoios concluídos e pendências de revisão/complementação. Capacidade começa como não informada; o gestor pode registrar um limite inteiro de empresas simultâneas, inclusive zero, com contexto e histórico. Nenhuma estimativa de horas, SLA ou capacidade real é inferida. Encerramentos são contabilizados pelo responsável registrado no evento de conclusão, sem transferência retroativa após reatribuição.
- **6.5 — Atendimento:** responsável próprio, filtros por empresa, estado, responsável e prioridade, atribuição com justificativa, histórico de atendimento e notificações internas com foco no pedido específico. O cliente acompanha os estados e o histórico, sem os formulários da gestão. Trocar o consultor da empresa não altera silenciosamente o responsável de atendimentos existentes. Pedidos novos recebem o consultor atual da empresa fictícia.

## Validação

- TypeScript sem erros.
- Chrome: filtros e retorno à carteira, perfis com dados separados, atribuição com justificativa, atualização dos volumes, capacidade ausente/zero/informada, filtros de atendimento, responsável próprio, encerramento histórico, retorno ao cliente e foco por notificação.
- Chrome: dois períodos no mesmo escopo e questionário, revisão contextual por empresa, comentários de meta/ação somente leitura no cliente, falha e recuperação do conector simulado refletidas na carteira.
- Modelo de carteira: separação dos registros por empresa, comparação por período/escopo/versão, recuperação da fonte, filtros combinados e atualização por eventos.
- Layout de carteira, perfil, consultores e atendimento verificado em 320 px; inspeção visual da carteira no desktop. Tabela de consultores com cabeçalhos semânticos e apresentação empilhada por container query, seguindo Modern Web Guidance.
- Build de produção concluído com sucesso: página principal de 51,5 kB, com 154 kB de JavaScript no primeiro carregamento. Permanece o aviso preexistente do SWC nativo do Windows; o Next concluiu a compilação com a alternativa disponível no ambiente.

## Limitações

A alternância de áreas é uma demonstração; não autentica pessoas nem concede permissões reais. Os filtros e verificações locais não substituem autorização no servidor, RBAC, RLS ou testes de isolamento. Os critérios de segurança e escopo administrativo do épico permanecem pendentes do backend.

Dados, atribuições, capacidade e auditoria são apenas da sessão e se perdem ao recarregar. Notificações usam o canal interno simulado existente, sem envio externo ou roteamento real para contas de consultores. Estados iniciais de acompanhamento são exemplos; falta de dados e falha de integração não representam baixa performance. Maturidade, performance e XP permanecem separados.

## Arquivos

Novos: `src/lib/portfolio.ts`, `src/app/hub-portfolio.tsx`, `src/app/hub-consultants.tsx`, `src/app/hub-portfolio.css` e este registro.

Alterados: `src/app/page.tsx`, `src/app/hub-navigation.tsx`, `src/app/hub-dashboard.tsx`, `src/app/hub-insights.tsx`, `src/app/hub-company-profile.tsx`, `src/app/hub-support.tsx`, `src/app/hub-comments.tsx`, `src/app/hub-notifications.tsx` e `README.md`.

Próximo passo: épico 7 — gamificação e planos, após confirmação do usuário. Login e página de vendas permanecem adiados.
