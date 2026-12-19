# Programa de adequação à LGPD — ICF Hub

Lei nº 13.709/2018 (LGPD). Este diretório reúne o que o sistema já faz, o que falta e o que depende da iLimit. Não substitui parecer jurídico: os textos das políticas e as retenções precisam ser revisados por advogado antes de receber dados reais.

## O que está no código

| Requisito | Artigo | Onde |
|---|---|---|
| Política de Privacidade pública | art. 9º | `/privacidade` (`src/app/privacidade/page.tsx`) |
| Termos de Uso | — | `/termos` |
| Política de Cookies + inventário | art. 8º, Guia ANPD de cookies | `/cookies`, `cookieInventory` em `src/lib/legal.ts` |
| Banner de consentimento (opt-in, recusar com mesmo peso, revogável) | art. 8º, §5º | `src/app/cookie-consent.tsx`, `src/lib/consent.ts` |
| Canal do titular com protocolo e prazo | arts. 18 e 19 | `/lgpd` (`src/app/lgpd/`) |
| Fila de pedidos de titulares para o encarregado | arts. 18, 41 | Management › Privacidade e governança › Titulares (LGPD) |
| Registro das operações de tratamento (ROPA) | art. 37 | `processingActivities` em `src/lib/legal.ts`, Management › Registro de tratamento, `ROPA.md` |
| Ciência dos Termos/Política no login, versionada | arts. 8º e 9º | `src/app/hub-demo-login.tsx` → `acceptDocuments` |
| Meus dados: consentimentos, revogação, portabilidade (JSON) | art. 18, II, V, IX | Privacidade e governança › Meus dados |
| Solicitações sobre dados da empresa (export, correção, anonimização, exclusão) | art. 18 | já existia: `hub-privacy-requests.tsx` |
| Políticas de retenção e execução | arts. 15 e 16 | já existia: Retenção |
| Incidentes | art. 48 | já existia: Incidentes (prazo de 3 dias úteis, ver `INCIDENTES.md`) |
| Trilha de auditoria | art. 37, 46 | já existia: Auditoria |

Dados da empresa ficam em um só lugar: `controller` e `dpo` em `src/lib/legal.ts`. Hoje são **fictícios** (decisão do Luan em 2026-12-19) e `fictitiousData = true` faz as páginas exibirem, logo abaixo de cada trecho com esses dados, o aviso de que são fictícios. Ao receber os dados oficiais, troque os valores e mude para `false`.

Ao alterar um texto que exija nova ciência, suba `version` e `updatedAt` em `legalDocuments`: o aceite anterior deixa de valer e a política de cookies volta a pedir escolha.

## Pendências da iLimit (bloqueiam a publicação definitiva)

1. Substituir os dados fictícios por: razão social, CNPJ, endereço, e-mail de privacidade, e-mail de suporte e foro.
2. Encarregado (DPO): nome e e-mail. Agente de pequeno porte pode dispensar a indicação (Res. CD/ANPD nº 2/2022), mas precisa manter um canal com o titular.
3. Validar com o jurídico as retenções da tabela (`ROPA.md`) e os textos das três políticas.
4. Confirmar o compromisso "dados de clientes não são usados para treinar modelos de terceiros" quando o ICF Coach usar IA real.
5. Assinar DPA com Vercel, Supabase e Railway e adotar as cláusulas-padrão da ANPD (Res. CD/ANPD nº 19/2024). Preferir Supabase em `sa-east-1` (São Paulo).
6. Modelo de contrato com clientes contendo o acordo de tratamento de dados (iLimit operadora). Ver `DPA_CLIENTE.md`.
7. Ferramenta de e-mail e de análise, se forem usadas: incluir no inventário de cookies e na ROPA antes de ativar.

## Ao ligar o backend

Ver `BACKEND.md`: tabelas, RLS, criptografia, logs, jobs de retenção e endpoints dos direitos do titular.
