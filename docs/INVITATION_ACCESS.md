# Convites e associação de empresa

## Criação

`POST /api/v1/tenants/{tenantId}/access/invitations` exige associação administrativa ativa e CSRF. O servidor valida e-mail, role definida, validade futura e filiais pertencentes ao tenant. Owner e Support não são roles convidáveis. A política existente dá acesso global às unidades para Administrator/Manager; essas roles exigem seleção de todas as filiais. Para escopo parcial, usar Viewer/Analyst. A matriz definitiva de roles continua pendente de validação da iLimit; esta entrega não amplia acesso interno de CRM/Work.

## Aceite

`POST /api/v1/tenants/{tenantId}/access/invitations/{invitationId}/accept` exige cookie autenticado, e-mail confirmado e CSRF. Role, e-mail ou unidades enviados no body não são utilizados para atribuir permissões. O destinatário é comparado com o e-mail verificado da identidade, normalizado pelo Identity.

O identificador do convite não é credencial de acesso. Não há consulta pública de convite ou endpoint que revele o destinatário antes de autenticar. Contas com outro e-mail não podem aceitar o convite. A fábrica de principal emite a confirmação a partir do registro Identity, e a revalidação do security stamp mantém esse estado atualizado nas requisições.

O filtro mantém o contexto RLS e a transação. Somente esta ação marcada no código valida o convite em lugar de exigir membership prévia. As outras rotas continuam exigindo membership ativa. O marcador de aceite não pode ser enviado pelo navegador para alterar a autorização.

## Persistência e concorrência

O primeiro aceite grava perfil de domínio, membership, escopos, usuário/data do aceite e auditoria numa única transação. Lock transacional por tenant/usuário e lock na linha do convite serializam operações concorrentes. Falha na auditoria descarta todos os registros do aceite.

Repetir o mesmo aceite retorna sucesso somente para o mesmo usuário e associação ativa, sem duplicar auditoria nem restaurar permissões alteradas. Convite novo não substitui associação existente; usuário suspenso/revogado não é reativado por esse fluxo. O administrador deve revisar esse caso explicitamente.

Respostas: 204 para aceite/repetição válida; 401 sem sessão; 403 para identidade incompatível; 404 para convite inexistente/no tenant errado; 410 para pendente expirado ou revogado; 409 para conflito de associação/aceite; 400 para CSRF ou configuração inválida. Repetição idempotente não concede novo acesso quando a validade original já passou.

## Implantação e pendências

Aplicar as migrations `InvitationAcceptance` e `InvitationRevocation` no AppDbContext. Campos de aceite e revogação estão na tabela de convites, cobertos pela RLS existente. Listagem administrativa retorna `acceptedAt`/`acceptedByUserId` e o estado de revogação.

O endpoint `POST /api/v1/tenants/{tenantId}/access/invitations/{invitationId}/revoke` exige associação administrativa ativa, CSRF e justificativa de até 1000 caracteres. Ele é idempotente para convites já revogados, registra auditoria e rejeita convites aceitos. A revogação e o aceite são serializados pela linha do convite.

No [Portal do Cliente conectado](AUTH_SESSION.md#interface-conectada), uma conta administradora pode criar um convite e copiar o link `/cliente#convite?tenantId=...&invitationId=...` para compartilhá-lo com o destinatário. O destinatário entra com seu e-mail confirmado e aceita explicitamente. Depois, a interface consulta a empresa e as filiais autorizadas pela API. Os controles administrativos dependem do papel na empresa. Envio externo de e-mails e validação no banco remoto continuam pendentes.

Referência de concorrência: [locks no PostgreSQL 17](https://www.postgresql.org/docs/17/explicit-locking.html).
