import { useState, type FormEvent } from 'react';
import {
  compareCommercialMeasurement,
  formatCommercialValue,
  type CommercialActionMeasurement,
  type CommercialActionMeasurementDraft,
} from '@/lib/commercial-priority';
import type { PlanAction } from '@/lib/mock';

const recordedAtFormatter = new Intl.DateTimeFormat('pt-BR', {
  dateStyle: 'short',
  timeStyle: 'short',
  timeZone: 'America/Cuiaba',
});

const monthFormatter = new Intl.DateTimeFormat('pt-BR', { month: 'long', year: 'numeric', timeZone: 'UTC' });

function monthLabel(period: string) {
  const [year, month] = period.split('-').map(Number);
  if (!year || !month) return period;
  return monthFormatter.format(new Date(Date.UTC(year, month - 1, 1)));
}

export function ActionCommercialMeasurement({ action, onAdd }: {
  action: PlanAction;
  onAdd: (id: string, measurement: CommercialActionMeasurementDraft) => void;
}) {
  const [feedback, setFeedback] = useState('');
  const baseline = action.commercialBaseline;
  const measurements = action.commercialMeasurements ?? [];

  if (!baseline) return null;

  function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const actionBaseline = action.commercialBaseline;
    if (!actionBaseline) return;
    const fields = new FormData(event.currentTarget);
    const period = String(fields.get('period') ?? '');
    const source = String(fields.get('source') ?? '').trim();
    const rawValue = Number(fields.get('value'));
    const value = actionBaseline.unit === 'rate' ? rawValue / 100 : rawValue;
    if (!/^\d{4}-(0[1-9]|1[0-2])$/.test(period) || period <= actionBaseline.period) {
      setFeedback(`Escolha um mês posterior à linha de base (${monthLabel(actionBaseline.period)}).`);
      return;
    }
    if (!Number.isFinite(rawValue) || rawValue < 0 || (actionBaseline.unit === 'rate' && rawValue > 100)) {
      setFeedback(actionBaseline.unit === 'rate' ? 'Informe uma taxa entre 0 e 100%.' : 'Informe uma quantidade igual ou maior que zero.');
      return;
    }
    if (actionBaseline.unit === 'count' && !Number.isInteger(rawValue)) {
      setFeedback('Para este indicador, informe uma quantidade inteira.');
      return;
    }
    if (!source) {
      setFeedback('Informe a fonte usada para obter a medição.');
      return;
    }
    onAdd(action.id, { period, value, source });
    event.currentTarget.reset();
    setFeedback('Medição registrada nesta demonstração.');
  }

  return <section className="action-commercial-measurement" aria-labelledby={`commercial-measurement-${action.id}`}>
    <h3 id={`commercial-measurement-${action.id}`}>Medição após a ação</h3>
    <p className="helper">Registre o mesmo indicador em outro mês e informe a fonte. A comparação mostra a mudança observada, sem atribuí-la automaticamente à ação.</p>
    <form className="data-form" onSubmit={submit}>
      <label>Mês observado<input name="period" type="month" min="0001-01" required /></label>
      <label>{baseline.unit === 'rate' ? 'Taxa observada (%)' : 'Valor observado'}<input name="value" type="number" min="0" max={baseline.unit === 'rate' ? 100 : undefined} step={baseline.unit === 'rate' ? '0.01' : '1'} required /></label>
      <label>Fonte da medição<input name="source" maxLength={120} required placeholder="Ex.: relatório de vendas da loja" /></label>
      <button type="submit" className="secondary-button">Registrar medição</button>
    </form>
    <p className="goal-feedback" role="status">{feedback}</p>
    {measurements.length === 0
      ? <p className="helper">Nenhuma medição posterior registrada. Linha de base: {formatCommercialValue(baseline.value, baseline.unit)} · {monthLabel(baseline.period)}.</p>
      : <ol className="commercial-measurement-history" aria-label="Medições comerciais registradas">
        {measurements.map((measurement: CommercialActionMeasurement) => {
          const comparison = compareCommercialMeasurement(baseline, measurement);
          return <li key={measurement.id}>
            <div>
              <strong>{formatCommercialValue(measurement.value, baseline.unit)} · {monthLabel(measurement.period)}</strong>
              <small>Fonte: {measurement.source}</small>
              <small>{measurement.author} · <time dateTime={measurement.recordedAt}>{recordedAtFormatter.format(new Date(measurement.recordedAt))} · horário de Cuiabá</time></small>
            </div>
            {comparison.comparable
              ? <p><span>Linha de base {monthLabel(baseline.period)}: {formatCommercialValue(baseline.value, baseline.unit)}</span><strong aria-label={`Diferença observada: ${comparison.label}`}>{comparison.label}</strong></p>
              : <p><span>Linha de base {monthLabel(baseline.period)}: {formatCommercialValue(baseline.value, baseline.unit)}</span><span>Sem comparação: {comparison.reason}</span></p>}
          </li>;
        })}
      </ol>}
  </section>;
}
