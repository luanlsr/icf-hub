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
