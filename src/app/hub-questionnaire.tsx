import { useEffect, useRef } from 'react';
import { ArrowLeft, CheckCircle2, ChevronRight } from 'lucide-react';
import { SaveDiagnosticVersion } from './hub-diagnostic-history';
import type { BusinessUnit } from './hub-company-setup';
import {
  DiagnosticEvidenceEditor, DiagnosticEvidenceHistory,
  type DiagnosticEvidence, type EvidenceDraft,
} from './hub-diagnostic-evidence';

export type DiagnosticQuestion = { dimension: string; prompt: string; options: string[] };
export const diagnosticQuestionnaireVersion = 'Questionário de exemplo v2';

export function Questionnaire({ questions, questionIndex, answers, evidence, units, onAnswer, onBack, onNext, onReview, onEvidence, onSaveVersion }: {
  questions: DiagnosticQuestion[];
  questionIndex: number;
  answers: Record<number,string>;
  evidence: Record<number,DiagnosticEvidence[]>;
  onAnswer: (answer: string) => void;
  onBack: () => void;
  onNext: () => void;
  onReview: () => void;
  onEvidence: (draft: EvidenceDraft) => void;
  onSaveVersion: (period:string,unitId:string,simulateFailure:boolean)=>string;
  units:BusinessUnit[];
}) {
  const title = useRef<HTMLHeadingElement>(null);
  useEffect(()=>{title.current?.focus();},[questionIndex]);
  if (questionIndex>=questions.length) {
    return <section className="diagnostic-result">
      <div className="result-orbit"><CheckCircle2 size={26} aria-hidden="true"/></div>
      <div>
        <span className="eyebrow">{diagnosticQuestionnaireVersion}</span>
        <h2 ref={title} tabIndex={-1}>Respostas e contexto registrados</h2>
        <p>Revise as informações desta sessão. O conteúdo metodológico e o cálculo oficial aguardam aprovação.</p>
      </div>
      <div className="diagnostic-review">
        {questions.map((question,index)=><section key={question.dimension}>
          <h3>{question.dimension}</h3>
          <p>{answers[index]??'Não respondida'}</p>
          {evidence[index]?.length
            ? <DiagnosticEvidenceHistory evidence={evidence[index]}/>
            : <p className="helper">Sem evidência registrada.</p>}
        </section>)}
      </div>
      <SaveDiagnosticVersion onSave={onSaveVersion} units={units}/>
      <button type="button" className="secondary-button" onClick={onReview}>Revisar respostas</button>
    </section>;
  }
  const question = questions[questionIndex];
  const progress = ((questionIndex+1)/questions.length)*100;
  return <div className="diagnostic-shell">
    <aside className="diagnostic-rail">
      <span className="eyebrow">Etapa {questionIndex+1} de {questions.length}</span>
      <div className="diagnostic-progress" aria-hidden="true" style={{'--progress-width':`${progress}%`} as React.CSSProperties}>
        <span style={{height:`${progress}%`}}/>
      </div>
      <div className="diagnostic-steps">
        {questions.map((item,index)=><div key={item.dimension}
          className={`diagnostic-step ${index===questionIndex?'active':''} ${index<questionIndex?'done':''}`}>
          <i>{index<questionIndex?<CheckCircle2 size={13} aria-hidden="true"/>:index+1}</i><span>{item.dimension}</span>
        </div>)}
      </div>
      <small>Questionário demonstrativo. Contexto e fontes acompanham cada resposta.</small>
    </aside>
    <section className="diagnostic-question">
      <div className="questionnaire-head">
        <div><span className="eyebrow">{diagnosticQuestionnaireVersion}</span><h2 ref={title} tabIndex={-1}>{question.dimension}</h2></div>
        <strong>{questionIndex+1}/{questions.length}</strong>
      </div>
      {!answers[questionIndex]&&<p className="helper" role="status">Escolha uma resposta para continuar.</p>}
      <p className="question-prompt">{question.prompt}</p>
      <div className="answer-options" role="group" aria-label="Resposta à pergunta">
        {question.options.map((option,index)=><button type="button" key={option}
          className={answers[questionIndex]===option?'answer-option selected':'answer-option'}
          aria-pressed={answers[questionIndex]===option} onClick={()=>onAnswer(option)}>
          <span className="answer-index">{answers[questionIndex]===option?<CheckCircle2 size={18} aria-hidden="true"/>:String.fromCharCode(65+index)}</span>
          <span>{option}</span><ChevronRight size={16} aria-hidden="true"/>
        </button>)}
      </div>
      <DiagnosticEvidenceEditor key={questionIndex} evidence={evidence[questionIndex]??[]} onSave={onEvidence}/>
      <div className="questionnaire-actions">
        {questionIndex>0&&<button type="button" className="secondary-button" onClick={onBack}><ArrowLeft size={16} aria-hidden="true"/>Voltar</button>}
        <button type="button" className="primary-button" disabled={!answers[questionIndex]} onClick={onNext}>
          {questionIndex===questions.length-1?'Concluir diagnóstico':'Continuar'}<ChevronRight size={16} aria-hidden="true"/>
        </button>
      </div>
    </section>
  </div>;
}
