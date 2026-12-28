import { funnelStages, type FunnelRecord } from './commercial-funnel';
import { parseCsv } from './import-preview';

export const spendColumn = { column: 'investimento_anuncios', label: 'Investimento em anúncios', unit: 'R$', source: 'Exportação de mídia ou planilha da loja' };
const columns = ['periodo', 'unidade_id', spendColumn.column, ...funnelStages.map(stage => stage.column)];
export type FunnelImportRow = { line: number; record: FunnelRecord; errors: string[] };
export type FunnelReconciliation = {
  id: string;
  schemaVersion: 'funnel-csv-v1';
  file: string;
  recordedAt: string;
  rowCount: number;
  validRows: number;
  rejectedRows: number;
  matchedHubRows: number;
  sourceTotals: { adSpend: number; received: number; served: number; qualified: number; proposals: number; sales: number };
  hubTotals: { adSpend: number; received: number; served: number; qualified: number; proposals: number; sales: number };
  decision: 'accepted' | 'discarded';
  responsible: string;
  note: string;
};

export const funnelImportSchemaVersion = 'funnel-csv-v1' as const;

export function funnelTemplate(unitId: string) {
  const escaped = `"${unitId.replace(/"/g, '""')}"`;
  return `${columns.join(';')}\n2026-12;${escaped};1800,50;120;100;72;44;20\n`;
}

export function funnelRecordKey(record: FunnelRecord) {
  return `${record.period}/${record.unitId}`;
}

export function parseFunnelImport(text: string, unitIds: readonly string[]): FunnelImportRow[] {
  const file = parseCsv(text);
  const headers = file.headers.map(header => header.toLowerCase());
  if (headers.length !== columns.length || !columns.every(column => headers.includes(column))) {
    throw new Error('O cabeçalho deve ter as colunas do modelo CSV do funil. Confira os nomes e remova colunas extras.');
  }
  const indexes = new Map(headers.map((header, index) => [header, index]));
  const rows = file.rows.map((cells, index) => {
    const errors: string[] = [];
    const value = (column: string) => cells[indexes.get(column)!];
    const period = value('periodo');
    const unitId = value('unidade_id');
    if (!/^[1-9]\d{3}-(0[1-9]|1[0-2])$/.test(period)) errors.push('Informe o período no formato AAAA-MM.');
    if (!unitIds.includes(unitId)) errors.push('Use o código de uma unidade cadastrada.');

    const spend = value(spendColumn.column);
    const adSpend = Number(spend.replace(',', '.'));
    if (!/^\d+([.,]\d{1,2})?$/.test(spend) || !Number.isSafeInteger(Math.round(adSpend * 100))) {
      errors.push('Informe o investimento em reais, sem separador de milhar e com até duas casas decimais.');
    }
    const record: FunnelRecord = { period, unitId, adSpend, received: 0, served: 0, qualified: 0, proposals: 0, sales: 0 };
    for (const stage of funnelStages) {
      const field = value(stage.column);
      const amount = Number(field);
      if (!/^\d+$/.test(field) || !Number.isSafeInteger(amount)) {
        errors.push(`${stage.label} deve ser um número inteiro a partir de zero.`);
      }
      record[stage.key] = amount;
    }
    if (errors.length === 0 && funnelStages.some(({ key }, position) => position > 0 && record[key] > record[funnelStages[position - 1].key])) {
      errors.push('Em uma mesma coorte, cada etapa pode ter no máximo o volume da anterior.');
    }
    return { line: file.lineNumbers[index], record, errors };
  });

  const counts = new Map<string, number>();
  for (const { record } of rows) {
    const key = funnelRecordKey(record);
    counts.set(key, (counts.get(key) ?? 0) + 1);
  }
  for (const row of rows) {
    if ((counts.get(funnelRecordKey(row.record)) ?? 0) > 1) row.errors.push('Há outra linha para a mesma unidade e período.');
  }
  return rows;
}

export function funnelRecordStatus(previous: FunnelRecord | undefined, next: FunnelRecord) {
  if (!previous) return 'Nova';
  const sameValues = previous.adSpend === next.adSpend && funnelStages.every(({ key }) => previous[key] === next[key]);
  return sameValues ? 'Sem alteração' : 'Atualização';
}
