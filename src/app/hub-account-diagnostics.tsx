import { useEffect, useState, type FormEvent } from 'react';
import { DiagnosticAssessmentPanel } from './hub-diagnostic-assessments';
import { DiagnosticPlans } from './hub-diagnostic-plans';
import { ConsultativeUpdates } from './hub-consultative-updates';
import { ActionInbox } from './hub-plan-execution';
import { GovernedCoach } from './hub-governed-coach';
import {
  AccessApiError, addDiagnosticEvidence, answerDiagnostic, completeDiagnostic, createDiagnostic, getDiagnostic, listDiagnostics, listDiagnosticTemplates,
  listDiagnosticResults, requestDiagnosticResult, type DiagnosticResultDto,
  listDiagnosticReviews, createDiagnosticReview, type DiagnosticReviewDto,
  getDiagnosticPriority, selectDiagnosticPriority, type DiagnosticPriorityDto,
  getDiagnosticGuidance, createGuidanceFollowup, type DiagnosticGuidanceDto,
  listDiagnosticGoals, createDiagnosticGoal, type DiagnosticGoalDto,
  type AccessApiConfig, type AccessUnitDto, type DiagnosticDetailDto, type DiagnosticSummaryDto, type DiagnosticTemplateDto,
} from '@/lib/access-api';

export function AccountDiagnostics({ config, units, canWrite, onSessionExpired }: {
  config: AccessApiConfig; units: AccessUnitDto[]; canWrite: boolean; onSessionExpired: () => void;
}) {
  const [templates, setTemplates] = useState<DiagnosticTemplateDto[] | null>(null);
  const [items, setItems] = useState<DiagnosticSummaryDto[]>([]);
  const [detail, setDetail] = useState<DiagnosticDetailDto | null>(null);
  const [index, setIndex] = useState(0);
  const [dimensionId, setDimensionId] = useState<string | null>(null);
  const [review, setReview] = useState(false);
  const [text, setText] = useState('');
  const [editingEvidenceId, setEditingEvidenceId] = useState<string | null>(null);
  const [message, setMessage] = useState('');
  const [busy, setBusy] = useState(false);
  const [revision, setRevision] = useState(0);
  const { baseUrl, tenantId } = config;

  useEffect(() => {
    const id = new URLSearchParams(window.location.search).get('diagnostic');
    if (!id || !/^[0-9a-f-]{36}$/i.test(id)) return;
    let active = true;
    void getDiagnostic({ baseUrl, tenantId }, id).then(result => {
      if (active) { setDetail(result); setIndex(0); setDimensionId(result.dimensions[0]?.id ?? null); }
    }).catch(() => { if (active) setMessage('Diagnóstico indisponível.'); });
    return () => { active = false; };
  }, [baseUrl, tenantId]);

  useEffect(() => {
    let cancelled = false;
    Promise.all([listDiagnosticTemplates({ baseUrl, tenantId }), listDiagnostics({ baseUrl, tenantId })])
      .then(([catalog, diagnostics]) => { if (!cancelled) { setTemplates(catalog); setItems(diagnostics); } })
      .catch(error => {
        if (cancelled) return;
        if (error instanceof AccessApiError && error.status === 401) onSessionExpired();
        else setMessage('Não foi possível carregar os diagnósticos.');
      });
    return () => { cancelled = true; };
  }, [baseUrl, tenantId, onSessionExpired, revision]);

  async function run(action: () => Promise<DiagnosticDetailDto>) {
    setBusy(true);
    setMessage('');
    try {
      const result = await action();
      setDetail(result);
      setRevision(value => value + 1);
      return result;
    } catch (error) {
      if (error instanceof AccessApiError && error.status === 401) onSessionExpired();
      else if (error instanceof AccessApiError && error.status === 403) setMessage('Acesso ou limite do plano impede esta operação. Consulte Plano e recursos.');
      else if (error instanceof AccessApiError && error.status === 422) setMessage('Existem respostas ou evidências obrigatórias pendentes.');
      else setMessage('Não foi possível salvar ou consultar o diagnóstico.');
      return null;
    } finally { setBusy(false); }
  }

  async function create(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const fields = new FormData(event.currentTarget);
    const start = String(fields.get('start'));
    const end = String(fields.get('end'));
    if (end < start) { setMessage('O fim do período deve ser posterior ao início.'); return; }
    const result = await run(() => createDiagnostic(config, { templateId: String(fields.get('template')),
      unitId: String(fields.get('unit')) || null, periodStart: start, periodEnd: end }));
    if (result) { setEditingEvidenceId(null); setReview(false); setIndex(0); setDimensionId(result.template.questions[0]?.dimensionId ?? result.dimensions[0]?.id ?? null); setText(''); }
  }

  async function open(id: string) {
    const result = await run(() => getDiagnostic(config, id));
    if (result) {
      setEditingEvidenceId(null);
      setReview(false);
      const next = result.status === 'draft' ? result.template.questions.findIndex(item => item.id === result.progress.nextQuestionId) : 0;
      const position = Math.max(0, next);
      setIndex(position);
      setDimensionId(result.template.questions[position]?.dimensionId ?? result.dimensions[0]?.id ?? null);
      setText(result.answers.find(item => item.questionId === result.template.questions[position]?.id)?.response ?? '');
    }
  }

  const question = detail?.template.questions[index];
  const answer = detail?.answers.find(item => item.questionId === question?.id);
  const editingEvidence = detail?.evidence.find(item => item.id === editingEvidenceId);
  async function save(optionId: string | null) {
    if (!detail || !question) return;
    const result = await run(() => answerDiagnostic(config, detail.id, question.id, { optionId, response: optionId ? null : text.trim() }));
    if (result) setMessage('Resposta salva.');
  }
  function move(next: number) {
    setEditingEvidenceId(null);
    setIndex(next);
    setDimensionId(detail?.template.questions[next]?.dimensionId ?? dimensionId);
    setText(detail?.answers.find(item => item.questionId === detail.template.questions[next]?.id)?.response ?? '');
  }
  function selectDimension(id: string) {
    if (!detail) return;
    const positions = detail.template.questions.map((item, position) => ({ item, position })).filter(entry => entry.item.dimensionId === id);
    const next = positions.find(entry => !detail.answers.some(answer => answer.questionId === entry.item.id)) ?? positions[0];
    setDimensionId(id);
    setEditingEvidenceId(null);
    if (next) move(next.position);
    else { setIndex(-1); setText(''); }
    setReview(false);
  }
  const positions = detail?.template.questions.map((item, position) => ({ item, position }))
    .filter(entry => entry.item.dimensionId === dimensionId).map(entry => entry.position) ?? [];
  const localIndex = positions.indexOf(index);

  async function saveEvidence(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    if (!detail || !question) return;
    const form = event.currentTarget;
    const fields = new FormData(form);
    const start = String(fields.get('start') || '');
    const end = String(fields.get('end') || '');
    if (Boolean(start) !== Boolean(end) || (start && end < start)) { setMessage('Informe início e fim de um período válido.'); return; }
    const result = await run(() => addDiagnosticEvidence(config, detail.id, question.id, {
      description: String(fields.get('description')).trim(), source: String(fields.get('source') || '').trim() || null,
      periodStart: start || null, periodEnd: end || null, previousEvidenceId: editingEvidenceId,
    }));
    if (result) { form.reset(); setEditingEvidenceId(null); setMessage('Evidência registrada.'); }
  }

  return <section className="insight-panel account-card">
    <h2>Diagnósticos</h2>
    <ActionInbox config={config} diagnosticId={detail?.id} onSessionExpired={onSessionExpired} />
    {message && <p role="status">{message}</p>}
    {templates === null && <p>Carregando catálogo…</p>}
    {templates?.length === 0 && <p>Nenhum questionário publicado disponível. A metodologia oficial aguarda cadastro e aprovação.</p>}
    {canWrite && !!templates?.length && <form className="data-form" onSubmit={event => void create(event)}>
      <label>Questionário<select name="template">{templates.map(item => <option key={item.id} value={item.id}>{item.name} · v{item.version}</option>)}</select></label>
      <label>Escopo<select name="unit"><option value="">Empresa consolidada</option>{units.map(unit => <option key={unit.id} value={unit.id}>{unit.name}</option>)}</select></label>
      <label>Início<input name="start" type="date" required /></label>
      <label>Fim<input name="end" type="date" required /></label>
      <button className="primary-button" disabled={busy}>Iniciar diagnóstico</button>
    </form>}
    {!!items.length && <ul>{items.map(item => <li key={item.id}>
      <button type="button" className="secondary-button" disabled={busy} onClick={() => void open(item.id)}>
        {item.periodStart} a {item.periodEnd} · {item.status === 'draft' ? 'Rascunho' : 'Concluído'} · {item.unitId ? units.find(unit => unit.id === item.unitId)?.name ?? 'Filial' : 'Consolidado'}
      </button>
    </li>)}</ul>}
    {detail && <div>
      <h3>{detail.template.name} · v{detail.template.version}</h3>
      <DiagnosticPriority config={config} detail={detail} canWrite={canWrite} onSessionExpired={onSessionExpired}
        onOpen={questionId => {
          const position = detail.template.questions.findIndex(item => item.id === questionId);
          if (position >= 0) { move(position); setReview(false); }
        }} />
      <p>{detail.progress.answered} de {detail.progress.total} respostas salvas</p>
      <progress aria-label="Progresso do questionário" value={detail.progress.answered} max={Math.max(1, detail.progress.total)} />
      <nav aria-label="Dimensões do diagnóstico">
        <h4>Dimensões</h4>
        <ul>{detail.dimensions.map(dimension => <li key={dimension.id}>
          <button type="button" className={dimensionId === dimension.id && !review ? 'primary-button' : 'secondary-button'}
            aria-pressed={dimensionId === dimension.id && !review} onClick={() => selectDimension(dimension.id)}>
            {dimension.name} · {dimension.answered}/{dimension.questions}
          </button>
          <small>{dimension.status === 'no_questions' ? 'Sem perguntas no modelo' : dimension.status === 'pending' ? 'Pendente' : dimension.status === 'in_progress' ? 'Em andamento' : 'Respondida'}
            {dimension.missingEvidence > 0 ? ' · ' + dimension.missingEvidence + ' evidências pendentes' : ''}</small>
        </li>)}</ul>
      </nav>
      {!review && index < 0 && <p>Esta dimensão ainda não possui perguntas no modelo publicado. Consulte outra dimensão ou solicite uma nova versão do modelo.</p>}
      {review ? <div>
        <h4>Revisão do questionário</h4>
        <ol>{detail.template.questions.map((item, position) => {
          const saved = detail.answers.find(entry => entry.questionId === item.id);
          const value = item.options.find(option => option.id === saved?.optionId)?.text ?? saved?.response;
          return <li key={item.id}><strong>{item.dimension} · {item.prompt}</strong>
            <p>{value ?? 'Resposta pendente'}</p>
            {item.evidenceRequired && <p>{detail.evidenceQuestionIds.includes(item.id) ? 'Evidência registrada' : 'Evidência pendente'}</p>}
            <button type="button" className="secondary-button" onClick={() => { move(position); setReview(false); }}>Consultar pergunta</button>
          </li>;
        })}</ol>
        <button type="button" className="secondary-button" onClick={() => setReview(false)}>Voltar ao questionário</button>
        {canWrite && detail.status === 'draft' && <button type="button" className="primary-button"
          disabled={busy || detail.progress.answered !== detail.progress.total || detail.template.questions.some(item =>
            item.evidenceRequired && !detail.evidenceQuestionIds.includes(item.id))}
          onClick={() => void run(() => completeDiagnostic(config, detail.id)).then(result => { if (result) { setReview(false); setMessage('Questionário concluído.'); } })}>Confirmar conclusão</button>}
      </div> : question && <>
        <h4>{index + 1}. {question.dimension}</h4><p>{question.prompt}</p>
        {question.evidenceRequired && <p>Esta pergunta exige evidência para conclusão.</p>}
        {question.options.length ? question.options.map(option => <button key={option.id} type="button"
          className={answer?.optionId === option.id ? 'primary-button' : 'secondary-button'} disabled={busy || !canWrite || detail.status !== 'draft'}
          onClick={() => void save(option.id)}>{option.text}</button>)
          : <><label>Resposta<textarea value={text} maxLength={2000} disabled={!canWrite || detail.status !== 'draft'} onChange={event => setText(event.target.value)} /></label>
            {canWrite && detail.status === 'draft' && <button type="button" disabled={busy || !text.trim()} onClick={() => void save(null)}>Salvar resposta</button>}</>}
        <div>
          <h5>Evidências da pergunta</h5>
          {detail.evidence.filter(item => item.questionId === question.id).map(item => <article key={item.id}>
            <p>{item.description}</p>
            {!item.isCurrentAnswer && <p>Evidência de uma resposta anterior.</p>}
            {item.isSuperseded && <p>Substituída por uma revisão posterior.</p>}
            {item.previousEvidenceId && <small>Revisão de {item.previousEvidenceId}</small>}
            <small>{item.source ?? 'Fonte não informada'} · {item.periodStart ? item.periodStart + ' a ' + item.periodEnd : 'Sem período'} · responsável {item.submittedByUserId} · {item.createdAt.slice(0, 10)}</small>
            {canWrite && detail.status === 'draft' && !item.isSuperseded && <button type="button" className="secondary-button"
              onClick={() => setEditingEvidenceId(item.id)}>Corrigir evidência</button>}
          </article>)}
          {canWrite && detail.status === 'draft' && answer && <form key={question.id + ':' + editingEvidenceId} className="data-form" onSubmit={event => void saveEvidence(event)}>
            <label>Descrição da evidência<textarea name="description" required maxLength={2000} defaultValue={editingEvidence?.description ?? ''} /></label>
            <label>Fonte<input name="source" maxLength={160} defaultValue={editingEvidence?.source ?? ''} /></label>
            <label>Início do período, se aplicável<input name="start" type="date" defaultValue={editingEvidence?.periodStart ?? ''} /></label>
            <label>Fim do período, se aplicável<input name="end" type="date" defaultValue={editingEvidence?.periodEnd ?? ''} /></label>
            <button type="submit" className="secondary-button" disabled={busy}>Registrar evidência</button>
            {editingEvidenceId && <button type="button" onClick={() => setEditingEvidenceId(null)}>Cancelar correção</button>}
          </form>}
        </div>
        <div className="account-actions">
          <button type="button" className="secondary-button" disabled={localIndex <= 0} onClick={() => move(positions[localIndex - 1])}>Voltar</button>
          <button type="button" className="secondary-button" disabled={localIndex < 0 || localIndex >= positions.length - 1 || !answer} onClick={() => move(positions[localIndex + 1])}>Avançar</button>
        </div>
      </>}
      {!review && <button type="button" className="primary-button" disabled={busy} onClick={() => setReview(true)}>Revisar respostas</button>}
      {detail.status === 'completed' && <>
        <DiagnosticResults key={detail.id} config={config} id={detail.id} canWrite={canWrite} onSessionExpired={onSessionExpired} />
        {canWrite && detail.status === 'completed' && <GovernedCoach key={'coach:' + detail.id} config={config} id={detail.id} onSessionExpired={onSessionExpired} />}
        <DiagnosticGoals key={'goals:' + detail.id} config={config} detail={detail} canWrite={canWrite} onSessionExpired={onSessionExpired} />
        <DiagnosticPlans key={'plans:' + detail.id} config={config} detail={detail} canWrite={canWrite} onSessionExpired={onSessionExpired} />
        <ConsultativeUpdates key={'consultative:' + detail.id} config={config} id={detail.id} onSessionExpired={onSessionExpired} />
      </>}
    </div>}
  </section>;
}

function DiagnosticGoals({ config, detail, canWrite, onSessionExpired }: {
  config: AccessApiConfig; detail: DiagnosticDetailDto; canWrite: boolean; onSessionExpired: () => void;
}) {
  const { baseUrl, tenantId } = config;
  const [goals, setGoals] = useState<DiagnosticGoalDto[] | null>(null);
  const [priority, setPriority] = useState<DiagnosticPriorityDto | null>(null);
  const [dimension, setDimension] = useState('');
  const [revision, setRevision] = useState(0);
  const [busy, setBusy] = useState(false);
  const [message, setMessage] = useState('');
  useEffect(() => {
    let cancelled = false;
    const connection = { baseUrl, tenantId };
    void Promise.all([listDiagnosticGoals(connection, detail.id), getDiagnosticPriority(connection, detail.id)])
      .then(([items, selected]) => { if (!cancelled) { setGoals(items); setPriority(selected); } })
      .catch((cause: unknown) => {
        if (cancelled) return;
        if (cause instanceof AccessApiError && cause.status === 401) onSessionExpired();
        else setMessage('Não foi possível consultar as metas.');
      });
    return () => { cancelled = true; };
  }, [baseUrl, tenantId, detail.id, revision, onSessionExpired]);

  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const form = event.currentTarget;
    const fields = new FormData(form);
    const start = String(fields.get('start'));
    const due = String(fields.get('due'));
    if (due < start) { setMessage('O prazo deve ser igual ou posterior ao início.'); return; }
    setBusy(true);
    setMessage('');
    try {
      await createDiagnosticGoal({ baseUrl, tenantId }, detail.id, { title: String(fields.get('title')).trim(),
        dimensionId: dimension, periodStart: start, dueOn: due,
        priorityVersion: priority?.state === 'selected' && priority.dimensionId === dimension ? priority.version : null });
      form.reset();
      setDimension('');
      setMessage('Meta criada.');
      setRevision(value => value + 1);
    } catch (cause) {
      if (cause instanceof AccessApiError && cause.status === 401) onSessionExpired();
      else setMessage('Não foi possível criar a meta. Confira a dimensão e o período.');
    } finally { setBusy(false); }
  }
  return <section>
    <h4>Metas do diagnóstico</h4>
    {message && <p role="status">{message}</p>}
    {goals === null && !message && <p>Carregando metas…</p>}
    {goals?.length === 0 && <p>Nenhuma meta cadastrada.</p>}
    <ul>{goals?.map(goal => <li key={goal.id}>{goal.title} · {goal.dimensionName} · {goal.periodStart} a {goal.dueOn}
      {goal.priorityVersion && ` · prioridade v${goal.priorityVersion}`}</li>)}</ul>
    {canWrite && goals && <form className="data-form" onSubmit={event => void submit(event)}>
      <label>Meta<input name="title" required maxLength={160} /></label>
      <label>Dimensão<select required value={dimension} onChange={event => setDimension(event.target.value)}>
        <option value="">Selecione</option>{detail.dimensions.map(item => <option key={item.id} value={item.id}>{item.name}</option>)}
      </select></label>
      <label>Início<input type="date" name="start" required /></label>
      <label>Prazo<input type="date" name="due" required /></label>
      <button className="primary-button" disabled={busy}>Criar meta</button>
    </form>}
  </section>;
}

function DiagnosticPriority({ config, detail, canWrite, onSessionExpired, onOpen }: {
  config: AccessApiConfig; detail: DiagnosticDetailDto; canWrite: boolean; onSessionExpired: () => void; onOpen: (id: string) => void;
}) {
  const { baseUrl, tenantId } = config;
  const [priority, setPriority] = useState<DiagnosticPriorityDto | null>(null);
  const [results, setResults] = useState<DiagnosticResultDto[]>([]);
  const [busy, setBusy] = useState(false);
  const [revision, setRevision] = useState(0);
  const [error, setError] = useState('');
  useEffect(() => {
    let cancelled = false;
    setPriority(null);
    setError('');
    const connection = { baseUrl, tenantId };
    void Promise.all([getDiagnosticPriority(connection, detail.id),
      detail.status === 'completed' ? listDiagnosticResults(connection, detail.id) : Promise.resolve([])])
      .then(([data, runs]) => {
      if (!cancelled) { setPriority(data); setResults(runs); }
    }).catch((cause: unknown) => {
      if (cancelled) return;
      if (cause instanceof AccessApiError && cause.status === 401) onSessionExpired();
      else setError('Não foi possível consultar a prioridade.');
    });
    return () => { cancelled = true; };
  }, [baseUrl, tenantId, detail, onSessionExpired, revision]);
  const options = results.filter(run => run.status === 'completed' && run.ruleVersion === 'mvp-coverage-v1')
    .flatMap(run => run.dimensions.filter(dimension => dimension.coverage.state === 'covered')
      .map(dimension => ({ runId: run.id, dimensionId: dimension.id, name: dimension.name })));
  async function choose(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const form = event.currentTarget;
    const fields = new FormData(form);
    const option = options.find(item => item.dimensionId === fields.get('dimensionId'));
    if (!option) return;
    setBusy(true);
    setError('');
    try {
      await selectDiagnosticPriority({ baseUrl, tenantId }, detail.id, { runId: option.runId, dimensionId: option.dimensionId,
        reason: String(fields.get('reason')).trim(), expectedVersion: priority?.version ?? 0 });
      form.reset();
      setRevision(value => value + 1);
    } catch (cause) {
      if (cause instanceof AccessApiError && cause.status === 401) onSessionExpired();
      else if (cause instanceof AccessApiError && cause.status === 409) {
        setError('A prioridade mudou ou a base está indisponível. Atualize antes de tentar novamente.');
      } else setError('Não foi possível registrar a prioridade.');
    } finally { setBusy(false); }
  }
  return <aside className="account-card">
    <h4>Prioridade provisória</h4>
    {error && <p role="alert">{error} <button type="button" onClick={() => setRevision(value => value + 1)}>Atualizar</button></p>}
    {!priority && !error && <p>Consultando contexto…</p>}
    {priority && <>
      <strong>{priority.state === 'selected' ? 'Prioridade selecionada pelo gestor' : priority.state === 'complement' ? 'Complementar dados' : 'Base insuficiente para priorização de negócio'}</strong>
      <p>{priority.reason}</p>
      <small>{priority.dimensionName ?? 'Consolidado'} · {priority.periodStart} a {priority.periodEnd} · modelo v{priority.templateVersion} · {priority.ruleVersion}</small>
      {canWrite && detail.status === 'draft' && priority.questionId && <button type="button" className="secondary-button"
        onClick={() => onOpen(priority.questionId!)}>{priority.action === 'evidence' ? 'Registrar evidência' : 'Responder pergunta'}</button>}
      {priority.action === 'catalog' && <p>Solicite à administração uma nova versão do modelo.</p>}
      {priority.state === 'selected' && <p>Versão {priority.version} · responsável {priority.selectedBy} · {priority.selectedAt?.slice(0, 10)}</p>}
    </>}
    {canWrite && priority && options.length > 0 && <form className="data-form" onSubmit={event => void choose(event)}>
      <label>Dimensão com cobertura<select name="dimensionId">{options.map(item =>
        <option key={item.runId + item.dimensionId} value={item.dimensionId}>{item.name}</option>)}</select></label>
      <label>Justificativa da prioridade<textarea name="reason" required maxLength={2000} /></label>
      <button className="primary-button" disabled={busy}>Registrar prioridade</button>
      <small>A escolha é humana e provisória. A cobertura não determina impacto ou urgência.</small>
    </form>}
    {priority?.state === 'selected' && <DiagnosticGuidance key={priority.version} config={config} id={detail.id}
      canWrite={canWrite} onSessionExpired={onSessionExpired} />}
  </aside>;
}

function DiagnosticGuidance({ config, id, canWrite, onSessionExpired }: {
  config: AccessApiConfig; id: string; canWrite: boolean; onSessionExpired: () => void;
}) {
  const { baseUrl, tenantId } = config;
  const [guidance, setGuidance] = useState<DiagnosticGuidanceDto | null>(null);
  const [kind, setKind] = useState<'support' | 'plan'>('support');
  const [revision, setRevision] = useState(0);
  const [busy, setBusy] = useState(false);
  const [message, setMessage] = useState('');
  useEffect(() => {
    let cancelled = false;
    void getDiagnosticGuidance({ baseUrl, tenantId }, id).then(data => {
      if (!cancelled) setGuidance(data);
    }).catch((cause: unknown) => {
      if (cancelled) return;
      if (cause instanceof AccessApiError && cause.status === 401) onSessionExpired();
      else setMessage('Não foi possível consultar as recomendações.');
    });
    return () => { cancelled = true; };
  }, [baseUrl, tenantId, id, revision, onSessionExpired]);

  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    if (!guidance?.priorityVersion) return;
    const fields = new FormData(event.currentTarget);
    setBusy(true);
    setMessage('');
    try {
      await createGuidanceFollowup({ baseUrl, tenantId }, id, kind, { priorityVersion: guidance.priorityVersion,
        title: String(fields.get('title')).trim(), details: String(fields.get('details')).trim() });
      setMessage(kind === 'support' ? 'Solicitação registrada.' : 'Plano em rascunho criado.');
      setRevision(value => value + 1);
    } catch (cause) {
      if (cause instanceof AccessApiError && cause.status === 401) onSessionExpired();
      else if (cause instanceof AccessApiError && cause.status === 409) {
        setMessage('A prioridade mudou. Reabra o diagnóstico para consultar a versão atual.');
      } else setMessage('Não foi possível registrar a solicitação.');
    } finally { setBusy(false); }
  }
  return <section>
    <h4>Recomendações e apoio</h4>
    {message && <p role="status">{message}</p>}
    {!guidance && !message && <p>Consultando recomendações…</p>}
    {guidance && <>
      <ul>{guidance.recommendations.map(item => <li key={item}>{item}</li>)}</ul>
      {guidance.followups.map(item => <p key={item.kind}>{item.kind === 'support' ? 'Apoio solicitado' : 'Plano vinculado'} · {item.supportId ?? item.planId}</p>)}
      {canWrite && guidance.priorityVersion && <form className="data-form" onSubmit={event => void submit(event)}>
        <label>Próximo passo<select value={kind} onChange={event => setKind(event.target.value as 'support' | 'plan')}>
          <option value="support" disabled={guidance.followups.some(item => item.kind === 'support')}>Solicitar apoio</option>
          <option value="plan" disabled={guidance.followups.some(item => item.kind === 'plan')}>Iniciar plano</option>
        </select></label>
        {!guidance.followups.some(item => item.kind === kind) && <>
          <label>Título<input name="title" required maxLength={160} /></label>
          <label>Contexto<textarea name="details" required maxLength={2000} /></label>
          <button className="primary-button" disabled={busy}>Registrar</button>
        </>}
      </form>}
    </>}
  </section>;
}

function DiagnosticResults({ config, id, canWrite, onSessionExpired }: {
  config: AccessApiConfig; id: string; canWrite: boolean; onSessionExpired: () => void;
}) {
  const { baseUrl, tenantId } = config;
  const [results, setResults] = useState<DiagnosticResultDto[] | null>(null);
  const [error, setError] = useState('');
  const [busy, setBusy] = useState(false);
  const [revision, setRevision] = useState(0);
  const pending = results?.some(item => item.status === 'queued' || item.status === 'running') ?? false;

  useEffect(() => {
    let cancelled = false;
    const load = () => {
      void listDiagnosticResults({ baseUrl, tenantId }, id).then(data => {
        if (!cancelled) { setResults(data); setError(''); }
      }).catch((cause: unknown) => {
        if (cancelled) return;
        if (cause instanceof AccessApiError && cause.status === 401) onSessionExpired();
        else setError('Não foi possível carregar o resultado.');
      });
    };
    load();
    const timer = pending ? window.setInterval(load, 3000) : undefined;
    return () => { cancelled = true; if (timer !== undefined) window.clearInterval(timer); };
  }, [baseUrl, tenantId, id, pending, revision, onSessionExpired]);

  async function process() {
    setBusy(true);
    setError('');
    try {
      await requestDiagnosticResult({ baseUrl, tenantId }, id);
      setRevision(value => value + 1);
    } catch (cause) {
      if (cause instanceof AccessApiError && cause.status === 401) onSessionExpired();
      else setError('Não foi possível solicitar o processamento.');
    } finally { setBusy(false); }
  }

  return <section>
    <h4>Resultado provisório</h4>
    <p>Indica cobertura das respostas e evidências. A pontuação de maturidade aguarda a metodologia aprovada.</p>
    {error && <p role="alert">{error}</p>}
    {results === null && !error && <p>Carregando resultado…</p>}
    {results?.length === 0 && <p>Processamento ainda não solicitado.</p>}
    {results?.map(result => <article key={result.id}>
      <p>{result.ruleVersion} · {result.status === 'completed' ? 'Concluído' : result.status === 'failed' ? 'Falhou' : 'Em processamento'}</p>
      {result.status === 'failed' && <p>O processamento falhou. É possível tentar novamente.</p>}
      {result.consolidated && <p><strong>Consolidado</strong> · {result.consolidated.answered}/{result.consolidated.questions} respostas · {result.consolidated.missingEvidence} evidências pendentes · {result.consolidated.state === 'covered' ? 'Coberto' : result.consolidated.state === 'partial' ? 'Parcial' : 'Ausente'}</p>}
      {result.dimensions.map(dimension => <div key={dimension.id}>
        <strong>{dimension.name} · {dimension.coverage.state === 'covered' ? 'Coberta' : dimension.coverage.state === 'partial' ? 'Parcial' : 'Ausente'}</strong>
        <p>{dimension.coverage.answered}/{dimension.coverage.questions} respostas · {dimension.coverage.missingEvidence} evidências pendentes</p>
        <p>{dimension.coverage.nextStep}</p>
      </div>)}
    </article>)}
    {canWrite && results && (results.length === 0 || results.some(item => item.status === 'failed')) &&
      <button type="button" className="primary-button" disabled={busy} onClick={() => void process()}>
        {results.length ? 'Tentar novamente' : 'Processar resultado provisório'}
      </button>}
    {results && <DiagnosticReviewHistory config={config} id={id} results={results} canWrite={canWrite} onSessionExpired={onSessionExpired} />}
  </section>;
}

function DiagnosticReviewHistory({ config, id, results, canWrite, onSessionExpired }: {
  config: AccessApiConfig; id: string; results: DiagnosticResultDto[]; canWrite: boolean; onSessionExpired: () => void;
}) {
  const { baseUrl, tenantId } = config;
  const [history, setHistory] = useState<DiagnosticReviewDto[] | null>(null);
  const [selected, setSelected] = useState<string | null>(null);
  const [revision, setRevision] = useState(0);
  const [message, setMessage] = useState('');
  const [busy, setBusy] = useState(false);
  const completed = results.filter(item => item.status === 'completed');
  useEffect(() => {
    let cancelled = false;
    void listDiagnosticReviews({ baseUrl, tenantId }, id).then(data => {
      if (!cancelled) { setHistory(data); setSelected(previous => previous ?? data[0]?.id ?? null); }
    }).catch((cause: unknown) => {
      if (cancelled) return;
      if (cause instanceof AccessApiError && cause.status === 401) onSessionExpired();
      else setMessage('Não foi possível carregar o histórico.');
    });
    return () => { cancelled = true; };
  }, [baseUrl, tenantId, id, revision, onSessionExpired]);
  const review = history?.find(item => item.id === selected);
  const result = completed.find(item => item.id === review?.runId);

  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    if (!history) return;
    const form = event.currentTarget;
    const fields = new FormData(form);
    setBusy(true);
    setMessage('');
    try {
      const saved = await createDiagnosticReview({ baseUrl, tenantId }, id, {
        runId: String(fields.get('runId')), decision: String(fields.get('decision')),
        reason: String(fields.get('reason')).trim(), expectedVersion: history[0]?.version ?? 0,
      });
      setSelected(saved.id);
      form.reset();
      setMessage('Revisão registrada.');
      setRevision(value => value + 1);
    } catch (cause) {
      if (cause instanceof AccessApiError && cause.status === 401) onSessionExpired();
      else if (cause instanceof AccessApiError && cause.status === 409) {
        setMessage('O histórico mudou. Confira a versão atual antes de tentar novamente.');
        setRevision(value => value + 1);
      } else setMessage('Não foi possível registrar a revisão.');
    } finally { setBusy(false); }
  }

  return <section>
    <h4>Revisões do diagnóstico</h4>
    <p>A aprovação é provisória e registra uma decisão sobre o resultado selecionado.</p>
    {message && <p role="status">{message}</p>}
    {history === null && <p>Carregando histórico…</p>}
    {history?.length === 0 && <p>Nenhuma revisão registrada.</p>}
    {!!history?.length && <ul>{history.map(item => <li key={item.id}>
      <button type="button" className="secondary-button" aria-pressed={item.id === selected} onClick={() => setSelected(item.id)}>
        Versão {item.version} · {item.decision === 'approved' ? 'Aprovada' : 'Ajustes solicitados'}
      </button>
    </li>)}</ul>}
    <DiagnosticAssessmentPanel config={config} id={id} results={completed} latestReview={history?.[0]} canWrite={canWrite} />
    {review && <article>
      <p>{review.reason}</p><small>Autor {review.reviewerId} · {review.createdAt.slice(0, 10)}</small>
      {result && <><p>Resultado {result.ruleVersion}</p>{result.dimensions.map(item => <p key={item.id}>
        {item.name} · {item.coverage.answered}/{item.coverage.questions} respostas · {item.coverage.nextStep}
      </p>)}</>}
    </article>}
    {canWrite && history && completed.length > 0 && <form className="data-form" onSubmit={event => void submit(event)}>
      <label>Resultado<select name="runId">{completed.map(item => <option key={item.id} value={item.id}>{item.ruleVersion} · {item.id}</option>)}</select></label>
      <label>Decisão<select name="decision"><option value="approved">Aprovar</option><option value="changes_requested">Solicitar ajustes</option></select></label>
      <label>Justificativa<textarea name="reason" required maxLength={2000} /></label>
      <button className="primary-button" disabled={busy}>Registrar revisão</button>
    </form>}
  </section>;
}
