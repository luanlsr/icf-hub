import { useEffect, useState, type FormEvent } from 'react';
import { diagnosticAssessments, type AccessApiConfig, type DiagnosticResultDto, type DiagnosticReviewDto,
  type DiagnosticAssessment, type AssessmentPublication } from '@/lib/access-api';

export function DiagnosticAssessmentPanel({config,id,results,latestReview,canWrite}:{
  config:AccessApiConfig;id:string;results:DiagnosticResultDto[];latestReview?:DiagnosticReviewDto;canWrite:boolean;
}) {
  const {baseUrl,tenantId}=config;
  const [data,setData]=useState<{assessments:DiagnosticAssessment[];publications:AssessmentPublication[]}|null>(null);
  const [run,setRun]=useState('');
  const [revision,setRevision]=useState(0);
  const [message,setMessage]=useState('');
  useEffect(()=>{
    let live=true;
    diagnosticAssessments({baseUrl,tenantId},id).then(rows=>{if(live && 'assessments' in rows)setData(rows);})
      .catch(()=>{if(live)setMessage('Não foi possível consultar as avaliações.');});
    return ()=>{live=false;};
  },[baseUrl,tenantId,id,revision]);
  async function act(e:FormEvent<HTMLFormElement>,operation:'add'|'publish') {
    e.preventDefault(); const f=new FormData(e.currentTarget);
    try {
      await diagnosticAssessments(config,id,operation,operation==='add'?{
        runId:run,dimensionId:f.get('dimension'),questionId:f.get('question') || null,kind:f.get('kind'),source:f.get('source'),detail:f.get('detail')
      }:{reviewId:latestReview?.id,reason:f.get('reason'),confirmed:f.has('confirmed')});
      setMessage('Registro salvo.'); setRevision(n=>n+1);
    } catch {setMessage('Operação recusada. Confira a revisão e os dados.');}
  }
  return <section><h4>Evidências e publicação</h4>
    <p>A avaliação registra apoio, contraprova ou a justificativa de ausência de contraprova.</p>
    {data?.assessments.map(a=><p key={a.id}>{a.dimensionId} · {a.kind} · {a.source} · {a.detail} · {a.actorId}</p>)}
    {data?.publications.map(p=><p key={p.id}>Publicação da revisão {p.reviewId} · {p.reason} · {p.actorId}</p>)}
    {canWrite && <form className="data-form" onSubmit={e=>void act(e,'add')}>
      <label>Resultado<select value={run} onChange={e=>setRun(e.target.value)} required><option value="">Selecione</option>
        {results.map(r=><option key={r.id} value={r.id}>{r.ruleVersion} · {r.id}</option>)}</select></label>
      <label>Dimensão<select name="dimension" key={run} required><option value="">Selecione</option>
        {results.find(r=>r.id===run)?.dimensions.map(d=><option key={d.id} value={d.id}>{d.name}</option>)}</select></label>
      <label>ID da pergunta versionada, se aplicável<input name="question" pattern="[0-9a-fA-F-]{36}" /></label>
      <label>Tipo<select name="kind"><option value="support">Evidência de apoio</option><option value="counter">Contraprova</option>
        <option value="no-counter">Ausência justificada de contraprova</option></select></label>
      <label>Fonte<input name="source" required maxLength={500} /></label>
      <label>Justificativa<textarea name="detail" required maxLength={2000} /></label><button>Registrar avaliação</button>
    </form>}
    {canWrite && latestReview?.decision==='approved' && <form className="data-form" onSubmit={e=>void act(e,'publish')}>
      <label>Motivo da publicação<textarea name="reason" required maxLength={2000} /></label>
      <label><input type="checkbox" name="confirmed" required />Confirmo a publicação da revisão aprovada</label>
      <button>Publicar revisão</button></form>}
    {message && <p role="status">{message}</p>}
  </section>;
}
