# Épico 9 — Privacidade, governança e rastreabilidade no frontend

Data: 2026-12-11. Entrega de experiência demonstrativa; os critérios que exigem servidor, proteção de dados real ou operação jurídica continuam pendentes.

## Entrega por história

- **9.1 — Exportação e correção:** cliente solicita operação por categoria e empresa inteira ou unidade. O escopo de filial inclui apenas registros vinculados àquela unidade. O pedido guarda uma cópia dos registros fictícios existentes na sessão; o contexto adicional é opcional. Finalidade e base legal são informadas na avaliação pelo responsável. Exportação e correção aprovadas geram JSON local identificado como demonstração. A correção altera somente a cópia, sem atualizar o cadastro ou indicador original.
- **9.2 — Anonimização e exclusão:** revisão exige política demonstrativa aplicável, confirmação da análise de retenção, finalidade, base legal e justificativa. O responsável pode preservar itens com motivo e escopo. O resultado registra contagens e estado parcial quando necessário. Conteúdo é omitido do resultado dessas operações; os originais e a cópia inicial do pedido permanecem na memória da demonstração. Não há descarte real nem comprovação de anonimização irreversível.
- **9.3 — Classificação e retenção:** políticas começam vazias, com classificação, finalidade, base legal, responsável, restrições, justificativa e versões. Retenção pode exigir revisão caso a caso ou uma duração expressamente informada. A rotina manual usa data de referência explícita e datas de registro conhecidas, no calendário de Cuiabá. Registros sem data base ficam não avaliáveis. A prévia registra contagens sem modificar originais; não existe agendamento. Repetir a mesma política, referência e conjunto elegível na sessão é bloqueado.
- **9.4 — Auditoria:** somente leitura na visão de gestão, com filtros por empresa, módulo, ator informado e datas de Cuiabá. Reúne metadados dos históricos de indicadores, diagnósticos, execução, apoio, atribuições, comentários, planos, conquistas e IA, além dos novos eventos de estrutura e governança. Não copia textos livres, valores corrigidos, evidências ou resumo de incidentes. Eventos anteriores mantêm identidade e resultado ao mudar estado atual ou plano. Não representa cobertura completa de acessos e alterações do produto.
- **9.5 — Incidentes:** registro manual de empresa, categoria, severidade, responsável e resumo minimizado; acompanhamento com estado e justificativa. Um aviso interno opcional abre e focaliza o incidente específico. Nenhum detector de acesso indevido ou envio a terceiros foi implementado.
- **9.6 — Decisões:** estados recebida, em análise, aprovada, rejeitada, processando, concluída, parcial e falha. Aprovar não executa: a simulação em cópia exige nova confirmação. Rejeição permite motivo sem exigir finalidade/base legal ainda não avaliadas e bloqueia execução. Tentativas de falha e reprocessamento preservam histórico. Avisos ao cliente abrem o pedido específico.

## Validação

- TypeScript sem erros.
- Chrome local: visão do cliente sem controles administrativos; políticas inicialmente vazias; pedido com contexto opcional; bloqueio de pedido duplicado; avaliação separada da execução; falha e segunda tentativa; correção presente na cópia; operação destrutiva bloqueada sem política; preservação parcial; política versionada; retenção e bloqueio de rotina repetida; rejeição sem execução.
- Chrome local: aviso de resultado na visão do cliente; aviso de incidente abre e focaliza o registro; atualização de incidente; auditoria sem conteúdo livre e sem botões de edição; filtro por módulo e intervalo de datas inválido; download gera Blob e nome demonstrativo (clique de gravação interceptado no teste).
- Modelos: separação por empresa, unidade e categoria; cópia sem mutação dos originais; validação de campo e valor de correção; política obrigatória e pertencente ao escopo; motivo de preservação; contagens parciais; datas de retenção em Cuiabá e ausência de data base; versões vigentes; estabilidade e minimização da auditoria.
- Inspeção visual desktop; verificação de largura em 320 px para cliente e incidentes administrativos; preferência de movimento reduzido. Formulários, confirmações e progresso seguem as orientações consultadas do Modern Web Guidance.
- Build de produção concluído com sucesso: página principal de 76,2 kB e 179 kB de JavaScript no primeiro carregamento. O aviso preexistente do SWC nativo do Windows permanece; o Next concluiu com a alternativa disponível no ambiente. O comando isolado de lint não foi revalidado nesta etapa; a dependência `estraverse` estava ausente na verificação anterior.

## Limitações e decisões pendentes

Não há autenticação, RBAC real, autorização no servidor, RLS, trilha imutável, armazenamento persistente, captura de IP/sessão/dispositivo, exportação protegida ou eliminação física. As distinções entre áreas e filtros locais não comprovam segurança multi-tenant. Dados e decisões desaparecem ao recarregar. Download é um arquivo local de dados fictícios, sem link autenticado de produção.

Não há política, hipótese legal, prazo obrigatório, fórmula, recomendação jurídica ou regra de acesso presumida. O responsável precisa validar classificação, finalidade, bases legais, retenção, preservação, papéis e resposta a incidentes antes da implementação real. A referência da [ANPD sobre direitos dos titulares](https://www.gov.br/anpd/pt-br/assuntos/titular-de-dados/direito-dos-titulares) orientou a terminologia; este fluxo não declara conformidade com a LGPD.

Maturidade, performance e XP permanecem separados. Nenhuma operação de privacidade altera scores ou concede conquistas. Sem backend, conectores, mensageria ou serviços externos novos.

## Arquivos

Novos: `src/lib/governance.ts`, `src/lib/governance-data.ts`, `src/app/use-governance.ts`, `src/app/hub-governance.tsx`, `src/app/hub-governance.css`, `src/app/hub-privacy-requests.tsx`, `src/app/hub-governance-policies.tsx`, `src/app/hub-governance-security.tsx` e este registro.

Alterados: `src/app/page.tsx`, `src/app/hub-navigation.tsx`, `src/app/hub-notifications.tsx`, `src/app/hub-insights.tsx`, `src/app/hub-subscriptions.tsx` e `README.md`.

Próximo passo proposto: revisão geral do frontend, somente após confirmação do usuário. Login e página de vendas permanecem adiados. Nenhum início de backend está autorizado nesta etapa.
