# História 2.7 — Consultar origem e histórico dos dados

Status: in-progress

## Entrega

- [x] Consultar versões, período, origem, responsável e data para métricas manuais.
- [x] Relacionar métricas importadas ao lote CSV ou XLSX de origem.
- [x] Consultar nome, hash, versão, linha e lote anterior pela API e pelo Portal.
- [x] Restringir a consulta por empresa e escopo de filial.
- [ ] Incorporar fontes sincronizadas e seus estados quando os conectores estiverem autorizados.

## Referências

A consulta está em `apps/api/src/IcfHub.Api/Controllers/MetricsController.cs` e `src/app/hub-account-metrics.tsx`. O contrato e os limites estão em [métricas e CSV](../../docs/METRIC_DATA.md).
