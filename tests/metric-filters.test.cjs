const { strict: assert } = require('node:assert');
const { readFileSync } = require('node:fs');
const { runInNewContext } = require('node:vm');
const test = require('node:test');
const ts = require('typescript');
const source = readFileSync(require.resolve('../src/lib/metric-filters.ts'), 'utf8');
const compiled = ts.transpileModule(source, { compilerOptions: { module: ts.ModuleKind.CommonJS, target: ts.ScriptTarget.ES2022 } }).outputText;
const api = {};
runInNewContext(compiled, { exports: api, URLSearchParams });

test('restaura filtros e preserva parâmetros externos', () => {
  const filters = { unit: 'branch', dimension: 'Comercial', responsible: 'user', start: '2026-01-01', end: '' };
  const search = api.writeMetricFilters('?other=1', filters);
  assert.equal(new URLSearchParams(search).get('other'), '1');
  assert.equal(api.readMetricFilters(search).dimension, 'Comercial');
  assert.equal(api.readMetricFilters(search).unit, 'branch');
  assert.equal(api.writeMetricFilters(search, api.emptyMetricFilters), 'other=1');
});

test('filtra somente registros disponíveis e considera interseção de períodos', () => {
  const records = [
    { unitId: 'a', dimension: 'Comercial', enteredByUserId: 'u', periodStart: '2026-01-01', periodEnd: '2026-01-31' },
    { unitId: 'b', dimension: 'Comercial', enteredByUserId: 'u', periodStart: '2026-02-01', periodEnd: '2026-02-28' },
  ];
  const filters = { unit: 'a', dimension: 'Comercial', responsible: 'u', start: '2026-01-15', end: '2026-02-01' };
  assert.equal(api.filterMetrics(records, filters).length, 1);
  assert.equal(api.filterMetrics(records, { ...filters, unit: 'unauthorized' }).length, 0);
  assert.equal(api.filterMetrics(records, { ...filters, start: '2026-02-01' }).length, 0);
});
