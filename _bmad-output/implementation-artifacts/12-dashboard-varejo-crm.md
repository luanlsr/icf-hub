# Dashboards e CRM demonstrativos

A Horizonte Mobile representa uma rede fictícia de três lojas físicas de eletrônicos. O mostruário ilustra o recorte de quatro produtos em novembro e dezembro de 2026. O ranking permite selecionar produto, período, unidade e critério. O mix empilhado usa os mesmos dados do ranking. A receita mensal geral tem cobertura maior que esse recorte.

O iLimit Management reúne o fluxo da carteira e os próximos retornos na abertura. O CRM organiza as empresas pelos três estados de acompanhamento já usados na carteira. O quadro aceita arraste e seleção de etapa. Os cadastros, contatos, agenda, histórico de movimentações e a equipe compartilham o estado da sessão. Alocar um consultor a uma equipe atualiza o diretório usado nos filtros e formulários de atribuição.

As séries por dimensão em indicadores, prioridades, metas, ações e relatórios exibem contagens de registros. O portal continua usando o ciclo ICF do PRD. Maturidade, performance empresarial e XP têm significados próprios.

## Referências e ativos

- Os painéis densos das referências financeiras e de trading orientaram a leitura comparativa dos dados. [Trading Dashboard](https://dribbble.com/shots/27601386-Trading-Dashboard-for-Market-Data-Analysis-and-Execution) · [Steadi](https://dribbble.com/shots/27567784-Finance-Dashboard-Design) · [Personal Finance](https://dribbble.com/shots/26871197-Dashboard-Design-for-Personal-Finance-Management)
- O mostruário combina um item em destaque e um ranking navegável. [Car Rental Dashboard](https://dribbble.com/shots/27090855-Dashboard-Design-For-a-Car-Rental-Service)
- O quadro operacional, as visões por contexto e a adaptação para toque partiram dos exemplos de acompanhamento. [AgroControl](https://dribbble.com/shots/27386605-Agriculture-Task-Management-Dashboard-Design-AgroControl) · [CuraNet](https://dribbble.com/shots/26644396-Healthcare-Web-App-Dashboard-Design-CuraNet) · [AI Radiology](https://dribbble.com/shots/27858924-AI-Radiology-Medical-Imaging-Dashboard)
- O Web3 específico e o item individual do Magnific tiveram acesso indisponível. Os exemplos de vidro, órbita e gráficos enviados anteriormente orientaram a direção visual nesses pontos.
- As imagens de catálogo foram obtidas da Apple e otimizadas para WebP em `public/products`. [iPhone 16](https://www.apple.com/shop/buy-iphone/iphone-16) · [iPhone 17](https://www.apple.com/shop/buy-iphone/iphone-17) · [AirPods Pro](https://www.apple.com/airpods-pro/)

## Implementação

- `retail-demo.ts` e `hub-retail.tsx` contêm os dados fictícios e o mostruário com comparativos.
- `use-crm-session.ts` e `hub-crm.tsx` contêm os fluxos locais do relacionamento e da estrutura da iLimit.
- `hub-studio.css` e `hub-dimension-activity.tsx` adicionam componentes responsivos e movimento associado aos dados. O Motion Lab utiliza os mesmos componentes.
- `page.tsx`, `hub-dashboard.tsx` e `hub-navigation.tsx` ligam as visões às telas e aos menus. O perfil da empresa abre agenda e contatos no contexto da carteira. Os componentes existentes de carteira, apoio, consultores e distribuição usam o diretório da sessão.
- `public/sw.js` inclui os produtos no cache do PWA.

Os registros se encerram com a sessão. Contratos, integrações, armazenamento e autorização seguem como trabalho de backend. A animação ocorre nas trocas de conteúdo, entrada de componentes e interação. Desktop e mobile usam o mesmo conteúdo com composição responsiva.

## Verificação

O build de produção passou com checagem TypeScript. A execução independente do ESLint ficou bloqueada pela dependência `estraverse` ausente no ambiente.

No Chrome, os testes cobriram cadastro de empresa, mudança de etapa pelo seletor e por eventos de arraste, agenda filtrada a partir do perfil, criação de retorno e de contato, histórico, equipes e consultores. No portal, verificaram as imagens, troca de loja e mês, alteração do líder ao mudar o critério, distribuição em metas, navegação até Comercial e as prévias compartilhadas do Motion Lab. O mostruário foi conferido em 1.024, 768, 375 e 320 px, sem rolagem horizontal, e a preferência de movimento reduzido foi testada.

A versão atualizada está disponível em `http://127.0.0.1:3002/`. A próxima revisão visual pode comparar o mostruário e o fluxo da carteira nas duas visões do Hub.
