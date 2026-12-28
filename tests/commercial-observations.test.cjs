const {strict:assert}=require('node:assert');
const {readFileSync}=require('node:fs');
const {runInNewContext}=require('node:vm');
const test=require('node:test');
const ts=require('typescript');
const api={};
runInNewContext(ts.transpileModule(readFileSync(require.resolve('../src/lib/commercial-observations.ts'),'utf8'),{
  compilerOptions:{module:ts.ModuleKind.CommonJS,target:ts.ScriptTarget.ES2022}
}).outputText,{exports:api});
test('preserves independent subjects, sources and periods while selecting latest versions',()=>{
  const row={definitionId:'d',unitId:'u',grain:'seller',subjectKey:'s1',source:'a',periodStart:'2026-01-01',periodEnd:'2026-01-31',version:1};
  const result=api.latestCommercialObservations([row,{...row,version:2},{...row,subjectKey:'s2'},{...row,source:'b'},{...row,grain:'product'}]);
  assert.equal(result.length,4);
  assert.equal(result.filter(r=>r.version===2).length,1);
});
