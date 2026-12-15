---
stepsCompleted:
  - 1
  - 2
  - 3
  - 4
  - 5
  - 6
  - 7
  - 8
  - 9
  - 3
inputDocuments:
  - 'E:/Projetos 2027/1 - ICF Hub/_bmad-output/planning-artifacts/prd.md'
  - 'E:/Projetos 2027/1 - ICF Hub/_bmad-output/planning-artifacts/prd-validation-report.md'
  - 'E:/Projetos 2027/1 - ICF Hub/docs/DECISIONS.md'
  - 'E:/Projetos 2027/1 - ICF Hub/docs/IDENTIDADE_E_ESCOPO.md'
  - 'E:/Projetos 2027/1 - ICF Hub/docs/PERGUNTAS_BLOQUEANTES.md'
  - 'E:/Projetos 2027/1 - ICF Hub/docs/PRD_original_v1.md'
  - 'E:/Projetos 2027/1 - ICF Hub/docs/Painel de Gestão Estratégica ICF Hub.webp'
  - 'E:/Projetos 2027/1 - ICF Hub/docs/Dashboard ICF Hub em Português.webp'
  - 'E:/Projetos 2027/1 - ICF Hub/docs/Da Estratégia ao Crescimento Sustentável.webp'
  - 'E:/Projetos 2027/1 - ICF Hub/Skills/Skill de Design Premium pra Saas/saas-premium-ui/SKILL.md'
  - 'E:/Projetos 2027/1 - ICF Hub/Skills/UI-UX Design/UI-UX Designer/SKILL.md'
---

# UX Design Specification - 1 - ICF Hub

**Author:** Luanr
**Date:** 2026-12-09

<!-- UX design content will be appended sequentially through collaborative workflow steps -->

## Executive Summary

### Extensão interna aprovada — 2026-12-13

Acrescentar no iLimit Management grupos Comercial, Operação e Equipe: leads/contatos/funis/propostas; clientes/contratos/projetos/tarefas/agenda; consultores/atribuições/carga. CRM comercial e saúde da carteira são visões distintas. O Portal do Cliente mantém diagnóstico, dimensões, indicadores, metas e planos; CRM/Work não são habilitados para clientes nesta versão.

Lista, Kanban e calendário compartilham registros, filtros e ações; o Kanban deve ter alternativa acessível ao arraste. Conversão de negócio exibe prévia e confirma os vínculos a criar/reutilizar. Importação apresenta mapeamento, rejeições, duplicidades e reconciliação por lote. Conteúdo interno e compartilhado possuem estados explícitos. Aplicar o design system azul `#00002D`/dourado e motion acessível vigente, com movimento reduzido e feedback de carregamento, erro, vazio e sucesso. Nenhum gráfico apresenta fórmula ou métrica presumida.

### Project Vision

O ICF Hub será uma plataforma SaaS B2B multi-tenant para ajudar empresas a entender sua situação, identificar gargalos e executar melhorias contínuas usando a metodologia ICF. O produto terá dois ambientes: Portal do Cliente, orientado à ação da empresa, e iLimit Management, orientado à carteira e à operação consultiva.

A experiência será self-service. O consultor será apoio opcional, e a IA ficará disponível em um plano superior futuro. O MVP de experiência usará dados simulados e não representará cálculos oficiais de score.

### Target Users

- Proprietário ou administrador da empresa: configura a organização, dados, usuários, integrações, metas e planos.
- Gestor da empresa: acompanha indicadores, equipes, metas e execução autorizada.
- Colaborador: executa tarefas, missões e registra evidências.
- Consultor iLimit: revisa diagnósticos e acompanha empresas autorizadas.
- Gestor ou diretor iLimit: acompanha carteira, consultores, riscos e evolução.
- Superadmin e suporte temporário: administram o ambiente global com acesso restrito, justificado e auditado.

### Key Design Challenges

- Transformar complexidade empresarial em próximos passos claros.
- Diferenciar maturidade ICF, performance empresarial, XP, prioridades e progresso.
- Atender usuários com diferentes níveis de maturidade digital.
- Manter Portal do Cliente e iLimit Management coerentes, mas distintos.
- Exibir dados incompletos sem criar falsa precisão.

### Design Opportunities

- Criar onboarding progressivo que mostre sempre o próximo passo.
- Usar uma prioridade principal como eixo da experiência inicial.
- Transformar diagnósticos em planos visuais de execução.
- Criar dashboards com hierarquia clara e poucos cards relevantes.
- Usar gamificação como reforço de consistência, sem infantilizar a gestão.
- Projetar estados completos: vazio, carregando, erro, parcial, sem permissão e sucesso.
- Criar uma linguagem visual própria para a ICF, sem aparência genérica de dashboard.

## Core User Experience

### Defining Experience

O ICF Hub deve transformar dados empresariais em uma próxima ação compreensível. O usuário não deve precisar interpretar sozinho gráficos, índices ou sete dimensões para começar. A experiência central apresenta a situação atual, evidencia a principal prioridade e conecta essa prioridade a um plano com responsável, prazo e acompanhamento.

O ciclo principal é:

```text
Informar dados → Processar diagnóstico → Entender a situação → Escolher prioridade → Executar plano → Registrar evidências → Medir evolução
```

### Platform Strategy

- MVP acessado pelo navegador.
- Experiência responsiva desde o início, validada em 375px e desktop de 1280px ou mais.
- Uso combinado de mouse, teclado e toque.
- Desktop priorizado para dashboards, filtros, tabelas e gestão de carteira.
- Mobile priorizado para acompanhamento, notificações, tarefas e progresso.
- Aplicativo mobile dedicado em etapa posterior.
- Sem dependência de funcionamento offline no MVP.
- Navegação e contratos preparados para futura API e aplicativo mobile.

### Effortless Interactions

- Onboarding com progresso e próximo passo visível.
- Cadastro inicial com explicação sobre dados necessários e motivo da coleta.
- Importação com validação, erros compreensíveis e correção guiada.
- Diagnóstico com origem, período, limitações e confiança dos dados.
- Filtros por filial, dimensão, período e responsável preservando o contexto.
- Conversão direta de prioridade em plano de ação.
- Registro de andamento e evidências com poucos passos.
- Retorno ao ponto onde o usuário parou.
- Notificações que levam diretamente à ação pendente.
- Estados vazios com orientação concreta.

### Critical Success Moments

1. Onboarding concluído sem depender de consultor.
2. Primeiro diagnóstico reconhecido como representação da realidade da empresa.
3. Primeira prioridade compreendida e aceita.
4. Primeiro plano iniciado com responsável e prazo.
5. Primeira evolução registrada com evidência.
6. Falha ou insuficiência de dados tratada com transparência e próximo passo.

### Experience Principles

- **Próximo passo antes da complexidade:** mostrar o que fazer agora.
- **Explicabilidade antes da persuasão:** toda prioridade apresenta origem, contexto e limitação.
- **Uma ação principal por tela:** reduzir competição visual e decisória.
- **Dados com contexto:** indicador sem origem, período e atualização não parece conclusivo.
- **Progresso visível:** onboarding, diagnóstico, plano e evolução mostram estado e avanço.
- **Maturidade não é performance:** ICF, resultado empresarial e XP possuem linguagens distintas.
- **Self-service com saída de apoio:** usuário pode seguir sozinho, complementar dados ou solicitar consultor.
- **Densidade adequada ao papel:** cliente recebe clareza; iLimit recebe profundidade operacional.
- **Consistência antes de efeitos:** movimento orienta e não distrai.
- **Mobile como continuidade:** telas menores permitem acompanhar e agir sem reproduzir todo o painel desktop.

## Desired Emotional Response

### Primary Emotional Goals

O usuário deve sentir clareza, controle, confiança, progresso, autonomia e motivação. A emoção principal desejada é: “Agora eu entendo onde minha empresa está e sei exatamente o que fazer a seguir.”

### Emotional Journey Mapping

| Momento | Emoção desejada | Resposta da experiência |
|---|---|---|
| Primeiro contato | Curiosidade e segurança | Explicar o valor sem exageros |
| Onboarding | Orientação e confiança | Mostrar progresso e próximos passos |
| Inserção de dados | Controle | Explicar campos, fontes e finalidade |
| Diagnóstico | Clareza e reconhecimento | Representar a situação da empresa visualmente |
| Dados insuficientes | Transparência | Mostrar o que falta e como complementar |
| Primeira prioridade | Foco e alívio | Destacar uma ação principal e justificá-la |
| Plano de ação | Compromisso | Definir responsável, prazo e evidência |
| Evolução | Conquista | Mostrar avanço sem misturar XP e performance |
| Solicitação de consultor | Apoio | Oferecer ajuda sem comunicar fracasso |

### Micro-Emotions

Priorizar confiança, clareza, controle, progresso, conquista, transparência e apoio. Evitar sobrecarga, ansiedade causada por muitos indicadores, sensação de julgamento, frustração com importações, falsa precisão e infantilização pela gamificação.

### Design Implications

- Mostrar uma prioridade principal antes dos detalhes secundários.
- Usar linguagem direta, respeitosa e sem jargão desnecessário.
- Exibir explicações junto aos indicadores.
- Tratar dados insuficientes como estado orientador.
- Usar progresso, etapas e estados para reduzir incerteza.
- Celebrar execução e aprendizado, não apenas resultados positivos.
- Permitir revisar e corrigir quando possível.
- Diferenciar alerta, risco, progresso, maturidade, performance e XP.
- Usar gamificação discreta e ligada a comportamentos úteis.
- Respeitar acessibilidade, redução de movimento e leitura em telas pequenas.

### Emotional Design Principles

- Clareza gera confiança.
- Transparência reduz ansiedade.
- Ação gera autonomia.
- Progresso gera continuidade.
- Respeito preserva engajamento.
- Conquista deve ser proporcional à execução real.
- Apoio deve ampliar autonomia, não substituí-la.

## UX Pattern Analysis & Inspiration

### Inspiring Products Analysis

As referências consideradas foram as imagens aprovadas do ICF Hub, Duolingo para progressão e gamificação, e padrões de ferramentas B2B como Linear, Attio e Stripe para densidade, navegação, estados e hierarquia. Essas referências orientam princípios, não cópia visual.

As imagens do ICF Hub funcionam pela separação entre iLimit Management e Portal do Cliente, pelo uso de navy, azul profundo, âmbar/laranja e status semafóricos, e pela combinação de radar, evolução, indicadores e dimensões. A direção deve reduzir cards concorrentes, destacar uma prioridade e mostrar origem, período e limitações dos dados.

Duolingo oferece padrões úteis de progresso, missões curtas, feedback imediato e recompensa por consistência. No ICF Hub, gamificação será ligada a planos, evidências e prioridades, mantendo XP separado de maturidade e performance.

Linear, Attio e Stripe oferecem navegação estável, filtros acessíveis, ações contextuais, estados explícitos e alta densidade com acabamento. O Portal do Cliente usará mais orientação; iLimit Management usará maior profundidade operacional, mantendo componentes compartilhados.

### Transferable UX Patterns

- Shell persistente com sidebar no desktop e navegação inferior no mobile.
- Onboarding em etapas, com progresso, salvamento progressivo e retomada.
- Diagnóstico com resumo executivo, prioridade principal, origem, período e limitações.
- Conversão direta de prioridade em plano de ação.
- Responsável, prazo, status e evidência sempre visíveis no plano.
- Skeletons, estados vazios, erros com solução e estados parciais claramente identificados.
- Faixa de métricas relevantes em vez de muitos cards iguais.
- Gráficos com uma série principal, grid discreto, tooltips e cores semânticas.

### Anti-Patterns to Avoid

- Cards de KPI idênticos competindo pela atenção.
- Gradiente roxo genérico, glassmorphism espalhado ou visual neon sem função.
- Tudo dentro de cards com sombras e cantos exagerados.
- Ícones misturados ou emojis no lugar de ícones.
- Dashboard sem uma ação principal.
- Scores sem origem, período ou explicação.
- Maturidade, performance e XP com a mesma linguagem visual.
- Gamificação infantilizada ou ranking obrigatório.
- Erro de importação sem instrução de correção.
- Mobile como versão apertada do desktop.
- Animações longas ou movimento que prejudique a leitura.
- Dados fictícios sem identificação de demonstração.

### Design Inspiration Strategy

**Adotar:** progresso e missões curtas; navegação estável para ferramentas B2B; hierarquia visual; estados explícitos; paleta e referências visuais já aprovadas.

**Adaptar:** linguagem de gamificação para gestão empresarial; dashboards para priorização; filtros e sidebar para escopos de acesso; mobile para acompanhamento sem replicar a complexidade desktop.

**Evitar:** copiar produtos de referência; usar padrões de marketing em telas logadas; inserir efeitos sem função; transformar toda informação em card; esconder decisões importantes em detalhes avançados.

## Design System Foundation

### 1.1 Design System Choice

O ICF Hub usará um sistema themeable com Next.js, TypeScript, Tailwind CSS, primitivos acessíveis no estilo Radix/shadcn, componentes próprios baseados em tokens, Lucide para ícones e uma camada de gráficos reestilizada.

### Rationale for Selection

- A base acelera o MVP sem sacrificar acessibilidade.
- Tokens e componentes próprios evitam aparência genérica de template.
- A abordagem atende dois ambientes com diferentes densidades de informação.
- A fundação é compatível com responsividade, teclado, toque e evolução mobile.
- A manutenção será mais simples do que uma biblioteca totalmente customizada.

### Implementation Approach

1. Definir tokens globais de cor, tipografia, espaçamento, raio, sombra e movimento.
2. Construir componentes fundamentais antes das telas.
3. Criar shells separados para Portal do Cliente e iLimit Management.
4. Compartilhar tokens e componentes, permitindo densidade e navegação específicas por ambiente.
5. Validar em 375px, 768px e 1280px ou mais.
6. Manter dados simulados separados de regras oficiais de score.

### Customization Strategy

- Navy e azul profundo como base, com neutros levemente frios.
- Âmbar/laranja reservado para destaque e ações prioritárias.
- Cores semânticas controladas para sucesso, atenção, risco e erro.
- Sem gradientes como padrão de interface.
- Superfícies sólidas; vidro apenas em menus, modais e camadas flutuantes.
- Tipografia legível, escala fluida e carregamento com `font-display: swap`.
- Espaçamento baseado em múltiplos de 4 ou 8px.
- Um único conjunto de ícones.
- Maturidade ICF, performance e XP com tratamentos visuais distintos.
- Movimento curto, funcional e compatível com `prefers-reduced-motion`.
- Documentação visual dos tokens e componentes antes das telas principais.

## 2. Core User Experience

### 2.1 Defining Experience

A experiência definidora do ICF Hub é mostrar o principal gargalo da empresa e transformar o diagnóstico em um próximo passo executável. O usuário deve entender o problema, a justificativa, a origem dos dados, o responsável, o prazo e como acompanhar o avanço.

### 2.2 User Mental Model

O usuário pensa: “Quero saber como minha empresa está”, “Quero descobrir onde estou perdendo resultado”, “Quero saber o que fazer primeiro” e “Quero acompanhar se funcionou”. O produto deve traduzir sete dimensões, fontes e indicadores para o modelo mental:

```text
Minha empresa → Minha situação → Meu maior gargalo → Minha próxima ação → Meu progresso
```

### 2.3 Success Criteria

- Identificar a prioridade principal sem ajuda externa.
- Entender justificativa, origem e limitações dos dados.
- Diferenciar fato, hipótese e insuficiência de dados.
- Criar ou aceitar plano sem repetir informações.
- Definir responsável, prazo e evidência.
- Retornar depois e encontrar claramente o que mudou.
- Completar o fluxo inicial em poucos minutos quando os dados estiverem disponíveis.

### 2.4 Novel UX Patterns

A interação usa padrões conhecidos de onboarding, dashboard, filtros, tabelas, planos e notificações. A inovação está na combinação de diagnóstico ICF, prioridade, plano, evidências, evolução e gamificação. Não será criada uma interação exótica; a diferenciação virá da clareza do ciclo:

```text
Entender → Priorizar → Executar → Medir → Evoluir
```

### 2.5 Experience Mechanics

**Iniciação:** o usuário começa pelo onboarding ou por “Começar diagnóstico”, “Continuar configuração” ou “Completar dados pendentes”.

**Interação:** cadastra dados, responde questionário, importa arquivo, conecta integração, revisa dados e inicia processamento.

**Feedback:** o sistema informa dados aceitos, rejeitados, insuficientes, origem, período, limitações e ações para complementar a análise.

**Conclusão:** o sistema apresenta resumo, sete dimensões, prioridade principal, justificativa, dados ausentes, recomendação e ação para criar plano.

**Acompanhamento:** o plano mostra responsável, prazo, status, evidência, progresso, impacto observado e próxima revisão.

## Visual Design Foundation

### Color System

As imagens fornecidas indicam uma direção premium baseada em navy e azul profundo, com âmbar/laranja como destaque. Como não há manual de marca aprovado, esses tokens são provisórios e devem ser confirmados antes de representar a identidade oficial.

- `brand-900`: navy profundo para shells, navegação e superfícies escuras.
- `brand-700`: azul profundo para ações e elementos ativos.
- `accent-500`: âmbar/laranja para prioridade, chamada principal e progresso destacado.
- `surface-0`: quase branco levemente frio para áreas claras.
- `surface-1`: superfície clara de painéis e tabelas.
- `surface-dark-1`: superfície elevada do tema escuro.
- `text-strong`: texto principal com contraste elevado.
- `text-muted`: texto secundário com contraste validado.
- `success`, `warning`, `danger`, `info`: estados semânticos consistentes.

Regras:

- Accent aparece em aproximadamente 5–10% da superfície.
- Cores semânticas não dependem apenas de cor; sempre acompanham texto, ícone ou padrão.
- Contraste deve atender WCAG 2.2 AA, com referência mínima de 4,5:1 para texto normal.
- Tema claro e escuro compartilham semântica, não valores visuais necessariamente idênticos.
- Sem gradiente como padrão de interface.

### Typography System

- Escolher uma sans de produto legível para interface e dados, validada em português brasileiro.
- Evitar fonte genérica escolhida automaticamente.
- Corpo mínimo de 16px em experiências de consumidor e formulários críticos.
- Interface operacional pode usar 14px em metadados, preservando leitura e contraste.
- Pesos principais: 400, 500, 600 e 700 apenas quando necessários.
- Escala fluida para títulos com `clamp()`.
- `font-display: swap` e somente os pesos utilizados.
- Números de indicadores devem usar algarismos tabulares quando alinhamento for relevante.

### Spacing & Layout Foundation

- Escala baseada em múltiplos de 4px, com 8px como unidade principal.
- Container fluido com `max-width` e padding responsivo.
- iLimit Management: sidebar aproximada de 240px, topbar compacta e linhas operacionais de 36–44px.
- Portal do Cliente: mais respiro, blocos de leitura e alvos de toque de pelo menos 44px.
- Grid responsivo com colunas adaptáveis, sem largura fixa que cause rolagem horizontal.
- Uma ação primária por tela ou contexto.
- Hierarquia por tipografia, espaço e alinhamento antes de criar novos cards.
- Superfícies sólidas no conteúdo; camadas flutuantes podem usar vidro com fallback.

### Accessibility Considerations

- Navegação completa por teclado e foco visível.
- Contraste WCAG 2.2 AA.
- Informação nunca dependerá apenas de cor.
- Labels, instruções e mensagens de erro associadas aos campos.
- Área de toque mínima de 44px em ações móveis.
- Texto legível em 375px sem rolagem horizontal.
- `prefers-reduced-motion` respeitado.
- Gráficos acompanhados de resumo textual ou tabela equivalente.
- Estados de carregamento, erro, vazio, parcial e sem permissão comunicados textualmente.

## Design Direction Decision

### Design Directions Explored

Foram exploradas seis direções: Graphite, Obsidian, Porcelain, Ledger, Aurora e Editorial. Todas foram comparadas considerando hierarquia, densidade, clareza da prioridade, adequação aos dois ambientes, responsividade e alinhamento emocional.

### Chosen Direction

**A · Graphite orientado à ação.**

Graphite será a linguagem visual compartilhada do produto, com densidade adaptada por ambiente:

- Portal do Cliente: mais claro, espaçado e focado em uma próxima ação.
- iLimit Management: mais denso, com filtros, tabelas, histórico e exceções.
- Colaborador: tarefas, prazos e evidências em primeiro plano.
- Consultor e gestor iLimit: análise, revisão e acompanhamento de carteira.

### Design Rationale

Graphite equilibra a necessidade de uma ferramenta B2B densa com a percepção premium desejada para o ICF Hub. A direção transmite precisão e controle, mas pode ser adaptada para não deixar o Portal do Cliente frio ou excessivamente técnico.

Elementos principais: navy e azul profundo, âmbar/laranja para prioridade, poucos cards, divisores finos, estados semânticos, explicações próximas dos dados e separação visual entre maturidade, performance e XP.

### Implementation Approach

Aplicar Graphite primeiro nos tokens, shells, navegação e componentes fundamentais. O Portal do Cliente usará maior respiro e orientação; iLimit Management usará densidade e profundidade operacional. A direção será validada em 375px, 768px e 1280px ou mais, com estados completos e sem dados reais de clientes.
