# Domínio e ambientes do ICF Hub

O modo conectado usa a mesma sessão ASP.NET Core Identity no Portal do Cliente (`/cliente`) e no iLimit Management (`/management`). Cada ambiente exige seu próprio vínculo. O Management exige associação ativa à organização iLimit com um papel interno válido. O portal consulta a associação do usuário com a empresa e usa as regras existentes para administrar acessos e consultar filiais. Uma conta pode ter vínculos nos dois ambientes.

| Área | Entidades modeladas | Escopo no PostgreSQL |
| --- | --- | --- |
| Identidade e acesso | Conta, mensagens de confirmação e recuperação, tenant, perfil, filiais, associação, convite e suporte temporário | `identity`, tabelas de acesso existentes em `public` |
| Equipe e carteira | Organização, associação e papel internos, capacidades, equipes, consultores, atribuições, capacidade informada, saúde da carteira, agenda e auditoria | `hub_management`, com catálogo de capacidades em `hub_catalog` |
| CRM | Prospectos, contatos, leads, funis, etapas, oportunidades, histórico de etapa, atividades, propostas versionadas e conversão | `hub_management` |
| ICF Work | Clientes, serviços, contratos, onboarding, projetos, marcos, tarefas, subtarefas, checklists, comentários, arquivos, evidências, compartilhamento e vínculos à inteligência | `hub_management` |
| Automação e transição | Modelos versionados, recorrências, ocorrências, regras, execuções, lotes, linhas e referências externas | `hub_management` |
| Metodologia e estrutura | Segmentos, dimensões, metodologia versionada, questionário, critérios, perfil, funcionários e produtos | `hub_catalog` e `hub_client` |
| Inteligência e indicadores | Diagnósticos, respostas, evidências, revisões, execuções, maturidade, recomendações, prioridades, importação, fontes, sincronização e medições | `hub_client` |
| Execução e engajamento | Metas, medições de progresso, planos, ações, evidências, alertas, suporte, missões, XP, níveis, conquistas e planos de assinatura | `hub_client` e `hub_catalog` |
| Plataforma e governança | Notificações, entregas, preferências globais, solicitações de privacidade, operações de tratamento, retenção, incidentes e registros de IA | `hub_client` e `hub_catalog` |

As classes C# ficam em `IcfHub.Domain`. O EF Core mapeia o domínio de negócio em `BusinessDomainMapping.cs`. Entidades de empresa usam chave composta por tenant e identificador. Entidades internas usam chave composta por organização e identificador. Referências a recursos de cliente incluem o tenant, inclusive nos vínculos com filiais. A migração mantém a separação entre maturidade (`DimensionScore`), performance (`MetricSnapshot`) e XP (`XpEvent`).

## Acesso conectado

- O servidor resolve a identidade da sessão. `GET /api/v1/management/workspace` consulta a associação interna e retorna somente identificação da organização e papel atual.
- O servidor devolve o papel do cliente e a capacidade de administrar acessos no contexto da empresa. O endpoint de filiais continua aplicando o escopo da associação.
- A conta de runtime pode consultar os três registros de identidade organizacional necessários para abrir o Management. A RLS limita essas consultas ao vínculo ativo do usuário da transação. A criação e a alteração de vínculos internos exigem provisionamento administrativo.
- As tabelas novas dos módulos de negócio começam com RLS forçada e sem acesso pela conta de runtime. Cada módulo receberá permissões, operações e testes de isolamento junto com sua implementação. As políticas dos módulos dependem da matriz de papéis e escopos aprovada pela iLimit.

## Aplicação no Supabase

Use um projeto de staging dedicado. Aplique `AppDbContext` e `AccountDbContext` com a conexão de migrations e execute `infra/database/supabase/provision-runtime.sql` depois disso. A conexão de runtime é exclusiva da API. Os três schemas novos ficam fora dos schemas expostos pela Data API. O frontend usa a API do ICF Hub.

Para validar o ambiente interno, o operador do banco provisiona a organização com slug `ilimit`, cadastra o papel interno aprovado e cria uma associação `Active` com o ID de uma conta confirmada do Identity. Nenhuma associação interna é criada pela migration, pelo cadastro público ou por um convite de cliente. Use uma conta fictícia de teste em staging.

Comandos para migrations e configuração das conexões constam no [guia de hospedagem](DEPLOY_VERCEL_RAILWAY_SUPABASE.md). Os módulos de negócio continuam demonstrativos enquanto suas operações persistidas são implementadas.
