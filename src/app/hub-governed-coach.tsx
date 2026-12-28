import { useEffect, useState, type FormEvent } from 'react';
import { AccessApiError, coachApply, coachRequest, coachReview, coachRuns, listDiagnosticResults, listDiagnosticPlans,
  type AccessApiConfig, type CoachRun, type DiagnosticResultDto } from '@/lib/access-api';

export function GovernedCoach({ config, id, onSessionExpired }: { config: AccessApiConfig; id: string; onSessionExpired: () => void }) {
  const { baseUrl, tenantId } = config;
  const [runs, setRuns] = useState<CoachRun[] | null>(null);
  const [sources, setSources] = useState<DiagnosticResultDto[]>([]);
  const [source, setSource] = useState('');
  const [plans, setPlans] = useState<{ id: string; title: string; status: string }[]>([]);
  const [message, setMessage] = useState('');
  const [revision, setRevision] = useState(0);
  const [blocked, setBlocked] = useState(false);
  useEffect(() => {
    let active = true;
    const c = { baseUrl, tenantId };
    void coachRuns(c).then(async data => {
      const results = await listDiagnosticResults(c, id);
      const availablePlans = await listDiagnosticPlans(c, id);
      if (active) setPlans(availablePlans.filter(p => p.status === 'active'));
      if (active) { setRuns(data.filter(x => x.diagnosticId === id)); setSources(results.filter(x => x.status === 'completed')); setBlocked(false); }
    }).catch((e: unknown) => {
      if (!active) return;
      if (e instanceof AccessApiError && e.status === 401) onSessionExpired();
      else if (e instanceof AccessApiError && e.status === 403) setBlocked(true);
      else setMessage('Não foi possível consultar o Coach.');
    });
    return () => { active = false; };
  }, [baseUrl, tenantId, id, revision, onSessionExpired]);
  async function act(operation: () => Promise<unknown>) {
    try { await operation(); setMessage('Operação registrada.'); setRevision(n => n + 1); }
    catch (e) {
      if (e instanceof AccessApiError && e.status === 401) onSessionExpired();
      else setMessage('Não foi possível concluir. Confira a autorização e os dados.');
    }
  }
  function submit(event: FormEvent<HTMLFormElement>, operation: (fields: FormData) => Promise<unknown>) {
    event.preventDefault();
    void act(() => operation(new FormData(event.currentTarget)));
  }
  return <section><h4>ICF Coach</h4>
    {blocked ? <p>Recurso exige plano com AI Coach habilitado e acesso administrativo. Consulte Plano e recursos.</p> : <>
      <p>Resumo operacional local provisório. Fontes limitadas ao resultado do diagnóstico selecionado.</p>
      {message && <p role="status">{message}</p>}
      <form className="data-form" onSubmit={e => submit(e, () => coachRequest(config, id, source))}>
        <label>Resultado de origem<select required value={source} onChange={e => setSource(e.target.value)}>
          <option value="">Selecione</option>{sources.map(s => <option key={s.id} value={s.id}>{s.ruleVersion} · {s.id}</option>)}
        </select></label><button disabled={!source}>Solicitar análise</button>
      </form>
      <button type="button" onClick={() => setRevision(n => n + 1)}>Atualizar processamento</button>
      {runs?.map(run => <article key={run.id}><h5>Análise · {run.status}</h5>
        {run.source && <p>Fonte {run.source.diagnosticRunId} · {run.source.periodStart} a {run.source.periodEnd}</p>}
        {run.result && <><p>Versão {run.result.version}</p>
          <ul>{run.result.dimensions.map(d => <li key={d.id}>{d.name} · {d.state} · {d.answered}/{d.questions} respostas · {d.missingEvidence} evidências pendentes</li>)}</ul>
          <ul>{run.result.limitations.map(l => <li key={l}>{l}</li>)}</ul></>}
        {run.drafts.map(d => <div key={d.id}><strong>{d.content?.title}</strong>
          <p>{d.kind} · A aplicação exige aprovação humana.</p>
          {d.review && <p>{d.review.decision} · {d.review.reason} · {d.review.actorId}</p>}
          {!d.decision && <form className="data-form" onSubmit={e => submit(e, f => coachReview(config, d.id, String(f.get('decision')), String(f.get('reason'))))}>
            <label>Decisão<select name="decision"><option value="approved">Aprovar</option><option value="rejected">Rejeitar</option><option value="revision">Solicitar revisão</option></select></label>
            <label>Justificativa<textarea required name="reason" maxLength={2000} /></label><button>Registrar decisão</button>
          </form>}
          {d.decision === 'approved' && !d.resourceId && <form className="data-form" onSubmit={e => submit(e, f => coachApply(config, d.id, String(f.get('start')), String(f.get('due')), String(f.get('plan') || '')))}>
            <label>Início<input type="date" name="start" required /></label><label>Prazo<input type="date" name="due" required /></label>
            {d.kind === 'task' && <label>Plano ativo<select name="plan" required><option value="">Selecione</option>{plans.map(p => <option key={p.id} value={p.id}>{p.title}</option>)}</select></label>}
            <button>Aplicar sugestão aprovada</button>
          </form>}
          {d.resourceId && <p>Registro criado · {d.resourceId}</p>}
        </div>)}
      </article>)}
    </>}
  </section>;
}
