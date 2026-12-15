import { useEffect, useId, useRef, useState, type ChangeEvent } from 'react';
import { dimensions } from '@/lib/mock';
import { dataTimestamp, metricErrors, metricKey, parseMetricValue, scopeName, type MetricDraft, type ImportRun } from '@/lib/data-workspace';
import { exampleCsv, parseCsv, previewLimits, type ParsedFile } from '@/lib/import-preview';
import type { BusinessUnit } from './hub-company-setup';
import type { DataWorkspace } from './use-data-workspace';

type PreviewRow = { line:number; metric:string; value:string; period:string };
const labels = {metric:'Indicador',value:'Valor',period:'Período'} as const;
type Mapping = Record<keyof typeof labels,string>;

export function ImportWorkspace({ workspace, units }: { workspace:DataWorkspace; units:BusinessUnit[] }) {
  const [fileName,setFileName] = useState('');
  const [parsed,setParsed] = useState<ParsedFile | null>(null);
  const [mapping,setMapping] = useState<Mapping>({metric:'',value:'',period:''});
  const [rows,setRows] = useState<PreviewRow[]>([]);
  const [feedback,setFeedback] = useState('');
  const [loading,setLoading] = useState(false);
  const [demonstration,setDemonstration] = useState(false);
  const [needsExample,setNeedsExample] = useState(false);
  const [committed,setCommitted] = useState(false);
  const [dimension,setDimension] = useState('Comercial');
  const [unitId,setUnitId] = useState('all');
  const [measureUnit,setMeasureUnit] = useState('registros');
  const [responsible,setResponsible] = useState('Usuário demonstrativo');
  const request = useRef(0);
  const id = useId();
  useEffect(()=>()=>{request.current++;},[]);

  function prepare(data:ParsedFile) {
    setParsed(data);
    const match = (names:string[])=>String(data.headers.findIndex(header=>names.includes(header.toLocaleLowerCase('pt-BR'))));
    setMapping({metric:match(['indicador','metrica','métrica']),value:match(['valor','value']),period:match(['periodo','período','period'])});
  }
  async function selectFile(event:ChangeEvent<HTMLInputElement>) {
    const file = event.target.files?.[0];
    if (!file) return;
    const current = ++request.current;
    setParsed(null);setRows([]);setFeedback('');setCommitted(false);setNeedsExample(false);setFileName(file.name);
    setDemonstration(false);setLoading(false);
    if (!/\.(csv|xlsx?|pdf)$/i.test(file.name)) {setFeedback('Formato não previsto. Escolha CSV, Excel ou PDF.');return;}
    if (file.size>previewLimits.bytes) {setFeedback('O limite desta prévia é 2 MB. Escolha um arquivo menor.');return;}
    if (!/\.csv$/i.test(file.name)) {setNeedsExample(true);return;}
    setLoading(true);
    try {
      const data = parseCsv(await file.text());
      if (request.current===current) prepare(data);
    } catch(error) {
      if (request.current===current) setFeedback(error instanceof Error?error.message:'Não foi possível ler o arquivo.');
    } finally {if(request.current===current) setLoading(false);}
  }
  function useExample() {
    request.current++;
    setLoading(false);setRows([]);setCommitted(false);setFeedback('');
    if (!needsExample) setFileName('exemplo-icf.csv');
    setDemonstration(needsExample);
    setNeedsExample(false);
    prepare(parseCsv(exampleCsv));
  }
  function downloadTemplate() {
    const url = URL.createObjectURL(new Blob(['\uFEFF'+exampleCsv],{type:'text/csv;charset=utf-8'}));
    const link = document.createElement('a');
    link.href=url;link.download='modelo-icf-exemplo.csv';link.click();
    window.setTimeout(()=>URL.revokeObjectURL(url),0);
  }
  function review() {
    if (!parsed) return;
    const indexes = Object.values(mapping).map(Number);
    if (indexes.some(index=>index<0) || new Set(indexes).size!==3) {
      setFeedback('Associe três colunas diferentes a indicador, valor e período.');
      return;
    }
    setRows(parsed.rows.map((row,index)=>({
      line:parsed.lineNumbers[index],metric:row[Number(mapping.metric)]??'',value:row[Number(mapping.value)]??'',period:row[Number(mapping.period)]??'',
    })));
    setFeedback('Revise as linhas antes de confirmar. Você pode corrigir os campos abaixo.');
    setCommitted(false);
  }
  const drafts:MetricDraft[] = rows.map(row=>({
    metric:row.metric.trim(),value:parseMetricValue(row.value),period:row.period.trim(),
    dimension,unitId,measureUnit:measureUnit.trim(),responsible:responsible.trim(),
  }));
  const keyCounts = new Map<string,number>();
  drafts.forEach(draft=>keyCounts.set(metricKey(draft),(keyCounts.get(metricKey(draft))??0)+1));
  const reviewed = drafts.map((draft,index)=>{
    const errors = metricErrors(draft,['all',...units.map(unit=>unit.id)]);
    if ((keyCounts.get(metricKey(draft))??0)>1) errors.metric='Outra linha possui o mesmo indicador, dimensão, filial e período.';
    return {draft,row:rows[index],errors,valid:Object.keys(errors).length===0};
  });
  const valid = reviewed.filter(item=>item.valid);
  function commit() {
    if (!valid.length || committed) return;
    workspace.importMetrics(fileName,valid.map(item=>item.draft),
      reviewed.filter(item=>!item.valid).map(item=>({...item.row,errors:Object.values(item.errors)})),
      demonstration,{dimension,unitId,measureUnit:measureUnit.trim(),responsible:responsible.trim()});
    setCommitted(true);
    setFeedback(`${valid.length} linhas válidas processadas. ${rows.length-valid.length} linhas precisam de correção. Consulte os resultados e versões no histórico de importações.`);
  }
  function changeRow(index:number,key:keyof typeof labels,value:string) {
    setRows(current=>current.map((row,position)=>position===index?{...row,[key]:value}:row));
    setCommitted(false);
  }
  function resume(run:ImportRun) {
    request.current++;
    setLoading(false);setNeedsExample(false);setParsed(null);setCommitted(false);
    setFileName(run.name);setDemonstration(run.demonstration);
    setRows(run.rejectedRows.map(({line,metric,value,period})=>({line,metric,value,period})));
    setDimension(run.context.dimension);setUnitId(run.context.unitId);
    setMeasureUnit(run.context.measureUnit);setResponsible(run.context.responsible);
    setFeedback(`Correção da versão ${run.version} retomada. Os registros já aceitos foram mantidos.`);
  }
  return <div className="hub-dashboard">
    <section className="insight-panel">
      <h2>Importar dados</h2>
      <p className="helper">Prévia local · até 2 MB e 300 linhas de dados. Use arquivos fictícios.</p>
      <div className="data-form">
        <label>Arquivo CSV, Excel ou PDF<input type="file" accept=".csv,.xls,.xlsx,.pdf" onChange={selectFile}/></label>
      </div>
      <div className="priority-actions">
        <button type="button" className="secondary-button" onClick={downloadTemplate}>Baixar CSV de exemplo</button>
        <button type="button" className="secondary-button" onClick={useExample}>Carregar exemplo fictício</button>
      </div>
      {loading&&<p role="status">Lendo arquivo…</p>}
      {needsExample&&<div className="notice">
        <p>{fileName}: a extração de Excel e PDF será conectada ao processamento futuro. Nesta demonstração, a prévia usa linhas fictícias.</p>
        <button type="button" className="secondary-button" onClick={useExample}>Usar prévia de exemplo</button>
      </div>}
      <p className="goal-feedback" role="status">{feedback}</p>
    </section>
    {(parsed||rows.length>0)&&<section className="insight-panel data-form">
      <h2>Mapeamento · {fileName}</h2>
      {demonstration&&<p className="notice">Prévia fictícia. O conteúdo deste Excel/PDF não foi extraído.</p>}
      {parsed&&<div className="goal-fields">
        {(Object.keys(labels) as (keyof typeof labels)[]).map(key=><label key={key}>Coluna de {labels[key]}
          <select value={mapping[key]} onChange={event=>{setMapping({...mapping,[key]:event.target.value});setRows([]);setCommitted(false);}}>
            <option value="-1">Escolha uma coluna</option>
            {parsed.headers.map((header,index)=><option key={header} value={String(index)}>{header}</option>)}
          </select>
        </label>)}
      </div>}
      <div className="goal-fields" onChange={()=>setCommitted(false)}>
        <label>Dimensão das linhas<select value={dimension} onChange={event=>setDimension(event.target.value)}>{dimensions.map(item=><option key={item.id}>{item.name}</option>)}</select></label>
        <label>Filial das linhas<select value={unitId} onChange={event=>setUnitId(event.target.value)}>
          <option value="all">Todas as unidades</option>{units.map(unit=><option key={unit.id} value={unit.id}>{unit.name}</option>)}
        </select></label>
        <label>Unidade de medida<input value={measureUnit} onChange={event=>setMeasureUnit(event.target.value)} maxLength={40}/></label>
        <label>Responsável<input value={responsible} onChange={event=>setResponsible(event.target.value)} maxLength={100}/></label>
      </div>
      {parsed&&<button type="button" className="primary-button" onClick={review}>Validar prévia</button>}
    </section>}
    {rows.length>0&&<section className="insight-panel">
      <header className="insight-heading"><div><h2>Revisão das linhas</h2><p>{valid.length} válidas · {rows.length-valid.length} rejeitadas · {scopeName(unitId,units)}</p></div></header>
      <p className="helper">Valores usam ponto ou vírgula decimal, sem separador de milhar. Um indicador já existente recebe uma nova versão quando seu valor ou origem muda.</p>
      <div className="import-rows">
        {reviewed.map((item,index)=><details key={item.row.line} className="import-row" open={!item.valid}>
          <summary>Linha {item.row.line} · {item.row.metric||'Sem indicador'} · {item.valid?'Válida':'Corrigir campos'}</summary>
          <div className="goal-fields data-form">
            {(Object.keys(labels) as (keyof typeof labels)[]).map(key=><label key={key}>{labels[key]}
              <input value={item.row[key]} maxLength={key==='metric'?100:40} onChange={event=>changeRow(index,key,event.target.value)}
                aria-invalid={Boolean(item.errors[key])} aria-describedby={item.errors[key]?`${id}-${index}-${key}`:undefined}/>
              {item.errors[key]&&<small className="data-field-error" id={`${id}-${index}-${key}`}>{item.errors[key]}</small>}
            </label>)}
          </div>
          {Object.entries(item.errors).filter(([key])=>!['metric','value','period'].includes(key)).map(([key,message])=><p key={key} className="data-field-error">{message}</p>)}
        </details>)}
      </div>
      <button type="button" className="primary-button" disabled={!valid.length||committed} onClick={commit}>Importar {valid.length} linhas válidas</button>
    </section>}
    <section className="insight-panel">
      <h2>Histórico de importações</h2>
      {workspace.state.imports.length===0&&<p className="helper">Nenhuma importação nesta sessão.</p>}
      <ol className="evidence-history">
        {workspace.state.imports.map(run=><li key={run.id}>
          <strong>{run.name} · versão {run.version} · {run.rejected?'Concluída com rejeições':'Concluída'}</strong>
          <p>{run.accepted} aceitas · {run.rejected} rejeitadas · {run.inserted} novas · {run.updated} atualizadas · {run.unchanged} sem alteração</p>
          <small>{run.id} · {dataTimestamp.format(new Date(run.at))} · Cuiabá</small>
          {run.rejectedRows.length>0&&<details className="goal-details">
            <summary>Consultar {run.rejectedRows.length} rejeições</summary>
            <ul>{run.rejectedRows.map(row=><li key={row.line}>Linha {row.line} · {row.metric||'Sem indicador'} · {row.errors.join(' ')}</li>)}</ul>
            <button type="button" className="secondary-button" onClick={()=>resume(run)}>Retomar correção da versão {run.version}</button>
          </details>}
        </li>)}
      </ol>
    </section>
  </div>;
}
