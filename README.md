# ICF Hub — Starter para Codex

Protótipo inicial navegável do **ICF Hub**, plataforma da **iLimit** baseada na metodologia **ICF**.

## Executar

Pré-requisito: Node.js 20+ e npm.

```bash
npm install
npm run dev
```

Abra http://localhost:3000. A página inicial `/` é a landing pública de vendas ([src/landing](src/landing)); o login fica em `/login`.

No modo demonstrativo, [demo-data.json](src/lib/demo-data.json) fornece os dados fictícios iniciais. A interface salva as alterações em JSON no armazenamento local do navegador, sob a chave `icf-hub:demo`. Os registros reaparecem ao recarregar no mesmo perfil e endereço. Para retornar aos dados iniciais, remova essa chave nas ferramentas do navegador. Use somente dados fictícios na demonstração.

A leitura e a gravação passam por [demo-store.ts](src/lib/demo-store.ts), por meio do hook `useDemoState`. A base versionada fornece os registros iniciais e as alterações ficam no navegador de cada pessoa. A futura persistência no Supabase exige operações de API e permissões para cada módulo.

Execute `npm run test:demo` para verificar a persistência local. As fontes da landing estão em [src/landing/fonts](src/landing/fonts), com as licenças de Inter e Inter Tight.

### Contas de demonstração

O login demonstrativo usa as contas de [demo-accounts.json](src/lib/demo-accounts.json), lidas só no servidor ([route handler](src/app/api/demo-auth/route.ts)). A sessão fica em um cookie httpOnly assinado com `DEMO_AUTH_SECRET`. O [middleware](src/middleware.ts) aplica as regras por rota: `/management` só para admin, `/cliente` só para usuário de empresa, e quem não entrou volta para o login em `/login`. É uma proteção de demonstração; os dados de verdade dependem da autorização da API.

| Visão | E-mail | Senha |
| --- | --- | --- |
| iLimit Management (admin) | `admin@icfhub.demo` | `Admin@Demo2026` |
| Portal do Cliente (usuário) | `cliente@icfhub.demo` | `Cliente@Demo2026` |

Cada conta vê somente a sua visão; não há troca de visão na interface.

## O que existe
- Next.js + TypeScript, interface responsiva
- Ambiente demonstrativo com login e rotas próprias para iLimit Management e Portal do Cliente. No modo conectado, a API valida os vínculos de cada conta.
- Guia inicial conectado ao cadastro e às unidades da sessão, com encaminhamento ao diagnóstico; navegação acessível por teclado e menu mobile com fundo inativo
- Dashboard, empresas, sete dimensões e planos de ação com mocks
- Portal da Horizonte Mobile com mostruário Apple, ranking por unidades ou receita e comparação por loja e período
- CRM demonstrativo da iLimit com kanban, agenda, contatos, movimentações, equipes e consultores compartilhados com os fluxos da carteira
- ICF Work demonstrativo com projetos e tarefas editáveis, checklist, calendário e histórico de alterações por registro no JSON
- Motion Lab em `/design-system`: componentes de vidro azul, contadores, gráficos alternáveis, órbitas e matriz de execução reutilizados nos dashboards; controle de pausa, movimento reduzido e animações condicionadas à visibilidade
- Indicadores da sessão com filtros, evolução temporal e rastreabilidade; pedidos de complementação do diagnóstico ligados a metas, ações e apoio consultivo
- Acompanhamento de execução com histórico, evidências, alertas de prazo configuráveis e simulação de falha/reprocessamento dos avisos internos
- Carteira filtrável da iLimit, atribuições com histórico, visão de consultores com capacidade informada e central de apoio com responsável próprio
- Missões e conquistas com origem, evidências e histórico; pontuação de XP configurável sem valores presumidos; planos versionados e pedidos de upgrade/serviço com revisão demonstrativa
- ICF Coach em prévia local: seleção de fontes, contexto preservado, processamento/falhas simulados e rascunhos aplicados somente após revisão humana
- Privacidade e governança em demonstração: solicitações revisadas, operações em cópias fictícias, políticas versionadas, prévia de retenção, auditoria minimizada e incidentes informados
- Fronteiras de evolução documentadas em `docs/WORKSPACE_BOUNDARIES.md`
- PRD original em `docs/PRD_original_v1.md`
- Contexto, decisões, perguntas bloqueantes e `AGENTS.md` para Codex

## O que NÃO existe
Fluxo completo de autenticação/cadastro/recuperação em produção, integrações reais Kommo/Reportei, IA conectada e metodologia oficial implementada. O backend .NET/EF Core possui base de sessão Identity (login de conta confirmada, sessão, logout e CSRF), migrations e RLS comprovadas no PostgreSQL de testes; implantação e conta runtime ainda precisam ser provisionadas. Os módulos de negócio usam mocks. O modo conectado cobre conta, convites e consulta das filiais autorizadas. **Não usar com dados reais.**

Panorama atualizado: [MVP_STATUS.md](docs/MVP_STATUS.md). Contrato da sessão e pendências: [AUTH_SESSION.md](docs/AUTH_SESSION.md).

Testes de banco: `& ./infra/database/test-isolation.ps1` (Docker ativo, dependências .NET restauradas). Consulte `infra/database/README.md`. A API exige `ConnectionStrings__IcfHub` com conta runtime sem privilégios administrativos.

## Escopo vigente

Hospedagem preparada: [Vercel + Railway + Supabase](docs/DEPLOY_VERCEL_RAILWAY_SUPABASE.md). A demonstração segue disponível e há um modo de acesso conectado. A configuração de hospedagem do repositório ainda precisa ser validada em staging. A API usa Docker e exige conexão runtime explícita; migrations usam `ConnectionStrings__IcfHubMigrations` separadamente.

O [PRD](_bmad-output/planning-artifacts/prd.md) inclui ICF CRM e ICF Work exclusivos da equipe iLimit na primeira versão. A expansão cobre comercial, clientes/contratos, projetos/tarefas, equipes e automações, com transição gradual de Kommo/ClickUp. O Portal do Cliente mantém o fluxo estratégico self-service. O original v1 permanece histórico.

O backlog preserva Epics 1–9 e acrescenta 10–13. Consulte [o plano de expansão](docs/CRM_WORK_PLANO.md) para dependências, critérios de corte e estado real da implementação.

## Abrir no Codex
Extraia o ZIP, abra a pasta no editor com Codex ou importe para um repositório Git e selecione-o no Codex. Leia `AGENTS.md`.

Prompt inicial sugerido:

> Leia AGENTS.md e os documentos em docs. Inspecione o projeto e proponha um plano incremental para evoluir o protótipo frontend do ICF Hub, sem implementar backend ainda. Priorize qualidade visual, componentes reutilizáveis, estados vazios e responsividade. Não altere a metodologia nem invente regras de negócio.
