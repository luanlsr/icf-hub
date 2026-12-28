# Métricas e importação de arquivos

## Entrada manual

O Portal conectado consulta `GET /api/v1/tenants/{tenantId}/metrics` e registra versões por `POST` na mesma rota. Proprietário e administrador podem gravar. A consulta exige associação ativa e respeita o escopo de filiais. A dimensão é um rótulo informado pelo usuário, sem vínculo automático ao Manual ICF.

O registro recebe nome, dimensão, unidade de medida, filial opcional, valor decimal, início e fim do período, origem e versão esperada. O responsável vem da sessão autenticada. Uma alteração exige a versão atual e cria uma nova linha. Conflitos retornam HTTP 409. Nenhum score é calculado.

## CSV

O Portal oferece um modelo com o cabeçalho `name,dimension,measureUnit,unitId,value,periodStart,periodEnd,source`. O limite é 1 MB e 1.000 linhas. Datas usam `AAAA-MM-DD`, valores usam ponto decimal e `unitId` pode ficar vazio para o consolidado.

`POST /api/v1/tenants/{tenantId}/metric-imports` registra o hash e enfileira a validação. O Portal consulta o estado até a prévia ficar pronta, com linhas e motivos de rejeição. O reenvio do mesmo conteúdo retorna o lote existente. Uma correção pode apontar para a versão anterior. `GET` na rota lista as 50 prévias recentes e `GET /{batchId}` consulta as linhas.

`POST /{batchId}/confirm` coloca a aplicação das linhas válidas na fila persistida. O Portal acompanha os estados na consulta do lote. O worker revalida a permissão do solicitante e aplica as linhas em uma transação. Valores iguais são preservados. Valores diferentes exigem revisão manual e causam falha sem aplicar o lote. A confirmação é idempotente e auditada. A métrica aponta para a linha e o lote de origem.

A validação e a aplicação usam a fila PostgreSQL, com bloqueio de trabalhos em execução, retomada de concessões vencidas e até três tentativas automáticas. Falhas transitórias de validação podem ser reenviadas pelo administrador. O conteúdo original fica temporariamente em tabela isolada por empresa e é removido após validação bem-sucedida ou rejeição do arquivo. Falhas operacionais preservam o conteúdo para recuperação. A política de expurgo de trabalhos abandonados ainda precisa ser definida. PDF segue pendente de contrato de extração. Integrações Kommo e Reportei dependem de autorização e configuração próprias.

## Excel

O endpoint `GET /api/v1/tenants/{tenantId}/metrics/{snapshotId}/provenance` retorna a origem e o responsável do registro autorizado. Para importações, inclui lote, linha, nome, hash SHA-256, versão e referência à versão anterior quando disponíveis. A consulta respeita o mesmo escopo de filial da listagem de métricas. O Portal carrega os detalhes ao expandir a proveniência.

`POST /api/v1/tenants/{tenantId}/metric-imports/excel` recebe nome e conteúdo XLSX em Base64. A primeira planilha deve seguir as mesmas oito colunas do CSV, com linhas contíguas. Use datas como texto no formato AAAA-MM-DD e substitua fórmulas por valores. A leitura limita o arquivo a 1 MB, 1.000 linhas e 8 MB de conteúdo descompactado. A prévia preserva o nome e o hash do arquivo original. A validação e a confirmação usam a mesma fila do CSV. PDF permanece pendente de definição do contrato de extração.

Falhas operacionais de validação podem ser reenviadas por `POST /{batchId}/retry-validation`. Arquivos inválidos exigem uma versão corrigida.

## Implantação

Aplicar as migrations `ManualMetrics`, `MetricImportStaging`, `MetricImportQueue` e `MetricImportValidation` e executar `infra/database/supabase/provision-runtime.sql` após as migrations. A conta runtime recebe permissões limitadas para a fila, o conteúdo temporário e o estado do lote. A RLS restringe o tenant. A descoberta global de trabalhos usa uma configuração local à transação, restrita à tabela da fila. A API e o worker verificam associação e permissões.
