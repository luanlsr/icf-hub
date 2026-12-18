# Registro das Operações de Tratamento (art. 37)

Fonte viva: `processingActivities` e `processors` em `src/lib/legal.ts` (também exportável em JSON na tela Management › Registro de tratamento). Este arquivo resume para revisão jurídica. Retenções são propostas.

| # | Atividade | Papel iLimit | Titulares | Dados | Base legal | Retenção proposta | Compartilhamento | Transf. internacional |
|---|---|---|---|---|---|---|---|---|
| 1 | Cadastro e autenticação | Controladora | Usuários | nome, e-mail, cargo, perfil, hash de senha, empresa/unidade | Contrato (7º, V) | conta ativa + 6 meses | hospedagem, BD/auth | Sim |
| 2 | Diagnóstico, indicadores, metas, planos | **Operadora** (cliente controlador) | usuários e colaboradores citados | respostas, indicadores, responsáveis, comentários, evidências | Contrato; instruções do cliente (art. 39) | contrato + 90 dias | hospedagem, BD | Sim |
| 3 | Registros de acesso e auditoria | Controladora | usuários autenticados | IP, data/hora UTC, ação, usuário, navegador | Obrigação legal (Marco Civil art. 15) + legítimo interesse | 6 meses (acesso); 5 anos (auditoria administrativa) | hospedagem; autoridades sob ordem judicial | Sim |
| 4 | Contratação e faturamento | Controladora | representantes e contatos financeiros | nome, e-mail, telefone, CPF quando exigido | Contrato + obrigação legal fiscal | 5 anos fiscais; contratos até 10 anos | contabilidade, meio de pagamento | Não |
| 5 | Suporte | Controladora | usuários | nome, e-mail, chamado | Contrato | 2 anos após encerramento | hospedagem | Sim |
| 6 | Atendimento a titulares | Controladora | solicitantes | nome, e-mail, pedido, verificação | Obrigação legal | 5 anos após resposta | encarregado | Não |
| 7 | Comunicação comercial / demonstração | Controladora | leads | nome, e-mail, empresa, telefone | Pré-contrato (7º, V) / consentimento (newsletter) | revogação ou 2 anos sem interação | ferramenta de e-mail (a definir) | Sim |
| 8 | Métricas da página pública | Controladora | visitantes | ID pseudônimo, páginas, origem | Consentimento | 13 meses | nenhuma ativa | — |

## Suboperadores

| Fornecedor | Serviço | Local | Situação | DPA / cláusulas ANPD |
|---|---|---|---|---|
| Vercel Inc. | hospedagem web e logs | EUA | em uso | pendente |
| Supabase Inc. | BD, auth, arquivos | a definir (preferir sa-east-1) | planejado | pendente |
| Railway Corp. | API | EUA | planejado | pendente |

## Avaliação de necessidade de RIPD (art. 38)

O ICF Hub não trata dados sensíveis nem faz decisões automatizadas com efeito jurídico. Recomenda-se elaborar o Relatório de Impacto (modelo em `RIPD.md`) antes de: ativar IA generativa sobre dados de clientes, tratar dados de colaboradores em escala (desempenho individual) ou integrar ERPs/CRMs com dados de pessoas físicas.

Última revisão: 2026-12-18 · Responsável: [A PREENCHER]
