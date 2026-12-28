import { useEffect, useState, type FormEvent } from 'react';
import { MetricEvolution } from './hub-metric-evolution';
import { MetricQuality } from './hub-metric-quality';
import { MetricFilterControls } from './hub-metric-filters';
import { emptyMetricFilters, filterMetrics, readMetricFilters, writeMetricFilters, type MetricFilters } from '@/lib/metric-filters';
import { AccessApiError, getMetricProvenance, listMetrics, saveMetric, type AccessApiConfig, type AccessUnitDto, type ManualMetricInput, type MetricDto, type MetricProvenance } from '@/lib/access-api';

export function AccountMetrics({ config, units, canWrite, onSessionExpired }: {
  config: AccessApiConfig; units: AccessUnitDto[]; canWrite: boolean; onSessionExpired: () => void;
}) {
  const [records, setRecords] = useState<MetricDto[] | null>(null);
  const [message, setMessage] = useState('');
  const [pending, setPending] = useState<ManualMetricInput | null>(null);
  const [busy, setBusy] = useState(false);
  const [revision, setRevision] = useState(0);
  const [filters, setFilters] = useState<MetricFilters>(emptyMetricFilters);
  const filtered = filterMetrics(records ?? [], filters);
  const { baseUrl, tenantId } = config;
  const groups = new Map<string, MetricDto[]>();
  for (const row of filtered) {
    const key = [row.definitionId, row.unitId ?? 'empresa', row.periodStart, row.periodEnd].join(':');
    groups.set(key, [...(groups.get(key) ?? []), row]);
  }
  useEffect(() => {
    const restore = () => setFilters(readMetricFilters(window.location.search));
    restore();
    window.addEventListener('popstate', restore);
    return () => window.removeEventListener('popstate', restore);
  }, []);

  function changeFilters(next: MetricFilters) {
    setFilters(next);
    const search = writeMetricFilters(window.location.search, next);
    window.history.replaceState(window.history.state, '', window.location.pathname + (search ? '?' + search : '') + window.location.hash);
  }

  useEffect(() => {
    let cancelled = false;
    listMetrics({ baseUrl, tenantId }).then(data => { if (!cancelled) setRecords(data); }, error => {
      if (cancelled) return;
      if (error instanceof AccessApiError && error.status === 401) onSessionExpired();
      else setMessage('Não foi possível consultar as métricas.');
    });
    return () => { cancelled = true; };
  }, [baseUrl, tenantId, onSessionExpired, revision]);

  async function persist(input: ManualMetricInput) {
    setBusy(true);
    try {
      await saveMetric(config, input);
      setPending(null);
      setMessage('Métrica salva com histórico.');
      setRevision(value => value + 1);
    } catch (error) {
      if (error instanceof AccessApiError && error.status === 401) onSessionExpired();
      else if (error instanceof AccessApiError && error.status === 409) {
        setPending(null);
        setMessage('A métrica mudou. Atualize a lista antes de tentar novamente.');
        setRevision(value => value + 1);
      } else setMessage('Não foi possível salvar. Confira os campos e o período.');
    } finally { setBusy(false); }
  }

  function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const fields = new FormData(event.currentTarget);
    const input: ManualMetricInput = {
      name: String(fields.get('name')).trim(), dimension: String(fields.get('dimension')).trim(),
      measureUnit: String(fields.get('measureUnit')).trim(), unitId: String(fields.get('unitId')) || null,
      value: String(fields.get('value')).trim().replace(',', '.'), periodStart: String(fields.get('start')),
      periodEnd: String(fields.get('end')), source: String(fields.get('source')).trim(), expectedVersion: 0,
    };
    if (!/^[+-]?\d+(\.\d{1,8})?$/.test(input.value) || input.periodEnd < input.periodStart) {
      setMessage('Informe um valor com até oito casas decimais e um período válido.');
      return;
    }
    const matching = (records ?? []).filter(row => row.name.toUpperCase() === input.name.toUpperCase()
      && row.dimension?.toUpperCase() === input.dimension.toUpperCase() && row.measureUnit.toUpperCase() === input.measureUnit.toUpperCase()
      && row.unitId === input.unitId && row.periodStart === input.periodStart && row.periodEnd === input.periodEnd);
    input.expectedVersion = Math.max(0, ...matching.map(row => row.version));
    setMessage('');
    if (input.expectedVersion) setPending(input);
    else void persist(input);
  }

  return <section className="insight-panel account-card">
    <h2>Dados e métricas</h2>
    {records && <>
      <MetricFilterControls records={records} units={units} filters={filters} onChange={changeFilters} />
      {records.length > 0 && filtered.length === 0 && <p>Nenhuma métrica corresponde ao contexto selecionado.</p>}
      <MetricEvolution records={filtered} units={units} />
      <MetricQuality config={config} records={records} units={units} canWrite={canWrite} />
    </>}
    {message && <p role="status">{message}</p>}
    {records === null ? <button type="button" className="secondary-button" onClick={() => setRevision(value => value + 1)}>Consultar métricas</button>
      : records.length ? <ul className="account-units">{Array.from(groups.entries()).map(([key, versions]) => {
        const ordered = [...versions].sort((a, b) => b.version - a.version);
        const current = ordered[0];
        return <li key={key}>
          <strong>{current.name} · versão atual {current.version}</strong><span>{current.value} {current.measureUnit} · {current.dimension} · {current.periodStart} a {current.periodEnd}</span>
          <small>{current.unitId ? units.find(unit => unit.id === current.unitId)?.name ?? 'Filial' : 'Empresa consolidada'} · origem {current.source ?? 'não informada'}</small>
          <details><summary>Histórico e origem ({ordered.length} versões)</summary><ol>{ordered.map(row => <li key={row.id}>
            <strong>Versão {row.version} · {row.value} {row.measureUnit}</strong>
            <span>{row.source ?? 'Origem não informada'} · responsável {row.enteredByUserId ?? 'não informado'} · {row.createdAt.slice(0, 10)}</span>
            {row.importBatchId && <small>Importação {row.importBatchId}</small>}
            <ProvenanceDetails config={config} id={row.id} onSessionExpired={onSessionExpired} />
          </li>)}</ol></details>
        </li>;
      })}</ul> : <p>Nenhuma métrica registrada. Adicione uma entrada manual para começar.</p>}
    {canWrite && <form className="data-form" onSubmit={submit} onInput={() => setPending(null)}>
      <h3>Entrada manual</h3>
      <label>Indicador<input name="name" required maxLength={160} /></label>
      <label>Dimensão informada<input name="dimension" required maxLength={160} /></label>
      <label>Unidade de medida<input name="measureUnit" required maxLength={160} /></label>
      <label>Filial<select name="unitId"><option value="">Empresa consolidada</option>{units.map(unit => <option key={unit.id} value={unit.id}>{unit.name}</option>)}</select></label>
      <label>Valor<input name="value" required inputMode="decimal" /></label>
      <label>Início do período<input name="start" type="date" required /></label>
      <label>Fim do período<input name="end" type="date" required /></label>
      <label>Origem<input name="source" required maxLength={160} placeholder="Ex. relatório interno" /></label>
      <button type="submit" className="primary-button" disabled={busy || records === null}>Salvar métrica</button>
    </form>}
    {pending && <div className="priority-actions"><p>Já existe uma versão para este período.</p>
      <button type="button" className="secondary-button" disabled={busy} onClick={() => void persist(pending)}>Confirmar nova versão</button>
      <button type="button" className="secondary-button" onClick={() => setPending(null)}>Cancelar</button>
    </div>}
  </section>;
}

function ProvenanceDetails({ config, id, onSessionExpired }: { config: AccessApiConfig; id: string; onSessionExpired: () => void }) {
  const [data, setData] = useState<MetricProvenance | null>(null);
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(false);
  async function load() {
    if (data || loading) return;
    setLoading(true);
    setError('');
    try { setData(await getMetricProvenance(config, id)); }
    catch (failure) {
      if (failure instanceof AccessApiError && failure.status === 401) onSessionExpired();
      else setError('Não foi possível consultar a proveniência.');
    } finally { setLoading(false); }
  }
  return <details onToggle={event => { if (event.currentTarget.open) void load(); }}>
    <summary>Detalhes da proveniência</summary>
    {loading && <p role="status">Consultando…</p>}
    {error && <p role="alert">{error} <button type="button" onClick={() => void load()}>Tentar novamente</button></p>}
    {data && <div>
      <p>Origem informada {data.source ?? 'não informada'} · registro {data.createdAt}</p>
      <p>Responsável {data.enteredByUserId ?? 'não informado'}</p>
      {data.importBatchId && <>
        <p>Arquivo {data.fileName ?? 'não informado'} · versão {data.importVersion ?? 'não informada'} · linha {data.rowNumber ?? 'não informada'}</p>
        <p>Lote {data.importBatchId}</p>
        {data.previousBatchId && <p>Lote anterior {data.previousBatchId}</p>}
        {data.fileSha256 && <p>SHA-256 <code>{data.fileSha256}</code></p>}
      </>}
    </div>}
  </details>;
}
