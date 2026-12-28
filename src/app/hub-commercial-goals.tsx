import { useState, type FormEvent } from 'react';
import { funnelSalesPlan, type FunnelRecord, type FunnelSalesTarget } from '@/lib/commercial-funnel';
import { demoStorageFailed, writeDemoChanges } from '@/lib/demo-store';
import { validMonth } from '@/lib/execution';
import type { BusinessUnit } from './hub-company-setup';
import { useDemoState } from './use-demo-state';

const count = new Intl.NumberFormat('pt-BR');
const percent = new Intl.NumberFormat('pt-BR', { style: 'percent', maximumFractionDigits: 1 });
const timestamp = new Intl.DateTimeFormat('pt-BR', { dateStyle: 'short', timeStyle: 'short', timeZone: 'America/Cuiaba' });

function CommercialDataContext({ records, period, scope, unitIds }: { records: FunnelRecord[]; period: string; scope: string; unitIds: string[] }) {
  const selected = records.filter(record => record.period === period && unitIds.includes(record.unitId));
  const coverage = new Set(selected.map(record => record.unitId)).size;
  const sources = [...new Set(selected.map(record => record.source?.file).filter((file): file is string => Boolean(file)))];
  const withoutOrigin = selected.filter(record => !record.source).length;
  const updated = selected.map(record => record.source?.importedAt).filter((value): value is string => Boolean(value)).sort().at(-1);
  const sourceLabel = sources.length
    ? `${sources.join(', ')}${withoutOrigin ? ` · ${withoutOrigin} registro(s) sem origem` : ''}`
    : 'JSON fictício da demonstração';
  return <p className="commercial-data-context">
    {scope} · {period || 'Período sem seleção'} · cobertura {coverage}/{unitIds.length} unidades · fonte {sourceLabel} · atualização {updated ? `${timestamp.format(new Date(updated))} · Cuiabá` : 'sem horário de importação'}
  </p>;
}

export function CommercialGoalProgress({ plan, unitCount, context }: {
  plan: ReturnType<typeof funnelSalesPlan>;
  unitCount: number;
  context?: { records: FunnelRecord[]; period: string; scope: string; unitIds: string[] };
}) {
  if (!unitCount) return null;
  const contextLine = context && <CommercialDataContext {...context} />;
  if (plan.configuredUnits === 0) return <>{contextLine}<p className="helper">Nenhuma meta M1 ou M2 configurada neste recorte.</p></>;
  if (plan.configuredUnits < unitCount) {
    return <>{contextLine}<p className="helper">Metas configuradas para {plan.configuredUnits} de {unitCount} unidades. Selecione uma unidade com meta para ver o progresso.</p></>;
  }
  return <section className="commercial-goals" aria-label="Progresso das metas M1 e M2">
    <h3>Metas de vendas M1 e M2</h3>
    {contextLine}
    <p className="helper">{plan.sales === null
      ? `Dados de vendas disponíveis para ${plan.measuredUnits} de ${unitCount} unidades. O saldo fica em aberto até completar o recorte.`
      : `${count.format(plan.sales)} vendas atribuídas a leads no período.`}</p>
    <div className="commercial-goal-cards">
      {plan.levels.map(goal => <section key={goal.level} className="commercial-goal-card" aria-label={`Meta ${goal.level.toUpperCase()}`}>
        <h4>{goal.level.toUpperCase()} <span>{count.format(goal.target!)} vendas</span></h4>
        <dl>
          <div><dt>Quanto falta</dt><dd>{goal.remaining === null ? 'Sem medição' : goal.remaining === 0
            ? 'Meta atingida' : `${count.format(goal.remaining)} ${goal.remaining === 1 ? 'venda' : 'vendas'} (${percent.format(goal.remainingRate!)})`}</dd></div>
          <div><dt>Leads para a meta inteira</dt><dd>{goal.totalLeads === null ? 'Sem base' : count.format(goal.totalLeads)}</dd></div>
          <div><dt>Leads adicionais estimados</dt><dd>{goal.additionalLeads === null ? 'Sem base' : count.format(goal.additionalLeads)}</dd></div>
        </dl>
      </section>)}
    </div>
    {plan.historicalRate ? <p className="helper">
      Conversão histórica fictícia de {percent.format(plan.historicalRate)}. Base comparável de {plan.historyMonths.map(month => `${month.slice(5)}/${month.slice(0, 4)}`).join(', ')}. A estimativa do saldo desconsidera leads ainda em aberto.
    </p> : <p className="helper">A estimativa precisa de meses anteriores com dados completos do recorte e conversão maior que zero.</p>}
  </section>;
}

export function CommercialGoalsEditor({ units }: { units: BusinessUnit[] }) {
  const [records] = useDemoState<FunnelRecord[]>('commercialFunnel');
  const [targets] = useDemoState<FunnelSalesTarget[]>('commercialSalesTargets');
  const [chosenPeriod, setPeriod] = useState('');
  const [chosenUnit, setUnit] = useState('');
  const [feedback, setFeedback] = useState('');
  const unitId = units.some(unit => unit.id === chosenUnit) ? chosenUnit : units[0]?.id ?? '';
  const period = chosenPeriod || [...records.map(record => record.period)].sort().at(-1) || '';
  const target = targets.find(item => item.period === period && item.unitId === unitId);

  function save(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const fields = new FormData(event.currentTarget);
    const m1 = Number(fields.get('m1'));
    const m2 = Number(fields.get('m2'));
    if (!unitId || !validMonth(period) || !Number.isSafeInteger(m1) || !Number.isSafeInteger(m2) || m1 < 1 || m2 < m1) {
      setFeedback('Informe um mês válido e metas inteiras positivas. Na demonstração, a M2 deve ser igual ou maior que a M1.');
      return;
    }
    let conflict = false;
    writeDemoChanges(read => {
      const latest = read<FunnelSalesTarget[]>('commercialSalesTargets');
      const saved = latest.find(item => item.period === period && item.unitId === unitId);
      conflict = saved?.m1 !== target?.m1 || saved?.m2 !== target?.m2 || !read<BusinessUnit[]>('businessUnits').some(unit => unit.id === unitId);
      if (conflict || (saved?.m1 === m1 && saved.m2 === m2)) return null;
      return { commercialSalesTargets: [...latest.filter(item => item.period !== period || item.unitId !== unitId), { unitId, period, m1, m2 }] };
    });
    setFeedback(conflict ? 'Os dados mudaram em outra aba. Confira a unidade e os valores antes de salvar novamente.'
      : demoStorageFailed() ? 'Metas atualizadas nesta sessão. O navegador bloqueou a gravação local.' : 'Metas M1 e M2 salvas na demonstração.');
  }

  return <section className="insight-panel">
    <h2>Configurar metas de vendas M1 e M2</h2>
    <p className="helper">Defina metas fictícias de vendas atribuídas a leads para cada unidade e mês. O realizado vem da planilha do funil.</p>
    <div className="goal-fields data-form">
      <label>Unidade da meta<select value={unitId} onChange={event => { setUnit(event.target.value); setFeedback(''); }}>
        {!unitId && <option value="">Sem unidade cadastrada</option>}
        {units.map(unit => <option value={unit.id} key={unit.id}>{unit.name}</option>)}
      </select></label>
      <label>Mês da meta<input type="month" value={period} onChange={event => { setPeriod(event.target.value); setFeedback(''); }}/></label>
    </div>
    <form className="data-form" key={JSON.stringify([period, unitId, target?.m1, target?.m2])} onSubmit={save}>
      <div className="goal-fields">
        <label>Alvo M1<input name="m1" type="number" min="1" step="1" required defaultValue={target?.m1}/></label>
        <label>Alvo M2<input name="m2" type="number" min="1" step="1" required defaultValue={target?.m2}/></label>
      </div>
      <button className="primary-button" type="submit" disabled={!unitId || !validMonth(period)}>Salvar M1 e M2</button>
    </form>
    {feedback && <p className="goal-feedback" role="status">{feedback}</p>}
    <CommercialGoalProgress plan={funnelSalesPlan(records, targets, period, unitId ? [unitId] : [])} unitCount={unitId ? 1 : 0}
      context={{ records, period, scope: units.find(unit => unit.id === unitId)?.name ?? 'Sem unidade', unitIds: unitId ? [unitId] : [] }}/>
  </section>;
}
