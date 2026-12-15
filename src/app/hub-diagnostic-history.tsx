import { useState, type FormEvent } from 'react';
import { DiagnosticEvidenceHistory, type DiagnosticEvidence } from './hub-diagnostic-evidence';
import type { BusinessUnit } from './hub-company-setup';
import { DiagnosticReviewPanel, type DiagnosticReview, type ReviewState } from './hub-diagnostic-review';
import { DiagnosticResults, type DiagnosticRun } from './hub-diagnostic-results';

export type DiagnosticSnapshot = {
  id: string;
  companyId: string;
  companyName: string;
  sequence: number;
  period: string;
  savedAt: string;
  scopeId?:string;
  scopeName?:string;
  questionnaireVersion?:string;
  runs?:DiagnosticRun[];
  reviews?:DiagnosticReview[];
  responses: { dimension: string; prompt: string; answer: string; evidence: DiagnosticEvidence[] }[];
};
const date = new Intl.DateTimeFormat('pt-BR', {
  dateStyle: 'short', timeStyle: 'short', timeZone: 'America/Cuiaba',
});
function label(snapshot: DiagnosticSnapshot) {
  return `Versão ${snapshot.sequence} · ${snapshot.period.split('-').reverse().join('/')}`;
}

export function SaveDiagnosticVersion({ onSave, units }: {
  onSave: (period:string,unitId:string,simulateFailure:boolean)=>string;
  units:BusinessUnit[];
}) {
  const [feedback,setFeedback] = useState('');
  function save(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const fields = new FormData(event.currentTarget);
    const period = String(fields.get('period')??'');
    if (!period) return;
    setFeedback(onSave(period,String(fields.get('unitId')??'all'),fields.get('failure')==='on'));
  }
  return <form className="data-form goal-form diagnostic-save-version" aria-label="Salvar versão do diagnóstico" onSubmit={save}>
    <label>Mês de referência<input type="month" name="period" required/></label>
    <label>Escopo deste ciclo<select name="unitId"><option value="all">Todas as unidades</option>{units.map(unit=><option key={unit.id} value={unit.id}>{unit.name}</option>)}</select></label>
    <label className="diagnostic-demo-toggle"><input type="checkbox" name="failure"/>Simular falha no processamento</label>
    <button type="submit" className="primary-button">Salvar versão do diagnóstico</button>
    <p className="goal-feedback" role="status">{feedback}</p>
  </form>;
}

export function DiagnosticHistory({ snapshots, onOpenReport, onReview, onRetry }: {
  snapshots: DiagnosticSnapshot[];
  onOpenReport: (id: string, button: HTMLElement) => void;
  onReview?: (id:string,state:ReviewState,message:string)=>void;
  onRetry:(id:string)=>void;
}) {
  const [selectedId,setSelectedId] = useState(snapshots[0]?.id??'');
  const [baseId,setBaseId] = useState(snapshots[1]?.id??'');
  const selected = snapshots.find(snapshot=>snapshot.id===selectedId);
  const baseline = snapshots.find(snapshot=>snapshot.id===baseId);
  const comparable = baseline && selected && baseline.id!==selected.id;

  return <div className="hub-dashboard">
    <section className="insight-panel">
      <header className="insight-heading">
        <div><h2>Ciclos de diagnóstico</h2><p>{snapshots.length} versões guardadas nesta sessão</p></div>
      </header>
      {snapshots.length===0
        ? <p className="helper">Conclua o questionário e salve uma versão para consultar o histórico.</p>
        : <div className="goal-fields data-form goal-form">
          <label>Versão para consultar<select value={selectedId} onChange={event=>{
            setSelectedId(event.target.value);
            if (baseId===event.target.value) setBaseId('');
          }}>
            {snapshots.map(snapshot=><option key={snapshot.id} value={snapshot.id}>{snapshot.companyName} · {label(snapshot)}</option>)}
          </select></label>
          <label>Comparar com<select value={baseId} onChange={event=>setBaseId(event.target.value)}>
            <option value="">Sem comparação</option>
            {snapshots.filter(snapshot=>snapshot.id!==selectedId).map(snapshot=><option key={snapshot.id} value={snapshot.id}>{label(snapshot)}</option>)}
          </select></label>
        </div>}
    </section>
    {selected&&<section className="insight-panel">
      <header className="insight-heading">
        <div><h2>{selected.companyName} · {label(selected)}</h2>
          <p>Salva em <time dateTime={selected.savedAt}>{date.format(new Date(selected.savedAt))}</time> · Cuiabá</p>
          <p>{selected.questionnaireVersion??'Questionário de exemplo v1'} · {selected.scopeName??'Todas as unidades'}</p>
        </div>
        <button type="button" className="secondary-button" disabled={Boolean(selected.runs?.[0]&&selected.runs[0].state!=='ready')}
          onClick={event=>onOpenReport(selected.id,event.currentTarget)}>Abrir relatório desta versão</button>
      </header>
      <DiagnosticResults snapshot={selected}/>
      {selected.runs?.[0]?.state==='error'&&<button type="button" className="secondary-button" onClick={()=>onRetry(selected.id)}>Reprocessar diagnóstico</button>}
      {(selected.runs?.length??0)>0&&<details className="goal-details">
        <summary>Processamento ({selected.runs?.length} tentativas)</summary>
        <ol className="evidence-history">{selected.runs?.map(run=><li key={run.id}>
          <strong>{run.state==='ready'?'Concluído':run.state==='error'?'Falha simulada':'Processando'}</strong>
          <p>Início {date.format(new Date(run.startedAt))}{run.endedAt&&` · fim ${date.format(new Date(run.endedAt))}`} · Cuiabá</p>
        </li>)}</ol>
      </details>}
      <DiagnosticReviewPanel key={selected.id} reviews={selected.reviews??[]}
        onReview={onReview&&(!selected.runs?.[0]||selected.runs[0].state==='ready')?(state,message)=>onReview(selected.id,state,message):undefined}/>
      {comparable&&<p className="helper">Comparação com {label(baseline)}</p>}
      <div className="diagnostic-cycle-responses">
        {selected.responses.map(response=>{
          const before = comparable ? baseline.responses.find(item=>item.dimension===response.dimension) : undefined;
          const sameAnswer = before?.answer===response.answer;
          const sameEvidence = JSON.stringify(before?.evidence)===JSON.stringify(response.evidence);
          return <section key={response.dimension}>
            <h3>{response.dimension}</h3><p>{response.prompt}</p>
            {comparable&&<p className="pill">{!before?'Sem registro no ciclo comparado':!sameAnswer?'Resposta alterada':!sameEvidence?'Contexto alterado':'Sem alteração'}</p>}
            <div className={comparable?'insight-grid':'diagnostic-cycle-current'}>
              {comparable&&<CycleResponse title={label(baseline)} answer={before?.answer??'Sem resposta'} evidence={before?.evidence??[]}/>}
              <CycleResponse title={label(selected)} answer={response.answer} evidence={response.evidence}/>
            </div>
          </section>;
        })}
      </div>
    </section>}
  </div>;
}

function CycleResponse({ title, answer, evidence }: { title: string; answer: string; evidence: DiagnosticEvidence[] }) {
  return <div className="cycle-response">
    <h4>{title}</h4><p>{answer}</p>
    {evidence.length>0 ? <details className="goal-details">
      <summary>Contexto e evidências ({evidence.length})</summary>
      <DiagnosticEvidenceHistory evidence={evidence}/>
    </details> : <p className="helper">Sem evidência neste ciclo.</p>}
  </div>;
}
