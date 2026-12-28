# História 2.3 — Corrigir e reenviar dados rejeitados

Status: in-progress

## Entrega

- [x] Mostrar linha e motivo da rejeição na prévia CSV.
- [x] Vincular um novo arquivo à prévia anterior e preservar suas versões.
- [x] Confirmar apenas linhas válidas e preservar valores iguais já registrados.
- [x] Recusar conflitos de valor sem aplicar o lote.
- [x] Incorporar o estado de aplicação assíncrona e a prévia XLSX.
- [ ] Incorporar PDF após definição do contrato de extração.

## Referências

O fluxo e seus limites estão em [métricas e CSV](../../docs/METRIC_DATA.md). A API e a interface usam os arquivos listados na história 2.2. A validação HTTP está em `apps/api/tests/IcfHub.Api.Tests/MetricImportHttpTests.cs`.
