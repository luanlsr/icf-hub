import { useState, type FormEvent } from 'react';
import { dataTimestamp, scopeName, type Provider } from '@/lib/data-workspace';
import type { BusinessUnit } from './hub-company-setup';
import type { DataWorkspace } from './use-data-workspace';

const providers: Provider[] = ['Kommo','Reportei'];
export function IntegrationWorkspace({ workspace, units, companyName }: {
  workspace:DataWorkspace; units:BusinessUnit[]; companyName:string;
}) {
  return <div className="hub-dashboard data-workspace">
    <section className="insight-panel">
      <h2>Integrações · {companyName}</h2>
      <p className="helper">Simulação local de autorização e sincronização. Os indicadores gerados são fictícios e ficam na sessão.</p>
    </section>
    <div className="insight-grid">
      {providers.map(provider=><Connector key={provider} provider={provider} workspace={workspace} units={units}/>)}
    </div>
    <section className="insight-panel">
      <h2>Execuções e reprocessamento</h2>
      {workspace.state.syncs.length===0&&<p className="helper">Autorize uma conexão e sincronize um período para acompanhar a execução.</p>}
      <ol className="evidence-history">
        {workspace.state.syncs.map(run=>{
          const connection = workspace.state.connections.find(item=>item.provider===run.provider);
          const busy = workspace.state.syncs.some(item=>item.provider===run.provider&&item.state==='running');
          const canRetry = connection?.state==='authorized'&&connection.unitId===run.unitId&&!busy;
          return <li key={run.id} className="sync-execution">
            <strong>{run.provider} · {run.period} · {scopeName(run.unitId,units)} · {run.state==='running'?'Processando':run.state==='success'?'Concluída':'Falha'}</strong>
            <p>Início {dataTimestamp.format(new Date(run.startedAt))}{run.endedAt&&` · fim ${dataTimestamp.format(new Date(run.endedAt))}`} · Cuiabá</p>
            {run.state==='running'&&<progress aria-label={`Sincronização simulada ${run.provider}`}/>}
            {run.result&&<p>{run.result.inserted} novos · {run.result.updated} atualizados · {run.result.unchanged} sem alteração</p>}
            {run.error&&<p className="data-field-error">{run.error}</p>}
            <small>Execução {run.id}{run.retryOf&&` · nova tentativa de ${run.retryOf}`}</small>
            {run.state==='error'&&<>
              <button type="button" className="secondary-button" disabled={!canRetry}
                onClick={()=>workspace.synchronize(run.provider,run.period,run.unitId,false,run.id)}>Reprocessar exemplo {run.provider}</button>
              {!canRetry&&<p className="helper">Aguarde a execução atual ou autorize novamente esta conexão no mesmo escopo para repetir.</p>}
            </>}
          </li>;
        })}
      </ol>
    </section>
  </div>;
}

function Connector({ provider,workspace,units }: {
  provider:Provider;workspace:DataWorkspace;units:BusinessUnit[];
}) {
  const connection = workspace.state.connections.find(item=>item.provider===provider);
  const busy = workspace.state.syncs.some(run=>run.provider===provider&&run.state==='running');
  const [ownership,setOwnership] = useState<'individual'|'central'>('individual');
  const [unitId,setUnitId] = useState('all');
  const [feedback,setFeedback] = useState('');
  const [failure,setFailure] = useState(false);
  function authorize(state:'authorized'|'denied') {
    workspace.connect({provider,ownership,unitId,state});
    setFeedback(state==='authorized'?'Conexão demonstrativa autorizada.':'Acesso insuficiente simulado. Reveja a conta e tente autorizar novamente.');
  }
  function sync(event:FormEvent<HTMLFormElement>) {
    event.preventDefault();
    if (connection?.state!=='authorized'||busy) return;
    const period = String(new FormData(event.currentTarget).get('period')??'');
    if (!/^\d{4}-(0[1-9]|1[0-2])$/.test(period)) {setFeedback('Escolha um mês de referência válido.');return;}
    workspace.synchronize(provider,period,connection.unitId,failure);
    setFeedback('Execução simulada iniciada. Consulte o histórico abaixo.');
  }
  return <section className="insight-panel connector-panel">
    <header className="insight-heading">
      <h2>{provider}</h2><span className="pill">{connection?.state==='authorized'?'Autorizada · demo':connection?.state==='denied'?'Acesso recusado':connection?.state==='revoked'?'Desconectada':'Não conectada'}</span>
    </header>
    <p className="helper">{provider==='Kommo'?'Dados comerciais de exemplo.':'Indicadores de marketing de exemplo.'}</p>
    <details className="goal-details" open={connection?.state!=='authorized'}>
      <summary>Configurar autorização demonstrativa</summary>
      <div className="data-form">
        <fieldset disabled={busy}>
          <legend>Titularidade e escopo</legend>
          <label>Modelo de conta<select value={ownership} onChange={event=>setOwnership(event.target.value as 'individual'|'central')}>
            <option value="individual">Conta individual da empresa</option><option value="central">Conta central da iLimit</option>
          </select></label>
          <label>Filial<select value={unitId} onChange={event=>setUnitId(event.target.value)}>
            <option value="all">Todas as unidades</option>{units.map(unit=><option key={unit.id} value={unit.id}>{unit.name}</option>)}
          </select></label>
          <div className="priority-actions">
            <button type="button" className="primary-button" onClick={()=>authorize('authorized')}>Autorizar exemplo {provider}</button>
            <button type="button" className="secondary-button" onClick={()=>authorize('denied')}>Simular acesso insuficiente</button>
          </div>
        </fieldset>
      </div>
    </details>
    {connection?.state==='authorized'&&<>
      <p>{connection.ownership==='central'?'Conta central da iLimit':'Conta individual da empresa'} · {scopeName(connection.unitId,units)}</p>
      <p className="helper">Autorização registrada em {dataTimestamp.format(new Date(connection.at))} · Cuiabá</p>
      <form className="data-form goal-form" aria-label={`Sincronizar exemplo ${provider}`} onSubmit={sync}>
        <label>Período<input type="month" name="period" required/></label>
        <label className="data-checkbox"><input type="checkbox" checked={failure} onChange={event=>setFailure(event.target.checked)} disabled={busy}/>Simular falha nesta execução</label>
        <button type="submit" className="primary-button" disabled={busy}>{busy?'Processando…':`Sincronizar exemplo ${provider}`}</button>
      </form>
      <button type="button" className="secondary-button" disabled={busy} onClick={()=>{
        workspace.connect({...connection,state:'revoked'});
        setFeedback('Conexão demonstrativa encerrada. O histórico e os dados anteriores foram mantidos.');
      }}>Desconectar exemplo {provider}</button>
    </>}
    <p className="goal-feedback" role="status">{feedback}</p>
  </section>;
}
