# 10.4 — Converter negócio e acompanhar resultados

## Status

Concluída no escopo MVP.

## Tasks/Subtasks

- [x] Apresentar prévia e permitir reutilizar cadastro interno, contrato e onboarding.
- [x] Converter ganho em transação idempotente.
- [x] Consultar contagens e valores por período, responsável, funil, etapa e moeda.
- [x] Vincular cadastro interno ao tenant mediante convite temporário direcionado e consentimento de administrador.

## Dev Agent Record

Nenhum tenant é criado automaticamente. O código é exibido uma vez ao operador e compartilhado manualmente. O vínculo verifica o ambiente destinatário e impede duplicação. O relatório conta registros criados no intervalo informado e separa moedas.
