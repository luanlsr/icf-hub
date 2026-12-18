import { useLayoutEffect,useState } from 'react';
import { ShieldCheck } from 'lucide-react';
import type { AuditEntry,PrivacyDataItem } from '@/lib/governance';
import type { Area } from './hub-navigation';
import type { BusinessUnit } from './hub-company-setup';
import { PrivacyRequests,type GovernanceWorkspace } from './hub-privacy-requests';
import { GovernancePolicies,RetentionWorkspace } from './hub-governance-policies';
import { GovernanceAudit,GovernanceIncidents } from './hub-governance-security';
import { MyPrivacy,ProcessingRegister,SubjectRequestsQueue } from './hub-governance-lgpd';
import './hub-governance.css';

export function GovernanceView({area,workspace,company,companies,units,data,baseAudit,target,viewerName='Usuário'}:{viewerName?:string;area:Area;workspace:GovernanceWorkspace;company:{id:string;name:string};companies:{id:string;name:string}[];units:BusinessUnit[];data:PrivacyDataItem[];baseAudit:AuditEntry[];target?:'privacy'|'incident'}) {
  const [section,setSection]=useState(target==='incident'&&area==='management'?'Incidentes':'Solicitações');
  useLayoutEffect(()=>{if(target) setSection(target==='incident'&&area==='management'?'Incidentes':'Solicitações');},[target,area]);
  const sections=area==='management'?['Solicitações','Titulares (LGPD)','Registro de tratamento','Políticas','Retenção','Auditoria','Incidentes','Meus dados']:['Solicitações','Políticas informadas','Meus dados'];
  const audit=[...baseAudit,...workspace.audit].sort((a,b)=>b.at.localeCompare(a.at));
  return <div className="hub-dashboard governance-workspace"><section className="insight-panel governance-hero"><div><span className="eyebrow"><ShieldCheck size={17} aria-hidden="true"/> PRIVACIDADE E GOVERNANÇA</span><h2>Controle com contexto e rastreabilidade.</h2><p>Fluxos locais sobre cópias de dados fictícios. Nenhuma política legal vem pré-aprovada e nenhum registro original é excluído nesta demonstração.</p></div></section>
    <div className="dashboard-tabs" role="group" aria-label="Áreas de governança">{sections.map(label=><button type="button" key={label} aria-pressed={section===label} onClick={()=>setSection(label)}>{label}</button>)}</div>
    <div className="governance-section" key={section}>
      {section==='Solicitações'&&<PrivacyRequests area={area} workspace={workspace} company={company} companies={companies} units={units} data={data}/>}
      {['Políticas','Políticas informadas'].includes(section)&&<GovernancePolicies area={area} workspace={workspace} companyId={company.id} companies={companies}/>}
      {area==='management'&&section==='Retenção'&&<RetentionWorkspace workspace={workspace} data={data}/>}
      {area==='management'&&section==='Auditoria'&&<GovernanceAudit entries={audit} companies={[{id:'ilimit',name:'iLimit (organização gestora)'},...companies]}/>}
      {area==='management'&&section==='Titulares (LGPD)'&&<SubjectRequestsQueue/>}
      {area==='management'&&section==='Registro de tratamento'&&<ProcessingRegister/>}
      {section==='Meus dados'&&<MyPrivacy viewerName={viewerName} area={area}/>}
      {area==='management'&&section==='Incidentes'&&<GovernanceIncidents workspace={workspace} companies={companies}/>}
    </div>
  </div>;
}
