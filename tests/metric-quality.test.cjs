const { strict: assert }=require('node:assert');
const { readFileSync }=require('node:fs');
const { runInNewContext }=require('node:vm');
const test=require('node:test');
const ts=require('typescript');
const api={};
runInNewContext(ts.transpileModule(readFileSync(require.resolve('../src/lib/metric-quality.ts'),'utf8'),{
  compilerOptions:{module:ts.ModuleKind.CommonJS,target:ts.ScriptTarget.ES2022}
}).outputText,{exports:api});
const catalog={definitionId:'d',category:'service',grain:'unit',source:'approved',version:1};
const row={definitionId:'d',unitId:'a',source:'approved',periodStart:'2026-01-01',periodEnd:'2026-01-31',version:1,value:0};
test('zero is data, missing units and incompatible sources are reported',()=>{
  const result=api.metricCoverage(catalog,[row,{...row,unitId:'b',source:'other'}],'2026-01-01','2026-01-31',['a','b']);
  assert.equal(result.values.length,1);
  assert.equal(result.values[0].value,0);
  assert.equal(result.missing[0],'b');
  assert.equal(result.warnings.length,1);
});
test('selects latest version and refuses full coverage for partial windows',()=>{
  const result=api.metricCoverage(catalog,[row,{...row,version:2,periodEnd:'2026-01-15'}],'2026-01-01','2026-02-01',['a']);
  assert.equal(result.missing.length,1);
  assert.equal(api.currentInterpretations([catalog,{...catalog,version:2}])[0].version,2);
});
