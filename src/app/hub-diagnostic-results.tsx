import { dimensions } from '@/lib/mock';
import type { DiagnosticSnapshot } from './hub-diagnostic-history';

export type DiagnosticRun = {
  id:string;
  state:'processing'|'ready'|'error';
  startedAt:string;
  endedAt?:string;
  simulateFailure:boolean;
};

export function DiagnosticResults({ snapshot, dimension }: { snapshot:DiagnosticSnapshot; dimension?:string }) {
  const run = snapshot.runs?.[0];
  if (run?.state==='processing') return <div className="diagnostic-processing" role="status">
    <p>Organizando respostas e evidências da versão {snapshot.sequence}…</p>
    <progress aria-label="Processamento demonstrativo do diagnóstico"/>
  </div>;
  if (run?.state==='error') return <p className="data-field-error" role="status">O processamento demonstrativo falhou. As respostas desta versão foram preservadas. Reprocesse no Histórico.</p>;
  const visible = dimensions.filter(item=>!dimension||item.name===dimension);
  return <section className="diagnostic-results">
    <h3>{dimension?'Contexto do último ciclo':'Resultado por dimensão'}</h3>
    <p className="helper">Versão {snapshot.sequence} · {snapshot.period.split('-').reverse().join('/')} · {snapshot.scopeName??'Todas as unidades'}</p>
    <p className="helper">Registro de contexto. Cálculo de maturidade oficial aguardando metodologia aprovada.</p>
    <ul>{visible.map(item=>{
      const response = snapshot.responses.find(answer=>answer.dimension===item.name);
      return <li key={item.id}>
        <strong>{item.name}</strong>
        <span>{!response?'Sem resposta neste ciclo':response.evidence.length?'Resposta e contexto registrados':'Contexto a complementar'}</span>
        <small>{!response?'Responda a dimensão em um novo ciclo.':response.evidence.length
          ? `${response.evidence.length} registros de evidência disponíveis.`
          : 'Adicione fonte, período e responsável na revisão das respostas.'}</small>
      </li>;
    })}</ul>
  </section>;
}
