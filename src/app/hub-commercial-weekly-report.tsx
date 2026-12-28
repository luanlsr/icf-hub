import { useState } from 'react';
import type { PlanAction } from '@/lib/mock';
import { commercialPriority, formatCommercialValue } from '@/lib/commercial-priority';
import { funnelSalesPlan, funnelStages, funnelTotals, type FunnelRecord, type FunnelSalesTarget } from '@/lib/commercial-funnel';
import { useDemoState } from './use-demo-state';
import { useBusinessDate } from './hub-action-deadlines';
import type { BusinessUnit } from './hub-company-setup';
import './hub-weekly-report.css';

type WeeklyReport = {
  key: string;
  week: string;
  period: string;
  unitId: string;
  text: string;
  state: 'draft' | 'ready';
  signature: string;
  preparedAt: string;
};

const count = new Intl.NumberFormat('pt-BR');
const dateLabel = new Intl.DateTimeFormat('pt-BR', { day: '2-digit', month: '2-digit', year: 'numeric', timeZone: 'UTC' });
const monthLabel = new Intl.DateTimeFormat('pt-BR', { month: 'long', year: 'numeric', timeZone: 'UTC' });

function currentIsoWeek(date: string) {
  const day = new Date(`${date}T00:00:00Z`);
  const weekday = (day.getUTCDay() + 6) % 7;
  day.setUTCDate(day.getUTCDate() - weekday + 3);
  const year = day.getUTCFullYear();
  const jan4 = new Date(Date.UTC(year, 0, 4));
  const firstThursday = new Date(jan4);
  firstThursday.setUTCDate(jan4.getUTCDate() - ((jan4.getUTCDay() + 6) % 7) + 3);
  const week = 1 + Math.round((day.getTime() - firstThursday.getTime()) / (7 * 24 * 60 * 60 * 1000));
  return `${year}-W${String(week).padStart(2, '0')}`;
}

function weekRange(week: string) {
  const match = /^(\d{4})-W(\d{2})$/.exec(week);
  if (!match) return week;
  const year = Number(match[1]);
  const number = Number(match[2]);
  const jan4 = new Date(Date.UTC(year, 0, 4));
  const monday = new Date(jan4);
  monday.setUTCDate(jan4.getUTCDate() - ((jan4.getUTCDay() + 6) % 7) + (number - 1) * 7);
  const sunday = new Date(monday);
  sunday.setUTCDate(monday.getUTCDate() + 6);
  return `${dateLabel.format(monday)} a ${dateLabel.format(sunday)}`;
}

function formatPeriod(period: string) {
  const [year, month] = period.split('-').map(Number);
  return year && month ? monthLabel.format(new Date(Date.UTC(year, month - 1, 1))) : period;
}

function createSummary({
  companyName, scopeName, week, period, records, current, plan, priority, relatedActions,
  selectedUnitCount,
}: {
  companyName: string;
  scopeName: string;
  week: string;
  period: string;
  records: FunnelRecord[];
  current: ReturnType<typeof funnelTotals>;
  plan: ReturnType<typeof funnelSalesPlan>;
  priority: ReturnType<typeof commercialPriority>;
  relatedActions: PlanAction[];
  selectedUnitCount: number;
}) {
  const covered = new Set(records.map(record => record.unitId)).size;
  const leadLine = current
    ? funnelStages.map(stage => `${stage.label}: ${count.format(current[stage.key])}`).join(' · ')
    : 'Sem registros de funil no período.';
  const coverageLine = records.length ? `${covered} de ${selectedUnitCount} unidade(s) selecionada(s) com dados importados no recorte.` : `0 de ${selectedUnitCount} unidade(s) selecionada(s) com dados importados no recorte.`;
  const sourceFiles = [...new Set(records.map(record => record.source?.file).filter((file): file is string => Boolean(file)))];
  const withoutOrigin = records.filter(record => !record.source).length;
  const sourceLine = sourceFiles.length ? `Fonte(s): ${sourceFiles.join(', ')}${withoutOrigin ? ` · ${withoutOrigin} registro(s) sem origem` : ''}.` : 'Fonte: dados JSON fictícios da demonstração.';
  const updates = records.map(record => record.source?.importedAt).filter((value): value is string => Boolean(value)).sort();
  const updateLine = updates.length ? `Importação mais recente registrada em ${updates.at(-1)}.` : 'Sem data de importação registrada para os dados de exemplo.';
  const goals = plan.levels.map(level => {
    const name = level.level.toUpperCase();
    if (level.target === null || level.remaining === null) return `${name}: sem alvo ou cobertura completa para calcular o saldo.`;
    const leadText = level.additionalLeads === null ? 'leads adicionais estimados indisponíveis' : `${count.format(level.additionalLeads)} leads adicionais estimados para o saldo`;
    return `${name}: alvo de ${count.format(level.target)} vendas; faltam ${count.format(level.remaining)}; ${leadText}.`;
  }).join('\n');
  const priorityLine = priority.kind === 'missing'
    ? `Leitura do gargalo: conclusão indisponível. ${priority.message}`
    : priority.kind === 'clear'
      ? `Leitura preliminar: nenhum gargalo sinalizado. Referência observada de ${priority.comparison.baseline.indicator}: ${formatCommercialValue(priority.comparison.baseline.value, priority.comparison.baseline.unit)}; base de comparação ${priority.comparison.referenceLabel}: ${formatCommercialValue(priority.comparison.reference, priority.comparison.baseline.unit)}.`
      : `Gargalo provável a revisar: ${priority.title}. ${priority.comparison.baseline.indicator}: ${formatCommercialValue(priority.comparison.baseline.value, priority.comparison.baseline.unit)}; referência ${priority.comparison.referenceLabel}: ${formatCommercialValue(priority.comparison.reference, priority.comparison.baseline.unit)}. Próxima ação sugerida: ${priority.action}.`;
  const actionLines = relatedActions.length
    ? relatedActions.map(action => {
      const latest = action.commercialMeasurements?.[0];
      return latest
        ? `Ação: ${action.title} · ${action.completed ? 'concluída' : action.status} · responsável ${action.owner} · prazo ${action.due} · medição ${formatCommercialValue(latest.value, action.commercialBaseline!.unit)} em ${latest.period}, fonte ${latest.source}.`
        : `Ação: ${action.title} · ${action.completed ? 'concluída' : action.status} · responsável ${action.owner} · prazo ${action.due} · medição posterior pendente.`;
    }).join('\n')
    : 'Ação: nenhuma ação comercial vinculada à linha de base deste recorte; responsável, prazo e medição ainda precisam ser registrados no Plano.';
  return [
    `Relatório semanal de revisão · ${companyName}`,
    `Semana de revisão: ${weekRange(week)} · ${scopeName}.`,
    `Dados disponíveis por mês: ${formatPeriod(period)}. O funil não contém granularidade diária/semanal; os números abaixo são o retrato do mês selecionado.`,
    `Cobertura: ${coverageLine} ${sourceLine} ${updateLine}`,
    `Funil: ${leadLine}`,
    `Metas comerciais: ${goals}`,
    priorityLine,
    actionLines,
    'Limitações: demonstração com dados fictícios. Estimativas e leitura preliminar não são números conciliados com uma fonte real e não provam que uma ação causou a mudança observada.',
  ].join('\n\n');
}

export function CommercialWeeklyReport({ companyName, units, actions }: { companyName: string; units: BusinessUnit[]; actions: PlanAction[] }) {
  const [records] = useDemoState<FunnelRecord[]>('commercialFunnel');
  const [targets] = useDemoState<FunnelSalesTarget[]>('commercialSalesTargets');
  const [savedReports, setSavedReports] = useDemoState<WeeklyReport[]>('commercialWeeklyReports');
  const today = useBusinessDate();
  const [selectedWeek, setSelectedWeek] = useState('');
  const [selectedPeriod, setSelectedPeriod] = useState('');
  const [selectedUnit, setSelectedUnit] = useState('');
  const [editing, setEditing] = useState<{ key: string; text: string } | null>(null);
  const periods = [...new Set([...records, ...targets].map(record => record.period))].sort().reverse();
  const week = /^\d{4}-W\d{2}$/.test(selectedWeek) ? selectedWeek : today ? currentIsoWeek(today) : '';
  const period = periods.includes(selectedPeriod) ? selectedPeriod : records.map(record => record.period).sort().at(-1) ?? periods[0] ?? '';
  const unitId = units.some(unit => unit.id === selectedUnit) ? selectedUnit : '';
  const unitIds = unitId ? [unitId] : units.map(unit => unit.id);
  const scopeName = units.find(unit => unit.id === unitId)?.name ?? 'Todas as unidades';
  const currentRecords = records.filter(record => record.period === period && unitIds.includes(record.unitId));
  const current = funnelTotals(records, period, unitIds);
  const plan = funnelSalesPlan(records, targets, period, unitIds);
  const priority = commercialPriority(period, current, plan);
  const relatedActions = actions.filter(action => action.commercialBaseline?.period === period && (!action.scope || action.scope === scopeName));
  const signature = JSON.stringify({ current, goals: plan.levels, history: plan.history, priority, currentRecords, relatedActions: relatedActions.map(action => ({ id: action.id, title: action.title, owner: action.owner, due: action.due, completed: action.completed, measurements: action.commercialMeasurements })) });
  const key = `${week}|${period}|${unitId || 'all'}`;
  const saved = savedReports.find(report => report.key === key);
  const generatedText = createSummary({ companyName, scopeName, week, period, records: currentRecords, current, plan, priority, relatedActions, selectedUnitCount: unitIds.length });
  const text = editing?.key === key ? editing.text : saved?.text ?? generatedText;
  const isCurrent = Boolean(saved && saved.signature === signature);
  const dirty = Boolean(editing?.key === key && editing.text !== saved?.text);
  const state = isCurrent ? saved!.state : 'draft';

  function save(nextState: WeeklyReport['state']) {
    if (!week || !period || !text.trim()) return;
    const report: WeeklyReport = { key, week, period, unitId, text: text.trim(), state: nextState, signature, preparedAt: new Date().toISOString() };
    setSavedReports(currentReports => [report, ...currentReports.filter(item => item.key !== key)]);
    setEditing(null);
  }

  return <section className="insight-panel weekly-commercial-report" aria-labelledby="weekly-commercial-report-title">
    <header className="insight-heading">
      <div><p className="eyebrow">Dados fictícios · revisão local</p><h2 id="weekly-commercial-report-title">Relatório semanal comercial</h2><p>Revise o resumo. Preparar ou marcar como pronto não envia o relatório.</p></div>
      <span className={`pill ${state === 'ready' && isCurrent && !dirty ? 'weekly-report-ready' : ''}`}>{state === 'ready' && isCurrent && !dirty ? 'Pronto para revisão' : dirty ? 'Alterações não salvas' : 'Rascunho'}</span>
    </header>
    <div className="weekly-report-filters">
      <label>Semana de revisão<input aria-label="Semana de revisão" type="week" value={week} onChange={event => setSelectedWeek(event.target.value)} /></label>
      <label>Período dos dados<select value={period} onChange={event => setSelectedPeriod(event.target.value)}>{periods.map(value => <option key={value} value={value}>{formatPeriod(value)}</option>)}</select></label>
      <label>Unidade<select value={unitId} onChange={event => setSelectedUnit(event.target.value)}><option value="">Todas as unidades</option>{units.map(unit => <option key={unit.id} value={unit.id}>{unit.name}</option>)}</select></label>
    </div>
    <p className="weekly-report-coverage">Recorte semanal {weekRange(week)} · os dados do funil estão disponíveis em granularidade mensal.</p>
    {priority.kind === 'missing' && <p className="notice">Conclusão de gargalo indisponível: {priority.message} O relatório conserva essa limitação.</p>}
    {saved && !isCurrent && <p className="notice">Os dados do funil ou da ação mudaram desde a revisão salva. Revise o texto e marque como pronto novamente.</p>}
    <label className="weekly-report-editor">Resumo para revisão<textarea value={text} onChange={event => setEditing({ key, text: event.target.value })} rows={15} /></label>
    <div className="weekly-report-actions">
      <button type="button" className="secondary-button" onClick={() => save('draft')}>Salvar rascunho</button>
      <button type="button" className="primary-button" onClick={() => save('ready')}>Marcar como pronto para revisão</button>
    </div>
    {saved && isCurrent && <small className="weekly-report-saved">Última gravação: {new Intl.DateTimeFormat('pt-BR', { dateStyle: 'short', timeStyle: 'short', timeZone: 'America/Cuiaba' }).format(new Date(saved.preparedAt))} · horário de Cuiabá.</small>}
  </section>;
}
