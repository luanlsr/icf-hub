import { useState, type FormEvent } from 'react';

export type DiagnosticEvidence = {
  id: string;
  context: string;
  source: string;
  period: string;
  responsible: string;
  recordedAt: string;
};
export type EvidenceDraft = Omit<DiagnosticEvidence, 'id' | 'recordedAt'>;

const timestamp = new Intl.DateTimeFormat('pt-BR', {
  dateStyle: 'short', timeStyle: 'short', timeZone: 'America/Cuiaba',
});

export function DiagnosticEvidenceHistory({ evidence }: { evidence: DiagnosticEvidence[] }) {
  return <ol className="evidence-history diagnostic-history">
    {evidence.map((item,index)=><li key={item.id}>
      <strong>{index===0?'Registro atual':'Registro anterior'}</strong>
      <p>{item.context}</p>
      <dl>
        <div><dt>Fonte</dt><dd>{item.source}</dd></div>
        <div><dt>Período</dt><dd>{item.period.split('-').reverse().join('/')}</dd></div>
        <div><dt>Responsável informado</dt><dd>{item.responsible}</dd></div>
      </dl>
      <small>Registrado na sessão · <time dateTime={item.recordedAt}>{timestamp.format(new Date(item.recordedAt))}</time> · Cuiabá</small>
    </li>)}
  </ol>;
}

export function DiagnosticEvidenceEditor({ evidence, onSave }: {
  evidence: DiagnosticEvidence[];
  onSave: (draft: EvidenceDraft) => void;
}) {
  const [feedback,setFeedback] = useState('');
  const latest = evidence[0];
  function save(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const form = event.currentTarget;
    const data = new FormData(form);
    const draft: EvidenceDraft = {
      context: String(data.get('context')??'').trim(),
      source: String(data.get('source')??'').trim(),
      period: String(data.get('period')??''),
      responsible: String(data.get('responsible')??'').trim(),
    };
    if (!draft.context || !draft.source || !draft.period || !draft.responsible) {
      setFeedback('Preencha contexto, fonte, período e responsável para salvar a evidência.');
      form.querySelector<HTMLTextAreaElement>('textarea')?.focus();
      return;
    }
    if (latest && Object.entries(draft).every(([key,value])=>latest[key as keyof EvidenceDraft]===value)) {
      setFeedback('Este contexto já está salvo.');
      return;
    }
    onSave(draft);
    setFeedback('Contexto salvo nesta sessão.');
  }
  return <details className="goal-details diagnostic-evidence">
    <summary>Contexto e evidências ({evidence.length})</summary>
    <form key={latest?.id??'new'} className="data-form goal-form" aria-label="Registrar contexto do diagnóstico" onSubmit={save}>
      <p className="helper">Para adicionar uma evidência, preencha todos os campos.</p>
      <label>Contexto da resposta<textarea name="context" rows={3} maxLength={2000} defaultValue={latest?.context} required/></label>
      <label>Fonte da informação<input name="source" maxLength={200} defaultValue={latest?.source} placeholder="Ex.: planilha comercial de demonstração" required/></label>
      <div className="goal-fields">
        <label>Período de referência<input name="period" type="month" defaultValue={latest?.period} required/></label>
        <label>Responsável pela informação<input name="responsible" maxLength={100} defaultValue={latest?.responsible} required/></label>
      </div>
      <button type="submit" className="secondary-button">Salvar contexto</button>
    </form>
    <p className="goal-feedback" role="status">{feedback}</p>
    <DiagnosticEvidenceHistory evidence={evidence}/>
  </details>;
}
