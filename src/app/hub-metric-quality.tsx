import { useEffect, useState, type FormEvent } from 'react';
import { approveMetricInterpretation, listMetricInterpretations, approveMetricAlert, listMetricAlerts, type MetricAlertRule, type AccessApiConfig, type AccessUnitDto, type MetricDto, type MetricInterpretation } from '@/lib/access-api';
import { currentInterpretations, metricCategories, metricCoverage, approvedAlerts, alertKinds } from '@/lib/metric-quality';
import { CommercialObservations } from './hub-commercial-observations';

export function MetricQuality({ config, records, units, canWrite }: {
  config: AccessApiConfig; records: MetricDto[]; units: AccessUnitDto[]; canWrite: boolean;
}) {
  const {baseUrl,tenantId}=config;
  const [catalog,setCatalog]=useState<MetricInterpretation[] | null>(null);
  const [rules,setRules]=useState<MetricAlertRule[]>([]);
  const [message,setMessage]=useState('');
  const [revision,setRevision]=useState(0);
  const [start,setStart]=useState('');
  const [end,setEnd]=useState('');
  const [unit,setUnit]=useState('');
  useEffect(()=>{
    let live=true;
    Promise.all([listMetricInterpretations({baseUrl,tenantId}),listMetricAlerts({baseUrl,tenantId})]).then(([rows,alerts])=>{if(live){setCatalog(rows);setRules(alerts);}})
      .catch(()=>{if(live)setMessage('Não foi possível consultar o catálogo aprovado.');});
    return ()=>{live=false;};
  },[baseUrl,tenantId,revision]);
  const valid=Boolean(start && end && start<=end);
  const allowed=units.filter(u=>!unit || u.id===unit).map(u=>u.id);
  const definitions=[...new Map(records.map(r=>[r.definitionId,r])).values()];
  async function approve(e: FormEvent<HTMLFormElement>) {
    e.preventDefault(); const f=new FormData(e.currentTarget);
    try {
      await approveMetricInterpretation(config,{definitionId:String(f.get('definition')),category:String(f.get('category')),
        grain:String(f.get('grain')),source:String(f.get('source')).trim(),description:String(f.get('description')).trim(),
        formulaReference:String(f.get('formula')).trim() || null});
      setMessage('Definição aprovada e versionada.'); setRevision(n=>n+1);
    } catch { setMessage('Não foi possível aprovar. Confira origem, granularidade e permissão.'); }
  }
  async function approveRule(e: FormEvent<HTMLFormElement>) {
    e.preventDefault(); const f=new FormData(e.currentTarget);
    try {
      await approveMetricAlert(config,{interpretationId:String(f.get('interpretation')),kind:String(f.get('kind')),
        comparison:String(f.get('comparison')),threshold:Number(f.get('threshold')),reason:String(f.get('reason')),
        nextStep:String(f.get('nextStep'))});
      setMessage('Critério aprovado. Para alterá-lo, publique nova versão da definição.'); setRevision(n=>n+1);
    } catch { setMessage('Não foi possível aprovar. Verifique o critério e se já existe uma regra para esta versão.'); }
  }
  return <section className="account-card">
    <h3>Qualidade e indicadores comerciais</h3>
    <CommercialObservations config={config} units={units} records={records} catalog={catalog ?? []} canWrite={canWrite} onSaved={()=>setRevision(n=>n+1)} />
    <p>Os avisos abaixo tratam cobertura de dados. Alertas comerciais exigem critérios aprovados.</p>
    <div className="data-form">
      <label>Início<input type="date" value={start} onChange={e=>setStart(e.target.value)} /></label>
      <label>Fim<input type="date" value={end} onChange={e=>setEnd(e.target.value)} /></label>
      <label>Filial<select value={unit} onChange={e=>setUnit(e.target.value)}><option value="">Todas as autorizadas</option>
        {units.map(u=><option key={u.id} value={u.id}>{u.name}</option>)}</select></label>
    </div>
    {!valid && <p>Selecione um período válido para verificar a cobertura.</p>}
    {catalog && Object.entries(metricCategories).map(([category,label])=>{
      const entries=currentInterpretations(catalog).filter(c=>c.category===category && (c.grain==='company' || c.grain==='unit') && (!unit || c.grain==='unit'));
      return <details key={category}><summary>{label}</summary>
        {!entries.length && <p>Indisponível. Nenhuma definição aprovada para esta categoria.</p>}
        {entries.map(c=>{
          const coverage=valid ? metricCoverage(c,records,start,end,allowed) : null;
          const name=definitions.find(d=>d.definitionId===c.definitionId)?.name ?? c.definitionId;
          return <article key={c.id}><strong>{name} · v{c.version}</strong>
            <p>{c.description} · {c.grain==='unit'?'Filial':'Empresa'} · origem {c.source}</p>
            <p>Referência da fórmula: {c.formulaReference ?? 'Não informada. Exibição de valores registrados.'}</p>
            {coverage?.warnings.map(w=><p key={w} role="status">Qualidade de dados · {w} Confira a fonte e complete o período.</p>)}
            {coverage && approvedAlerts(rules,c,coverage).map(({rule,value})=><p key={rule.id+value.id} role="status">
              Alerta aprovado · {alertKinds[rule.kind]} · {value.periodStart} a {value.periodEnd} · {c.source} ·
              {' '}{value.unitId ? units.find(u=>u.id===value.unitId)?.name ?? 'Filial' : 'Empresa'} · valor {value.value} {value.measureUnit}.
              {' '}{rule.reason} Próximo passo: {rule.nextStep}</p>)}
            {coverage?.values.map(r=><p key={r.id}>{r.unitId ? units.find(u=>u.id===r.unitId)?.name ?? 'Filial' : 'Empresa'} ·
              {' '}{r.periodStart} a {r.periodEnd} · {r.value} {r.measureUnit} · atualizado {r.createdAt.slice(0,10)}</p>)}
          </article>;
        })}
      </details>;
    })}
    {canWrite && <details><summary>Aprovar definição de indicador</summary>
      <form className="data-form" onSubmit={approve}>
        <label>Indicador registrado<select name="definition" required><option value="">Selecione</option>
          {definitions.map(d=><option key={d.definitionId} value={d.definitionId}>{d.name} · {d.measureUnit}</option>)}</select></label>
        <label>Categoria<select name="category">{Object.entries(metricCategories).map(([k,v])=><option key={k} value={k}>{v}</option>)}</select></label>
        <label>Granularidade<select name="grain"><option value="company">Empresa</option><option value="unit">Filial</option><option value="seller">Vendedor</option><option value="product">Produto</option></select></label>
        <label>Origem exata<input name="source" required maxLength={160} /></label>
        <label>Definição aprovada<textarea name="description" required maxLength={2000} /></label>
        <label>Referência da fórmula, se houver<input name="formula" maxLength={1000} /></label>
        <button>Aprovar e versionar</button>
      </form></details>}
    {canWrite && <details><summary>Aprovar critério de alerta comercial</summary>
      <form className="data-form" onSubmit={approveRule}>
        <label>Definição<select name="interpretation" required><option value="">Selecione</option>
          {currentInterpretations(catalog ?? []).filter(c=>c.grain==='company' || c.grain==='unit').map(c=><option key={c.id} value={c.id}>{c.category} · {c.source} · v{c.version}</option>)}</select></label>
        <label>Tipo<select name="kind">{Object.entries(alertKinds).map(([k,v])=><option key={k} value={k}>{v}</option>)}</select></label>
        <label>Comparação<select name="comparison"><option value="lt">Menor que</option><option value="gt">Maior que</option><option value="eq">Igual a</option></select></label>
        <label>Limite aprovado<input name="threshold" type="number" step="any" required /></label>
        <label>Motivo<textarea name="reason" required maxLength={1000} /></label>
        <label>Próximo passo<textarea name="nextStep" required maxLength={1000} /></label>
        <button>Aprovar critério</button></form></details>}
    {message && <p role="status">{message}</p>}
  </section>;
}
