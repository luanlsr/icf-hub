# Story 18.4 — Indicadores comerciais

Status: review

## Implementação local

Observações individuais por vendedor e produto têm filial obrigatória, origem, período e histórico de versões. O servidor valida associação, permissão de escrita e pertencimento da filial. A consulta limita a leitura às filiais autorizadas.

## Validação

Suíte .NET/PostgreSQL local aprovada com 78 testes, incluindo versões e acesso entre tenants. A migration 20270205000000_CommercialBreakdowns foi aplicada apenas ao banco de testes.

## Pendências

Validar definições oficiais e cadastro de referência com a iLimit. A cobertura total e os alertas individuais dependem dessa aprovação. Não há cálculo automático de indicadores derivados.

O catálogo mantém interpretações versionadas por granularidade e origem. Os indicadores de atendimento continuam disponíveis por empresa e filial. A interface permite registrar e consultar observações por vendedor e produto.
