# História 3.2 — Organizar as sete dimensões ICF

Status: review — escopo provisório do MVP implementado. Correspondência oficial pendente.

## Entrega

- [x] Consultar dimensões na ordem da versão publicada da metodologia.
- [x] Navegar por dimensão e mostrar respostas e evidências pendentes.
- [x] Informar quando o modelo não contém perguntas para uma dimensão.
- [x] Restringir a consulta ao diagnóstico autorizado por empresa e filial.
- [x] Proteger o mapeamento de dimensões publicado contra alterações.
- [ ] Validar as sete dimensões e os critérios de suficiência com o Manual ICF oficial.

## Decisões

Os estados representam o preenchimento do questionário. A suficiência metodológica depende dos critérios oficiais da 3.4. Nenhum score é calculado.

## Arquivos

- `apps/api/src/IcfHub.Api/Controllers/DiagnosticsController.cs`
- `apps/api/src/IcfHub.Infrastructure/Migrations/20261224210000_DiagnosticDimensions.cs`
- `apps/api/tests/IcfHub.Api.Tests/DiagnosticDraftHttpTests.cs`
- `src/app/hub-account-diagnostics.tsx`
- `src/lib/access-api.ts`
- `infra/database/supabase/provision-runtime.sql`
