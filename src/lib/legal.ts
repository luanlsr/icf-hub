// Fonte única dos dados legais e do programa de privacidade (LGPD, Lei 13.709/2018).
// As páginas públicas (/privacidade, /termos, /cookies, /lgpd), o banner de cookies,
// o aceite no login e a área de governança leem daqui. Ao mudar um texto que exija
// novo aceite, suba a versão do documento: o aceite anterior deixa de valer.
//
// Os dados da empresa e do encarregado abaixo são FICTÍCIOS, por decisão do Luan
// (2026-12-19), até a iLimit informar os oficiais. Enquanto `fictitiousData` for true,
// as páginas mostram, logo abaixo de cada trecho com esses dados, um aviso de que são
// fictícios. Ao preencher os dados reais, troque os valores e mude para false.
export const fictitiousData = true;
export const fictitiousNotice = 'Dados de identificação fictícios, usados apenas nesta versão de demonstração. Serão substituídos pelos dados oficiais da iLimit.';

export const controller = {
  brand: 'iLimit',
  product: 'ICF Hub',
  legalName: 'iLimit Gestão Empresarial Ltda.', // razão social (fictícia)
  cnpj: '00.000.000/0000-00', // fictício
  address: 'Av. Exemplo, 1000, sala 100, Centro, Cuiabá/MT, CEP 00000-000', // fictício
  privacyEmail: 'privacidade@icfhub.example', // fictício (domínio reservado .example)
  supportEmail: 'suporte@icfhub.example', // fictício
  forum: 'Cuiabá/MT', // fictício
  site: 'https://icf-hub-eight.vercel.app',
};

// Encarregado pelo tratamento de dados pessoais (art. 41 da LGPD; Res. CD/ANPD nº 18/2024).
export const dpo = {
  name: 'Marina Exemplo', // fictícia
  email: 'encarregado@icfhub.example', // fictício
  // Agente de pequeno porte pode dispensar a indicação (Res. CD/ANPD nº 2/2022, art. 11),
  // mas precisa manter um canal de comunicação com o titular.
  note: 'Pessoa natural ou jurídica indicada pela iLimit para atuar como canal de comunicação com os titulares e com a ANPD.',
};

export type LegalDocument = 'privacy' | 'terms' | 'cookies';
export const legalDocuments: Record<LegalDocument, { title: string; path: string; version: string; updatedAt: string }> = {
  privacy: { title: 'Política de Privacidade', path: '/privacidade', version: '1.0', updatedAt: '2026-12-18' },
  terms: { title: 'Termos de Uso', path: '/termos', version: '1.0', updatedAt: '2026-12-18' },
  cookies: { title: 'Política de Cookies', path: '/cookies', version: '1.0', updatedAt: '2026-12-18' },
};
export const rightsPage = { title: 'Central do Titular (LGPD)', path: '/lgpd' };

export function formatDate(iso: string) {
  return new Intl.DateTimeFormat('pt-BR', { dateStyle: 'long', timeZone: 'UTC' }).format(new Date(`${iso}T00:00:00Z`));
}

// Bases legais do art. 7º (dados pessoais) usadas no inventário.
export const legalBases = {
  contract: 'Execução de contrato (art. 7º, V)',
  legalObligation: 'Cumprimento de obrigação legal ou regulatória (art. 7º, II)',
  legitimateInterest: 'Legítimo interesse (art. 7º, IX)',
  consent: 'Consentimento (art. 7º, I)',
  rights: 'Exercício regular de direitos (art. 7º, VI)',
  credit: 'Proteção do crédito (art. 7º, X)',
} as const;
export type LegalBasis = keyof typeof legalBases;

// Registro das operações de tratamento (art. 37). Espelhado em docs/lgpd/ROPA.md.
// Retenções são propostas a validar pelo jurídico da iLimit.
export type ProcessingActivity = {
  id: string; name: string; purpose: string; subjects: string; data: string[];
  basis: LegalBasis; basisNote?: string; retention: string; sharing: string[]; international: boolean; role: 'controller' | 'processor';
};
export const processingActivities: ProcessingActivity[] = [
  { id: 'account', name: 'Cadastro e autenticação de usuários', purpose: 'Criar e manter contas, autenticar o acesso e aplicar permissões por empresa e perfil.', subjects: 'Usuários das empresas clientes e da iLimit', data: ['Nome', 'E-mail corporativo', 'Cargo e perfil de acesso', 'Senha (armazenada apenas como hash)', 'Empresa e unidade vinculadas'], basis: 'contract', retention: 'Enquanto a conta estiver ativa; até 6 meses após o encerramento do contrato para devolução dos dados, depois eliminação ou anonimização.', sharing: ['Provedor de hospedagem', 'Provedor de banco de dados e autenticação'], international: true, role: 'controller' },
  { id: 'diagnostic', name: 'Diagnóstico, indicadores, metas e planos de ação', purpose: 'Prestar o serviço contratado: diagnóstico pela metodologia ICF, acompanhamento de indicadores, metas, planos de ação e evidências.', subjects: 'Usuários e colaboradores citados pelas empresas clientes', data: ['Respostas do diagnóstico', 'Indicadores de negócio', 'Responsáveis por ações (nome e e-mail)', 'Comentários e evidências enviadas'], basis: 'contract', basisNote: 'Para os dados inseridos pela empresa cliente, a iLimit atua como operadora e segue as instruções do cliente (art. 39).', retention: 'Durante o contrato; devolução ou eliminação em até 90 dias após o término, salvo instrução diferente do cliente.', sharing: ['Provedor de hospedagem', 'Provedor de banco de dados'], international: true, role: 'processor' },
  { id: 'access-logs', name: 'Registros de acesso e auditoria', purpose: 'Segurança da informação, prevenção a fraudes, apuração de incidentes e rastreabilidade de ações administrativas.', subjects: 'Todos os usuários autenticados', data: ['Endereço IP', 'Data e hora (UTC)', 'Ação realizada', 'Identificador do usuário', 'Navegador e dispositivo'], basis: 'legalObligation', basisNote: 'Guarda mínima de 6 meses dos registros de acesso a aplicações (Marco Civil da Internet, art. 15). Trilhas de auditoria além disso: legítimo interesse.', retention: '6 meses para registros de acesso; 5 anos para trilha de auditoria de ações administrativas.', sharing: ['Provedor de hospedagem', 'Autoridades, mediante ordem judicial'], international: true, role: 'controller' },
  { id: 'billing', name: 'Contratação, faturamento e cobrança', purpose: 'Emitir propostas, contratos, notas fiscais e realizar a cobrança do plano.', subjects: 'Representantes legais e contatos financeiros das empresas clientes', data: ['Nome', 'E-mail', 'Telefone', 'CPF do representante, quando exigido', 'Dados de faturamento da empresa'], basis: 'legalObligation', basisNote: 'Contrato (art. 7º, V) para a cobrança; obrigação legal para documentos fiscais.', retention: '5 anos após o exercício fiscal (CTN, art. 173 e 174); contratos por até 10 anos (Código Civil, art. 205).', sharing: ['Contabilidade', 'Meio de pagamento (a definir)'], international: false, role: 'controller' },
  { id: 'support', name: 'Atendimento e suporte', purpose: 'Responder chamados, investigar problemas e conceder acesso temporário de suporte autorizado pelo cliente.', subjects: 'Usuários que abrem chamados', data: ['Nome', 'E-mail', 'Conteúdo do chamado', 'Registros técnicos relacionados'], basis: 'contract', retention: '2 anos após o encerramento do chamado.', sharing: ['Provedor de hospedagem'], international: true, role: 'controller' },
  { id: 'rights', name: 'Atendimento a titulares (art. 18)', purpose: 'Receber, verificar a identidade e responder pedidos de titulares e da ANPD.', subjects: 'Titulares que fazem solicitações', data: ['Nome', 'E-mail', 'Tipo de pedido', 'Documentos de verificação, quando necessários', 'Histórico da resposta'], basis: 'legalObligation', retention: '5 anos após a resposta, para comprovar o atendimento (exercício regular de direitos).', sharing: ['Encarregado'], international: false, role: 'controller' },
  { id: 'marketing', name: 'Comunicações comerciais e demonstrações', purpose: 'Responder pedidos de demonstração e enviar novidades do ICF Hub a quem pediu.', subjects: 'Visitantes da página pública e leads', data: ['Nome', 'E-mail', 'Empresa', 'Telefone (opcional)'], basis: 'consent', basisNote: 'Pedido de demonstração: procedimentos preliminares a contrato (art. 7º, V). Newsletter: consentimento, revogável a qualquer momento.', retention: 'Até a revogação do consentimento ou 2 anos sem interação.', sharing: ['Ferramenta de e-mail (a definir)'], international: true, role: 'controller' },
  { id: 'analytics', name: 'Métricas de uso da página pública', purpose: 'Medir audiência e melhorar a página. Só ocorre com consentimento de cookies de análise.', subjects: 'Visitantes da página pública', data: ['Identificador de navegador pseudonimizado', 'Páginas visitadas', 'Origem do acesso'], basis: 'consent', retention: 'Até 13 meses.', sharing: ['Ferramenta de análise (nenhuma ativa hoje)'], international: true, role: 'controller' },
];

// Suboperadores. Confirmar contratos (DPA) e cláusulas-padrão da ANPD para transferência
// internacional (Res. CD/ANPD nº 19/2024) antes de armazenar dados reais.
export const processors = [
  { name: 'Vercel Inc.', service: 'Hospedagem da aplicação web e registros de acesso', country: 'Estados Unidos', status: 'Em uso' },
  { name: 'Supabase Inc.', service: 'Banco de dados, autenticação e armazenamento de arquivos', country: 'Região a definir (preferir São Paulo, sa-east-1)', status: 'Planejado' },
  { name: 'Railway Corp.', service: 'Hospedagem da API', country: 'Estados Unidos', status: 'Planejado' },
];

// Inventário de cookies e armazenamento local. Mantenha em sincronia com o código.
export type CookieCategory = 'necessary' | 'preferences' | 'analytics' | 'marketing';
export const cookieCategories: Record<CookieCategory, { label: string; description: string; required: boolean }> = {
  necessary: { label: 'Estritamente necessários', description: 'Mantêm a sessão, a segurança e as suas escolhas de privacidade. Sem eles o serviço não funciona, por isso não podem ser desligados.', required: true },
  preferences: { label: 'Preferências', description: 'Lembram ajustes de uso que você escolheu, como a continuação da animação de entrada.', required: false },
  analytics: { label: 'Análise', description: 'Medem visitas de forma agregada para melhorar a página. Nenhuma ferramenta de análise está ativa hoje.', required: false },
  marketing: { label: 'Marketing', description: 'Medem campanhas e personalizam anúncios. Nenhuma ferramenta de marketing está ativa hoje.', required: false },
};
export const cookieInventory: { name: string; type: 'Cookie' | 'localStorage' | 'sessionStorage'; category: CookieCategory; provider: string; purpose: string; duration: string }[] = [
  { name: 'icf_demo_session', type: 'Cookie', category: 'necessary', provider: 'ICF Hub (próprio)', purpose: 'Sessão autenticada, assinada e inacessível a scripts (HttpOnly).', duration: '8 horas' },
  { name: 'icf-hub:consent', type: 'localStorage', category: 'necessary', provider: 'ICF Hub (próprio)', purpose: 'Guarda suas escolhas de cookies e o histórico de aceites dos documentos.', duration: '12 meses, depois pedimos de novo' },
  { name: 'icf-hub:demo', type: 'localStorage', category: 'necessary', provider: 'ICF Hub (próprio)', purpose: 'Dados fictícios da demonstração salvos apenas no seu navegador.', duration: 'Até você limpar o navegador ou sair da demonstração' },
  { name: 'icf-hub:login-handoff', type: 'sessionStorage', category: 'preferences', provider: 'ICF Hub (próprio)', purpose: 'Continua a animação do login na tela seguinte.', duration: 'Até fechar a aba' },
  { name: 'icf-hub:pending-invitation', type: 'localStorage', category: 'necessary', provider: 'ICF Hub (próprio)', purpose: 'Guarda o link de um convite durante a confirmação da conta ou a recuperação de senha.', duration: 'Expira em 24 horas e é removido após o aceite, dispensa ou consulta após a expiração' },
];

// Direitos do titular (art. 18) e como exercê-los.
export const subjectRights = [
  { id: 'confirm', label: 'Confirmação da existência de tratamento', article: 'art. 18, I' },
  { id: 'access', label: 'Acesso aos dados', article: 'art. 18, II' },
  { id: 'correct', label: 'Correção de dados incompletos, inexatos ou desatualizados', article: 'art. 18, III' },
  { id: 'anonymize', label: 'Anonimização, bloqueio ou eliminação de dados desnecessários, excessivos ou tratados em desconformidade', article: 'art. 18, IV' },
  { id: 'portability', label: 'Portabilidade dos dados a outro fornecedor', article: 'art. 18, V' },
  { id: 'delete', label: 'Eliminação dos dados tratados com base no consentimento', article: 'art. 18, VI' },
  { id: 'sharing', label: 'Informação sobre com quem compartilhamos seus dados', article: 'art. 18, VII' },
  { id: 'consent-info', label: 'Informação sobre a possibilidade de não consentir e as consequências', article: 'art. 18, VIII' },
  { id: 'revoke', label: 'Revogação do consentimento', article: 'art. 18, IX e art. 8º, §5º' },
  { id: 'review', label: 'Revisão de decisões tomadas unicamente com base em tratamento automatizado', article: 'art. 20' },
  { id: 'oppose', label: 'Oposição a tratamento feito em desconformidade com a lei', article: 'art. 18, §2º' },
] as const;
export type SubjectRight = typeof subjectRights[number]['id'];

// Prazos de resposta. Confirmação/acesso completo: até 15 dias (art. 19, II).
export const responseDeadlineDays = 15;
