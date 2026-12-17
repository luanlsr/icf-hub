import { useId, useState, type FormEvent } from 'react';
import { ArrowUpRight, CalendarDays, GitBranch, GripVertical, UsersRound } from 'lucide-react';
import { formatActionDate, type Company } from '@/lib/mock';
import { stages, stageColors, type CrmSession } from './use-crm-session';
import { MotionNumber, MotionSurface } from './hub-motion';
import type { Navigate } from './hub-navigation';

type OpenCompany = (company: Company, button: HTMLElement) => void;
type CrmProps = { companies: Company[]; crm: CrmSession; onOpen: OpenCompany; onNavigate: Navigate };
type FormValues = (key:string) => string;
function handleForm(event:FormEvent<HTMLFormElement>, save:(get:FormValues)=>boolean, feedback:(message:string)=>void) {
  event.preventDefault();
  const form = event.currentTarget;
  const fields = new FormData(form);
  if (save(key => String(fields.get(key) ?? '').trim())) { form.reset(); feedback('Registro atualizado na demonstração.'); }
  else feedback('Confira os campos e verifique se o registro já existe.');
}

export function RelationshipOverview({ companies, crm, onNavigate, onOpen }: CrmProps) {
  const [stage, setStage] = useState<Company['status']>('Em acompanhamento');
  const gradient = useId();
  const agenda = crm.agenda.filter(item => !item.done).sort((a,b) => a.date.localeCompare(b.date));
  const scoped = companies.filter(c => c.status === stage);
  return <div className="storefront-grid crm-overview">
    <MotionSurface className="flow-panel" tone="cyan"><span className="motion-overline"><GitBranch size={14}/> RELACIONAMENTO</span><h2>Fluxo da carteira</h2>
      <div className="flow-chart"><div className="flow-source"><strong><MotionNumber value={companies.length}/></strong><small>empresas</small></div>
        <svg viewBox="0 0 220 144" preserveAspectRatio="none" aria-hidden="true"><defs>{stageColors.map((color,i) => <linearGradient key={color} id={gradient+i}><stop stopColor="#7771db"/><stop offset="1" stopColor={color}/></linearGradient>)}</defs>
          {stages.map((s,i) => { const count=companies.filter(c=>c.status===s).length; const path=`M0 72 C94 72 111 ${24+i*48} 220 ${24+i*48}`;return <g key={s}><path d={path} fill="none" stroke={`url(#${gradient+i})`} strokeWidth={count?3+22*count/companies.length:1} opacity={s === stage ? 0.9 : 0.34}/>{count>0&&<path className="flow-pulse" d={path} pathLength="100" fill="none" stroke={stageColors[i]} strokeWidth="2"/>}</g>;})}
        </svg><div className="flow-stages">{stages.map((s,i)=><button type="button" key={s} aria-pressed={s===stage} onClick={()=>setStage(s)}><i style={{background:stageColors[i]}}/>{s}<b>{companies.filter(c=>c.status===s).length}</b></button>)}</div></div>
      <div className="flow-selection">{scoped.length ? scoped.map(c=><button type="button" key={c.id} onClick={e=>onOpen(c,e.currentTarget)}>{c.name}<ArrowUpRight size={13}/></button>) : <small>Nenhuma empresa nesta etapa.</small>}</div>
    </MotionSurface><MotionSurface className="agenda-preview" tone="gold"><div className="studio-heading"><div><span className="motion-overline">OPERAÇÃO DA ILIMIT</span><h2>Próximos retornos</h2></div><CalendarDays size={23}/></div>
      {agenda.slice(0,3).map(item=><div key={item.id} className="agenda-line"><time dateTime={item.date}>{item.date.slice(8)}<small>{item.date.slice(5,7)}/{item.date.slice(0,4)}</small></time><span><strong>{item.title}</strong><small>{companies.find(c=>c.id===item.companyId)?.name} · {item.owner}</small></span></div>)}
      {!agenda.length&&<p>Nenhum retorno pendente.</p>}
      <button type="button" className="hub-shortcut" onClick={e=>onNavigate('crm',e.currentTarget)}>Abrir CRM <ArrowUpRight size={15}/></button>
    </MotionSurface></div>;
}

export function CrmWorkspace({companies,crm,onOpen,onNavigate,initialCompany}:CrmProps & {initialCompany:string}) {
  const [section,setSection]=useState(initialCompany?'Agenda':'Kanban');
  const [query,setQuery]=useState('');
  const [owner,setOwner]=useState('');
  const [companyId,setCompany]=useState(initialCompany);
  const [feedback,setFeedback]=useState('');
  const [dragStage,setDragStage]=useState('');
  const [agendaState,setAgendaState]=useState('Pendentes');
  const list = companies.filter(c=>(!owner||c.consultant===owner)&&c.name.toLocaleLowerCase('pt-BR').includes(query.trim().toLocaleLowerCase('pt-BR')));
  const companyOptions=companies.map(c=><option key={c.id} value={c.id}>{c.name}</option>);
  const owners=crm.roster.map(name=><option key={name}>{name}</option>);
  const agenda=crm.agenda.filter(item=>(!companyId||item.companyId===companyId)&&(agendaState==='Todos'||item.done===(agendaState==='Concluídos'))).sort((a,b)=>a.date.localeCompare(b.date));
  function move(id:string,to:Company['status']) { const c=companies.find(c=>c.id===id);if(c&&c.status!==to){crm.move(id,to);setFeedback(`${c.name} · ${to}.`);} }
  return <div className="hub-dashboard crm-workspace">
    <div className="dashboard-tabs" role="group" aria-label="Visões do CRM">{['Kanban','Agenda','Contatos','Atividade'].map(s=><button type="button" key={s} aria-pressed={s===section} onClick={()=>{setSection(s);setFeedback('');}}>{s}</button>)}</div>
    {section==='Kanban'?<>
      <div className="studio-toolbar"><div><span className="motion-overline">CARTEIRA DA ILIMIT</span><h2>Quadro de empresas</h2></div><div className="studio-controls"><input type="search" aria-label="Pesquisar no kanban" placeholder="Buscar empresa" value={query} onChange={e=>setQuery(e.target.value)}/><select aria-label="Consultor do kanban" value={owner} onChange={e=>setOwner(e.target.value)}><option value="">Todos os consultores</option>{owners}</select></div></div>
      <div className="crm-board">{stages.map((s,i)=>{const rows=list.filter(c=>c.status===s);return <section className="crm-lane" key={s} data-drop={dragStage===s}
        onDragOver={e=>{if(e.dataTransfer.types.includes('application/x-icf-company')){e.preventDefault();setDragStage(s);}}} onDrop={e=>{e.preventDefault();move(e.dataTransfer.getData('application/x-icf-company'),s);setDragStage('');}}>
        <header><i style={{background:stageColors[i]}}/><h3>{s}</h3><b>{rows.length}</b></header>
        {rows.map(c=><article key={c.id} data-motion-surface draggable onDragStart={e=>{e.dataTransfer.effectAllowed='move';e.dataTransfer.setData('application/x-icf-company',c.id);}} onDragEnd={()=>setDragStage('')}>
          <small>{c.sector}<GripVertical size={14}/></small><button className="company-name-link" type="button" onClick={e=>onOpen(c,e.currentTarget)}>{c.name} <ArrowUpRight size={14}/></button>
          <p><UsersRound size={14}/> {c.consultant}</p><small>{crm.agenda.filter(t=>t.companyId===c.id&&!t.done).length} retornos pendentes</small>
          <label>Mover para<select aria-label={`Etapa de ${c.name}`} value={s} onChange={e=>move(c.id,e.target.value as Company['status'])}>{stages.map(st=><option key={st}>{st}</option>)}</select></label>
        </article>)}{!rows.length&&<p className="lane-empty">Sem empresas neste filtro.</p>}</section>;})}</div>
      <details className="crm-editor"><summary>Cadastrar empresa</summary><form className="data-form" onSubmit={e=>handleForm(e,g=>crm.addAccount(g('name'),g('sector'),g('owner')),setFeedback)}><label>Nome da empresa fictícia<input required name="name" maxLength={80}/></label><label>Segmento<input required name="sector" maxLength={80}/></label><label>Consultor<select name="owner">{owners}</select></label><button className="primary-button" type="submit">Adicionar à carteira</button></form></details>
    </>:<>
      <div className="studio-toolbar"><h2>{section==='Agenda'?'Agenda de relacionamento':section==='Contatos'?'Contatos por empresa':'Histórico do CRM'}</h2><div className="studio-controls"><select aria-label="Empresa do relacionamento" value={companyId} onChange={e=>setCompany(e.target.value)}><option value="">Todas as empresas</option>{companyOptions}</select>{section==='Agenda'&&<select aria-label="Situação do retorno" value={agendaState} onChange={e=>setAgendaState(e.target.value)}>{['Pendentes','Concluídos','Todos'].map(s=><option key={s}>{s}</option>)}</select>}</div></div>
      {section==='Agenda'&&<><section className="insight-panel">{agenda.map(item=><div className="agenda-line" key={item.id}><time>{formatActionDate(item.date)}</time><span><strong>{item.title}</strong><small>{companies.find(c=>c.id===item.companyId)?.name} · {item.owner}</small></span>{item.done?<small>Concluído</small>:<button type="button" className="secondary-button" onClick={()=>{crm.complete(item);setFeedback('Retorno concluído.');}}>Concluir</button>}</div>)}{!agenda.length&&<p>Nenhum retorno neste filtro.</p>}</section>
        <details className="crm-editor"><summary>Agendar retorno</summary><form className="data-form" onSubmit={e=>handleForm(e,g=>crm.schedule({companyId:g('company'),title:g('subject'),owner:g('owner'),date:g('date')}),setFeedback)}><label>Empresa<select name="company" key={companyId} defaultValue={companyId||companies[0].id}>{companyOptions}</select></label><label>Assunto<input required name="subject" maxLength={160}/></label><label>Responsável<select name="owner">{owners}</select></label><label>Data<input type="date" required name="date"/></label><button className="primary-button" type="submit">Salvar retorno</button></form></details></>}
      {section==='Contatos'&&<><section className="insight-panel">{crm.contacts.filter(c=>!companyId||c.companyId===companyId).map(c=><div key={c.id} className="agenda-line"><span><strong>{c.name}</strong><small>{c.channel} · {companies.find(item=>item.id===c.companyId)?.name}</small></span></div>)}{!crm.contacts.some(c=>!companyId||c.companyId===companyId)&&<p>Nenhum contato neste filtro.</p>}</section><details className="crm-editor"><summary>Adicionar contato fictício</summary><form className="data-form" onSubmit={e=>handleForm(e,g=>crm.addContact(g('company'),g('name'),g('channel')),setFeedback)}><label>Empresa<select name="company" key={companyId} defaultValue={companyId||companies[0].id}>{companyOptions}</select></label><label>Nome<input required name="name" maxLength={80}/></label><label>Canal de contato<input required name="channel" maxLength={120} placeholder="Ex. contato@example.com"/></label><button className="primary-button">Salvar contato</button></form></details></>}
      {section==='Atividade'&&<section className="insight-panel">{crm.events.filter(e=>!companyId||companyId===e.companyId).map(e=><div key={e.id} className="agenda-line"><span><strong>{e.message}</strong><small>{companies.find(c=>c.id===e.companyId)?.name}</small></span></div>)}{!crm.events.some(e=>!companyId||companyId===e.companyId)&&<p>As movimentações registradas aparecerão aqui.</p>}</section>}
    </>}
    <p className="helper" role="status">{feedback}</p><button className="hub-shortcut" type="button" onClick={e=>onNavigate('organization',e.currentTarget)}>Ver estrutura da iLimit <ArrowUpRight size={15}/></button>
  </div>;
}

export function OrganizationStudio({companies,crm,onNavigate}:Omit<CrmProps,'onOpen'>) {
  const [feedback,setFeedback]=useState('');
  return <div className="hub-dashboard"><header className="studio-toolbar"><div><span className="motion-overline">EQUIPE DEMONSTRATIVA</span><h2>Distribuição da carteira</h2></div><button className="hub-shortcut" type="button" onClick={e=>onNavigate('consultants',e.currentTarget)}>Capacidade e entregas <ArrowUpRight size={15}/></button></header>
    <div className="org-grid">{crm.teams.map((team,i)=><MotionSurface key={team} order={i} className="org-team"><UsersRound size={22}/><h3>{team}</h3>{crm.members.filter(m=>m.team===team).map(m=>{const count=companies.filter(c=>c.consultant===m.name).length;return <div key={m.name} className="mix-row"><header><strong>{m.name}</strong><span>{count} empresas</span></header><div className="rank-track"><b style={{transform:`scaleX(${count/Math.max(1,companies.length)})`,background:stageColors[i%3]}}/></div></div>;})}{!crm.members.some(m=>m.team===team)&&<p>Equipe sem consultores.</p>}</MotionSurface>)}</div>
    <details className="crm-editor"><summary>Adicionar equipe</summary><form className="data-form" onSubmit={e=>handleForm(e,g=>crm.addTeam(g('team')),setFeedback)}><label>Nome da equipe<input name="team" maxLength={60} required/></label><button className="primary-button">Criar equipe</button></form></details>
    <details className="crm-editor"><summary>Cadastrar ou realocar consultor</summary><form className="data-form" onSubmit={e=>handleForm(e,g=>crm.saveMember(g('name'),g('team')),setFeedback)}><label>Nome do consultor<input name="name" list="crm-members" required maxLength={80}/><datalist id="crm-members">{crm.roster.map(n=><option key={n} value={n}/>)}</datalist></label><label>Equipe<select name="team">{crm.teams.map(t=><option key={t}>{t}</option>)}</select></label><button className="primary-button">Salvar consultor</button></form></details>
    <p role="status">{feedback}</p></div>;
}
