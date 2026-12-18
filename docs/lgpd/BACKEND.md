# Requisitos de LGPD para a API .NET e o Supabase

Hoje o frontend usa dados fictícios no navegador. Antes de armazenar dados reais, a API precisa cumprir os itens abaixo (complementa o item 8 do `AGENTS.md`).

## Segurança e isolamento (art. 46)
- RLS em todas as tabelas com `company_id`; testes automatizados de isolamento entre empresas.
- Autorização sempre no servidor; o cliente nunca decide perfil ou empresa.
- TLS em todo tráfego; criptografia em repouso (padrão do Supabase) e de campos de maior risco (CPF, telefone) com chave fora do banco.
- Senhas só via Supabase Auth (hash); MFA para perfis administrativos da iLimit.
- Segredos só em variáveis de ambiente (nunca no repositório).
- Backups com retenção definida e restauração testada.

## Tabelas
- `consent_events` (id, subject_id ou anon_id, kind, document, version, choices jsonb, origin, ip_hash, user_agent, created_at). Somente inserção. Recebe o mesmo evento que `src/lib/consent.ts` grava no navegador.
- `document_acceptances` (user_id, document, version, accepted_at) com índice único por usuário/documento/versão.
- `subject_requests` (espelha `SubjectRequest` em `src/lib/subject-requests.ts`) + `subject_request_events`.
- `processing_activities` opcional, se o ROPA passar a ser editado pela interface.
- `access_logs` (Marco Civil art. 15): IP, data/hora UTC, usuário, rota. Retenção de 6 meses, acesso restrito.

## Endpoints dos direitos do titular
- `POST /privacy/requests` público, com rate limit e verificação de e-mail (link de confirmação) antes de entrar na fila.
- `GET /me/data` exportação em JSON de todos os dados do usuário (portabilidade).
- `POST /me/consents` registra escolhas; `DELETE /me` inicia exclusão de conta (com período de 15 dias e preservação do que a lei obriga).
- Pedidos sobre dados inseridos pelo cliente geram tarefa para o admin do cliente, não execução automática.

## Retenção (arts. 15 e 16)
- Job agendado diário aplica as políticas de retenção (anonimizar ou excluir) e grava em `audit`.
- Ao encerrar contrato: exportação disponível por 90 dias, depois eliminação, com registro.

## Logs e observabilidade
- Não registrar senhas, tokens, conteúdo de evidências ou textos livres nos logs.
- Pseudonimizar IP em métricas; IP completo só em `access_logs`.

## Login conectado
- O fluxo `HubAccount` (modo API) deve exibir o mesmo aviso de Termos/Política do login de demonstração e gravar `document_acceptances` no primeiro acesso e a cada nova versão.
