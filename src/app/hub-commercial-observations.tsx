import { useEffect, useState, type FormEvent } from 'react';
import { commercialObservations, saveCommercialObservation, type AccessApiConfig, type AccessUnitDto,
  type CommercialObservation, type MetricDto, type MetricInterpretation } from '@/lib/access-api';
import { latestCommercialObservations } from '@/lib/commercial-observations';
import { currentInterpretations } from '@/lib/metric-quality';

export function CommercialObservations({config,units,records,catalog,canWrite,onSaved}: {
  config:AccessApiConfig; units:AccessUnitDto[]; records:MetricDto[]; catalog:MetricInterpretation[]; canWrite:boolean; onSaved:()=>void;
}) {
  const {baseUrl,tenantId}=config;
  const [rows,setRows]=useState<CommercialObservation[] | null>(null);
  const [grain,setGrain]=useState('seller');
  const [unit,setUnit]=useState('');
  const [message,setMessage]=useState('');
  const [revision,setRevision]=useState(0);
  const [busy,setBusy]=useState(false);
  useEffect(()=>{
    let live=true;
    commercialObservations({baseUrl,tenantId}).then(data=>{if(live)setRows(data);})
      .catch(()=>{if(live)setMessage('Não foi possível consultar os indicadores individuais.');});
    return ()=>{live=false;};
  },[baseUrl,tenantId,revision]);
  const definitions=[...new Map(records.map(r=>[r.definitionId,r])).values()];
  const visible=latestCommercialObservations(rows ?? []).filter(r=>r.grain===grain && (!unit || r.unitId===unit));
  async function submit(e:FormEvent<HTMLFormElement>) {
    e.preventDefault();
    if(!rows || busy)return;
    const f=new FormData(e.currentTarget);
    const value=String(f.get('value')).trim().replace(',','.');
    const input={definitionId:String(f.get('definition')),unitId:String(f.get('unitId')),grain,
      subjectKey:String(f.get('key')).trim(),subjectLabel:String(f.get('label')).trim(),source:String(f.get('source')).trim(),
      value,periodStart:String(f.get('start')),periodEnd:String(f.get('end')),expectedVersion:0};
    if(!/^[+-]?\d+(\.\d{1,8})?$/.test(value) || input.periodEnd<input.periodStart) {
      setMessage('Confira o valor e o período.');return;
    }
    input.expectedVersion=Math.max(0,...rows.filter(r=>r.definitionId===input.definitionId && r.unitId===input.unitId &&
      r.grain===grain && r.subjectKey===input.subjectKey && r.source===input.source &&
      r.periodStart===input.periodStart && r.periodEnd===input.periodEnd).map(r=>r.version));
    setBusy(true);
    try {
      await saveCommercialObservation(config,input);
      setMessage('Observação registrada com histórico.');setRevision(n=>n+1);onSaved();
    } catch {setMessage('Não foi possível salvar. Atualize os dados e confira os campos.');setRevision(n=>n+1);}
    finally {setBusy(false);}
  }
  return <section className="account-card"><h3>Indicadores por vendedor e produto</h3>
    <p>Observações individuais por filial e origem. Use códigos internos pseudonimizados.</p>
    <div className="data-form">
      <label>Visão<select value={grain} onChange={e=>setGrain(e.target.value)}><option value="seller">Vendedor</option><option value="product">Produto</option></select></label>
      <label>Filial<select value={unit} onChange={e=>setUnit(e.target.value)}><option value="">Todas as autorizadas</option>
        {units.map(u=><option key={u.id} value={u.id}>{u.name}</option>)}</select></label>
    </div>
    {rows && !visible.length && <p>Nenhuma observação disponível nesta visão.</p>}
    <ul>{visible.map(r=><li key={r.id}><strong>{r.subjectLabel} · {definitions.find(d=>d.definitionId===r.definitionId)?.name ?? r.definitionId}</strong>
      <span> · {r.value} {definitions.find(d=>d.definitionId===r.definitionId)?.measureUnit} · {units.find(u=>u.id===r.unitId)?.name ?? 'Filial'}
        {' '}· {r.periodStart} a {r.periodEnd} · {r.source} · v{r.version}</span>
      {currentInterpretations(catalog).filter(c=>c.definitionId===r.definitionId && c.grain===r.grain && c.source===r.source)
        .map(c=><p key={c.id}>{c.description} · {c.formulaReference ?? 'Sem referência de fórmula'}</p>)}
    </li>)}</ul>
    <p>A cobertura total por vendedor ou produto depende de um cadastro de referência aprovado.</p>
    {canWrite && <details><summary>Registrar observação individual</summary>
      <form className="data-form" onSubmit={submit}>
        <label>Indicador registrado<select name="definition" required><option value="">Selecione</option>
          {definitions.map(d=><option key={d.definitionId} value={d.definitionId}>{d.name} · {d.measureUnit}</option>)}</select></label>
        <label>Filial<select name="unitId" required><option value="">Selecione</option>{units.map(u=><option key={u.id} value={u.id}>{u.name}</option>)}</select></label>
        <label>Código do {grain==='seller'?'vendedor':'produto'}<input name="key" required maxLength={120}/></label>
        <label>Rótulo pseudonimizado<input name="label" required maxLength={160}/></label>
        <label>Origem<input name="source" required maxLength={160}/></label>
        <label>Valor<input name="value" inputMode="decimal" required/></label>
        <label>Início<input name="start" type="date" required/></label><label>Fim<input name="end" type="date" required/></label>
        <button disabled={busy || !rows}>Salvar observação</button>
      </form></details>}
    {message && <p role="status">{message}</p>}
  </section>;
}
