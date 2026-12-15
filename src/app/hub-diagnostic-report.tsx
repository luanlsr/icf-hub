import { Printer } from 'lucide-react';
import { DiagnosticEvidenceHistory } from './hub-diagnostic-evidence';
import type { DiagnosticSnapshot } from './hub-diagnostic-history';
import type { Navigate } from './hub-navigation';
import './hub-report.css';
import {DiagnosticReviewPanel} from './hub-diagnostic-review';
import {DiagnosticResults} from './hub-diagnostic-results';

const timestamp = new Intl.DateTimeFormat('pt-BR', {
  dateStyle: 'short', timeStyle: 'short', timeZone: 'America/Cuiaba',
});

export function DiagnosticReport({ snapshots, selectedId, onSelect, onNavigate }: {
  snapshots: DiagnosticSnapshot[];
  selectedId: string | null;
  onSelect: (id: string) => void;
  onNavigate: Navigate;
}) {
  const selected = snapshots.find(snapshot=>snapshot.id===selectedId)??snapshots[0];
  if (!selected) {
    return <section className="insight-panel">
      <h2>Nenhuma versão disponível</h2>
      <p className="helper">Conclua o questionário e salve uma versão para preparar seu relatório.</p>
      <button type="button" className="primary-button" onClick={event=>onNavigate('diagnostic',event.currentTarget)}>Abrir diagnóstico</button>
    </section>;
  }
  if(selected.runs?.[0]&&selected.runs[0].state!=='ready') return <section className="insight-panel">
    <h2>{selected.runs[0].state==='processing'?'Diagnóstico em processamento':'Processamento a recuperar'}</h2>
    <p className="helper">Acompanhe a versão {selected.sequence} no Histórico antes de abrir o relatório.</p>
    <button type="button" className="secondary-button" onClick={event=>onNavigate('history',event.currentTarget)}>Abrir Histórico</button>
  </section>;
  const evidenceCount = selected.responses.reduce((count,response)=>count+response.evidence.length,0);
  return <div className="hub-dashboard report-page">
    <section className="insight-panel report-controls">
      <div className="insight-heading">
        <label className="data-form">Versão do relatório
          <select value={selected.id} onChange={event=>onSelect(event.target.value)}>
            {snapshots.map(snapshot=><option key={snapshot.id} value={snapshot.id}>
              {snapshot.companyName} · versão {snapshot.sequence} · {snapshot.period.split('-').reverse().join('/')}
            </option>)}
          </select>
        </label>
        <button type="button" className="primary-button" onClick={()=>window.print()}><Printer size={17} aria-hidden="true"/>Imprimir / Salvar PDF</button>
      </div>
      <p className="helper">Na janela de impressão, escolha “Salvar como PDF” para guardar uma cópia.</p>
    </section>
    <article className="report-document" aria-label="Relatório do diagnóstico">
      <header className="diagnostic-report-heading">
        <img src="/icons/ilimit.svg" width="50" height="51" alt="iLimit"/>
        <div><span>ICF Hub</span><h2>Relatório de diagnóstico</h2><p>{selected.companyName}</p></div>
      </header>
      <dl className="report-identification">
        <div><dt>Versão</dt><dd>{selected.sequence}</dd></div>
        <div><dt>Período de referência</dt><dd>{selected.period.split('-').reverse().join('/')}</dd></div>
        <div><dt>Registro salvo</dt><dd><time dateTime={selected.savedAt}>{timestamp.format(new Date(selected.savedAt))}</time> · Cuiabá</dd></div>
        <div><dt>Escopo</dt><dd>{selected.scopeName??'Todas as unidades'}</dd></div>
        <div><dt>Questionário</dt><dd>{selected.questionnaireVersion??'Questionário de exemplo v1'}</dd></div>
      </dl>
      <section className="report-scope">
        <h3>Escopo do registro</h3>
        <p>{selected.responses.length} respostas · {evidenceCount} registros de evidência</p>
        <p>Questionário de demonstração. Conteúdo metodológico, pesos e cálculo oficial aguardam aprovação.</p>
      </section>
      <DiagnosticReviewPanel reviews={selected.reviews??[]}/>
      <DiagnosticResults snapshot={selected}/>
      {selected.responses.map(response=><section className="report-response" key={response.dimension}>
        <h3>{response.dimension}</h3>
        <p>{response.prompt}</p>
        <p className="report-answer"><strong>Resposta</strong><br/>{response.answer}</p>
        <h4>Fontes e evidências</h4>
        {response.evidence.length
          ? <DiagnosticEvidenceHistory evidence={response.evidence}/>
          : <p>Sem evidência registrada para esta resposta.</p>}
      </section>)}
      <footer className="diagnostic-report-footer">ICF Hub · iLimit · versão {selected.sequence} · dados fictícios da sessão</footer>
    </article>
  </div>;
}
