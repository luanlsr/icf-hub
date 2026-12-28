const { strict: assert } = require('node:assert');
const { readFileSync } = require('node:fs');
const { runInNewContext } = require('node:vm');
const test = require('node:test');
const ts = require('typescript');

const source = readFileSync(require.resolve('../src/lib/metric-evolution.ts'), 'utf8');
const compiled = ts.transpileModule(source, { compilerOptions: { module: ts.ModuleKind.CommonJS, target: ts.ScriptTarget.ES2022 } }).outputText;
const moduleExports = {};
runInNewContext(compiled, { exports: moduleExports, Map, Date, JSON });
const row = (id, start, end, version, source = 'A', unitId = null) => ({
  id, definitionId: 'definition', unitId, periodStart: start, periodEnd: end, version, source, value: 5,
});

test('separa escopos, seleciona versões e identifica lacunas e mudanças de origem', () => {
  const groups = moduleExports.metricSeries([
    row('old', '2026-01-01', '2026-01-31', 1),
    row('new', '2026-01-01', '2026-01-31', 2),
    row('feb', '2026-02-01', '2026-02-28', 1),
    row('apr', '2026-04-01', '2026-04-30', 1, 'B'),
    row('unit', '2026-01-01', '2026-01-31', 1, 'A', 'branch'),
  ]);
  assert.equal(groups.size, 2);
  const points = groups.get(JSON.stringify(['definition', null]));
  assert.equal(points.length, 3);
  assert.equal(points[0].metric.id, 'new');
  assert.equal(points[1].gapBefore, false);
  assert.equal(points[2].gapBefore, true);
  assert.equal(points[2].sourceChanged, true);
});

test('identifica períodos sobrepostos sem criar continuidade artificial', () => {
  const points = [...moduleExports.metricSeries([
    row('a', '2026-01-01', '2026-03-31', 1),
    row('b', '2026-02-01', '2026-02-28', 1),
    row('c', '2026-03-01', '2026-03-31', 1),
  ]).values()][0];
  assert.equal(points[1].overlap, true);
  assert.equal(points[2].overlap, true);
});
