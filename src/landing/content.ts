// Textos da landing. Tudo o que é número de produto aqui é fictício e
// aparece marcado como demonstração na interface. Não inclua métricas de
// clientes, depoimentos ou logos sem autorização (ver src/landing/AGENTS.md).

export const cta = {
  // TODO(Luan): trocar pelo link real de agendamento (Calendly, WhatsApp ou formulário).
  primary: { label: 'Agendar demonstração', href: '#agendar' },
  secondary: { label: 'Ver a metodologia', href: '#dimensoes' },
};

export const hero = {
  overline: 'Central de inteligência empresarial · Metodologia ICF',
  title: 'Sua empresa. Uma única visão.',
  titleAccent: 'Infinitas possibilidades.',
  lead: 'O ICF Hub reúne diagnóstico, indicadores, metas e planos de ação num só lugar, para você decidir com clareza o próximo passo da sua empresa.',
};

export const manifesto = {
  lines: ['Sua empresa não precisa de mais dados.', 'Precisa entender o que fazer com eles.'],
  accent: ['entender', 'o', 'que', 'fazer'],
  reveal: ['O problema não é a falta de dados.', 'É a falta de direção.'],
};

export interface Dimension {
  id: string;
  name: string;
  verb: string;
  description: string;
  signals: string[];
}

export const dimensions: Dimension[] = [
  { id: 'posicionamento', name: 'Posicionamento', verb: 'Definir quem você é', description: 'Identidade, diferenciação e proposta de valor alinhadas ao público que a empresa quer conquistar.', signals: ['Proposta de valor', 'Público ideal', 'Diferenciais'] },
  { id: 'marketing', name: 'Marketing', verb: 'Gerar demanda', description: 'Canais, conteúdos e campanhas trabalhando juntos, com objetivo claro e leitura de resultado.', signals: ['Canais ativos', 'Calendário', 'Campanhas'] },
  { id: 'trafego', name: 'Tráfego', verb: 'Atrair as pessoas certas', description: 'Fluxo de visitantes acompanhado do primeiro clique até a conversão, sem verba às cegas.', signals: ['Origem do tráfego', 'Custo por lead', 'Conversão'] },
  { id: 'comercial', name: 'Comercial', verb: 'Converter oportunidades', description: 'Pipeline organizado, etapas claras e cada lead avançando com responsável e próximo passo.', signals: ['Pipeline', 'Taxa de fechamento', 'Ciclo de venda'] },
  { id: 'operacao', name: 'Operação', verb: 'Entregar com consistência', description: 'Processos e tarefas conectados, para a empresa crescer sem depender de improviso.', signals: ['Processos', 'Responsáveis', 'Prazos'] },
  { id: 'dados', name: 'Dados', verb: 'Medir o que importa', description: 'Indicadores confiáveis, de fontes conectadas, que mostram a empresa como ela realmente está.', signals: ['Fontes', 'Indicadores', 'Histórico'] },
  { id: 'inteligencia', name: 'Inteligência', verb: 'Decidir com clareza', description: 'Tudo o que foi medido converge em prioridades, metas e decisões que a equipe executa.', signals: ['Prioridades', 'Metas', 'Decisões'] },
];

export const diagnosis = {
  title: 'Antes de crescer, você precisa saber onde está.',
  lead: 'O diagnóstico ICF mede a maturidade da empresa nas sete dimensões e mostra onde estão as maiores oportunidades de evolução.',
  note: 'Dados fictícios para demonstração do conceito visual.',
};

// ---------------------------------------------------------------------------
// Dobras 03 a 22
// ---------------------------------------------------------------------------

export const problems = {
  overline: 'O problema',
  title: 'Gestão fragmentada.',
  lead: 'A informação existe. Ela só está espalhada por ferramentas que não conversam entre si.',
  morph: ['Dados', 'Informação', 'Complexidade', 'Sobrecarga'],
  cards: [
    { label: 'Planilhas', detail: 'Versões diferentes do mesmo número' },
    { label: 'CRM', detail: 'Pipeline sem ligação com metas' },
    { label: 'Marketing', detail: 'Relatórios que ninguém cruza' },
    { label: 'Financeiro', detail: 'Resultado visto só no fim do mês' },
    { label: 'Tarefas', detail: 'Ações soltas, sem prioridade' },
    { label: 'Relatórios', detail: 'Horas para montar, minutos de uso' },
    { label: 'Indicadores', detail: 'Cada área mede de um jeito' },
  ],
};

export const solution = {
  overline: 'A solução',
  title: 'Uma plataforma. Toda a inteligência da sua empresa.',
  lead: 'O ICF Hub reúne o que estava espalhado e transforma em uma leitura única da empresa, conectada à metodologia ICF.',
};

export const ecosystem = {
  overline: 'Ecossistema ICF Hub',
  title: 'Tudo conectado a um só núcleo.',
  lead: 'Cada área alimenta o núcleo, e o núcleo devolve clareza para cada área.',
  nodes: ['Marketing', 'Comercial', 'Operação', 'Estratégia', 'Dados', 'Indicadores', 'Pessoas'],
  environments: [
    { name: 'ICF Management', detail: 'Para a consultoria acompanhar carteira, equipe e operação.' },
    { name: 'ICF Client', detail: 'Para a empresa enxergar diagnóstico, metas e evolução.' },
  ],
};

export const management = {
  overline: 'ICF Management',
  title: 'Controle estratégico e operacional da consultoria.',
  modules: [
    { id: 'carteira', name: 'Carteira de clientes', detail: 'Todas as empresas atendidas, com estágio, maturidade e próximos passos.', kpis: [['Empresas', '24'], ['Em diagnóstico', '6'], ['Em execução', '14']] },
    { id: 'consultores', name: 'Consultores', detail: 'Quem atende quem, capacidade da equipe e agenda da semana.', kpis: [['Consultores', '5'], ['Ocupação média', '78%'], ['Reuniões na semana', '31']] },
    { id: 'saude', name: 'Saúde dos clientes', detail: 'Sinais de atenção antes que virem problema: prazos, engajamento e evolução.', kpis: [['Saudáveis', '17'], ['Atenção', '5'], ['Risco', '2']] },
    { id: 'operacao', name: 'Operação', detail: 'Projetos, tarefas e entregas da consultoria num quadro único.', kpis: [['Projetos ativos', '19'], ['Tarefas na semana', '86'], ['No prazo', '91%']] },
    { id: 'performance', name: 'Performance', detail: 'Evolução da carteira ao longo do tempo, por consultor e por dimensão.', kpis: [['Evolução média', '+8 pts'], ['Planos concluídos', '42'], ['Ciclos fechados', '11']] },
  ],
  note: 'Valores fictícios, apenas para demonstrar a interface.',
};

export const client = {
  overline: 'ICF Client',
  title: 'Uma visão clara da empresa para quem toma decisões.',
  cards: [
    { id: 'executiva', name: 'Visão executiva', detail: 'O resumo da empresa numa tela: maturidade, metas e alertas.' },
    { id: 'diagnostico', name: 'Diagnóstico', detail: 'A pontuação nas sete dimensões e o que puxa cada uma para baixo.' },
    { id: 'indicadores', name: 'Indicadores', detail: 'Os números que importam, com histórico e origem rastreável.' },
    { id: 'metas', name: 'Metas', detail: 'Objetivos do ciclo com responsável, prazo e progresso.' },
    { id: 'planos', name: 'Planos de ação', detail: 'Cada meta quebrada em ações que a equipe executa.' },
    { id: 'evolucao', name: 'Evolução', detail: 'Como a empresa mudou de um diagnóstico para o outro.' },
  ],
};

export const integrations = {
  overline: 'Dados e integrações',
  title: 'Conecte suas ferramentas. Centralize sua inteligência.',
  lead: 'As fontes entram de um lado. Do outro, saem análises, diagnósticos e estratégia.',
  sources: ['Kommo', 'Reportei', 'Planilhas', 'Outros sistemas'],
  outputs: ['Análise', 'Diagnóstico', 'Estratégia'],
  note: 'Conectores com Kommo e Reportei estão no roadmap. Hoje os dados entram por planilha ou cadastro manual.',
};

export const actionPlans = {
  overline: 'Metas e planos de ação',
  title: 'Transformar diagnóstico em execução.',
  steps: ['Diagnóstico', 'Meta', 'Ações', 'Execução'],
  columns: ['Pendente', 'Em andamento', 'Concluída'],
  tasks: ['Mapear origem dos leads', 'Definir meta de conversão', 'Revisar etapas do funil'],
};

export const gamification = {
  overline: 'Gamificação empresarial',
  title: 'Tornar a evolução visível e incentivar a execução.',
  lead: 'Pontos de atividade premiam quem executa. Eles são separados da pontuação de maturidade, que só muda com um novo diagnóstico.',
  badges: ['Primeiro diagnóstico', 'Meta cumprida', 'Sete dimensões', 'Ciclo completo'],
};

export const coach = {
  overline: 'ICF Coach · em desenvolvimento',
  title: 'Um assistente conectado ao contexto da sua empresa.',
  question: 'Qual deve ser minha prioridade para os próximos 90 dias?',
  answer: 'Dados é a dimensão mais baixa (38) e limita Comercial e Inteligência. Sugiro conectar as fontes de vendas e definir três indicadores de acompanhamento semanal.',
  plan: ['Conectar fonte de vendas', 'Definir 3 indicadores semanais', 'Revisar em 30 dias'],
  note: 'O ICF Coach faz parte do roadmap. A conversa acima é uma simulação.',
};

export const beforeAfter = {
  overline: 'Antes e depois',
  title: 'De ferramentas soltas para uma visão estratégica.',
  before: { label: 'Sem o ICF Hub', items: ['Planilhas isoladas', 'Metas desconectadas', 'Reuniões sem dados', 'Decisão por intuição'] },
  after: { label: 'Com o ICF Hub', items: ['Indicadores integrados', 'Plano de ação vivo', 'Reuniões com contexto', 'Decisão com clareza'] },
};

export const implementation = {
  overline: 'Jornada de implementação',
  title: 'Do diagnóstico à evolução contínua.',
  steps: [
    { name: 'Diagnóstico', detail: 'Compreender o cenário atual da empresa nas sete dimensões.' },
    { name: 'Conexão', detail: 'Organizar as fontes de informação num só lugar.' },
    { name: 'Estratégia', detail: 'Definir prioridades, metas e indicadores.' },
    { name: 'Execução', detail: 'Implementar os planos de ação com responsáveis e prazos.' },
    { name: 'Monitoramento', detail: 'Acompanhar a performance com dados atualizados.' },
    { name: 'Evolução', detail: 'Reavaliar e aprimorar continuamente.' },
  ],
};

export const benefits = {
  overline: 'Benefícios',
  title: 'Menos complexidade. Mais clareza. Melhores decisões.',
  words: ['Clareza', 'Controle', 'Produtividade', 'Inteligência', 'Crescimento'],
  items: [
    { name: 'Uma única fonte da verdade', detail: 'Todos olham para os mesmos números.' },
    { name: 'Prioridades explícitas', detail: 'A equipe sabe o que fazer primeiro e por quê.' },
    { name: 'Execução acompanhada', detail: 'Metas e ações com dono, prazo e progresso.' },
    { name: 'Evolução mensurável', detail: 'Cada ciclo mostra o que mudou na empresa.' },
  ],
};

export const segments = {
  overline: 'Segmentos',
  title: 'Inteligência para diferentes segmentos.',
  items: [
    { name: 'Indústria', kpis: ['Produtividade', 'Custo por unidade', 'Prazo de entrega'] },
    { name: 'Comércio', kpis: ['Ticket médio', 'Giro de estoque', 'Vendas por loja'] },
    { name: 'Serviços', kpis: ['Recorrência', 'Satisfação', 'Margem por contrato'] },
    { name: 'Saúde', kpis: ['Agenda ocupada', 'Retorno de pacientes', 'Custo por atendimento'] },
    { name: 'Imobiliário', kpis: ['Leads por imóvel', 'Ciclo de venda', 'Visitas agendadas'] },
    { name: 'Educação', kpis: ['Captação', 'Evasão', 'Matrículas por canal'] },
    { name: 'Tecnologia', kpis: ['MRR', 'Churn', 'CAC'] },
  ],
};

// Depoimentos e cases só entram com autorização do cliente. Enquanto a lista
// estiver vazia, a dobra 18 não é exibida.
export interface Testimonial { quote: string; name: string; role: string; company: string }
export const testimonials: Testimonial[] = [];

export const offer = {
  overline: 'Demonstração',
  title: 'Conheça uma nova forma de gerenciar sua empresa.',
  lead: 'Uma conversa guiada para ver o ICF Hub funcionando e entender como a metodologia ICF se aplica ao seu negócio.',
  items: ['Apresentação dos dois ambientes da plataforma', 'Visão das sete dimensões aplicada ao seu segmento', 'Espaço para tirar dúvidas sobre implantação e dados', 'Sem compromisso de contratação'],
};

export const faq = [
  { q: 'O que é o ICF Hub?', a: 'Uma plataforma de inteligência empresarial que reúne diagnóstico, indicadores, metas e planos de ação, baseada na metodologia ICF da iLimit.' },
  { q: 'O ICF Hub substitui meu CRM?', a: 'Não é essa a proposta. O ICF Hub organiza a leitura estratégica da empresa e se conecta às ferramentas que você já usa. A integração com CRMs como o Kommo está no roadmap.' },
  { q: 'Minha empresa precisa de uma equipe de tecnologia?', a: 'Não. Os dados podem entrar por planilha ou cadastro, e a consultoria acompanha a implantação.' },
  { q: 'Como os dados da minha empresa são protegidos?', a: 'Cada empresa vê apenas os próprios dados, com controle de acesso por perfil. O tratamento segue a Lei Geral de Proteção de Dados (LGPD), conforme a nossa política de privacidade.' },
  { q: 'O que é a pontuação de maturidade?', a: 'É o resultado do diagnóstico ICF nas sete dimensões. Ela é diferente dos pontos de atividade da gamificação e só muda com um novo diagnóstico.' },
  { q: 'Como conhecer a plataforma?', a: 'Agende uma demonstração. Mostramos os dois ambientes e como a metodologia se aplica ao seu negócio.' },
];

// Links legais do rodapé. A frente de LGPD pode ajustar as rotas aqui.
export const legalLinks = [
  { label: 'Política de privacidade', href: '/privacidade' },
  { label: 'Termos de uso', href: '/termos' },
  { label: 'Política de cookies', href: '/cookies' },
  { label: 'Seus direitos (LGPD)', href: '/lgpd' },
];

export const footer = {
  tagline: 'Central de inteligência empresarial baseada na metodologia ICF.',
  company: 'Uma plataforma iLimit',
  nav: [
    { label: 'Metodologia', href: '#dimensoes' },
    { label: 'Diagnóstico', href: '#diagnostico' },
    { label: 'Plataforma', href: '#management' },
    { label: 'Perguntas frequentes', href: '#faq' },
    { label: 'Entrar', href: '/login' },
  ],
};
