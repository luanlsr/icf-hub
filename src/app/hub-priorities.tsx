import { useState } from 'react';
import { dimensions } from '@/lib/mock';
import { scopeName, type MetricRecord } from '@/lib/data-workspace';
import type { BusinessUnit } from './hub-company-setup';
import type { DiagnosticSnapshot } from './hub-diagnostic-history';
import type { GoalSource } from './hub-goals';
import type { SupportDraft } from './hub-support';
import type { Navigate } from './hub-navigation';
import './hub-indicators.css';

export function ExplainablePriorities({ company, units, snapshots, records, onNavigate, onCreateGoal, onCreateAction, onSupport }: {
  company: { id: string; name: string }; snapshots: DiagnosticSnapshot[]; records: MetricRecord[];
  units: BusinessUnit[];
  onNavigate: Navigate; onCreateGoal: (source: GoalSource, button: HTMLElement) => void;
  onCreateAction: (source: GoalSource, button: HTMLElement) => void;
  onSupport: (source: SupportDraft, button: HTMLElement) => void;
}) {
  const [dimension, setDimension] = useState('');
  // O parecer mais recente de cada versão substitui os anteriores; nenhuma classificação por score.
  const pending = snapshots.filter(item => item.companyId === company.id && item.runs?.[0]?.state === 'ready'
    && item.reviews?.[0]?.state === 'Complementação solicitada');
  const [selectedId, setSelectedId] = useState('');
  const selected = pending.find(item => item.id === selectedId) ?? pending[0];
  const review = selected?.reviews?.[0];
  const ownRecords = records.filter(item => item.companyId === company.id);
  const reference = selected ? `Diagnóstico v${selected.sequence} · ${selected.period} · ${selected.scopeName ?? 'Todas as unidades'}` : 'Base de indicadores da sessão';
  const title = `Complementar contexto · ${reference}`;
  const context = `${company.name}\n${reference}\n${review ? `${review.author}: ${review.message.slice(0, 1200)}` : 'Ainda não há prioridade validada. Solicito orientação para organizar os dados e interpretar o contexto.'}\nLimitação: não há cálculo oficial de prioridade ICF neste protótipo.`;
  const source: GoalSource = { dimension, title, scope:selected ? scopeName(selected.scopeId??'all',units) : undefined, period:selected?.period,
    origin:selected && review ? { companyId:company.id, snapshotId:selected.id, reviewId:review.id, reference } : undefined };
  return <div className="priority-stage">
    <section className="priority-summary"><div><span className="eyebrow">DECISÕES COM CONTEXTO</span><h2>Entenda antes de agir.</h2><p>{company.name} · Os registros e os pareceres permanecem separados dos scores visuais da demonstração.</p></div></section>
    {pending.length > 0 && <label className="indicator-series">Pedido de complementação<select value={selected?.id ?? ''} onChange={event => setSelectedId(event.target.value)}>{pending.map(item => <option key={item.id} value={item.id}>Diagnóstico v{item.sequence} · {item.period} · {item.scopeName}</option>)}</select></label>}
    <div className="priority-grid">
      <article className="priority-card priority-card-0">
        <span className="priority-badge">{review ? 'Foco solicitado pelo consultor' : 'Base insuficiente para priorizar'}</span>
        <h2>{review ? 'Atenda ao pedido de complementação' : 'Ainda não há conclusão confiável'}</h2>
        <p>{review?.message ?? 'Indicadores isolados e respostas de exemplo não determinam qual problema deve vir primeiro. Complete o contexto ou peça uma análise.'}</p>
        <div className="priority-provenance">
          <p><strong>Origem:</strong> {reference}</p>
          {review && <p><strong>Responsável:</strong> {review.author} · <time dateTime={review.at}>{new Intl.DateTimeFormat('pt-BR', { dateStyle: 'short', timeStyle: 'short', timeZone: 'America/Cuiaba' }).format(new Date(review.at))}</time></p>}
          <details><summary>Por que este próximo passo?</summary><p>{review ? 'Existe um pedido explícito de mais contexto nesta versão. A orientação vem do parecer humano registrado; não representa um ranking automático entre dimensões.' : 'Faltam critérios metodológicos homologados para relacionar dados, evidências e prioridade. Nenhum score ou diagnóstico definitivo é calculado aqui.'}</p><p>Limitação: os dados são simulados e ficam apenas nesta sessão. Uma variação de indicador não comprova, por si só, causa ou resultado.</p></details>
        </div>
        <div className="priority-next"><span>PRÓXIMO PASSO</span><strong>{review ? 'Revise o parecer e registre os dados ou evidências solicitados.' : 'Registre indicadores com origem, período e responsável; complete o diagnóstico.'}</strong></div>
        {review && <><label className="indicator-series">Dimensão para sua meta ou ação<select className="priority-context-select" value={dimension} onChange={event => setDimension(event.target.value)}><option value="">Selecione a dimensão relacionada</option>{dimensions.map(item => <option key={item.id}>{item.name}</option>)}</select></label><p className="helper">A dimensão será escolhida por você; o parecer geral não determina uma automaticamente.</p></>}
        <div className="priority-actions">
          <button className="secondary-button" onClick={event => onNavigate('data', event.currentTarget)}>Complementar dados</button>
          <button className="secondary-button" onClick={event => onNavigate(review ? 'history' : 'diagnostic', event.currentTarget)}>{review ? 'Ver parecer e evidências' : 'Responder diagnóstico'}</button>
          {review && <><button className="secondary-button" disabled={!dimension} onClick={event => onCreateGoal(source, event.currentTarget)}>Criar meta</button><button className="secondary-button" disabled={!dimension} onClick={event => onCreateAction(source, event.currentTarget)}>Criar ação</button></>}
          <button className="primary-button" onClick={event => onSupport({ subject: review ? `Apoio · diagnóstico v${selected!.sequence}` : 'Apoio para definir prioridades', context, dimension: dimension || 'Contexto geral', priority: 'Normal', source: selected && review ? { snapshotId: selected.id, reviewId: review.id, reference } : undefined }, event.currentTarget)}>Solicitar consultoria</button>
        </div>
      </article>
      <article className="priority-card priority-card-1"><span className="eyebrow">COBERTURA DA BASE</span><h2>{ownRecords.length} indicadores registrados</h2><p>Contagem de registros da empresa nesta sessão, sem inferência de qualidade ou maturidade.</p>
        <div className="priority-provenance">{dimensions.map(item => <p key={item.id}><strong>{item.name}:</strong> {ownRecords.filter(record => record.versions[0].dimension === item.name).length} registros</p>)}</div>
        <p>Ausência de registros é uma lacuna de informação, não um desempenho negativo.</p>
        <button className="secondary-button" onClick={event => onNavigate('overview', event.currentTarget)}>Abrir painel de indicadores</button>
      </article>
    </div>
  </div>;
}
