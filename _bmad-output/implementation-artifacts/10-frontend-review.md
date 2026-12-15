# Revisão geral do frontend — ICF Hub

Data: 2026-12-12. Escopo aprovado: revisar e corrigir a demonstração navegável nas visões iLimit Management e Portal do Cliente. Login, página de vendas e backend permanecem fora desta etapa.

## Resultado e correções

1. **Menu mobile:** o teste inicial confirmou que Tab alcançava o conteúdo atrás do painel. O estado de abertura agora é compartilhado com a estrutura principal; conteúdo, atalho e aviso de conquista ficam inativos enquanto o painel está aberto. A navegação é identificada como diálogo, recebe foco, impede rolagem do fundo e devolve foco ao botão ao fechar com Escape ou pelo fundo. Ao voltar ao layout desktop, o painel fecha e libera o conteúdo. Não foi criada uma política de autorização: isso é apenas comportamento de interface.
2. **Submenus:** disclosures passam a usar botões nativos com `aria-expanded`, `aria-controls` e conteúdo oculto quando recolhido. O grupo da tela escolhida se expande. Foram preservados os grupos, atalhos e estilos do modelo Sol.
3. **Atalho e contexto:** primeiro controle de teclado permite pular para o título principal. As trocas de tela atualizam o título da aba com página e área, além do foco já existente no cabeçalho.
4. **Onboarding:** removido o campo meramente ilustrativo. O guia exibe nome, segmento, objetivo, colaboradores, produtos e unidades da sessão; abre os formulários existentes; permite voltar à etapa anterior com os dados salvos; termina no diagnóstico. Progresso significa navegação pelo guia, sem atestar maturidade, performance, XP ou conclusão obrigatória do cadastro.
5. **Marca e PWA:** caminhos de logo e ícones foram padronizados conforme a capitalização real dos arquivos (`ilimit`). A divergência era tolerada no Windows, mas poderia falhar em hospedagem com caminhos sensíveis a maiúsculas. Cache atualizado para v3; ativação remove apenas os caches próprios v1/v2, preservando caches não relacionados.

As correções de navegação e foco seguiram o Modern Web Guidance. Nenhuma nova dependência foi adicionada.

## Verificações executadas

| Verificação | Resultado e alcance |
|---|---|
| Varredura de apresentação | 34 entradas de tela em 1440, 768, 375 e 320 px; 136 combinações iniciais |
| Regressão após correções | 167 estados, incluindo abas internas em desktop; sem transbordamento horizontal da página, imagens visíveis quebradas, controles de formulário visíveis sem rótulo ou botões visíveis sem nome nas verificações realizadas |
| Inspeção visual | Dashboards desktop de gestão e cliente; preservação do visual escuro e dourado |
| Teclado | Primeiro Tab alcança o atalho; Enter leva ao título; 60 avanços com Tab com painel aberto não alcançam o fundo; Escape fecha e restaura foco; redimensionamento para desktop libera o conteúdo |
| Onboarding funcional | Edição de empresa fictícia e cadastro de unidade fictícia nos formulários existentes; retorno ao guia com dados atualizados; etapa final abre diagnóstico |
| PWA | Service worker ativado; manifesto `standalone`; ícones retornam HTTP 200; após visita online, recarga offline abre shell e navegação para guia |
| Assets e cache | Caminhos de ícones conferidos contra os nomes exatos no filesystem; ativação do worker testada para excluir somente v1/v2 próprios |
| TypeScript | `tsc --noEmit --incremental false`: passou |
| Produção | `npm run build`: passou; página principal 77 kB, JavaScript inicial 180 kB |
| Regressão do build | `next start` na porta 3002; navegação, teclado, guia, ícones e shell offline passaram; sem exceções ou erros de console capturados no fluxo de navegação testado |
| Lint isolado | `npm run lint`: não passou; instalação existente não encontra a dependência transitiva `estraverse`. Falha antes da análise do código |

O aviso preexistente do SWC nativo do Windows permanece. O Next concluiu a compilação com a alternativa disponível. O build aprovado não equivale a um lint aprovado.

As verificações foram executadas no Chrome local por CDP com perfis temporários e dados fictícios. São verificações de apresentação e regressão direcionada; não substituem testes com leitores de tela, Safari/Firefox ou dispositivos físicos. Os roteiros desta revisão não foram instalados como uma suíte permanente de testes.

## Panorama do frontend

| Área | Estado atual da demonstração |
|---|---|
| Dashboards e sete dimensões | Navegáveis, com dados visuais identificados como fictícios e visões separadas de gestão e cliente |
| Guia e estrutura da empresa | Conectados aos formulários da sessão; matriz e filiais editáveis localmente |
| Dados, CSV e integrações | Fluxos de sessão e simulações de ingestão/sincronização; sem provedores conectados |
| Diagnóstico e relatórios | Respostas, contexto/evidências, versões, processamento simulado, revisão e relatório básico |
| Prioridades, metas e ações | Fluxos locais com acompanhamento, leituras, evidências, histórico e avisos |
| Carteira, consultores e apoio | Filtros, acompanhamento, atribuições e atendimento demonstrativo |
| Gamificação e planos | Missões/conquistas rastreáveis, XP configurável sem valores presumidos e solicitações comerciais locais |
| ICF Coach | Prévia determinística com revisão humana; sem modelo ou worker conectado |
| Privacidade e governança | Solicitações, políticas versionadas, prévia de retenção, auditoria minimizada e incidentes informados |
| PWA | Manifesto, ícones, worker e shell offline verificados localmente após visita online |

Esses estados qualificam a demonstração, não a conclusão dos critérios de produção dos épicos. As entregas específicas e suas limitações constam dos registros anteriores em `implementation-artifacts`.

## O que ainda falta

- **Qualidade técnica:** reparar a instalação das dependências do lint e executá-lo; estabelecer uma suíte permanente de regressão dos fluxos críticos.
- **Navegação persistente:** as telas continuam como estados locais na página `/`. URLs por tela, links diretos, integração com Voltar/Avançar do navegador e restauração de contexto após recarga ainda não foram implementados.
- **Validação da experiência:** aceite do cliente; leitura por tecnologia assistiva; Safari/Firefox; instalação e comportamento do PWA em Android/iOS reais. O teste offline cobre o shell após visita online, sem garantir toda combinação de módulo, versão e atualização.
- **Gestão de usuários:** a apresentação de usuários/acessos segue ilustrativa. Convites, edição de permissões e comportamento por papéis dependem das definições aprovadas; não foram inventadas regras de acesso.
- **Escopo visual e relatórios adicionais:** tema claro consta em documentos históricos, mas o modelo Sol atual é escuro. Sua retomada precisa ser confirmada frente à direção visual mais recente. Relatórios avançados continuam fora da entrega básica atual.
- **Adiados expressamente:** login e página de vendas.
- **Fora do frontend demonstrativo:** API .NET, banco, persistência, autenticação/autorização, multi-tenancy/RLS e seus testes, serviços externos, pagamentos, IA real e políticas legais aprovadas. O cache do shell deverá ser reavaliado antes de introduzir conteúdo autenticado ou dados reais.

Dados e alterações continuam somente em memória e desaparecem ao recarregar. Maturidade, performance e XP não foram combinados nem receberam fórmulas novas.

## Arquivos alterados

- Novo: `src/app/hub-onboarding.tsx` e este registro.
- Alterados: `src/app/page.tsx`, `src/app/hub-navigation.tsx`, `src/app/hub-shell.css`, `src/app/hub-insights.tsx`, `src/app/layout.tsx`, `public/manifest.webmanifest`, `public/sw.js` e `README.md`.

Servidor de demonstração: `http://127.0.0.1:3002`, executando o build local de produção. Nenhum deploy externo foi realizado.

Próximo passo sugerido: navegação por URL e histórico do navegador, preservando a demonstração local e sem iniciar autenticação ou backend. Aguardar confirmação do usuário antes de avançar para essa etapa.
