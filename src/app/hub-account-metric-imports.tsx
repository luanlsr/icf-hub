import { useEffect, useState, type FormEvent } from 'react';
import { AccessApiError, confirmMetricImport, getMetricImport, listMetricImports, retryMetricValidation, stageMetricImport, stageMetricWorkbook, type AccessApiConfig, type ImportPreview, type ImportSummary } from '@/lib/access-api';

const header = 'name,dimension,measureUnit,unitId,value,periodStart,periodEnd,source';

export function AccountMetricImports({ config, onSessionExpired, onConfirmed }: { config: AccessApiConfig; onSessionExpired: () => void; onConfirmed: () => void }) {
  const [batches, setBatches] = useState<ImportSummary[]>([]);
  const [preview, setPreview] = useState<ImportPreview | null>(null);
  const [message, setMessage] = useState('');
  const [revision, setRevision] = useState(0);
  const [busy, setBusy] = useState(false);
  const { baseUrl, tenantId } = config;
  const pendingId = preview && ['queued', 'running'].includes(preview.status) ? preview.id : null;
  useEffect(() => {
    if (!pendingId) return;
    let cancelled = false;
    let timer: ReturnType<typeof setTimeout>;
    async function poll() {
      try {
        const next = await getMetricImport({ baseUrl, tenantId }, pendingId!);
        if (cancelled) return;
        setPreview(next);
        if (next.status === 'confirmed') { setMessage('Importação concluída.'); onConfirmed(); setRevision(value => value + 1); }
        else if (next.status === 'ready' || next.status === 'partial') { setMessage('Prévia validada. Revise as linhas antes de confirmar.'); setRevision(value => value + 1); }
        else if (next.status === 'failed') setMessage('A importação falhou. Revise o motivo antes de tentar novamente.');
        else timer = setTimeout(() => void poll(), 2000);
      } catch (error) {
        if (cancelled) return;
        if (error instanceof AccessApiError && error.status === 401) onSessionExpired();
        else { setMessage('Não foi possível consultar o processamento. Tentando novamente.'); timer = setTimeout(() => void poll(), 5000); }
      }
    }
    timer = setTimeout(() => void poll(), 2000);
    return () => { cancelled = true; clearTimeout(timer); };
  }, [pendingId, baseUrl, tenantId, onConfirmed, onSessionExpired]);
  useEffect(() => {
    let cancelled = false;
    listMetricImports({ baseUrl, tenantId }).then(data => { if (!cancelled) setBatches(data); }, error => {
      if (cancelled) return;
      if (error instanceof AccessApiError && error.status === 401) onSessionExpired();
      else setMessage('Não foi possível consultar o histórico de arquivos.');
    });
    return () => { cancelled = true; };
  }, [baseUrl, tenantId, onSessionExpired, revision]);

  function downloadTemplate() {
    const url = URL.createObjectURL(new Blob([header + '\n'], { type: 'text/csv;charset=utf-8' }));
    const link = document.createElement('a');
    link.href = url;
    link.download = 'modelo-metricas.csv';
    link.click();
    URL.revokeObjectURL(url);
  }

  async function open(id: string) {
    setMessage('');
    try { setPreview(await getMetricImport(config, id)); }
    catch (error) {
      if (error instanceof AccessApiError && error.status === 401) onSessionExpired();
      else setMessage('Não foi possível abrir esta prévia.');
    }
  }

  async function stage(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const form = event.currentTarget;
    const fields = new FormData(form);
    const file = fields.get('file');
    if (!(file instanceof File) || !/\.(csv|xlsx)$/i.test(file.name) || file.size > 1_048_576) {
      setMessage('Selecione um CSV ou XLSX de até 1 MB.');
      return;
    }
    setBusy(true);
    setMessage('');
    try {
      const previousBatchId = String(fields.get('previous') ?? '') || null;
      const result = file.name.toLowerCase().endsWith('.xlsx')
        ? await stageMetricWorkbook(config, { fileName: file.name, contentBase64: await readWorkbookBase64(file), previousBatchId })
        : await stageMetricImport(config, { fileName: file.name, content: await file.text(), previousBatchId });
      setPreview(result);
      setRevision(value => value + 1);
      setMessage(['queued', 'running'].includes(result.status) ? 'Arquivo enviado para validação.' : 'Prévia recuperada.');
      form.reset();
    } catch (error) {
      if (error instanceof AccessApiError && error.status === 401) onSessionExpired();
      else setMessage('Não foi possível validar o arquivo. Confira o modelo, o período e os limites.');
    } finally { setBusy(false); }
  }

  async function confirm() {
    if (!preview) return;
    setBusy(true);
    setMessage('');
    try {
      const next = await confirmMetricImport(config, preview.id);
      setPreview(next);
      setMessage(next.status === 'confirmed' ? 'Importação concluída.' : 'Importação enviada para processamento.');
      if (next.status === 'confirmed') onConfirmed();
    } catch (error) {
      if (error instanceof AccessApiError && error.status === 401) onSessionExpired();
      else if (error instanceof AccessApiError && error.status === 409) setMessage('Há um valor diferente do registro atual. Revise a métrica manualmente antes de confirmar.');
      else setMessage('Não foi possível confirmar a importação.');
    } finally { setBusy(false); }
  }

  async function retryValidation() {
    if (!preview) return;
    setBusy(true);
    try {
      setPreview(await retryMetricValidation(config, preview.id));
      setMessage('Validação reenviada.');
    } catch (error) {
      if (error instanceof AccessApiError && error.status === 401) onSessionExpired();
      else setMessage('Não foi possível reenviar a validação.');
    } finally { setBusy(false); }
  }

  return <section className="insight-panel account-card">
    <h2>Prévia de importação CSV ou Excel</h2>
    <p>Use o modelo com até 1.000 linhas e 1 MB. No Excel, use a primeira planilha, datas como texto AAAA-MM-DD e valores sem fórmulas. A filial pode ficar vazia para dados consolidados.</p>
    <button type="button" className="secondary-button" onClick={downloadTemplate}>Baixar modelo CSV</button>
    <form className="data-form" onSubmit={stage}>
      <label>Arquivo CSV ou XLSX<input type="file" name="file" accept=".csv,.xlsx,text/csv,application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" required /></label>
      <label>Versão anterior, se for correção<select name="previous" defaultValue=""><option value="">Novo arquivo</option>
        {batches.map(batch => <option key={batch.id} value={batch.id}>{batch.fileName} · versão {batch.version}</option>)}
      </select></label>
      <button className="primary-button" type="submit" disabled={busy}>{busy ? 'Validando…' : 'Validar e salvar prévia'}</button>
    </form>
    {message && <p role="status">{message}</p>}
    {batches.length > 0 && <ul>{batches.map(batch => <li key={batch.id}>
      <button className="secondary-button" type="button" onClick={() => void open(batch.id)}>{batch.fileName} · versão {batch.version}</button>
    </li>)}</ul>}
    {preview && <div><h3>{preview.fileName} · versão {preview.version}</h3>
      <p>{preview.rows.filter(row => row.status === 'valid').length} linhas válidas · {preview.rows.filter(row => row.status === 'rejected').length} rejeitadas</p>
      <ol>{preview.rows.map(row => <li key={row.rowNumber}>Linha {row.rowNumber} · {row.status === 'valid' ? 'válida' : 'rejeitada'}
        {row.errors && <span> · {(JSON.parse(row.errors) as string[]).join(' ')}</span>}
      </li>)}</ol>
      {preview.status === 'confirmed' ? <p>Importação concluída.</p>
        : ['queued', 'running'].includes(preview.status) ? <p role="status">{preview.status === 'queued' ? 'Na fila' : 'Processando'} · tentativas {preview.attempts}</p>
        : preview.rows.some(row => row.status === 'valid') && <>
        {preview.status === 'failed' && <p role="alert">{preview.failure === 'invalid_file' ? 'Formato inválido. Confira o modelo e envie um arquivo corrigido.' : preview.failure?.startsWith('value_conflict:')
          ? `Conflito de valor na linha ${preview.failure.split(':')[1]}. Revise a métrica antes de tentar novamente.`
          : preview.failure === 'permission_revoked' ? 'A permissão de quem solicitou foi revogada.' : 'O processamento falhou após as tentativas disponíveis.'}</p>}
        <p>Somente linhas válidas serão aplicadas. Valores iguais serão ignorados e conflitos exigem revisão manual.</p>
        <button className="primary-button" type="button" disabled={busy} onClick={() => void confirm()}>{preview.status === 'failed' ? 'Tentar novamente' : 'Confirmar linhas válidas'}</button>
      </>}
      {preview.status === 'failed' && preview.failure === 'invalid_file' && <p role="alert">Arquivo inválido. Confira o modelo e envie uma versão corrigida.</p>}
      {preview.status === 'failed' && !preview.rows.length && preview.failure !== 'invalid_file' && <div>
        <p role="alert">A validação falhou após o processamento.</p>
        <button type="button" className="secondary-button" disabled={busy} onClick={() => void retryValidation()}>Reenviar validação</button>
      </div>}
    </div>}
  </section>;
}

async function readWorkbookBase64(file: File): Promise<string> {
  const bytes = new Uint8Array(await file.arrayBuffer());
  let binary = '';
  for (let offset = 0; offset < bytes.length; offset += 8192)
    binary += String.fromCharCode(...bytes.subarray(offset, offset + 8192));
  return btoa(binary);
}
