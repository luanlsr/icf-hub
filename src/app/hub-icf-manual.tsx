'use client';

import { useState, type FormEvent } from 'react';
import { dimensions } from '@/lib/mock';
import { useDemoState } from './use-demo-state';

type Capability = { id: string; name: string; domainId: string; dimensionIds: string[]; note: string };
type Domain = { id: string; name: string; confirmed: boolean };
type ManualVersion = { id: string; source: string; version: string; date: string; approver: string; state: 'draft' | 'review' | 'approved'; notes: string; domains: Domain[]; capabilities: Capability[]; updatedAt: string };

function blankVersion(): ManualVersion {
  const names = ['Financeiro', 'Pessoas', 'Governança', ...Array.from({ length: 6 }, (_, index) => `Domínio ${String(index + 4).padStart(2, '0')} · nome pendente`)];
  const domains = names.map((name, index) => ({ id: `domain-${index + 1}`, name, confirmed: index < 3 }));
  return { id: crypto.randomUUID(), source: '', version: '', date: '', approver: '', state: 'draft', notes: '', domains, capabilities: Array.from({ length: 37 }, (_, index) => ({ id: `capability-${index + 1}`, name: '', domainId: '', dimensionIds: [], note: '' })), updatedAt: new Date().toISOString() };
}

export function IcfManualWorkspace() {
  const [versions, setVersions] = useDemoState<ManualVersion[]>('icfManualVersions');
  const [selectedId, setSelectedId] = useState<string | null>(null);
  const [feedback, setFeedback] = useState('');
  const current = versions.find(item => item.id === selectedId) ?? versions[0] ?? null;

  function update(patch: Partial<ManualVersion>) {
    if (!current) return;
    setVersions(list => list.map(item => item.id === current.id ? { ...item, ...patch, updatedAt: new Date().toISOString(), state: item.state === 'approved' ? 'review' : item.state } : item));
    setFeedback('Rascunho atualizado no navegador.');
  }
  function saveMetadata(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    if (!current) return;
    const fields = new FormData(event.currentTarget);
    const source = String(fields.get('source') ?? '').trim();
    const version = String(fields.get('version') ?? '').trim();
    const approver = String(fields.get('approver') ?? '').trim();
    const state = fields.get('state') as ManualVersion['state'];
    if (state === 'approved' && (!source || !version || !approver)) { setFeedback('Para registrar aprovação no mock, informe origem, versão e aprovador. Isso não valida a metodologia.'); return; }
    setVersions(list => list.map(item => item.id === current.id ? { ...item, source, version, date: String(fields.get('date') ?? ''), approver, state, notes: String(fields.get('notes') ?? '').trim(), updatedAt: new Date().toISOString() } : item));
    setFeedback(state === 'approved' ? 'Aprovação documental registrada no mock. Pontuação e regras do método continuam sem implementação.' : 'Versão documental salva como rascunho ou em revisão.');
  }
  function updateCapability(id: string, patch: Partial<Capability>) { update({ capabilities: current!.capabilities.map(capability => capability.id === id ? { ...capability, ...patch } : capability) }); }

  return <div className="hub-dashboard icf-manual-workspace">
    <section className="insight-panel"><p className="eyebrow">Épico 17 · catálogo metodológico em demonstração</p><h2>Manual ICF e matriz de correspondência</h2><p className="helper">Use somente o documento oficial fornecido e aprovado pela iLimit. Esta matriz começa sem relações presumidas e não publica scores nem regras metodológicas.</p>
      <div className="manual-toolbar">{versions.map(item => <button type="button" key={item.id} className="secondary-button" aria-pressed={item.id === current?.id} onClick={() => setSelectedId(item.id)}>v{item.version || 'rascunho'} · {item.state === 'approved' ? 'aprovado no mock' : item.state === 'review' ? 'em revisão' : 'rascunho'}</button>)}<button type="button" className="primary-button" onClick={() => { const draft = blankVersion(); setVersions(list => [draft, ...list]); setSelectedId(draft.id); setFeedback('Nova versão criada com posições sem mapeamento.'); }}>Nova versão</button></div>
    </section>
    {!current ? <section className="insight-panel"><p>Nenhuma versão criada. Inicie um rascunho para registrar origem e preparar a matriz para revisão.</p></section> : <>
      <section className="insight-panel"><h2>Identificação e revisão da fonte</h2><form key={current.id} className="data-form manual-metadata" onSubmit={saveMetadata}>
        <div className="pilot-form-grid"><label>Documento ou origem<input name="source" defaultValue={current.source} maxLength={200} placeholder="Referência do Manual recebido" /></label><label>Versão declarada<input name="version" defaultValue={current.version} maxLength={80} placeholder="Versão e revisão do documento" /></label><label>Data da versão<input type="date" name="date" defaultValue={current.date} /></label><label>Aprovador iLimit<input name="approver" defaultValue={current.approver} maxLength={100} placeholder="Aprovador responsável" /></label><label>Estado<select name="state" defaultValue={current.state}><option value="draft">Rascunho</option><option value="review">Em revisão</option><option value="approved">Aprovado no registro demonstrativo</option></select></label></div>
        <label>Observações, divergências e limitações<textarea name="notes" defaultValue={current.notes} maxLength={1000} rows={3} /></label><button type="submit" className="primary-button">Salvar registro documental</button></form></section>
      <section className="insight-panel"><div className="manual-matrix-heading"><div><h2>Matriz de trabalho</h2><p>7 dimensões · 9 slots de domínio · 37 slots de capacidade</p></div><span>{current.capabilities.filter(item => item.name.trim() && item.domainId && item.dimensionIds.length).length} capacidades com dados e relações registradas</span></div>
        <p className="notice">Financeiro, Pessoas e Governança aparecem como nomes citados a representar; os outros seis domínios aguardam confirmação. Os 37 slots e relações começam sem correspondência. Divergências e sobreposições precisam de revisão humana.</p>
        <div className="manual-domain-list"><h3>Domínios</h3>{current.domains.map(domain => <label key={domain.id}>{domain.id.replace('domain-', 'Domínio ')}<input value={domain.name} maxLength={100} onChange={event => update({ domains: current.domains.map(item => item.id === domain.id ? { ...item, name: event.target.value, confirmed: Boolean(event.target.value.trim()) } : item) })}/><small>{domain.confirmed ? 'Nome informado no rascunho' : 'Pendente de confirmação'}</small></label>)}</div>
        <h3>Capacidades</h3><div className="manual-capability-list">{current.capabilities.map((capability, index) => <article key={capability.id} className="manual-capability"><strong>Capacidade {String(index + 1).padStart(2, '0')}</strong><div className="pilot-form-grid"><label>Nome<input value={capability.name} maxLength={160} onChange={event => updateCapability(capability.id, { name: event.target.value })} placeholder="Pendente de transcrição do Manual" /></label><label>Domínio<select value={capability.domainId} onChange={event => updateCapability(capability.id, { domainId: event.target.value })}><option value="">Sem mapeamento</option>{current.domains.map(domain => <option key={domain.id} value={domain.id}>{domain.name}</option>)}</select></label></div><fieldset><legend>Dimensões relacionadas · nenhuma pré-selecionada</legend><div className="pilot-check-grid">{dimensions.map(dimension => <label key={dimension.id}><input type="checkbox" checked={capability.dimensionIds.includes(dimension.id)} onChange={event => updateCapability(capability.id, { dimensionIds: event.target.checked ? [...capability.dimensionIds, dimension.id] : capability.dimensionIds.filter(id => id !== dimension.id) })}/>{dimension.name}</label>)}</div></fieldset><label className="manual-note">Divergência ou observação<textarea value={capability.note} maxLength={300} rows={2} onChange={event => updateCapability(capability.id, { note: event.target.value })}/></label></article>)}</div>
      </section>
      <section className="insight-panel"><h2>Limites desta versão</h2><ul><li>Sem pesos, faixas, score ou regra de cálculo.</li><li>As dimensões e pontuações atuais do dashboard continuam ilustrativas e separadas desta matriz.</li><li>A aprovação registrada aqui não altera diagnósticos publicados nem declara o método oficialmente implementado.</li></ul></section>
    </>}{feedback && <p className="goal-feedback" role="status">{feedback}</p>}
  </div>;
}
