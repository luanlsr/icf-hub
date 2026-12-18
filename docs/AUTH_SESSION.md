# Identidade e sessão web — incremento da Story 1.2

ASP.NET Core Identity, conforme arquitetura aprovada, usa `AccountDbContext` e tabelas no schema `identity`, separado de `AppDbContext` e das tabelas de negócio com RLS. As roles de Identity não atribuem acesso a tenants automaticamente: membership/filial continuam sendo verificadas em cada operação de negócio.

## Rotas implementadas

- `GET /api/v1/auth/csrf`: obtém cookie/token CSRF; resposta sem cache.
- `POST /api/v1/auth/login`: JSON com `email` e `password`; exige `X-CSRF-TOKEN` e o cookie correspondente. Conta deve ter e-mail confirmado.
- `GET /api/v1/auth/session`: retorna somente ID/e-mail/confirmação da identidade autenticada.
- `POST /api/v1/auth/logout`: encerra o cookie do cliente atual; exige autenticação e CSRF atualizado.
- `POST /api/v1/auth/register`: cadastro com e-mail e senha; resposta Accepted genérica para endereço novo ou existente, sem token/ID. Exige CSRF e aplica o limite de requisições da autenticação.
- `POST /api/v1/auth/confirm-email`: recebe `userId` e `token`; exige CSRF e valida o token padrão Identity. Token inválido, de outra conta ou confirmação repetida retorna 400 genérico.
- `POST /api/v1/auth/forgot-password`: recebe `email`, exige CSRF e retorna Accepted genérico. Somente conta confirmada gera mensagem privada com propósito `reset-password`.
- `POST /api/v1/auth/reset-password`: recebe `userId`, `token` e `password`, exige CSRF e valida token/senha no Identity. Falhas retornam 400 genérico.

O reset bem-sucedido altera o security stamp. Cookies passam a ser revalidados em cada requisição: sessões anteriores recebem 401 no próximo acesso, e o token de reset não pode ser reutilizado. Senha fraca e CSRF inválido não consomem token válido. A solicitação de recuperação não confirma e-mail nem concede acesso a tenant. Não remove lockout de conta automaticamente. Mensagens permanecem internas até implementar o provedor e o worker de entrega.

Cadastro grava conta e `identity.AccountEmailMessages` na mesma transação. O token fica protegido por Data Protection com propósito próprio, sem rota pública de consulta. Não há envio externo ou worker nesta etapa; template/link e provedor de entrega ainda precisam ser definidos.

Cookie `__Host-icfhub-session`: HttpOnly, Secure, Path=/, SameSite=Lax, sessão não persistente, ticket de uma hora sem renovação deslizante. Antiforgery usa cookie HttpOnly/Secure/Strict e token no cabeçalho. Obter novo token após login, pois a identidade mudou. Respostas de autenticação não são cacheadas. O cliente nunca precisa ler o cookie HttpOnly.

Identity aplica sua política de lockout por conta (padrão 5 tentativas/5 minutos); o endpoint de login também limita 20 requisições por minuto por IP, por instância. Isso não é limite de plano comercial. Balanceamento horizontal exige coordenação dessa proteção no gateway ou serviço compartilhado. Falhas de conta desconhecida, senha inválida, e-mail não confirmado e lockout devolvem mensagem genérica; nenhum redirecionamento para página HTML.

Rotas de identidade são declaradas no servidor com `IdentityEndpointAttribute`, usam seu store global e não exigem tenant prévio. Esse atributo não é um parâmetro de requisição. O header de demo nunca cria identidade autenticada nessas rotas. As mutações MVC agora validam CSRF; não ignorar o token nas futuras chamadas do frontend.

## Pendências de produto e implantação

Backend e telas para login, cadastro, confirmação, recuperação e aceite de convite implementados. O envio externo de e-mail continua pendente. A API exige um token válido para confirmação e redefinição de senha. Os testes recuperam a mensagem por acesso interno ao store/protetor no ambiente fictício. Auditoria de autenticação e gestão de sessões ainda precisam evoluir. A consulta adicional do security stamp deve ser medida no teste de capacidade do piloto. Ver `docs/INVITATION_ACCESS.md` para role, filiais e idempotência do aceite.

## Interface conectada

Defina `NEXT_PUBLIC_DATA_MODE=api` e `NEXT_PUBLIC_API_BASE_URL` para servir a página de conta em `/login`. `NEXT_PUBLIC_ICF_TENANT_ID` é opcional e indica a empresa inicial. Sem essa configuração, abra o convite ou o endereço da empresa `/login#empresa?tenantId=...`. A API valida a associação para consultar empresa e filiais, e responde às operações administrativas de acordo com as permissões vigentes. `NEXT_PUBLIC_DATA_MODE=mock` ou ausência de URL da API mantém a demonstração.

Os futuros templates de e-mail devem gerar links `/login#confirmar-email?userId=...&token=...` e `/login#redefinir-senha?userId=...&token=...`, com parâmetros codificados por `URLSearchParams`. O fragmento mantém o token fora da requisição de navegação. A interface envia o token à API depois da ação do usuário e remove o fragmento após sucesso. Se o cadastro partiu de um convite, o usuário pode reabrir o convite depois de confirmar a conta.

No Railway, persistir as chaves Data Protection (`DataProtection__KeyPath`) fora do Git e preparar o proxy confiável/HTTPS. Vercel + Railway exigem estratégia explícita de origem/cookies antes de conectar a interface. Não liberar CORS ou trust de proxy para qualquer origem como atalho. Ver `docs/DEPLOY_VERCEL_RAILWAY_SUPABASE.md`.

Referências: [Identity](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity?view=aspnetcore-10.0) e [antiforgery](https://learn.microsoft.com/en-us/aspnet/core/security/anti-request-forgery?view=aspnetcore-10.0).
