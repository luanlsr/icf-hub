import { useId, useState, type FormEvent } from 'react';
import { dimensions } from '@/lib/mock';
import {
  dataTimestamp, mergeMetrics, metricErrors, parseMetricValue, scopeName,
  type MetricDraft, type MetricRecord,
} from '@/lib/data-workspace';
import type { BusinessUnit } from './hub-company-setup';
import type { DataWorkspace } from './use-data-workspace';
import { ImportWorkspace } from './hub-import-workspace';
import { FunnelImport } from './hub-funnel-import';
import './hub-data.css';

export function DataWorkspaceView({ workspace, units, companyName, onManual }: {
  workspace: DataWorkspace;
  units: BusinessUnit[];
  companyName: string;
  onManual: (draft: MetricDraft) => void;
}) {
  const [section,setSection] = useState('Registros');
  return <div className="hub-dashboard data-workspace">
    <section className="insight-panel">
      <h2>Base de dados · {companyName}</h2>
      <p className="helper">{workspace.state.records.length} indicadores na sessão. Novas versões preservam a origem dos registros anteriores.</p>
      <div className="dashboard-tabs" role="group" aria-label="Áreas de dados">
        {['Registros','Entrada manual','Importar arquivos','Planilha do funil'].map(label=><button type="button" key={label}
          aria-pressed={section===label} onClick={()=>setSection(label)}>{label}</button>)}
      </div>
    </section>
    {section==='Entrada manual'&&<section className="insight-panel">
      <h2>Nova métrica</h2><MetricForm units={units} records={workspace.state.records} onSave={onManual}/>
    </section>}
    {section==='Registros'&&<MetricRecords records={workspace.state.records} units={units} onSave={onManual}/>}
    {section==='Importar arquivos'&&<ImportWorkspace workspace={workspace} units={units}/>}
    {section==='Planilha do funil'&&<FunnelImport units={units}/>}
  </div>;
}

function MetricForm({ units, records, initial, onSave }: {
  units: BusinessUnit[]; records: MetricRecord[]; initial?: MetricDraft; onSave:(draft:MetricDraft)=>void;
}) {
  const formId = useId();
  const [errors,setErrors] = useState<ReturnType<typeof metricErrors>>({});
  const [pending,setPending] = useState<MetricDraft | null>(null);
  const [feedback,setFeedback] = useState('');
  function save(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const form = event.currentTarget;
    const fields = new FormData(form);
    const draft: MetricDraft = {
      metric:initial?.metric??String(fields.get('metric')??'').trim(),
      dimension:initial?.dimension??String(fields.get('dimension')),
      period:initial?.period??String(fields.get('period')),
      unitId:initial?.unitId??String(fields.get('unitId')),
      value:parseMetricValue(String(fields.get('value')??'')),
      measureUnit:String(fields.get('measureUnit')??'').trim(),
      responsible:String(fields.get('responsible')??'').trim(),
    };
    const invalid = metricErrors(draft,['all',...units.map(unit=>unit.id)]);
    setErrors(invalid);
    if (Object.keys(invalid).length) {
      const name = Object.keys(invalid)[0];
      (form.elements.namedItem(name) as HTMLElement | null)?.focus();
      return;
    }
    const companyId = records[0]?.companyId??'preview';
    const result = mergeMetrics(records,companyId,[draft],{kind:'manual',name:'Entrada manual',reference:'preview'},'').result;
    if (result.unchanged) {setFeedback('Este valor já está registrado com a mesma origem.');return;}
    if (result.updated) {setPending(draft);setFeedback('Já existe uma métrica para este escopo e período. Confirme o registro de uma nova versão.');return;}
    onSave(draft);
    form.reset();
    setFeedback('Métrica registrada nesta sessão.');
  }
  const fieldError = (name: keyof MetricDraft) => errors[name]&&<small id={`${formId}-${name}`} className="data-field-error">{errors[name]}</small>;
  const accessibility = (name: keyof MetricDraft) => ({'aria-invalid':Boolean(errors[name]),'aria-describedby':errors[name]?`${formId}-${name}`:undefined});
  return <>
    <form className="data-form goal-form" aria-label={initial?'Registrar nova versão da métrica':'Inserir métrica manual'} onSubmit={save}
      onInput={()=>{setErrors({});setPending(null);setFeedback('');}}>
      <p className="helper">Todos os campos são obrigatórios. Valores aceitam ponto ou vírgula decimal, sem separador de milhar.</p>
      <div className="goal-fields">
        <label>Indicador<input name="metric" defaultValue={initial?.metric} disabled={Boolean(initial)} maxLength={100} required {...accessibility('metric')}/>{fieldError('metric')}</label>
        <label>Dimensão<select name="dimension" defaultValue={initial?.dimension} disabled={Boolean(initial)} {...accessibility('dimension')}>
          {dimensions.map(item=><option key={item.id}>{item.name}</option>)}
        </select>{fieldError('dimension')}</label>
        <label>Período<input name="period" type="month" defaultValue={initial?.period} disabled={Boolean(initial)} required {...accessibility('period')}/>{fieldError('period')}</label>
        <label>Filial<select name="unitId" defaultValue={initial?.unitId??'all'} disabled={Boolean(initial)} {...accessibility('unitId')}>
          <option value="all">Todas as unidades</option>{units.map(unit=><option key={unit.id} value={unit.id}>{unit.name}</option>)}
        </select>{fieldError('unitId')}</label>
        <label>Valor<input name="value" inputMode="decimal" defaultValue={initial?.value} required maxLength={40} {...accessibility('value')}/>{fieldError('value')}</label>
        <label>Unidade de medida<input name="measureUnit" defaultValue={initial?.measureUnit} placeholder="Ex.: R$, pedidos, horas" maxLength={40} required {...accessibility('measureUnit')}/>{fieldError('measureUnit')}</label>
        <label>Responsável<input name="responsible" defaultValue={initial?.responsible??'Usuário demonstrativo'} maxLength={100} required {...accessibility('responsible')}/>{fieldError('responsible')}</label>
      </div>
      <button type="submit" className="primary-button">Validar e salvar métrica</button>
    </form>
    <p className="goal-feedback" role="status">{feedback}</p>
    {pending&&<div className="priority-actions">
      <button type="button" className="secondary-button" onClick={()=>{onSave(pending);setPending(null);setFeedback('Nova versão registrada. O histórico anterior foi preservado.');}}>Confirmar nova versão</button>
      <button type="button" className="secondary-button" onClick={()=>{setPending(null);setFeedback('Alteração cancelada.');}}>Cancelar alteração</button>
    </div>}
  </>;
}

function MetricRecords({ records, units, onSave }: {
  records:MetricRecord[]; units:BusinessUnit[]; onSave:(draft:MetricDraft)=>void;
}) {
  const [query,setQuery] = useState('');
  const [unitId,setUnitId] = useState('*');
  const [dimension,setDimension] = useState('*');
  const [source,setSource] = useState('*');
  const [period,setPeriod] = useState('');
  const visible = records.filter(record=>{
    const latest = record.versions[0];
    return latest.metric.toLocaleLowerCase('pt-BR').includes(query.toLocaleLowerCase('pt-BR'))
      && (unitId==='*'||latest.unitId===unitId)&&(dimension==='*'||latest.dimension===dimension)
      && (source==='*'||latest.source.kind===source)&&(!period||latest.period===period);
  });
  return <>
    <search className="insight-panel data-form goal-fields" aria-label="Filtrar registros">
      <label>Buscar indicador<input type="search" value={query} onChange={event=>setQuery(event.target.value)}/></label>
      <label>Filial<select value={unitId} onChange={event=>setUnitId(event.target.value)}>
        <option value="*">Todos os escopos</option><option value="all">Registros consolidados</option>
        {units.map(unit=><option key={unit.id} value={unit.id}>{unit.name}</option>)}
      </select></label>
      <label>Dimensão<select value={dimension} onChange={event=>setDimension(event.target.value)}>
        <option value="*">Todas</option>{dimensions.map(item=><option key={item.id}>{item.name}</option>)}
      </select></label>
      <label>Origem<select value={source} onChange={event=>setSource(event.target.value)}>
        <option value="*">Todas as origens</option><option value="manual">Entrada manual</option><option value="file">Arquivo</option><option value="connector">Conector demonstrativo</option>
      </select></label>
      <label>Período<input type="month" value={period} onChange={event=>setPeriod(event.target.value)}/></label>
    </search>
    {visible.length===0&&<p className="helper" role="status">Nenhum registro para este filtro.</p>}
    {visible.map(record=>{
      const latest = record.versions[0];
      return <article className="insight-panel data-record" key={record.id}>
        <header className="insight-heading">
          <div><h2>{latest.metric}</h2><p>{latest.dimension} · {latest.period} · {scopeName(latest.unitId,units)}</p></div>
          <strong>{new Intl.NumberFormat('pt-BR').format(latest.value)} {latest.measureUnit}</strong>
        </header>
        <p className="helper">Origem atual · {latest.source.name} · {latest.responsible} · {dataTimestamp.format(new Date(latest.at))} · Cuiabá</p>
        <details className="goal-details"><summary>Histórico e origem ({record.versions.length} versões)</summary>
          <ol className="evidence-history">{record.versions.map((version,index)=><li key={`${version.at}-${index}`}>
            <strong>{index===0?'Atual':'Histórico'} · {version.value} {version.measureUnit}</strong>
            <p>{version.source.name}{version.source.version&&` · arquivo versão ${version.source.version}`} · referência {version.source.reference}</p>
            <small>{version.period} · {scopeName(version.unitId,units)} · {version.responsible} · {dataTimestamp.format(new Date(version.at))} · Cuiabá</small>
          </li>)}</ol>
        </details>
        <details className="goal-details"><summary>Registrar nova versão manual</summary>
          <MetricForm records={records} units={units} initial={latest} onSave={onSave}/>
        </details>
      </article>;
    })}
  </>;
}
