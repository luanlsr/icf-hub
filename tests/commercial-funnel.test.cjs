const { strict: assert } = require('node:assert');
const { readFileSync } = require('node:fs');
const test = require('node:test');
const { runInNewContext } = require('node:vm');
const ts = require('typescript');
const { data } = require('../src/lib/demo-data.json');

function loadModule(path, dependencies = {}) {
  const exports = {};
  const source = readFileSync(require.resolve(path), 'utf8');
  const { outputText } = ts.transpileModule(source, {
    compilerOptions: { module: ts.ModuleKind.CommonJS, target: ts.ScriptTarget.ES2022 },
  });
  runInNewContext(outputText, { exports, require: name => dependencies[name] ?? require(name) });
  return exports;
}

const funnel = loadModule('../src/lib/commercial-funnel.ts');
const { funnelRate, funnelTotals, previousFunnelPeriod, funnelSalesPlan } = funnel;
const { funnelTemplate, parseFunnelImport, funnelRecordStatus } = loadModule('../src/lib/commercial-funnel-import.ts', {
  './commercial-funnel': funnel,
  './import-preview': loadModule('../src/lib/import-preview.ts'),
});
const { getOverdueActions } = loadModule('../src/app/hub-action-deadlines.ts');
const { commercialPriority } = loadModule('../src/lib/commercial-priority.ts', { './commercial-funnel': funnel });

test('soma as unidades selecionadas e compara com o mês anterior', () => {
  const units = data.businessUnits.map(unit => unit.id);
  const current = funnelTotals(data.commercialFunnel, '2026-11', units);
  const previous = funnelTotals(data.commercialFunnel, previousFunnelPeriod('2026-11'), units);
  assert.equal(current.received, 469);
  assert.equal(current.sales, 78);
  assert.equal(previous.received, 423);
  assert.equal(previous.sales, 74);
  assert.equal(funnelRate(current.sales, current.received), 78 / 469);
  assert.equal(funnelTotals(data.commercialFunnel, '2026-11', ['center']).sales, 23);
  assert.equal(previousFunnelPeriod('2026-01'), '2025-12');
});

test('distingue volume zero de ausência de base ou de registros', () => {
  assert.equal(funnelRate(0, 10), 0);
  assert.equal(funnelRate(0, 0), null);
  assert.equal(funnelTotals(data.commercialFunnel, '2026-11', ['new-unit']), null);
  assert.equal(funnelTotals(data.commercialFunnel, '2026-08', ['center']), null);
});

test('mostra todos os atrasos, ordenados pelo vencimento e sem incluir ações do dia', () => {
  const actions = [
    { id: 'third', due: '2026-12-20', completed: false },
    { id: 'first', due: '2026-12-18', completed: false },
    { id: 'completed', due: '2026-12-17', completed: true },
    { id: 'today', due: '2026-12-21', completed: false },
    { id: 'second', due: '2026-12-19', completed: false },
  ];
  assert.deepEqual(getOverdueActions(actions, '2026-12-21').map(action => action.id), ['first', 'second', 'third']);
  assert.equal(actions[0].id, 'third');
});

test('o CSV baixado aceita decimal brasileiro e produz um registro do funil', () => {
  const [row] = parseFunnelImport('\uFEFF' + funnelTemplate('center'), ['center']);
  assert.equal(row.errors.length, 0);
  assert.equal(row.record.adSpend, 1800.5);
  assert.equal(row.record.sales, 20);
  assert.equal(funnelRecordStatus(undefined, row.record), 'Nova');
  assert.equal(funnelRecordStatus({ ...row.record, source: { file: 'anterior.csv', importedAt: '2026-12-22' } }, row.record), 'Sem alteração');
  assert.equal(funnelRecordStatus({ ...row.record, sales: 19 }, row.record), 'Atualização');
});

test('valida cabeçalho, período, unidade, ordem das etapas e linhas duplicadas', () => {
  const [header, valid] = funnelTemplate('center').trim().split('\n');
  const input = [
    header,
    valid,
    valid.replace('1800,50', '1900,25'),
    '2026-13;north;110;7;9;6;4;3',
    '2026-11;center;100;10;11;9;6;5',
    '2026-09;center;;10;8;6;4;2',
  ].join('\n');
  const rows = parseFunnelImport(input, ['center']);
  assert.equal(rows.length, 5);
  assert.ok(rows[0].errors.some(error => error.includes('mesma unidade')));
  assert.ok(rows[1].errors.some(error => error.includes('mesma unidade')));
  assert.ok(rows[2].errors.some(error => error.includes('AAAA-MM')));
  assert.ok(rows[2].errors.some(error => error.includes('unidade cadastrada')));
  assert.ok(rows[3].errors.some(error => error.includes('volume da anterior')));
  assert.ok(rows[4].errors.some(error => error.includes('investimento')));
  assert.throws(() => parseFunnelImport(input.replace('periodo;', 'mes;'), ['center']), /cabeçalho/);
});

test('usa as vendas importadas e a conversão ponderada de meses anteriores para M1 e M2', () => {
  const [row] = parseFunnelImport(funnelTemplate('center'), ['center']);
  const plan = funnelSalesPlan([...data.commercialFunnel, row.record], data.commercialSalesTargets, '2026-12', ['center']);
  assert.deepEqual([...plan.historyMonths], ['2026-09', '2026-10', '2026-11']);
  assert.equal(plan.historicalRate, 60 / 353);
  assert.equal(plan.sales, 20);
  assert.equal(plan.levels[0].target, 25);
  assert.equal(plan.levels[0].remaining, 5);
  assert.equal(plan.levels[0].remainingRate, 0.2);
  assert.equal(plan.levels[0].totalLeads, 148);
  assert.equal(plan.levels[0].additionalLeads, 30);
  assert.equal(plan.levels[1].remaining, 10);
  assert.equal(plan.levels[1].additionalLeads, 59);
});

test('saldo consolidado requer dados de todas as unidades e meses parciais ficam fora da referência', () => {
  const [row] = parseFunnelImport(funnelTemplate('center'), ['center']);
  const records = data.commercialFunnel.filter(record => !(record.period === '2026-10' && record.unitId === 'north'));
  const units = data.businessUnits.map(unit => unit.id);
  const plan = funnelSalesPlan([...records, row.record], data.commercialSalesTargets, '2026-12', units);
  assert.equal(plan.configuredUnits, 3);
  assert.equal(plan.measuredUnits, 1);
  assert.equal(plan.levels[0].target, 89);
  assert.equal(plan.levels[0].remaining, null);
  assert.equal(plan.levels[1].additionalLeads, null);
  assert.deepEqual([...plan.historyMonths], ['2026-09', '2026-11']);
});

test('separa meta atingida, meta sem medição e histórico com conversão zero', () => {
  const [row] = parseFunnelImport(funnelTemplate('center'), ['center']);
  const targets = [{ period: '2026-12', unitId: 'center', m1: 10, m2: 25 }];
  const plan = funnelSalesPlan([{ ...row.record, period: '2026-11', sales: 0 }, row.record], targets, '2026-12', ['center']);
  assert.equal(plan.historicalRate, 0);
  assert.equal(plan.levels[0].remaining, 0);
  assert.equal(plan.levels[0].additionalLeads, 0);
  assert.equal(plan.levels[1].remaining, 5);
  assert.equal(plan.levels[1].additionalLeads, null);
  const noTarget = funnelSalesPlan([row.record], targets, '2026-11', ['center']);
  assert.equal(noTarget.levels[0].target, null);
  assert.equal(noTarget.levels[0].remaining, null);
});

test('triagem avalia volume, qualificação e conversão nessa ordem', () => {
  const units = data.businessUnits.map(unit => unit.id);
  const period = '2026-11';
  function diagnose(records, targets = data.commercialSalesTargets) {
    return commercialPriority(period, funnelTotals(records, period, units), funnelSalesPlan(records, targets, period, units));
  }
  const highTargets = data.commercialSalesTargets.map(target => ({ ...target, m1: target.m1 + 10 }));
  const volume = diagnose(data.commercialFunnel, highTargets);
  assert.equal(volume.kind, 'volume');
  assert.equal(volume.comparison.baseline.value, 469);
  assert.equal(diagnose(data.commercialFunnel).kind, 'quality');

  const qualified = data.commercialFunnel.map(record => record.period === period ? { ...record, qualified: record.served } : record);
  assert.equal(diagnose(qualified).kind, 'conversion');
  const converted = qualified.map(record => record.period === period ? { ...record, sales: record.sales + 5 } : record);
  assert.equal(diagnose(converted).kind, 'clear');
});

test('triagem pede dados quando falta cobertura do recorte ou histórico comparável', () => {
  const units = data.businessUnits.map(unit => unit.id);
  const period = '2026-11';
  const partial = data.commercialFunnel.filter(record => !(record.period === period && record.unitId === 'north'));
  const noHistory = data.commercialFunnel.filter(record => record.period === period);
  for (const records of [partial, noHistory]) {
    const result = commercialPriority(period, funnelTotals(records, period, units), funnelSalesPlan(records, data.commercialSalesTargets, period, units));
    assert.equal(result.kind, 'missing');
  }
});
