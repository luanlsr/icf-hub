# Identidade e escopo aprovado vs. pendente

- **iLimit** é a empresa gestora e operadora da consultoria.
- **ICF** é a metodologia de diagnóstico e evolução empresarial.
- **ICF Hub** é o nome de trabalho da plataforma (validar marca e domínio).
- **iLimit Management** é o ambiente interno; **Portal do Cliente** é o ambiente externo.

O arquivo `PRD_original_v1.md` é mantido integralmente como documento histórico e contém nomenclaturas anteriores. Este arquivo prevalece apenas para **nomes e papéis organizacionais**, sem alterar requisitos metodológicos não aprovados.

## Ampliação aprovada — 2026-12-13

O PRD vigente é `_bmad-output/planning-artifacts/prd.md`. O original v1 permanece histórico: as exclusões antigas de CRM próprio e gestão completa de trabalho são substituídas apenas para o ambiente interno da iLimit.

- **ICF CRM:** leads, contatos, empresas prospectadas, funis, oportunidades, propostas, atividades e conversão em clientes.
- **ICF Work:** projetos, tarefas, subtarefas, checklists, lista/Kanban/calendário, responsáveis, prazos, comentários e evidências.
- Clientes, contratos cadastrais, equipes e consultores conectados à operação e à inteligência ICF.
- Primeira versão exclusiva da equipe iLimit. O Portal do Cliente preserva diagnóstico, indicadores, metas, planos e self-service; consultoria continua opcional.
- Substituição gradual de Kommo/ClickUp com migração validada; Reportei e compatibilidade com Kommo permanecem.
- Fundação segura → CRM → operação → inteligência vinculada → automação/transição. Epics 1–9 preservados; 10–13 acrescentados.

## Base inicial preservada
Autenticação e multi-tenancy seguros, gestão básica de clientes e consultores, diagnóstico ICF versionado e revisável, plano de ação, entrada manual/CSV, piloto e testes.

## MVP-1 (proposta)
Conectores Kommo/Reportei (após provas técnicas), alertas, gamificação mínima.

## Pós-piloto
ICF Coach com IA, gamificação avançada e novos conectores.

**Estado técnico:** frontend demonstrativo e fundação .NET/EF Core com migrations; RLS/isolamento/rollback e base de sessão ASP.NET Core Identity validados no PostgreSQL de testes em 2026-12-14. Cadastro/confirmação/recuperação, aceite de convite, UI de login, provisionamento e conexão frontend/API continuam pendentes. Os mocks não calculam scores oficiais. Não usar dados reais nesta etapa.
