# ICF Hub — Starter para Codex

Protótipo inicial navegável do **ICF Hub**, plataforma da **iLimit** baseada na metodologia **ICF**.

## Executar

Pré-requisito: Node.js 20+ e npm.

```bash
npm install
npm run dev
```

Abra http://localhost:3000.

## O que existe
- Next.js + TypeScript, interface responsiva
- Alternância entre iLimit Management e Portal do Cliente
- Guia inicial conectado ao cadastro e às unidades da sessão, com encaminhamento ao diagnóstico; navegação acessível por teclado e menu mobile com fundo inativo
- Dashboard, empresas, sete dimensões e planos de ação com mocks
- Portal da Horizonte Mobile com mostruário Apple, ranking por unidades ou receita e comparação por loja e período
- CRM demonstrativo da iLimit com kanban, agenda, contatos, movimentações, equipes e consultores compartilhados com os fluxos da carteira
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
Fluxo completo de autenticação/cadastro/recuperação em produção, integrações reais Kommo/Reportei, IA conectada e metodologia oficial implementada. O backend .NET/EF Core possui base de sessão Identity (login de conta confirmada, sessão, logout e CSRF), migrations e RLS comprovadas no PostgreSQL de testes; implantação e conta runtime ainda precisam ser provisionadas. O frontend usa mocks e não está conectado à API. **Não usar com dados reais.**

Panorama atualizado: [MVP_STATUS.md](docs/MVP_STATUS.md). Contrato da sessão e pendências: [AUTH_SESSION.md](docs/AUTH_SESSION.md).

Testes de banco: `& ./infra/database/test-isolation.ps1` (Docker ativo, dependências .NET restauradas). Consulte `infra/database/README.md`. A API exige `ConnectionStrings__IcfHub` com conta runtime sem privilégios administrativos.

## Escopo vigente

Hospedagem preparada: [Vercel + Railway + Supabase](docs/DEPLOY_VERCEL_RAILWAY_SUPABASE.md). O frontend continua demonstrativo; nenhuma publicação ou conexão remota foi realizada. A API usa Docker e exige conexão runtime explícita; migrations usam `ConnectionStrings__IcfHubMigrations` separadamente.

O [PRD](_bmad-output/planning-artifacts/prd.md) inclui ICF CRM e ICF Work exclusivos da equipe iLimit na primeira versão. A expansão cobre comercial, clientes/contratos, projetos/tarefas, equipes e automações, com transição gradual de Kommo/ClickUp. O Portal do Cliente mantém o fluxo estratégico self-service. O original v1 permanece histórico.

O backlog preserva Epics 1–9 e acrescenta 10–13. Consulte [o plano de expansão](docs/CRM_WORK_PLANO.md) para dependências, critérios de corte e estado real da implementação.

## Abrir no Codex
Extraia o ZIP, abra a pasta no editor com Codex ou importe para um repositório Git e selecione-o no Codex. Leia `AGENTS.md`.

Prompt inicial sugerido:

> Leia AGENTS.md e os documentos em docs. Inspecione o projeto e proponha um plano incremental para evoluir o protótipo frontend do ICF Hub, sem implementar backend ainda. Priorize qualidade visual, componentes reutilizáveis, estados vazios e responsividade. Não altere a metodologia nem invente regras de negócio.
