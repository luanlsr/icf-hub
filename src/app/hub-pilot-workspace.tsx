import { useState, type FormEvent } from 'react';
import type { CommercialPilotCandidate, CommercialSourceProof } from '@/lib/commercial-pilot';
import { pilotCandidateBlockers } from '@/lib/commercial-pilot';
import type { BusinessUnit } from './hub-company-setup';
import { useDemoState } from './use-demo-state';
import { PilotCycle } from './hub-pilot-cycle';
import { LaunchGates } from './hub-launch-gates';
import './hub-pilot.css';

const timestamp = new Intl.DateTimeFormat('pt-BR', { dateStyle: 'short', timeStyle: 'short', timeZone: 'America/Cuiaba' });

export function PilotWorkspace({ units }: { units: BusinessUnit[] }) {
  const [candidates, setCandidates] = useDemoState<CommercialPilotCandidate[]>('pilotCandidates');
  const [sourceProofs, setSourceProofs] = useDemoState<CommercialSourceProof[]>('commercialSourceProofs');
  const [editingId, setEditingId] = useState<string | null>(null);
  const [proofEditingId, setProofEditingId] = useState<string | null>(null);
  const [feedback, setFeedback] = useState('');
  const [proofFeedback, setProofFeedback] = useState('');
  const editing = candidates.find(candidate => candidate.id === editingId);
  const proofEditing = sourceProofs.find(proof => proof.id === proofEditingId);

  function save(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const fields = new FormData(event.currentTarget);
    const name = String(fields.get('name') ?? '').trim();
    if (!name) {
      setFeedback('Informe um nome fictício para identificar a candidata.');
      return;
    }
    const record: CommercialPilotCandidate = {
      id: editing?.id ?? crypto.randomUUID(), name,
      responsible: String(fields.get('responsible') ?? '').trim(),
      unitIds: fields.getAll('unitIds').map(String),
      hasFunnelStages: fields.get('hasFunnelStages') === 'on',
      hasDatedSales: fields.get('hasDatedSales') === 'on',
      linksLeadToSale: fields.get('linksLeadToSale') === 'on',
      hasHistoricalData: fields.get('hasHistoricalData') === 'on',
      canExport: fields.get('canExport') === 'on',
      weeklyCheckIn: fields.get('weeklyCheckIn') === 'on',
      authorized: fields.get('authorized') === 'on',
      analysisScope: fields.get('analysisScope') === 'reduced' ? 'reduced' : 'full',
      reducedScopeApproved: fields.get('reducedScopeApproved') === 'on',
      reducedScopeApprover: String(fields.get('reducedScopeApprover') ?? '').trim(),
      reducedScopeReason: String(fields.get('reducedScopeReason') ?? '').trim(),
      decisionMaker: String(fields.get('decisionMaker') ?? '').trim(),
      decision: 'candidate', decisionNote: String(fields.get('decisionNote') ?? '').trim(), updatedAt: new Date().toISOString(),
    };
    setCandidates(current => [record, ...current.filter(candidate => candidate.id !== record.id && candidate.name.toLocaleLowerCase() !== name.toLocaleLowerCase())]);
    setEditingId(record.id);
    setFeedback('Avaliação da candidata salva somente neste navegador.');
  }

  function selectCandidate(candidate: CommercialPilotCandidate) {
    const blockers = pilotCandidateBlockers(candidate);
    if (blockers.length) {
      setFeedback(`Seleção bloqueada: ${blockers.join(' ')}`);
      return;
    }
    setCandidates(current => current.map(item => ({ ...item, decision: item.id === candidate.id ? 'selected' : item.decision === 'selected' ? 'candidate' : item.decision, updatedAt: item.id === candidate.id ? new Date().toISOString() : item.updatedAt })));
    setFeedback(`${candidate.name} registrada como candidata selecionada. Isso não inicia o piloto.`);
  }

  function declineCandidate(candidate: CommercialPilotCandidate) {
    setCandidates(current => current.map(item => item.id === candidate.id ? { ...item, decision: 'declined', updatedAt: new Date().toISOString() } : item));
    setFeedback(`Decisão registrada para ${candidate.name}.`);
  }

  function saveSourceProof(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const fields = new FormData(event.currentTarget);
    const sourceName = String(fields.get('sourceName') ?? '').trim();
    const reviewer = String(fields.get('reviewer') ?? '').trim();
    if (!sourceName || !reviewer) {
      setProofFeedback('Informe o nome da fonte e quem registrou a avaliação.');
      return;
    }
    const proof: CommercialSourceProof = {
      id: proofEditing?.id ?? crypto.randomUUID(), sourceName,
      category: fields.get('category') === 'media' ? 'media' : 'sales_crm',
      accountModel: fields.get('accountModel') === 'client' ? 'client' : 'ilimit',
      operator: String(fields.get('operator') ?? '').trim(),
      accessAuthorizer: String(fields.get('accessAuthorizer') ?? '').trim(),
      fields: { leads: fields.get('leads') === 'on', stages: fields.get('stages') === 'on', datedSales: fields.get('datedSales') === 'on', unit: fields.get('unit') === 'on', origin: fields.get('origin') === 'on', cancellations: fields.get('cancellations') === 'on', leadSaleLink: fields.get('leadSaleLink') === 'on' },
      historicalMonths: String(fields.get('historicalMonths') ?? '').trim(),
      paginationAndLimits: String(fields.get('paginationAndLimits') ?? '').trim(),
      readOnlyAvailable: fields.get('readOnlyAvailable') === 'on',
      revocationDocumented: fields.get('revocationDocumented') === 'on',
      syntheticReconciliation: fields.get('syntheticReconciliation') === 'on',
      reviewer, notes: String(fields.get('notes') ?? '').trim(), recordedAt: new Date().toISOString(),
    };
    setSourceProofs(current => [proof, ...current.filter(item => item.id !== proof.id)]);
    setProofEditingId(proof.id);
    setProofFeedback('Prova sintética registrada no navegador. Nenhuma integração real foi criada.');
  }

  return <div className="hub-dashboard pilot-workspace">
    <section className="insight-panel pilot-intro">
      <p className="eyebrow">Épico 15 · demonstração com dados fictícios</p>
      <h2>Avaliar candidata ao piloto</h2>
      <p className="helper">Registre responsáveis, unidades, disponibilidade de dados e autorização antes de escolher a candidata. RD é citada nas diretrizes como possibilidade, mas não fica selecionada automaticamente.</p>
      <button type="button" className="secondary-button" onClick={() => { setEditingId(null); setFeedback(''); }}>Nova avaliação</button>
    </section>
    <section className="insight-panel">
      <h2>{editing ? `Editar avaliação · ${editing.name}` : 'Critérios da candidata'}</h2>
      <form key={editing?.id ?? 'new-candidate'} className="pilot-form data-form" onSubmit={save}>
        <div className="pilot-form-grid">
          <label>Nome fictício para a avaliação<input name="name" defaultValue={editing?.name} maxLength={100} placeholder="Ex.: Loja piloto de demonstração" required /></label>
          <label>Responsável ativo<input name="responsible" defaultValue={editing?.responsible} maxLength={100} placeholder="Pessoa que acompanhará a rotina" /></label>
        </div>
        <fieldset><legend>Unidades no recorte</legend><div className="pilot-check-grid">{units.map(unit => <label key={unit.id}><input type="checkbox" name="unitIds" value={unit.id} defaultChecked={editing?.unitIds.includes(unit.id)}/> {unit.name}</label>)}</div></fieldset>
        <fieldset><legend>Dados e rotina disponíveis</legend><div className="pilot-check-grid">
          <label><input type="checkbox" name="hasFunnelStages" defaultChecked={editing?.hasFunnelStages}/> Etapas recuperáveis do funil</label>
          <label><input type="checkbox" name="hasDatedSales" defaultChecked={editing?.hasDatedSales}/> Vendas com data</label>
          <label><input type="checkbox" name="linksLeadToSale" defaultChecked={editing?.linksLeadToSale}/> Vínculo lead–venda recuperável</label>
          <label><input type="checkbox" name="hasHistoricalData" defaultChecked={editing?.hasHistoricalData}/> Histórico recuperável</label>
          <label><input type="checkbox" name="canExport" defaultChecked={editing?.canExport}/> Exportação padronizada possível</label>
          <label><input type="checkbox" name="weeklyCheckIn" defaultChecked={editing?.weeklyCheckIn}/> Conferência semanal disponível</label>
          <label><input type="checkbox" name="authorized" defaultChecked={editing?.authorized}/> Autorização de compartilhamento recebida</label>
        </div></fieldset>
        <label>Recorte de análise<select name="analysisScope" defaultValue={editing?.analysisScope ?? 'full'}><option value="full">Conversão completa do lead à venda</option><option value="reduced">Recorte reduzido: volume e qualidade, sem conclusão de conversão</option></select></label>
        <fieldset><legend>Aprovação adicional para recorte reduzido</legend><div className="pilot-check-grid">
          <label><input type="checkbox" name="reducedScopeApproved" defaultChecked={editing?.reducedScopeApproved}/> A iLimit aprovou este recorte</label>
        </div>
        <div className="pilot-form-grid">
          <label>Aprovador iLimit<input name="reducedScopeApprover" defaultValue={editing?.reducedScopeApprover} maxLength={100} /></label>
          <label>Motivo e limitações<textarea name="reducedScopeReason" defaultValue={editing?.reducedScopeReason} maxLength={500} rows={2} /></label>
        </div></fieldset>
        <fieldset><legend>Decisão da iLimit sobre a candidata</legend><div className="pilot-form-grid">
          <label>Responsável pela decisão<input name="decisionMaker" defaultValue={editing?.decisionMaker} maxLength={100} placeholder="Aprovador iLimit" /></label>
          <label>Justificativa e restrições do escopo<textarea name="decisionNote" defaultValue={editing?.decisionNote} maxLength={500} rows={2} placeholder="Registre a justificativa da escolha e o que ficou fora do piloto." /></label>
        </div></fieldset>
        <button type="submit" className="primary-button">Salvar avaliação fictícia</button>
      </form>
      {feedback && <p className="goal-feedback" role="status">{feedback}</p>}
    </section>
    <section className="pilot-candidates" aria-label="Avaliações de candidatas">
      {candidates.length === 0 && <p className="insight-panel helper">Nenhuma candidata avaliada. Crie um registro fictício para começar.</p>}
      {candidates.map(candidate => {
        const blockers = pilotCandidateBlockers(candidate);
        const unitNames = candidate.unitIds.map(id => units.find(unit => unit.id === id)?.name).filter((name): name is string => Boolean(name));
        return <article key={candidate.id} className="insight-panel pilot-candidate-card">
          <header><div><span className={`pill ${candidate.decision === 'selected' ? 'pilot-selected' : ''}`}>{candidate.decision === 'selected' ? 'Candidata selecionada' : candidate.decision === 'declined' ? 'Encerrada' : 'Em avaliação'}</span><h3>{candidate.name}</h3></div><small>{timestamp.format(new Date(candidate.updatedAt))} · Cuiabá</small></header>
          <dl><div><dt>Responsável</dt><dd>{candidate.responsible || 'Não definido'}</dd></div><div><dt>Unidades</dt><dd>{unitNames.length ? unitNames.join(', ') : 'Nenhuma unidade selecionada'}</dd></div><div><dt>Recorte</dt><dd>{candidate.analysisScope === 'full' ? 'Conversão completa' : 'Reduzido: volume e qualidade'}</dd></div><div><dt>Decisão iLimit</dt><dd>{candidate.decisionMaker || 'Aguardando responsável'}{candidate.decisionNote ? ` · ${candidate.decisionNote}` : ''}</dd></div></dl>
          {blockers.length ? <div className="pilot-blockers"><strong>Bloqueios antes da seleção</strong><ul>{blockers.map(item => <li key={item}>{item}</li>)}</ul></div> : <p className="status-good">Critérios de prontidão registrados. A seleção continua dependendo da decisão da iLimit.</p>}
          {candidate.decision === 'selected' && <p className="notice">A candidata está selecionada no mock. O piloto de quatro semanas não foi iniciado.</p>}
          <div className="pilot-card-actions"><button type="button" className="secondary-button" onClick={() => { setEditingId(candidate.id); setFeedback(''); }}>Editar</button><button type="button" className="secondary-button" disabled={blockers.length > 0} onClick={() => selectCandidate(candidate)}>Selecionar candidata</button><button type="button" className="secondary-button" onClick={() => declineCandidate(candidate)}>Encerrar avaliação</button></div>
        </article>;
      })}
    </section>
    {(() => { const selected = candidates.find(candidate => candidate.decision === 'selected'); return selected ? <PilotCycle candidateId={selected.id} candidateName={selected.name}/> : null; })()}
    <LaunchGates />
    <section className="insight-panel pilot-source-proof">
      <p className="eyebrow">Épico 16 · sem credenciais</p>
      <h2>Prova técnica de fonte</h2>
      <p className="helper">Registre capacidades documentadas ou verificadas com dados sintéticos. Isso não comprova acesso real, não autoriza compartilhamento e não ativa um conector.</p>
      <button type="button" className="secondary-button" onClick={() => { setProofEditingId(null); setProofFeedback(''); }}>Nova prova sintética</button>
      <form key={proofEditing?.id ?? 'new-proof'} className="pilot-form data-form" onSubmit={saveSourceProof}>
        <div className="pilot-form-grid">
          <label>Fonte avaliada<input name="sourceName" defaultValue={proofEditing?.sourceName} maxLength={120} placeholder="Nome do sistema ou exportação" required /></label>
          <label>Categoria<select name="category" defaultValue={proofEditing?.category ?? 'sales_crm'}><option value="sales_crm">Vendas ou CRM</option><option value="media">Mídia</option></select></label>
          <label>Modelo de conta<select name="accountModel" defaultValue={proofEditing?.accountModel ?? 'ilimit'}><option value="ilimit">Conta central iLimit</option><option value="client">Conta do cliente</option></select></label>
          <label>Quem opera o acesso<input name="operator" defaultValue={proofEditing?.operator} maxLength={100} placeholder="Responsável pela operação" /></label>
          <label>Quem autoriza o acesso<input name="accessAuthorizer" defaultValue={proofEditing?.accessAuthorizer} maxLength={100} placeholder="Pendente de autorização real" /></label>
          <label>Histórico disponível<input name="historicalMonths" defaultValue={proofEditing?.historicalMonths} maxLength={80} placeholder="Ex.: meses disponíveis ou desconhecido" /></label>
          <label>Paginação e limites<textarea name="paginationAndLimits" defaultValue={proofEditing?.paginationAndLimits} maxLength={400} rows={2} placeholder="Anote o que foi documentado ou observado" /></label>
        </div>
        <fieldset><legend>Campos observados na prova sintética</legend><div className="pilot-check-grid">
          {([['leads','Leads'],['stages','Etapas do funil'],['datedSales','Vendas com data'],['unit','Unidade/loja'],['origin','Origem/canal'],['cancellations','Cancelamentos'],['leadSaleLink','Vínculo lead–venda']] as const).map(([name,label]) => <label key={name}><input type="checkbox" name={name} defaultChecked={proofEditing?.fields[name]}/>{label}</label>)}
        </div></fieldset>
        <fieldset><legend>Condições técnicas documentadas</legend><div className="pilot-check-grid">
          <label><input type="checkbox" name="readOnlyAvailable" defaultChecked={proofEditing?.readOnlyAvailable}/> A fonte oferece acesso somente de leitura</label>
          <label><input type="checkbox" name="revocationDocumented" defaultChecked={proofEditing?.revocationDocumented}/> Processo de revogação documentado</label>
          <label><input type="checkbox" name="syntheticReconciliation" defaultChecked={proofEditing?.syntheticReconciliation}/> Totais reconciliados com fixture sintética</label>
        </div></fieldset>
        <div className="pilot-form-grid"><label>Quem revisou a prova<input name="reviewer" defaultValue={proofEditing?.reviewer} maxLength={100} required /></label><label>Limitações e decisão pendente<textarea name="notes" defaultValue={proofEditing?.notes} maxLength={500} rows={2} /></label></div>
        <button type="submit" className="primary-button">Salvar prova sintética</button>
      </form>
      {proofFeedback && <p className="goal-feedback" role="status">{proofFeedback}</p>}
      {sourceProofs.length > 0 && <ul className="evidence-history pilot-proof-history">{sourceProofs.map(proof => <li key={proof.id}>
        <strong>{proof.sourceName} · {proof.category === 'media' ? 'Mídia' : 'Vendas/CRM'} · {proof.accountModel === 'ilimit' ? 'Conta iLimit' : 'Conta do cliente'}</strong>
        <small>Operador: {proof.operator || 'Não definido'} · autorizador: {proof.accessAuthorizer || 'Pendente'} · revisor: {proof.reviewer} · {timestamp.format(new Date(proof.recordedAt))} · Cuiabá</small>
        <p>Prova sintética. Acesso real e autorização permanecem pendentes.</p>
        <button type="button" className="secondary-button" onClick={() => { setProofEditingId(proof.id); setProofFeedback(''); }}>Editar avaliação</button>
      </li>)}</ul>}
    </section>
  </div>;
}
