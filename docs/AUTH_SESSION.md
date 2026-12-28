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

O reset bem-sucedido altera o security stamp. Cookies passam a ser revalidados em cada requisição: sessões anteriores recebem 401 no próximo acesso, e o token de reset não pode ser reutilizado. Senha fraca e CSRF inválido não consomem token válido. A solicitação de recuperação não confirma e-mail nem concede acesso a tenant. O lockout continua sujeito à política do Identity.

Cadastro grava conta e `identity.AccountEmailMessages` na mesma transação. O token fica protegido por Data Protection com propósito próprio, sem rota pública de consulta.

Quem deixou o link expirar pode repetir o cadastro com o e-mail e a senha originais. A mesma rota gera outra confirmação para a conta pendente quando o prazo do Identity já passou. Requisições simultâneas para o mesmo endereço normalizado geram uma única mensagem em vigor. A resposta continua genérica. A operação preserva a senha e exige a confirmação pelo link antes do primeiro acesso.

Cookie `__Host-icfhub-session`: HttpOnly, Secure, Path=/, SameSite=Lax, sessão não persistente, ticket de uma hora sem renovação deslizante. Antiforgery usa cookie HttpOnly/Secure/Strict e token no cabeçalho. Obter novo token após login, pois a identidade mudou. Respostas de autenticação não são cacheadas. O cliente nunca precisa ler o cookie HttpOnly.

Identity aplica sua política de lockout por conta (padrão 5 tentativas/5 minutos); o endpoint de login também limita 20 requisições por minuto por IP, por instância. Isso não é limite de plano comercial. Balanceamento horizontal exige coordenação dessa proteção no gateway ou serviço compartilhado. Falhas de conta desconhecida, senha inválida, e-mail não confirmado e lockout devolvem mensagem genérica; nenhum redirecionamento para página HTML.

Rotas de identidade são declaradas no servidor com `IdentityEndpointAttribute`, usam seu store global e não exigem tenant prévio. Esse atributo não é um parâmetro de requisição. O header de demo nunca cria identidade autenticada nessas rotas. As mutações MVC agora validam CSRF; não ignorar o token nas futuras chamadas do frontend.

## Pendências de produto e implantação

Backend e telas para login, cadastro, confirmação, recuperação e aceite de convite implementados. O envio externo de e-mail continua pendente. A API exige um token válido para confirmação e redefinição de senha. Os testes recuperam a mensagem por acesso interno ao store/protetor no ambiente fictício. Auditoria de autenticação e gestão de sessões ainda precisam evoluir. A consulta adicional do security stamp deve ser medida no teste de capacidade do piloto. Ver `docs/INVITATION_ACCESS.md` para role, filiais e idempotência do aceite.

## Interface conectada

Defina `NEXT_PUBLIC_DATA_MODE=api` e `NEXT_PUBLIC_API_BASE_URL` para servir a página de conta em `/login`. `NEXT_PUBLIC_ICF_TENANT_ID` é opcional. Sem essa configuração, a sessão consulta as empresas com vínculo ativo. A conta confirmada pode criar seu primeiro espaço quando a lista estiver vazia. Convites e endereços diretos continuam disponíveis. A API verifica a associação para consultar a empresa e aplica a regra de filial e papel em cada operação. `NEXT_PUBLIC_DATA_MODE=mock` mantém a demonstração.

O Portal do Cliente conectado salva os dados básicos, o segmento, as filiais e a etapa do onboarding. Proprietários e administradores usam a configuração da empresa e retomam a etapa pelo estado gravado. Alterações concorrentes na configuração exigem recarga. Tentativas recusadas de acesso a outro tenant geram um evento estruturado na API sem informações de autenticação.

Os links de conta seguem os formatos `/login#confirmar-email?userId=...&token=...` e `/login#redefinir-senha?userId=...&token=...`, com parâmetros codificados. O fragmento mantém o token fora da requisição de navegação. A interface envia o token à API depois da ação do usuário e remove o fragmento após sucesso. Quando o cadastro ou a recuperação começa em um convite, a interface oferece a opção de voltar ao convite após a conclusão, inclusive em outra aba do mesmo navegador.

No Railway, persistir as chaves Data Protection (`DataProtection__KeyPath`) fora do Git e preparar o proxy confiável/HTTPS. Vercel + Railway exigem estratégia explícita de origem/cookies antes de conectar a interface. Não liberar CORS ou trust de proxy para qualquer origem como atalho. Ver `docs/DEPLOY_VERCEL_RAILWAY_SUPABASE.md`.

## Caixa de saída local

No ambiente `Development`, defina `AccountMail__LocalCapture=true` e `AccountMail__FrontendUrl=http://localhost:3000` na API. Use o frontend local no modo conectado e cadastre uma conta fictícia, por exemplo `piloto@example.test`. A API verifica os tokens com o Identity e grava arquivos JSON com `email` e `link` na pasta `.account-mail` da raiz da API. Somente endereços terminados em `.test` são elegíveis. A pasta é ignorada pelo Git. Os arquivos contêm links que podem ser usados até expirar e devem ficar sob controle local e ser removidos após o teste. O processo preserva a fila no PostgreSQL. Convites continuam com cópia manual e o envio externo depende de provedor e remetente aprovados.

Referências: [Identity](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity?view=aspnetcore-10.0) e [antiforgery](https://learn.microsoft.com/en-us/aspnet/core/security/anti-request-forgery?view=aspnetcore-10.0).
