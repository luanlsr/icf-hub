import { useEffect, useRef, useState, type ChangeEvent } from 'react';
import { funnelStages, type FunnelRecord } from '@/lib/commercial-funnel';
import { funnelImportSchemaVersion, funnelRecordKey, funnelRecordStatus, funnelTemplate, parseFunnelImport, spendColumn, type FunnelImportRow, type FunnelReconciliation } from '@/lib/commercial-funnel-import';
import { demoStorageFailed, writeDemoChanges } from '@/lib/demo-store';
import { previewLimits } from '@/lib/import-preview';
import type { BusinessUnit } from './hub-company-setup';
import { useDemoState } from './use-demo-state';

type FunnelPreview = { name: string; rows: FunnelImportRow[]; baseline: FunnelRecord[] };

const money = new Intl.NumberFormat('pt-BR', { style: 'currency', currency: 'BRL' });
const time = new Intl.DateTimeFormat('pt-BR', { dateStyle: 'short', timeStyle: 'short', timeZone: 'America/Cuiaba' });

function sumRows(rows: FunnelRecord[]) {
  return rows.reduce((total, record) => ({
    adSpend: total.adSpend + record.adSpend,
    received: total.received + record.received,
    served: total.served + record.served,
    qualified: total.qualified + record.qualified,
    proposals: total.proposals + record.proposals,
    sales: total.sales + record.sales,
  }), { adSpend: 0, received: 0, served: 0, qualified: 0, proposals: 0, sales: 0 });
}

export function FunnelImport({ units }: { units: BusinessUnit[] }) {
  const [records] = useDemoState<FunnelRecord[]>('commercialFunnel');
  const [reconciliations, setReconciliations] = useDemoState<FunnelReconciliation[]>('funnelReconciliations');
  const [preview, setPreview] = useState<FunnelPreview | null>(null);
  const [feedback, setFeedback] = useState('');
  const [responsible, setResponsible] = useState('');
  const [decisionNote, setDecisionNote] = useState('');
  const [loading, setLoading] = useState(false);
  const request = useRef(0);
  useEffect(() => () => { request.current++; }, []);

  function downloadTemplate() {
    const csv = funnelTemplate(units[0]?.id ?? 'headquarters');
    const url = URL.createObjectURL(new Blob(['\uFEFF', csv], { type: 'text/csv;charset=utf-8' }));
    const link = document.createElement('a');
    link.href = url;
    link.download = 'modelo-funil-icf.csv';
    link.click();
    window.setTimeout(() => URL.revokeObjectURL(url), 0);
  }

  async function selectFile(event: ChangeEvent<HTMLInputElement>) {
    const input = event.currentTarget;
    const file = input.files?.[0];
    input.value = '';
    if (!file) return;

    const attempt = ++request.current;
    setPreview(null);
    setFeedback('');
    setLoading(false);
    if (!/\.csv$/i.test(file.name) || file.size > previewLimits.bytes) {
      setFeedback('Use um arquivo CSV de até 2 MB.');
      return;
    }

    setLoading(true);
    try {
      const text = await file.text();
      if (attempt !== request.current) return;
      setPreview({ name: file.name, rows: parseFunnelImport(text, units.map(unit => unit.id)), baseline: records });
    } catch (error) {
      if (attempt === request.current) setFeedback(error instanceof Error ? error.message : 'Não foi possível ler o CSV.');
    } finally {
      if (attempt === request.current) setLoading(false);
    }
  }

  function commit() {
    if (!preview || preview.rows.some(row => row.errors.length > 0) || !responsible.trim() || !decisionNote.trim()) return;
    let conflict = false;
    let changed = 0;
    const previous = new Map(preview.baseline.map(record => [funnelRecordKey(record), record]));
    writeDemoChanges(read => {
      const latestUnits = read<BusinessUnit[]>('businessUnits');
      const latest = new Map(read<FunnelRecord[]>('commercialFunnel').map(record => [funnelRecordKey(record), record]));
      const source = { file: preview.name, importedAt: new Date().toISOString() };
      const validRows = preview.rows.filter(row => row.errors.length === 0);
      const matched = validRows.map(row => latest.get(funnelRecordKey(row.record))).filter((record): record is FunnelRecord => Boolean(record));
      const batch: FunnelReconciliation = {
        id: crypto.randomUUID(), schemaVersion: funnelImportSchemaVersion, file: preview.name, recordedAt: source.importedAt,
        rowCount: preview.rows.length, validRows: validRows.length, rejectedRows: preview.rows.length - validRows.length, matchedHubRows: matched.length,
        sourceTotals: sumRows(validRows.map(row => row.record)), hubTotals: sumRows(matched), decision: 'accepted', responsible: responsible.trim(), note: decisionNote.trim(),
      };
      for (const { record } of preview.rows) {
        const key = funnelRecordKey(record);
        if (!latestUnits.some(unit => unit.id === record.unitId) || JSON.stringify(latest.get(key)) !== JSON.stringify(previous.get(key))) {
          conflict = true;
          return null;
        }
        if (funnelRecordStatus(latest.get(key), record) === 'Sem alteração') continue;
        latest.set(key, { ...record, source });
        changed++;
      }
      return { commercialFunnel: [...latest.values()], funnelReconciliations: [batch, ...read<FunnelReconciliation[]>('funnelReconciliations')] };
    });
    setPreview(null);
    setResponsible('');
    setDecisionNote('');
    const unchanged = preview.rows.length - changed;
    if (conflict) {
      setFeedback('Houve uma alteração nos dados ou unidades após a prévia. Selecione o arquivo novamente para conferir as mudanças.');
    } else if (changed && demoStorageFailed()) {
      setFeedback('A Visão geral foi atualizada nesta sessão. O navegador bloqueou a gravação local.');
    } else {
      setFeedback(`Importação concluída. ${changed} ${changed === 1 ? 'registro gravado' : 'registros gravados'} e ${unchanged} sem alteração.`);
    }
  }

  function discardPreview() {
    if (!preview || !responsible.trim() || !decisionNote.trim()) return;
    const validRows = preview.rows.filter(row => row.errors.length === 0);
    const rowMap = new Map(preview.baseline.map(record => [funnelRecordKey(record), record]));
    const matched = validRows.map(row => rowMap.get(funnelRecordKey(row.record))).filter((record): record is FunnelRecord => Boolean(record));
    const batch: FunnelReconciliation = {
      id: crypto.randomUUID(), schemaVersion: funnelImportSchemaVersion, file: preview.name, recordedAt: new Date().toISOString(),
      rowCount: preview.rows.length, validRows: validRows.length, rejectedRows: preview.rows.length - validRows.length, matchedHubRows: matched.length,
      sourceTotals: sumRows(validRows.map(row => row.record)), hubTotals: sumRows(matched), decision: 'discarded', responsible: responsible.trim(), note: decisionNote.trim(),
    };
    setReconciliations(current => [batch, ...current]);
    setPreview(null);
    setResponsible('');
    setDecisionNote('');
    setFeedback('Lote descartado. Os dados publicados não foram alterados.');
  }

  const invalid = preview?.rows.filter(row => row.errors.length > 0).length ?? 0;
  const baseline = new Map(preview?.baseline.map(record => [funnelRecordKey(record), record]));
  const imported = records.filter(record => record.source).sort((first, second) =>
    second.source!.importedAt.localeCompare(first.source!.importedAt));

  return <div className="hub-dashboard">
    <section className="insight-panel">
      <h2>Planilha do funil</h2>
      <p className="helper">Use dados fictícios. Envie uma linha por unidade e mês, agrupada pelo mês em que os leads entraram. O CSV aceita até 300 linhas de dados.</p>
      <div className="data-form">
        <label>Arquivo CSV do funil<input type="file" accept=".csv,text/csv" onChange={selectFile}/></label>
      </div>
      <button className="secondary-button" type="button" onClick={downloadTemplate}>Baixar modelo do funil</button>
      <p role="status">{loading ? 'Lendo arquivo…' : feedback}</p>
      <details className="goal-details">
        <summary>Códigos das unidades</summary>
        <ul>{units.map(unit => <li key={unit.id}>{unit.name} · <code>{unit.id}</code></li>)}</ul>
      </details>
      <details className="goal-details">
        <summary>Catálogo de indicadores do funil</summary>
        <ul>
          <li><code>{spendColumn.column}</code> · {spendColumn.label}, em {spendColumn.unit}. Fonte sugerida: {spendColumn.source}.</li>
          {funnelStages.map(stage => <li key={stage.key}><code>{stage.column}</code> · {stage.label}, em quantidade. Fonte sugerida: {stage.source}.</li>)}
          <li>A conversão divide vendas atribuídas pelos leads recebidos. A passagem entre etapas divide o volume de cada etapa pelo volume da anterior.</li>
        </ul>
      </details>
    </section>

    {preview && <section className="insight-panel">
      <h2>Prévia do funil</h2>
      <p>{preview.name} · {preview.rows.length - invalid} válidas · {invalid} com erros</p>
      <p className="helper">Contrato {funnelImportSchemaVersion} · uma linha por unidade e mês. O mapa de colunas segue o modelo baixado. A prévia compara apenas chaves que já existem; chaves novas são indicadas sem subtrair da soma anterior.</p>
      {(() => {
        const validRows = preview.rows.filter(row => row.errors.length === 0);
        const previousRows = new Map(preview.baseline.map(record => [funnelRecordKey(record), record]));
        const matched = validRows.map(row => previousRows.get(funnelRecordKey(row.record))).filter((record): record is FunnelRecord => Boolean(record));
        const sourceTotals = sumRows(validRows.map(row => row.record));
        const hubTotals = sumRows(matched);
        const fullMatch = validRows.length > 0 && matched.length === validRows.length;
        return <section className="funnel-reconciliation" aria-label="Reconciliação da prévia">
          <h3>Reconciliação antes da importação</h3>
          <p>{matched.length} de {validRows.length} linhas válidas têm chave correspondente no Hub. {fullMatch ? 'A diferença abaixo cobre todas as linhas válidas.' : 'Sem correspondência completa, a soma anterior é parcial e não é apresentada como diferença total.'}</p>
          <div className="table-wrap"><table><thead><tr><th>Indicador</th><th>CSV válido</th><th>Hub antes</th><th>Diferença</th></tr></thead><tbody>
            {[{ key: 'adSpend' as const, label: 'Investimento (R$)', formatter: money }, ...funnelStages.map(stage => ({ key: stage.key, label: stage.label, formatter: new Intl.NumberFormat('pt-BR') }))].map(metric => {
              const delta = sourceTotals[metric.key] - hubTotals[metric.key];
              return <tr key={metric.key}><th>{metric.label}</th><td>{metric.formatter.format(sourceTotals[metric.key])}</td><td>{matched.length ? metric.formatter.format(hubTotals[metric.key]) : 'Sem base correspondente'}</td><td>{fullMatch ? `${delta > 0 ? '+' : ''}${metric.formatter.format(delta)}` : 'Não comparável'}</td></tr>;
            })}
          </tbody></table></div>
        </section>;
      })()}
      <div className="import-rows">
        {preview.rows.map(({ line, record, errors }) => <details className="import-row" key={line} open={errors.length > 0}>
          <summary>Linha {line} · {record.period || 'Sem período'} · {units.find(unit => unit.id === record.unitId)?.name ?? 'Unidade inválida'} · {errors.length ? 'Corrigir' : funnelRecordStatus(baseline.get(funnelRecordKey(record)), record)}</summary>
          {errors.length ? <ul className="data-field-error">{errors.map(error => <li key={error}>{error}</li>)}</ul> : <ul>
            <li>Investimento em anúncios · {money.format(record.adSpend)}</li>
            {funnelStages.map(stage => <li key={stage.key}>{stage.label} · {record[stage.key]}</li>)}
          </ul>}
        </details>)}
      </div>
      <div className="funnel-reconciliation-review">
        <label>Responsável pela conferência<input value={responsible} onChange={event => setResponsible(event.target.value)} maxLength={100} required /></label>
        <label>Decisão e observações<input value={decisionNote} onChange={event => setDecisionNote(event.target.value)} maxLength={500} required placeholder="Registre divergências, aprovação ou motivo para descartar" /></label>
      </div>
      <div className="pilot-card-actions"><button className="primary-button" type="button" disabled={invalid > 0 || !responsible.trim() || !decisionNote.trim()} onClick={commit}>Confirmar importação</button>
        <button className="secondary-button" type="button" disabled={!responsible.trim() || !decisionNote.trim()} onClick={discardPreview}>Descartar lote</button></div>
    </section>}

    {reconciliations.length > 0 && <section className="insight-panel">
      <h2>Histórico de conferência dos lotes</h2>
      <ul className="evidence-history">{reconciliations.slice(0, 10).map(batch => <li key={batch.id}>
        <strong>{batch.file} · {batch.decision === 'accepted' ? 'Aceito' : 'Descartado'} · contrato {batch.schemaVersion}</strong>
        <small>{batch.validRows} válidas · {batch.rejectedRows} rejeitadas · correspondência Hub {batch.matchedHubRows}/{batch.validRows} · {batch.responsible} · {time.format(new Date(batch.recordedAt))} · Cuiabá</small>
        <p>{batch.note}</p>
      </li>)}</ul>
    </section>}

    {imported.length > 0 && <section className="insight-panel">
      <h2>Origem dos registros importados</h2>
      <ul className="evidence-history">{imported.map(record => <li key={funnelRecordKey(record)}>
        <strong>{units.find(unit => unit.id === record.unitId)?.name ?? record.unitId} · {record.period}</strong>
        <small>{record.source!.file} · {time.format(new Date(record.source!.importedAt))}</small>
      </li>)}</ul>
    </section>}
  </div>;
}
