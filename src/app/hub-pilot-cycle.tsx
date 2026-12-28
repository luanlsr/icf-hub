import { useState, type FormEvent } from 'react';
import type { PilotWeekReview } from '@/lib/commercial-pilot';
import { useDemoState } from './use-demo-state';

const timestamp = new Intl.DateTimeFormat('pt-BR', { dateStyle: 'short', timeStyle: 'short', timeZone: 'America/Cuiaba' });
const weeks = [
  { week: 1 as const, title: 'Semana 1 · fonte e linha de base', hint: 'Conferir fonte, cobertura, histórico e registrar a linha de base e uma ação.' },
  { week: 2 as const, title: 'Semana 2 · execução e qualidade dos dados', hint: 'Registrar execução, dúvidas, ajustes de mapeamento e evidência da ação.' },
  { week: 3 as const, title: 'Semana 3 · comparação e hipótese', hint: 'Conferir período comparável, hipótese e resultado observado.' },
  { week: 4 as const, title: 'Semana 4 · reconciliação e decisão', hint: 'Reconciliar totais com a origem e registrar aceite ou motivo de encerramento.' },
];

export function PilotCycle({ candidateId, candidateName }: { candidateId: string; candidateName: string }) {
  const [reviews, setReviews] = useDemoState<PilotWeekReview[]>('pilotWeekReviews');
  const [feedback, setFeedback] = useState('');
  const candidateReviews = reviews.filter(review => review.candidateId === candidateId);
  const finalReview = candidateReviews.find(review => review.week === 4 && review.state === 'reviewed' && review.decision.trim());
  const cycleComplete = Boolean(finalReview && weeks.every(item => candidateReviews.some(review => review.week === item.week && review.state === 'reviewed')));

  function save(event: FormEvent<HTMLFormElement>, week: PilotWeekReview['week']) {
    event.preventDefault();
    const form = event.currentTarget;
    const fields = new FormData(form);
    const value = (name: string) => String(fields.get(name) ?? '').trim();
    const state = value('state') === 'missed' ? 'missed' : 'reviewed';
    const missedReason = value('missedReason');
    if (state === 'missed' && !missedReason) {
      setFeedback(`Semana ${week}: informe por que a conferência não ocorreu.`);
      return;
    }
    if (state === 'reviewed') {
      if (!value('participants') || !/^\d{4}-(0[1-9]|1[0-2])$/.test(value('period')) || !value('sourceAndCoverage')) {
        setFeedback(`Semana ${week}: informe participantes, período mensal conferido e estado da fonte/cobertura.`);
        return;
      }
      if (week === 1 && (!value('outcome') || !value('action'))) {
        setFeedback('Semana 1: registre a linha de base e a ação escolhida.');
        return;
      }
      if ((week === 2 || week === 3) && (!value('hypothesis') || !value('action') || !value('owner') || !value('due') || !value('measure') || !value('outcome'))) {
        setFeedback(`Semana ${week}: registre hipótese, ação, responsável, prazo, medida esperada e resultado observado.`);
        return;
      }
      if (week === 4 && (!value('discrepancy') || !value('decision'))) {
        setFeedback('Semana 4: registre reconciliação dos totais e decisão final.');
        return;
      }
    }
    const existing = reviews.find(review => review.candidateId === candidateId && review.week === week);
    const record: PilotWeekReview = {
      id: existing?.id ?? crypto.randomUUID(), candidateId, week, state,
      participants: value('participants'), period: value('period'), sourceAndCoverage: value('sourceAndCoverage'), discrepancy: value('discrepancy'),
      hypothesis: value('hypothesis'), action: value('action'), owner: value('owner'), due: value('due'), measure: value('measure'), outcome: value('outcome'), decision: value('decision'), missedReason, updatedAt: new Date().toISOString(),
    };
    setReviews(current => [record, ...current.filter(item => item.id !== record.id)]);
    setFeedback(`Semana ${week} salva como ${state === 'missed' ? 'pendente por reunião não realizada' : 'conferida'} no mock.`);
  }

  return <section className="insight-panel pilot-cycle">
    <p className="eyebrow">Épico 15.3 · ciclo simulado</p>
    <h2>Acompanhamento de quatro semanas · {candidateName}</h2>
    <p className="helper">A seleção mock não autoriza o uso de dados reais nem inicia um piloto real. Cada revisão registra período, fonte, diferenças e próximos passos.</p>
    <div className="pilot-week-list">{weeks.map(item => {
      const review = candidateReviews.find(entry => entry.week === item.week);
      return <details className="pilot-week" key={item.week} open={!review}>
        <summary><span>{item.title}</span><span className={`pill ${review?.state === 'reviewed' ? 'pilot-selected' : ''}`}>{review ? review.state === 'reviewed' ? 'Conferida' : 'Reunião pendente' : 'Aguardando'}</span></summary>
        <p className="helper">{item.hint}</p>
        <form key={review?.updatedAt ?? 'new'} className="pilot-form data-form" onSubmit={event => save(event, item.week)}>
          <label>Estado da reunião<select name="state" defaultValue={review?.state ?? 'reviewed'}><option value="reviewed">Conferida</option><option value="missed">Não realizada</option></select></label>
          <div className="pilot-form-grid">
            <label>Participantes/responsáveis<input name="participants" defaultValue={review?.participants} maxLength={200}/></label>
            <label>Mês conferido<input type="month" name="period" defaultValue={review?.period}/></label>
            <label>Fonte e cobertura<textarea name="sourceAndCoverage" defaultValue={review?.sourceAndCoverage} maxLength={500} rows={2}/></label>
            <label>Diferenças encontradas / reconciliação<textarea name="discrepancy" defaultValue={review?.discrepancy} maxLength={500} rows={2}/></label>
            <label>Hipótese a investigar<textarea name="hypothesis" defaultValue={review?.hypothesis} maxLength={500} rows={2}/></label>
            <label>Ação escolhida<textarea name="action" defaultValue={review?.action} maxLength={500} rows={2}/></label>
            <label>Responsável pela ação<input name="owner" defaultValue={review?.owner} maxLength={100}/></label>
            <label>Prazo da ação<input name="due" type="date" defaultValue={review?.due}/></label>
            <label>Medida esperada<textarea name="measure" defaultValue={review?.measure} maxLength={300} rows={2}/></label>
            <label>Resultado observado<textarea name="outcome" defaultValue={review?.outcome} maxLength={500} rows={2}/></label>
            <label>Decisão da semana<textarea name="decision" defaultValue={review?.decision} maxLength={500} rows={2} placeholder={item.week === 4 ? 'Continuar, ajustar ou encerrar' : 'Próximo passo'} /></label>
            <label>Motivo se a reunião não ocorreu<textarea name="missedReason" defaultValue={review?.missedReason} maxLength={300} rows={2}/></label>
          </div>
          <button type="submit" className="secondary-button">Salvar semana {item.week}</button>
          {review && <small>Última atualização: {timestamp.format(new Date(review.updatedAt))} · Cuiabá</small>}
        </form>
      </details>;
    })}</div>
    <p className="goal-feedback" role="status">{feedback}</p>
    {finalReview && <p className="notice">{cycleComplete ? `Ciclo simulado fechado. Decisão registrada: ${finalReview.decision}` : 'A decisão da semana 4 está salva, mas o ciclo continua aberto enquanto houver semanas não conferidas ou reunião pendente.'}</p>}
  </section>;
}
