'use client';

import { useEffect, useState, type FormEvent } from 'react';
import { allChoices, consentChangeEvent, currentCookieChoices, openCookiePreferences, readConsent, saveCookieChoices, type ConsentRecord } from '@/lib/consent';
import { dataTimestamp } from '@/lib/data-workspace';
import { cookieCategories, legalBases, legalDocuments, processingActivities, processors, rightsPage, subjectRights, type CookieCategory, type LegalDocument } from '@/lib/legal';
import { closedStates, daysLeft, subjectRequestStates, type SubjectRequest, type SubjectRequestState } from '@/lib/subject-requests';
import type { Area } from './hub-navigation';
import { useDemoState } from './use-demo-state';

function useConsentRecord() {
  const [record, setRecord] = useState<ConsentRecord>({ documents: {}, history: [] });
  useEffect(() => {
    const sync = () => setRecord(readConsent());
    sync();
    window.addEventListener(consentChangeEvent, sync);
    window.addEventListener('storage', sync);
    return () => { window.removeEventListener(consentChangeEvent, sync); window.removeEventListener('storage', sync); };
  }, []);
  return record;
}

function downloadJson(name: string, payload: unknown) {
  const url = URL.createObjectURL(new Blob([JSON.stringify(payload, null, 2)], { type: 'application/json' }));
  const anchor = document.createElement('a');
  anchor.href = url; anchor.download = name; anchor.click();
  window.setTimeout(() => URL.revokeObjectURL(url), 1000);
}

const rightLabel = (id: string) => subjectRights.find(item => item.id === id)?.label ?? id;

// Visão do titular logado: consentimentos, ciência de documentos, portabilidade e revogação.
export function MyPrivacy({ viewerName, area }: { viewerName: string; area: Area }) {
  const record = useConsentRecord();
  const [feedback, setFeedback] = useState('');
  const choices = currentCookieChoices(record);
  const optional = (Object.keys(cookieCategories) as CookieCategory[]).filter(key => !cookieCategories[key].required);

  function exportMine() {
    // Portabilidade (art. 18, V) em formato estruturado e legível por máquina.
    downloadJson('icf-hub-meus-dados.json', {
      geradoEm: new Date().toISOString(),
      aviso: 'Ambiente de demonstração: inclui somente os dados guardados neste navegador e na sessão.',
      titular: { nome: viewerName, ambiente: area === 'management' ? 'iLimit Management' : 'Portal do Cliente' },
      documentosAceitos: record.documents,
      preferenciasDeCookies: choices,
      historicoDeConsentimento: record.history,
    });
    setFeedback('Arquivo com os seus dados gerado para download.');
  }

  function revokeAll() {
    saveCookieChoices(allChoices(false), 'Privacidade e governança');
    setFeedback('Consentimentos opcionais revogados. Os dados dessas categorias foram apagados deste navegador.');
  }

  return <div className="hub-dashboard">
    <section className="insight-panel">
      <h2>Meus dados e consentimentos</h2>
      <p className="helper">Você, {viewerName}, é titular dos seus dados de conta. Aqui você vê o que aceitou, muda suas escolhas e baixa uma cópia. Pedidos sobre outros dados vão pela <a href={rightsPage.path}>{rightsPage.title}</a>.</p>
      <dl className="governance-facts">
        {(['terms', 'privacy'] as LegalDocument[]).map(key => {
          const accepted = record.documents[key];
          const current = accepted?.version === legalDocuments[key].version;
          return <div key={key}><dt>{legalDocuments[key].title} (vigente v{legalDocuments[key].version})</dt><dd>{accepted ? `${current ? 'Ciência registrada' : 'Versão anterior aceita'} · v${accepted.version} em ${dataTimestamp.format(new Date(accepted.at))}` : 'Sem registro neste navegador'} · <a href={legalDocuments[key].path} target="_blank" rel="noreferrer">ler</a></dd></div>;
        })}
        <div><dt>Cookies e armazenamento opcionais</dt><dd>{choices ? optional.map(key => `${cookieCategories[key].label}: ${choices[key] ? 'permitido' : 'recusado'}`).join(' · ') : 'Nenhuma escolha registrada'}</dd></div>
      </dl>
      <div className="priority-actions">
        <button type="button" className="secondary-button" onClick={openCookiePreferences}>Alterar preferências de cookies</button>
        <button type="button" className="secondary-button" onClick={revokeAll}>Revogar todos os consentimentos opcionais</button>
        <button type="button" className="primary-button" onClick={exportMine}>Baixar meus dados (JSON)</button>
      </div>
      <p className="goal-feedback" role="status">{feedback}</p>
    </section>
    <section className="insight-panel">
      <h2>Histórico de consentimento</h2>
      {!record.history.length && <p className="helper">Nenhum evento registrado neste navegador.</p>}
      <ol className="governance-audit-list">{record.history.slice(0, 20).map(item => <li key={item.id}><strong>{item.detail}</strong><p>{dataTimestamp.format(new Date(item.at))}</p></li>)}</ol>
      <p className="helper">No ambiente oficial este histórico também fica guardado no servidor, como prova do consentimento (art. 8º, §2º).</p>
    </section>
  </div>;
}

// Fila de pedidos de titulares para o encarregado (iLimit Management).
export function SubjectRequestsQueue() {
  const [requests, setRequests] = useDemoState<SubjectRequest[]>('subjectRequests');
  const [filter, setFilter] = useState<'open' | 'all'>('open');
  const visible = requests.filter(item => filter === 'all' || !closedStates.includes(item.state));
  const overdue = requests.filter(item => !closedStates.includes(item.state) && daysLeft(item) < 0).length;

  return <div className="hub-dashboard">
    <section className="insight-panel">
      <h2>Pedidos de titulares (art. 18)</h2>
      <p className="helper">Pedidos feitos pela <a href={rightsPage.path} target="_blank" rel="noreferrer">{rightsPage.title}</a>. Prazo de resposta completa: 15 dias. Verifique a identidade antes de entregar dados. Pedidos sobre dados inseridos por um cliente devem ser encaminhados a ele, que é o controlador.</p>
      <search className="governance-filters" aria-label="Filtrar pedidos de titulares"><label>Mostrar<select value={filter} onChange={event => setFilter(event.target.value as 'open' | 'all')}><option value="open">Em aberto</option><option value="all">Todos</option></select></label></search>
      <p role="status">{visible.length} pedidos{overdue ? ` · ${overdue} fora do prazo` : ''}</p>
    </section>
    {!visible.length && <p className="helper">Nenhum pedido neste filtro. Faça um teste pela página pública {rightsPage.path}.</p>}
    {visible.map(request => <SubjectRequestCard key={request.id} request={request} onUpdate={next => setRequests(list => list.map(item => item.id === next.id ? next : item))} />)}
  </div>;
}

function SubjectRequestCard({ request, onUpdate }: { request: SubjectRequest; onUpdate: (next: SubjectRequest) => void }) {
  const [feedback, setFeedback] = useState('');
  const left = daysLeft(request);
  const open = !closedStates.includes(request.state);
  function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const form = new FormData(event.currentTarget);
    const state = String(form.get('state')) as SubjectRequestState;
    const note = String(form.get('note') ?? '').trim();
    if (note.length < 5) { setFeedback('Registre o que foi feito ou respondido.'); return; }
    onUpdate({ ...request, state, history: [{ at: new Date().toISOString(), state, note, actor: 'Encarregado (demonstração)' }, ...request.history] });
    setFeedback('Andamento registrado.');
    event.currentTarget.reset();
  }
  return <article className="insight-panel privacy-request">
    <header className="insight-heading"><div><span className="eyebrow">{request.protocol}</span><h2>{rightLabel(request.right)}</h2><p>{request.name} · {request.email} · {request.relation}{request.company ? ` · ${request.company}` : ''}</p></div><span className="pill">{request.state}</span></header>
    <p className="helper">Recebido em {dataTimestamp.format(new Date(request.createdAt))} · {open ? (left < 0 ? `Atrasado há ${-left} dia(s)` : `${left} dia(s) para responder`) : 'Encerrado'}</p>
    {request.details && <p className="governance-preserve">{request.details}</p>}
    <details className="goal-details"><summary>Histórico ({request.history.length})</summary><ol className="evidence-history">{request.history.map(item => <li key={item.at + item.state}><strong>{item.state}</strong><p>{dataTimestamp.format(new Date(item.at))} · {item.actor}</p><p>{item.note}</p></li>)}</ol></details>
    {open && <form className="data-form goal-form" aria-label={`Atualizar pedido ${request.protocol}`} onSubmit={submit}>
      <div className="goal-fields"><label>Novo estado<select name="state" defaultValue={request.state}>{subjectRequestStates.map(state => <option key={state}>{state}</option>)}</select></label></div>
      <label>Registro do atendimento<textarea name="note" rows={2} maxLength={1500} required placeholder="Ex.: identidade confirmada por e-mail; dados enviados em JSON." /></label>
      <button type="submit" className="primary-button">Registrar andamento</button>
    </form>}
    <p className="goal-feedback" role="status">{feedback}</p>
  </article>;
}

// Registro das operações de tratamento (art. 37), somente leitura, com exportação.
export function ProcessingRegister() {
  return <div className="hub-dashboard">
    <section className="insight-panel">
      <h2>Registro das operações de tratamento (ROPA)</h2>
      <p className="helper">Inventário mantido em <code>src/lib/legal.ts</code> e <code>docs/lgpd/ROPA.md</code>. Revise a cada nova funcionalidade, fornecedor ou mudança de finalidade.</p>
      <div className="priority-actions"><button type="button" className="secondary-button" onClick={() => downloadJson('icf-hub-ropa.json', { geradoEm: new Date().toISOString(), atividades: processingActivities, suboperadores: processors })}>Exportar registro (JSON)</button></div>
    </section>
    {processingActivities.map(item => <article className="insight-panel governance-policy-record" key={item.id}>
      <header className="insight-heading"><h2>{item.name}</h2><span className="pill">{item.role === 'controller' ? 'iLimit controladora' : 'iLimit operadora'}</span></header>
      <dl className="governance-facts">
        <div><dt>Finalidade</dt><dd>{item.purpose}</dd></div>
        <div><dt>Titulares</dt><dd>{item.subjects}</dd></div>
        <div><dt>Dados</dt><dd>{item.data.join(', ')}</dd></div>
        <div><dt>Base legal</dt><dd>{legalBases[item.basis]}{item.basisNote ? `. ${item.basisNote}` : ''}</dd></div>
        <div><dt>Retenção</dt><dd>{item.retention}</dd></div>
        <div><dt>Compartilhamento</dt><dd>{item.sharing.join(', ')}{item.international ? ' · envolve transferência internacional' : ''}</dd></div>
      </dl>
    </article>)}
    <section className="insight-panel">
      <h2>Suboperadores</h2>
      <ul className="governance-audit-list">{processors.map(item => <li key={item.name}><strong>{item.name}</strong> · {item.status}<p>{item.service} · {item.country}</p></li>)}</ul>
    </section>
  </div>;
}
