'use client';
import {useEffect,useLayoutEffect,useRef,useState} from 'react';
import {Bell, UsersRound, WandSparkles} from 'lucide-react';
import {MotionSystem,MotionControl} from './hub-motion';
import {companies as exampleCompanies,dimensions,actions as exampleActions,type ActionDraft,type PlanAction,type Company} from '@/lib/mock';
import {ClientDashboard, ManagementDashboard} from './hub-dashboard';
import {areaNames, HubNavigation, hubPages, type Area, type Navigate, type Tab} from './hub-navigation';
import './hub-shell.css';
import './hub-insights.css';
import {RewardNotice} from './hub-rewards';
import {useGamification} from './use-gamification';
import {GamificationView,XpRulesEditor} from './hub-gamification';
import {useSubscriptions} from './use-subscriptions';
import {SubscriptionWorkspace} from './hub-subscriptions';
import {useAiPreview} from './use-ai-preview';
import {AiCoachView} from './hub-ai-coach';
import {AiDiagnosticNotes} from './hub-ai-origin';
import {useGovernance} from './use-governance';
import {GovernanceView} from './hub-governance';
import {Onboarding} from './hub-onboarding';
import {governanceDataset,operationalAudit} from '@/lib/governance-data';
import type {AiContext,AiDiagnosticNote,AiOrigin,AiPayload,AiResource} from '@/lib/ai-preview';
import {HubEntrance} from './hub-entrance';
import {exampleGoals, GoalsView, type Goal, type GoalDraft, type GoalSource} from './hub-goals';
import {ActionPlanView,type ActionSource} from './hub-action-plan';
import {dimensionLinks} from './hub-dimension-links';
import {DimensionView} from './hub-dimensions';
import {NotificationsView,type HubNotification,type NotificationTarget} from './hub-notifications';
import {useNotificationDelivery} from './use-notification-delivery';
import {ExecutionProgress} from './hub-execution-progress';
import {executionEvent,dueSoon,validDate,validMonth} from '@/lib/execution';
import {isOverdue,useBusinessDate} from './hub-action-deadlines';
import {SupportView,supportStates,type SupportDraft,type SupportRequest,type SupportState} from './hub-support';
import {CompanyProfile} from './hub-company-profile';
import {CompanyPortfolio} from './hub-portfolio';
import {CrmWorkspace,OrganizationStudio} from './hub-crm';
import {OperationsHub} from './hub-operations';
import {ConsultantDirectory,useCrmSession} from './use-crm-session';
import {DimensionActivity} from './hub-dimension-activity';
import {WorkloadChart} from './hub-charts';
import {RetailStudio} from './hub-retail';
import {ConsultantOperations} from './hub-consultants';
import {portfolioFacts,emptyPortfolioFilters,type PortfolioFilters,type AssignmentEvent,type ConsultantCapacity} from '@/lib/portfolio';
import type {CommentTarget,ConsultativeComment} from './hub-comments';
import type {ActionChanges,GoalChanges} from './hub-item-editors';
import {CompanySetup,initialBusinessUnits,initialCompanyDetails,type BusinessUnit,type CompanyDetails} from './hub-company-setup';
import {AccessWorkspace,type AccessInvite,type AccessMember,type SupportGrant} from './hub-access';
import {accessApiConfig,changeAccessMemberStatus,createAccessInvitation,createSupportGrant,listAccessInvitations,listAccessMembers,listAccessUnits,listSupportGrants,revokeAccessInvitation,revokeSupportGrant,type AccessInvitationDto,type AccessMemberDto,type SupportGrantDto} from '@/lib/access-api';
import {Questionnaire,diagnosticQuestionnaireVersion} from './hub-questionnaire';
import type {DiagnosticEvidence,EvidenceDraft} from './hub-diagnostic-evidence';
import {DiagnosticHistory,type DiagnosticSnapshot} from './hub-diagnostic-history';
import {DiagnosticReport} from './hub-diagnostic-report';
import {reviewStates,type ReviewState,type DiagnosticReview} from './hub-diagnostic-review';
import type {DiagnosticRun} from './hub-diagnostic-results';
import type {MetricDraft} from '@/lib/data-workspace';
import {useDataWorkspace} from './use-data-workspace';
import {DataWorkspaceView} from './hub-data-workspace';
import {IntegrationWorkspace} from './hub-integration-workspace';
import {ExplainablePriorities} from './hub-priorities';
const onboardingSteps = [
 {title:'Dados da empresa',description:'Conte o essencial sobre sua operação.',hint:'Nome, segmento e objetivo principal'},
 {title:'Estrutura do negócio',description:'Organize produtos, equipe e filiais.',hint:'Você poderá completar depois'},
 {title:'Pronto para o diagnóstico',description:'Revise o que será analisado no próximo passo.',hint:'As sete dimensões ICF ficam separadas'},
];
const diagnosticQuestions = [
 {dimension:'Posicionamento',prompt:'Sua empresa tem clareza sobre o público que atende e o valor que entrega?',options:['Ainda estamos definindo','Temos uma direção inicial','Sim, isso está documentado']},
 {dimension:'Marketing',prompt:'Como sua empresa acompanha a origem das oportunidades comerciais?',options:['Ainda não acompanhamos','Acompanhamos parcialmente','Temos rotina e indicadores']},
 {dimension:'Operação',prompt:'Os principais processos da operação estão visíveis para a equipe?',options:['Dependem muito de pessoas-chave','Alguns estão documentados','Estão documentados e revisados']},
 {dimension:'Tráfego',prompt:'Como sua empresa acompanha os resultados dos canais de aquisição?',options:['Ainda não acompanhamos','Revisamos alguns canais','Registramos resultados por canal e período']},
 {dimension:'Comercial',prompt:'Como a empresa acompanha as oportunidades comerciais?',options:['Ainda não temos uma rotina','Acompanhamos parte das oportunidades','Registramos etapas e responsáveis']},
 {dimension:'Dados',prompt:'Os indicadores têm origem e período identificados?',options:['Ainda precisamos organizar','Alguns possuem essa informação','Mantemos origem e período nos registros']},
 {dimension:'Inteligência',prompt:'Como a empresa transforma análises em decisões acompanháveis?',options:['As decisões ficam dispersas','Registramos algumas decisões','Acompanhamos decisões e próximos passos']},
];
const apiRoleToUi: Record<string, AccessInvite['role']> = {Administrator:'Administrador',Manager:'Gestor',Analyst:'Analista',Viewer:'Visualizador'};
function mapApiInvitation(item: AccessInvitationDto): AccessInvite {
 const status = item.revokedAt ? 'Revogado' : item.acceptedAt ? 'Aceito' : new Date(item.expiresAt).getTime() <= Date.now() ? 'Expirado' : 'Pendente';
 return {id:item.id,email:item.email,role:apiRoleToUi[item.role] ?? 'Visualizador',unitIds:item.unitIds,expiresAt:item.expiresAt.slice(0,10),status,revocationReason:item.revocationReason ?? undefined};
}
const apiStatusToUi: Record<string, AccessMember['status']> = {Active:'Ativa',Suspended:'Suspensa',Revoked:'Revogada'};
const apiMemberRoleToUi: Record<string, AccessMember['role']> = {Owner:'Administrador',Administrator:'Administrador',Manager:'Gestor',Analyst:'Analista',Viewer:'Visualizador',Support:'Visualizador'};
function mapApiMember(item: AccessMemberDto): AccessMember {
 return {id:item.id,name:item.name,email:item.email,role:apiMemberRoleToUi[item.role] ?? 'Visualizador',unitIds:item.unitIds,status:apiStatusToUi[item.status] ?? 'Suspensa'};
}
function mapApiGrant(item: SupportGrantDto): SupportGrant {
 const status = item.active ? 'Ativo' : new Date(item.expiresAt).getTime() <= Date.now() ? 'Expirado' : 'Revogado';
 return {id:item.id,reason:item.reason,scope:item.scope,expiresAt:item.expiresAt.slice(0,10),status};
}
export default function Home(){
 const [area,setArea]=useState<Area>('management'); const [tab,setTab]=useState<Tab>('overview'); const [onboardingStep,setOnboardingStep]=useState(0); const [questionIndex,setQuestionIndex]=useState(0); const [answers,setAnswers]=useState<Record<number,string>>({});
 const [actions,setActions]=useState<PlanAction[]>(exampleActions);
 const [actionSource,setActionSource]=useState<ActionSource | null>(null);
 const [goals, setGoals] = useState<Goal[]>(exampleGoals);
 const [goalSource, setGoalSource] = useState<GoalSource | null>(null);
 const [hasNavigated, setHasNavigated] = useState(false);
 const [mobileMenuOpen,setMobileMenuOpen]=useState(false);
 const [setupFromOnboarding,setSetupFromOnboarding]=useState(false);
 const [notifications,setNotifications] = useState<HubNotification[]>([]);
 const delivery = useNotificationDelivery(notifications,setNotifications);
 const notify = delivery.send;
 useEffect(()=>{
   if(!accessApiConfig) return;
   let cancelled=false;
   Promise.all([listAccessInvitations(accessApiConfig),listAccessMembers(accessApiConfig),listAccessUnits(accessApiConfig),listSupportGrants(accessApiConfig)]).then(([invitations,members,units,grants])=>{if(!cancelled){setAccessInvites(invitations.map(mapApiInvitation));setAccessMembers(members.map(mapApiMember));setBusinessUnits(units);setSupportGrants(grants.map(mapApiGrant));}}).catch(()=>{if(!cancelled) notify({title:'API de acessos indisponível',detail:'A demonstração local continua ativa até a sessão ser configurada.',page:'setup'});});
   return ()=>{cancelled=true;};
 },[]);
 const [warningDays,setWarningDays] = useState(0);
 const today = useBusinessDate();
 const deadlineNotices = useRef(new Set<string>());
 const [focusTarget,setFocusTarget] = useState<NotificationTarget | null>(null);
 const [supportRequests,setSupportRequests] = useState<SupportRequest[]>([]);
 const [supportSource,setSupportSource] = useState<SupportDraft | null>(null);
 const [companies,setCompanies] = useState<Company[]>(exampleCompanies);
 const [crmCompany,setCrmCompany] = useState('');
 const crm = useCrmSession(companies,setCompanies);
 const consultants = crm.roster;
 const [assignments,setAssignments] = useState<AssignmentEvent[]>([]);
 const [capacities,setCapacities] = useState<Record<string,ConsultantCapacity>>({});
 const [portfolioFilters,setPortfolioFilters] = useState<PortfolioFilters>(emptyPortfolioFilters);
 const [supportCompanyFilter,setSupportCompanyFilter] = useState('');
 const [historyCompanyId,setHistoryCompanyId] = useState<string|null>(null);
 const dataWorkspace = useDataWorkspace(companies[0].id);
 const [diagnosticEvidence,setDiagnosticEvidence] = useState<Record<number,DiagnosticEvidence[]>>({});
 const [diagnosticSnapshots,setDiagnosticSnapshots] = useState<DiagnosticSnapshot[]>([]);
 const [reportSnapshotId,setReportSnapshotId] = useState<string | null>(null);
 const [businessUnits,setBusinessUnits] = useState<BusinessUnit[]>(initialBusinessUnits);
 const [companyDetails,setCompanyDetails] = useState<CompanyDetails>(initialCompanyDetails);
 const [accessMembers,setAccessMembers] = useState<AccessMember[]>([
   {id:'member-owner',name:'Luana Martins',email:'luana@horizontemobile.demo',role:'Administrador',unitIds:['headquarters','center','north'],status:'Ativa'},
   {id:'member-consultant',name:'Consultor A',email:'consultor.a@ilimit.demo',role:'Visualizador',unitIds:['headquarters'],status:'Ativa'},
 ]);
 const [accessInvites,setAccessInvites] = useState<AccessInvite[]>([]);
 const [supportGrants,setSupportGrants] = useState<SupportGrant[]>([]);
 const [comments,setComments] = useState<ConsultativeComment[]>([]);
 const [aiNotes,setAiNotes] = useState<AiDiagnosticNote[]>([]);
 const clientComments = comments.filter(comment=>comment.companyId===companies[0].id);
 const [selectedCompanyId,setSelectedCompanyId] = useState<string | null>(null);
 const selectedCompany = companies.find(company=>company.id===selectedCompanyId);
 const areaNotifications = notifications.filter(item=>item.area===area);
 const unreadNotifications = areaNotifications.filter(item=>!item.read).length;
 const heading = useRef<HTMLHeadingElement>(null);
 const marker = useRef<HTMLSpanElement>(null);
 const viewport = useRef<HTMLDivElement>(null);
 const origin = useRef<DOMRect | null>(null);
 const previousPage = useRef({area, tab, selectedCompanyId});
 const portfolio = portfolioFacts({companies,records:dataWorkspace.state.records,snapshots:diagnosticSnapshots,requests:supportRequests,actions,goals,comments,actionCompanyId:companies[0].id,syncs:dataWorkspace.state.syncs,today,assignments});
 const game=useGamification(companies[0].id,actions,dataWorkspace.state.records,diagnosticSnapshots);
 const {earned,notice}=game;
 const membership=useSubscriptions(companies[0],{units:businessUnits.length,metrics:dataWorkspace.state.records.length},area,notify);
 const ai=useAiPreview({company:companies[0],plan:membership.subscription.plan,area,records:dataWorkspace.state.records,snapshots:diagnosticSnapshots,units:businessUnits,goals,onApply:applyAiSuggestion,notify});
 const governanceInput={company:companies[0],details:companyDetails,units:businessUnits,records:dataWorkspace.state.records,snapshots:diagnosticSnapshots,goals,actions,support:supportRequests,analyses:ai.analyses,notes:aiNotes};
 const privacyData=governanceDataset(governanceInput);
 const governance=useGovernance({company:companies[0],companies,unitIds:businessUnits.map(unit=>unit.id),data:privacyData,area,notify});
 const baseAudit=operationalAudit({...governanceInput,assignments,comments,commercial:membership.requests,catalog:membership.catalog,subscription:membership.subscription,achievements:game.events,xpRules:game.ruleHistory});
 const xpLabel=Object.values(game.rules.points).some(value=>value!==null)||game.events.some(item=>item.points!==null)?`${new Intl.NumberFormat('pt-BR').format(game.xp)} XP ativos`:'XP não configurado';

 useEffect(()=>{
   const timers = diagnosticSnapshots.filter(snapshot=>snapshot.runs?.[0]?.state==='processing').map(snapshot=>{
     const run = snapshot.runs![0];
     return window.setTimeout(()=>{
       const endedAt = new Date().toISOString();
       setDiagnosticSnapshots(current=>current.map(item=>{
         if(item.id!==snapshot.id || item.runs?.[0]?.id!==run.id || item.runs[0].state!=='processing') return item;
         return {...item,runs:[{...run,state:run.simulateFailure?'error':'ready',endedAt},...item.runs.slice(1)]};
       }));
     },Math.max(0,Date.parse(run.startedAt)+750-Date.now()));
   });
   return ()=>timers.forEach(timer=>window.clearTimeout(timer));
 },[diagnosticSnapshots]);

 useEffect(()=>{
   if(!today) return;
   actions.filter(action=>isOverdue(action,today)||dueSoon(action,today,warningDays)).forEach(action=>{
     const late = isOverdue(action,today);
     const key = `${action.id}:${action.due}:${late?'late':`soon-${warningDays}`}`;
     if(deadlineNotices.current.has(key)) return;
     deadlineNotices.current.add(key);
     notify({title:late?'Ação atrasada':'Prazo próximo', detail:`${action.title} · ${action.owner} · ${action.scope??'Todas as unidades'} · prazo ${action.due}`,page:'actions',target:{kind:'action',id:action.id}});
   });
 },[actions,today,warningDays,notify]);

 useEffect(()=>{
   if(!focusTarget) return;
   const frame = requestAnimationFrame(()=>{
     const element = document.querySelector<HTMLElement>(`[data-${focusTarget.kind}-id="${CSS.escape(focusTarget.id)}"]`);
     element?.scrollIntoView({block:'center',behavior:window.matchMedia('(prefers-reduced-motion: reduce)').matches?'instant':'smooth'});
     element?.focus({preventScroll:true});
     setFocusTarget(null);
   });
   return ()=>cancelAnimationFrame(frame);
 },[focusTarget,tab]);

 function markNotification(id: string, read: boolean) {
   setNotifications(current=>current.map(item=>item.id===id?{...item,read}:item));
 }

 function assignConsultant(id: string, consultant: string, reason:string) {
   const company = companies.find(item=>item.id===id);
   if (area!=='management'||!company || company.consultant===consultant || !consultants.includes(consultant)||!reason.trim()) return;
   const event:AssignmentEvent = {...executionEvent(`Consultor: ${company.consultant} → ${consultant} · escopo: empresa inteira · ${reason.trim()}`),companyId:id,from:company.consultant,to:consultant,reason:reason.trim(),author:'Gestor iLimit demonstrativo'};
   setAssignments(current=>[event,...current]);
   setCompanies(current=>current.map(item=>item.id===id?{...item,consultant}:item));
   notify({title:'Responsável da empresa atualizado',detail:`${company.name} · ${company.consultant} → ${consultant}`,page:'companies',target:{kind:'company',id}},'management');
 }

 function saveCapacity(consultant:string,limit:number,note:string) {
   if(area!=='management'||!consultants.includes(consultant)||!Number.isSafeInteger(limit)||limit<0||!note.trim()) return;
   const previous=capacities[consultant];
   const event=executionEvent(`Limite informado de empresas: ${previous?.limit??'não informado'} → ${limit} · ${note.trim()}`);
   setCapacities(current=>({...current,[consultant]:{limit,note:note.trim(),history:[event,...(current[consultant]?.history??[])]}}));
   notify({title:'Capacidade informada atualizada',detail:`${consultant} · limite de ${limit} empresas`,page:'consultants'},'management');
 }

 function saveCompany(name: string, sector: string, details: CompanyDetails) {
   const company = companies[0];
   setCompanies(current=>current.map(item=>item.id===company.id?{...item,name,sector}:item));
   setCompanyDetails(details);
   governance.record('Cadastro atualizado',`company:${company.id}`,'Registrado',company.id,'Estrutura');
   setSupportRequests(current=>current.map(request=>request.companyId===company.id?{...request,company:name}:request));
   notify({title:'Dados da empresa atualizados',detail:name,page:'setup'});
 }

 async function inviteAccess(invite: Omit<AccessInvite,'id'|'status'>) {
   if(accessApiConfig){
     const created=await createAccessInvitation(accessApiConfig,invite);
     setAccessInvites(current=>[mapApiInvitation(created),...current]);
     notify({title:'Convite criado na API',detail:invite.email+' · '+invite.role,page:'setup'});
     return;
   }
   setAccessInvites(current=>[{...invite,id:crypto.randomUUID(),status:'Pendente'},...current]);
   notify({title:'Convite criado',detail:invite.email+' · '+invite.role,page:'setup'});
 }

 async function revokeAccessInvite(id: string, reason: string) {
   if(accessApiConfig) await revokeAccessInvitation(accessApiConfig,id,reason);
   setAccessInvites(current=>current.map(invite=>invite.id===id?{...invite,status:'Revogado',revocationReason:reason}:invite));
   notify({title:'Convite revogado',detail:'A operação foi registrada com justificativa.',page:'setup'});
 }

 async function toggleAccessMember(id: string) {
   const member=accessMembers.find(item=>item.id===id);
   if(accessApiConfig && member){
     await changeAccessMemberStatus(accessApiConfig,id,member.status!=='Ativa');
   }
   setAccessMembers(current=>current.map(member=>member.id===id?{...member,status:member.status==='Ativa'?'Suspensa':'Ativa'}:member));
   notify({title:'Status de acesso atualizado',detail:'Alteração demonstrativa registrada.',page:'setup'});
 }

 async function grantSupport(grant: Omit<SupportGrant,'id'|'status'>) {
   if(accessApiConfig){
     const created=await createSupportGrant(accessApiConfig,grant);
     setSupportGrants(current=>[mapApiGrant(created),...current]);
     notify({title:'Suporte temporário concedido na API',detail:'Escopo: '+grant.scope+' · expira em '+grant.expiresAt,page:'setup'});
     return;
   }
   setSupportGrants(current=>[{...grant,id:crypto.randomUUID(),status:'Ativo'},...current]);
   notify({title:'Suporte temporário concedido',detail:'Escopo: '+grant.scope+' · expira em '+grant.expiresAt,page:'setup'});
 }

 async function revokeSupport(id: string) {
   if(accessApiConfig) await revokeSupportGrant(accessApiConfig,id);
   setSupportGrants(current=>current.map(grant=>grant.id===id?{...grant,status:'Revogado'}:grant));
   notify({title:'Acesso temporário revogado',detail:'A operação demonstrativa foi registrada.',page:'setup'});
 }

 function saveDiagnosticEvidence(draft: EvidenceDraft) {
   const record: DiagnosticEvidence = {...draft,id:crypto.randomUUID(),recordedAt:new Date().toISOString()};
   setDiagnosticEvidence(current=>({...current,[questionIndex]:[record,...(current[questionIndex]??[])]}));
   notify({title:'Contexto do diagnóstico registrado',detail:diagnosticQuestions[questionIndex].dimension,page:'diagnostic'});
 }

 function saveDiagnosticVersion(period: string, unitId: string, simulateFailure: boolean) {
   if(!/^\d{4}-(0[1-9]|1[0-2])$/.test(period)||!['all',...businessUnits.map(unit=>unit.id)].includes(unitId)) return 'Informe um período e um escopo válidos.';
   if (diagnosticQuestions.some((_,index)=>!answers[index])) return 'Responda todas as perguntas antes de salvar uma versão.';
   const responses = diagnosticQuestions.map((question,index)=>({
     dimension:question.dimension,prompt:question.prompt,answer:answers[index],
     evidence:structuredClone(diagnosticEvidence[index]??[]),
   }));
   const repeated = diagnosticSnapshots.find(snapshot=>snapshot.companyId===companies[0].id&&snapshot.period===period&&(snapshot.scopeId??'all')===unitId&&JSON.stringify(snapshot.responses)===JSON.stringify(responses));
   if (repeated) return `Este conteúdo já está salvo na versão ${repeated.sequence} deste período.`;
   const snapshot: DiagnosticSnapshot = {
     id:crypto.randomUUID(),companyId:companies[0].id,companyName:companies[0].name,
     sequence:diagnosticSnapshots.length+1,period,savedAt:new Date().toISOString(),responses,
     scopeId:unitId,scopeName:unitId==='all'?'Todas as unidades':businessUnits.find(unit=>unit.id===unitId)!.name,
     questionnaireVersion:diagnosticQuestionnaireVersion,
     runs:[{id:crypto.randomUUID(),state:'processing',startedAt:new Date().toISOString(),simulateFailure}],
     reviews:[],
   };
   setDiagnosticSnapshots(current=>[snapshot,...current]);
   notify({title:'Versão do diagnóstico salva',detail:`Versão ${snapshot.sequence} · ${period.split('-').reverse().join('/')}`,page:'history'});
   return `Versão ${snapshot.sequence} salva. Processamento demonstrativo iniciado; acompanhe no Histórico.`;
 }

 function retryDiagnostic(id:string) {
   const snapshot = diagnosticSnapshots.find(item=>item.id===id);
   if(snapshot?.runs?.[0]?.state!=='error') return;
   const run:DiagnosticRun = {id:crypto.randomUUID(),state:'processing',startedAt:new Date().toISOString(),simulateFailure:false};
   setDiagnosticSnapshots(current=>current.map(item=>item.id===id?{...item,runs:[run,...(item.runs??[])]}:item));
 }

 function reviewDiagnostic(id:string,state:ReviewState,message:string) {
   const snapshot = diagnosticSnapshots.find(item=>item.id===id);
   if(area!=='management'||!snapshot||snapshot.runs?.[0]?.state==='processing'||snapshot.runs?.[0]?.state==='error'||!reviewStates.includes(state)||!message.trim()) return;
   const review:DiagnosticReview = {id:crypto.randomUUID(),state,message:message.trim(),author:'iLimit · revisor demonstrativo',at:new Date().toISOString()};
   setDiagnosticSnapshots(current=>current.map(item=>item.id===id?{...item,reviews:[review,...(item.reviews??[])]}:item));
   notify({title:'Parecer da iLimit registrado',detail:`Versão ${snapshot.sequence} · ${state}`,page:'history'});
 }

 function saveBusinessUnit(unit: BusinessUnit) {
   const previous = businessUnits.find(item=>item.id===unit.id);
   governance.record(previous?'Unidade atualizada':'Unidade cadastrada',`unit:${unit.id}`,'Registrada',companies[0].id,'Estrutura');
   setBusinessUnits(current=>previous?current.map(item=>item.id===unit.id?unit:item):[...current,unit]);
   if (previous&&previous.name!==unit.name) {
     setGoals(current=>current.map(goal=>goal.scope===previous.name?{...goal,scope:unit.name}:goal));
     setActions(current=>current.map(action=>action.scope===previous.name?{...action,scope:unit.name}:action));
   }
   notify({title:previous?'Unidade atualizada':'Filial cadastrada',detail:unit.name,page:'setup'});
 }

 function commentOnItem(target: CommentTarget, message: string) {
   const company = companies.find(item=>item.id===selectedCompanyId);
   const item = target.kind==='goal' ? goals.find(goal=>goal.id===target.id) : actions.find(action=>action.id===target.id);
   if (area!=='management' || company?.id!==companies[0].id || !item || !message.trim()) return;
   const comment: ConsultativeComment = {
     id:crypto.randomUUID(),companyId:company.id,target,message:message.trim(),
     author:'iLimit · usuário demonstrativo',at:new Date().toISOString(),
   };
   setComments(current=>[comment,...current]);
   notify({title:'Novo comentário da iLimit',detail:item.title,page:target.kind==='goal'?'goals':'actions',target});
 }

 function createSupport(draft: SupportDraft) {
   const request: SupportRequest = {
     ...draft, id: crypto.randomUUID(), company: companies[0].name, companyId:companies[0].id, state: 'Aberta',assignee:companies[0].consultant,
     history: [{id:crypto.randomUUID(),state:'Aberta',kind:'created',assignee:companies[0].consultant,message:'Solicitação enviada pela empresa.',author:'Cliente demonstrativo',at:new Date().toISOString()}],
   };
   setSupportRequests(current=>[request,...current]);
   notify({title:'Solicitação de apoio enviada',detail:request.subject,page:'support',target:{kind:'support',id:request.id}});
   notify({title:'Nova solicitação de apoio',detail:`${request.company} · ${request.subject} · ${request.assignee}`,page:'support',target:{kind:'support',id:request.id}},'management');
 }

 function updateSupport(id: string, state: SupportState, message: string) {
   const request = supportRequests.find(item=>item.id===id);
   if (area!=='management'||!request || !message.trim() || !supportStates.includes(state)) return;
   const entry = {id:crypto.randomUUID(),state,kind:request.state===state?'comment' as const:'status' as const,assignee:request.assignee,message:message.trim(),author:'Gestor iLimit demonstrativo',at:new Date().toISOString()};
   setSupportRequests(current=>current.map(item=>item.id===id?{...item,state,history:[entry,...item.history]}:item));
   notify({title:'Atendimento atualizado',detail:`${request.subject} · ${state}`,page:'support',target:{kind:'support',id}});
 }

 function assignSupport(id:string,consultant:string,reason:string) {
   const request=supportRequests.find(item=>item.id===id);
   if(area!=='management'||!request||!consultants.includes(consultant)||request.assignee===consultant||!reason.trim()) return;
   const entry={id:crypto.randomUUID(),state:request.state,kind:'assignment' as const,assignee:consultant,message:`Responsável: ${request.assignee??'não atribuído'} → ${consultant} · ${reason.trim()}`,author:'Gestor iLimit demonstrativo',at:new Date().toISOString()};
   setSupportRequests(current=>current.map(item=>item.id===id?{...item,assignee:consultant,history:[entry,...item.history]}:item));
   notify({title:'Responsável do apoio atualizado',detail:`${request.subject} · ${consultant}`,page:'support',target:{kind:'support',id}});
 }

 function saveMetric(entry: MetricDraft) {
   dataWorkspace.saveMetric(entry);
   notify({title:'Métrica registrada',detail:`${entry.metric} · ${entry.dimension}`,page:'data'});
 }

 function toggleAction(id: string) {
   const action = actions.find(item => item.id === id);
   if (!action) return;
   const event = executionEvent(action.completed?'Ação reaberta.':'Ação concluída.');
   const next = actions.map(item => item.id === id ? {...item, completed: !item.completed, history:[event,...(item.history??[])]} : item);
   setActions(next);
   notify({title:action.completed?'Ação reaberta':'Ação concluída',detail:action.title,page:'actions',target:{kind:'action',id}});
 }

 function addAction(draft: ActionDraft) {
   if(!draft.title.trim()||!draft.owner.trim()||!validDate(draft.due)||!dimensions.some(item=>item.name===draft.dimension)||!['Todas as unidades',...businessUnits.map(item=>item.name)].includes(draft.scope??'Todas as unidades')) return;
   const action: PlanAction = {...draft, id: crypto.randomUUID(), status: 'Pendente', completed: false,history:[executionEvent(`Ação criada · responsável ${draft.owner} · prazo ${draft.due}.`)]};
   setActions(current => [action, ...current]);
   notify({title:'Ação criada',detail:`${action.title} · responsável ${action.owner}`,page:'actions',target:{kind:'action',id:action.id}});
 }

 function setActionStatus(id:string,status:'Pendente'|'Em andamento') {
   const action = actions.find(item=>item.id===id);
   if(!action||action.completed||action.status===status) return;
   setActions(current=>current.map(item=>item.id===id?{...item,status,history:[executionEvent(`Execução: ${action.status} → ${status}.`),...(item.history??[])]}:item));
   notify({title:'Execução atualizada',detail:`${action.title} · ${status}`,page:'actions',target:{kind:'action',id}});
 }

 function editAction(id: string, changes: ActionChanges) {
   const action = actions.find(item=>item.id===id);
   if (!action || !changes.title.trim() || !changes.owner.trim() || !validDate(changes.due)) return;
   if (action.title===changes.title && action.owner===changes.owner && action.due===changes.due) return;
   const changed = [action.title!==changes.title?`Nome: ${action.title} → ${changes.title}`:'',action.owner!==changes.owner?`Responsável: ${action.owner} → ${changes.owner}`:'',action.due!==changes.due?`Prazo: ${action.due} → ${changes.due}`:''].filter(Boolean).join(' · ');
   setActions(current=>current.map(item=>item.id===id?{...item,...changes,history:[executionEvent(changed),...(item.history??[])]}:item));
   notify({title:'Ação atualizada',detail:changes.title,page:'actions',target:{kind:'action',id}});
 }

 function editGoal(id: string, changes: GoalChanges) {
   const goal = goals.find(item=>item.id===id);
   if (!goal || !changes.title.trim() || !Number.isFinite(changes.target)) return;
   if (goal.title===changes.title && goal.target===changes.target && goal.direction===changes.direction) return;
   const changed = `Meta revisada · nome: ${goal.title} → ${changes.title} · alvo: ${goal.target} (${goal.direction==='minimum'?'mínimo':'máximo'}) → ${changes.target} (${changes.direction==='minimum'?'mínimo':'máximo'}) ${goal.unit}.`;
   setGoals(current=>current.map(item=>item.id===id?{...item,...changes,history:[executionEvent(changed),...(item.history??[])]}:item));
   notify({title:'Meta atualizada',detail:changes.title,page:'goals',target:{kind:'goal',id}});
 }

 function addActionEvidence(id: string, description: string) {
   const content = description.trim();
   const action = actions.find(item=>item.id===id);
   if (!content || !action) return;
   const evidence = {
     id: crypto.randomUUID(),
     description: content,
     recordedAt: new Date().toISOString(),
     author: 'Usuário demonstrativo',
   };
   setActions(current => current.map(action => action.id === id
     ? {...action, evidence: [evidence, ...(action.evidence ?? [])],history:[executionEvent('Evidência registrada na ação.'),...(action.history??[])]}
     : action));
   notify({title:'Evidência registrada',detail:action.title,page:'actions',target:{kind:'action',id}});
 }

 const navigate: Navigate = (page, source) => {
   if(page!=='setup'&&page!=='onboarding') setSetupFromOnboarding(false);
   if (page==='crm') setCrmCompany('');
   if (page==='companies') setSelectedCompanyId(null);
   if (page === tab) return;
   setHasNavigated(true);
   origin.current = source?.getBoundingClientRect() ?? marker.current?.getBoundingClientRect() ?? null;
   if (page === 'goals') setGoalSource(null);
   if (page === 'actions') setActionSource(null);
   if (page === 'support') setSupportSource(null);
   if (page === 'support') setSupportCompanyFilter('');
   if (page === 'history') setHistoryCompanyId(null);
   setTab(page);
 };

 function openCompany(company: Company, button: HTMLElement) {
   navigate('companies',button);
   setSelectedCompanyId(company.id);
 }

 function openGoalFromPriority(source: GoalSource, button: HTMLElement) {
   navigate('goals', button);
   setGoalSource(source);
 }

 function openAction(source: ActionSource, button: HTMLElement) {
   navigate('actions', button);
   setActionSource(source);
 }

 function openTrackedItem(target:NotificationTarget,button:HTMLElement) {
   navigate(target.kind==='goal'?'goals':target.kind==='action'?'actions':target.kind==='support'?'support':target.kind==='subscription'?'account':target.kind==='analysis'?'coach':target.kind==='privacy'||target.kind==='incident'?'governance':'companies',button);
   if(target.kind==='company') setSelectedCompanyId(target.id);
   setFocusTarget(target);
 }

 function addGoal(draft: GoalDraft) {
   if(!draft.title.trim()||!draft.unit.trim()||!Number.isFinite(draft.target)||!validMonth(draft.period)||!dimensions.some(item=>item.name===draft.dimension)||!['Todas as unidades',...businessUnits.map(item=>item.name)].includes(draft.scope)) return;
   const goal = {...draft, id: crypto.randomUUID(), readings: [],history:[executionEvent(`Meta criada · alvo ${draft.target} ${draft.unit} · ${draft.scope} · ${draft.period}.`)]};
   setGoals(current => [goal, ...current]);
   notify({title:'Meta criada',detail:goal.title,page:'goals',target:{kind:'goal',id:goal.id}});
 }

 function applyAiSuggestion(payload:AiPayload,aiOrigin:AiOrigin,context:AiContext):AiResource {
   const scope=context.scopeId==='all'?'Todas as unidades':businessUnits.find(unit=>unit.id===context.scopeId)!.name;
   const id=crypto.randomUUID();const event=executionEvent(`Rascunho do ICF Coach revisado e confirmado · ${context.dimension} · ${context.period}.`);
   if(payload.kind==='goal') {
     const goal:Goal={id,title:payload.title,dimension:context.dimension,scope,period:context.period,unit:payload.unit,direction:payload.direction,target:payload.target,aiOrigin,readings:[],history:[event]};
     setGoals(current=>[goal,...current]);notify({title:'Meta revisada do ICF Coach criada',detail:goal.title,page:'goals',target:{kind:'goal',id},aiOrigin});
     return {id,title:goal.title,page:'goals'};
   }
   if(payload.kind==='action') {
     const action:PlanAction={id,title:payload.title,owner:payload.owner,due:payload.due,dimension:context.dimension,scope,goalId:payload.goalId,aiOrigin,status:'Pendente',completed:false,history:[event]};
     setActions(current=>[action,...current]);notify({title:'Ação revisada do ICF Coach criada',detail:action.title,page:'actions',target:{kind:'action',id},aiOrigin});
     return {id,title:action.title,page:'actions'};
   }
   if(payload.kind==='notification') {
     const noticeId=notify({title:payload.title,detail:payload.detail,page:'coach',target:{kind:'analysis',id:aiOrigin.analysisId},aiOrigin});
     return {id:noticeId,title:payload.title,page:'notifications'};
   }
   const note:AiDiagnosticNote={id,companyId:context.companyId,title:payload.title,body:payload.body,dimension:context.dimension,period:context.period,scopeId:context.scopeId,scopeName:scope,aiOrigin};
   setAiNotes(current=>[note,...current]);notify({title:'Nota qualitativa revisada registrada',detail:note.title,page:'history',aiOrigin});
   return {id,title:note.title,page:'history'};
 }

 function recordGoalReading(id: string, value: number, date: string) {
   const goal = goals.find(item=>item.id===id);
   if (!goal || !Number.isFinite(value) || !validDate(date) || !date.startsWith(`${goal.period}-`)) return;
   setGoals(current => current.map(goal => goal.id === id
     ? {...goal, readings: [{value, date,author:'Usuário demonstrativo',at:new Date().toISOString()}, ...goal.readings].sort((a, b) => b.date.localeCompare(a.date)),history:[executionEvent(`Medição: ${value} ${goal.unit} · referência ${date}.`),...(goal.history??[])]}
     : goal));
   notify({title:'Medição registrada',detail:`${goal.title} · ${value} ${goal.unit}`,page:'goals',target:{kind:'goal',id}});
 }

 useLayoutEffect(() => {
   if (previousPage.current.area === area && previousPage.current.tab === tab && previousPage.current.selectedCompanyId === selectedCompanyId) return;
   previousPage.current = {area, tab, selectedCompanyId};
   if (viewport.current) viewport.current.scrollTop = 0;
   if (window.matchMedia('(max-width: 850px)').matches) window.scrollTo(0, 0);
   heading.current?.focus({preventScroll:true});

   const source = origin.current;
   origin.current = null;
   const badge = marker.current;
   if (!source || !badge?.animate || badge.closest('[data-motion]')?.getAttribute('data-motion') !== 'playing' || window.matchMedia('(prefers-reduced-motion: reduce)').matches) return;

   // Use the same destination icon from the selected control through to the title.
   const destination = badge.getBoundingClientRect();
   const x = source.left + (source.width - destination.width) / 2 - destination.left;
   const y = source.top + (source.height - destination.height) / 2 - destination.top;
   const animation = badge.animate([
     {transform: `translate(${x}px, ${y}px) scale(.55)`, opacity: .7},
     {transform: 'translate(0, 0) scale(1)', opacity: 1},
   ], {duration: 360, easing: 'cubic-bezier(.22,1,.36,1)'});
   return () => animation.cancel();
 }, [area, tab, selectedCompanyId]);

 const selectArea = (selected: Area, source: HTMLElement) => {
   if (selected === area) return;
   setHasNavigated(true);
   origin.current = source.getBoundingClientRect();
   setArea(selected);
   setMobileMenuOpen(false);
   setSetupFromOnboarding(false);
   setTab('overview');
   setSelectedCompanyId(null);
   game.setNotice(null);
 };
 const PageIcon = hubPages[tab].icon;
 const selectedDimension = dimensionLinks.find(dimension => dimension.tab === tab);
 const pageTitle=tab==='overview'?(area==='management'?'Visão da iLimit':companies[0].name):tab==='companies'&&selectedCompany?selectedCompany.name:tab==='account'&&area==='management'?'Planos e recursos':hubPages[tab].label;
 useEffect(()=>{document.title=`${pageTitle} | ${areaNames[area]} | ICF Hub`;},[pageTitle,area]);
 return (
   <ConsultantDirectory.Provider value={consultants}><MotionSystem><HubEntrance>
   <div className="hub-shell">
     <a className="hub-skip-link" href="#hub-content-title" inert={mobileMenuOpen} onClick={event=>{event.preventDefault();heading.current?.focus();}}>Pular para o conteúdo</a>
     <HubNavigation key={area} area={area} tab={tab} onNavigate={navigate} menuOpen={mobileMenuOpen} onMenuOpen={setMobileMenuOpen} />
     <main className="main hub-main" inert={mobileMenuOpen}>
       <header className="topbar hub-topbar">
         <img className="hub-mobile-brand" src="/icons/ilimit.svg" width="27" height="28" alt="iLimit" data-brand-destination />
         <div className="hub-area-switch" role="group" aria-label="Alternar visão de demonstração">
           {(['management','client'] as const).map(view => (
             <button key={view} type="button" aria-pressed={area === view}
               onClick={event=>selectArea(view, event.currentTarget)}>{areaNames[view]}</button>
           ))}
         </div>
         <div className="hub-topbar-status">
           <a className="motion-lab-link" href="/design-system" aria-label="Abrir Motion Lab, o design system"><WandSparkles size={14} aria-hidden="true"/><span>Motion Lab</span></a>
           <MotionControl/>
           <span className="demo">Dados demonstrativos</span>
           <button type="button" className="hub-notification-bell" aria-label={`Notificações, ${unreadNotifications} não lidas`}
             onClick={event=>navigate('notifications',event.currentTarget)}>
             <Bell size={18} aria-hidden="true"/><span aria-hidden="true">{unreadNotifications}</span>
           </button>
         </div>
       </header>
       <div className="content hub-content" ref={viewport} data-route-motion={hasNavigated}>
         <header className="hub-page-heading">
           <span ref={marker} className="hub-page-icon" aria-hidden="true"><PageIcon size={24} /></span>
           <h1 id="hub-content-title" ref={heading} tabIndex={-1}><span className="hub-page-title" key={`${area}-${tab}-${selectedCompanyId??''}`}>{pageTitle}</span></h1>
         </header>
         <div key={`${area}-${tab}-${selectedCompanyId??''}`} className="hub-page-body">
           {tab === 'overview' && (area === 'management'
             ? <ManagementDashboard crm={crm} companies={companies} facts={portfolio} onNavigate={navigate} onOpenCompany={openCompany} onOpenClientDimension={(page, source)=>{
                 navigate(page, source);
                 setArea('client');
               }} />
             : <ClientDashboard answered={Object.keys(answers).length} questions={diagnosticQuestions.length}
                 metrics={dataWorkspace.state.records.length} records={dataWorkspace.state.records} company={companies[0]} actions={actions} earned={earned} xpLabel={xpLabel} goals={goals} units={businessUnits} onNavigate={navigate} />)}
 {tab==='crm'&&area==='management'&&<CrmWorkspace initialCompany={crmCompany} companies={companies} crm={crm} onOpen={openCompany} onNavigate={navigate}/>}
 {tab==='operations'&&area==='management'&&<OperationsHub/>}
 {tab==='organization'&&area==='management'&&<OrganizationStudio companies={companies} crm={crm} onNavigate={navigate}/>}
 {area==='client'&&['actions','goals','data','reports','priorities'].includes(tab)&&<DimensionActivity actions={actions} goals={goals} metrics={dataWorkspace.state.records.filter(r=>r.companyId===companies[0].id).map(r=>r.versions[0])} initial={tab==='goals'?'Metas':tab==='data'?'Indicadores':'Ações'} onNavigate={navigate}/>}
 {area==='client'&&tab==='dimension-comercial'&&<RetailStudio units={businessUnits} onNavigate={navigate}/>}
 {area==='management'&&tab==='consultants'&&<section className="insight-panel"><div className="studio-toolbar"><h2>Empresas por consultor</h2><button type="button" className="hub-shortcut" onClick={e=>navigate('organization',e.currentTarget)}>Organizar equipes</button></div><WorkloadChart companies={companies}/></section>}
 {tab==='retail'&&area==='client'&&<RetailStudio detail units={businessUnits} onNavigate={navigate}/>}
 {tab==='onboarding'&&<Onboarding steps={onboardingSteps} step={onboardingStep} company={companies[0]} details={companyDetails} units={businessUnits} onBack={()=>setOnboardingStep(Math.max(0,onboardingStep-1))} onNext={()=>setOnboardingStep(Math.min(onboardingSteps.length-1,onboardingStep+1))} onSetup={button=>{setSetupFromOnboarding(true);navigate('setup',button);}} onFinish={()=>navigate('diagnostic')}/>}
 {tab==='data'&&<DataWorkspaceView workspace={dataWorkspace} units={businessUnits} companyName={companies[0].name} onManual={saveMetric}/>}
 {tab==='governance'&&<GovernanceView area={area} workspace={governance} company={companies[0]} companies={companies} units={businessUnits} data={privacyData} baseAudit={baseAudit} target={focusTarget?.kind==='incident'?'incident':focusTarget?.kind==='privacy'?'privacy':undefined}/>}
 {tab==='coach'&&<AiCoachView workspace={ai} company={companies[0]} units={businessUnits} records={dataWorkspace.state.records} snapshots={diagnosticSnapshots} goals={goals} targetId={focusTarget?.kind==='analysis'?focusTarget.id:undefined} onNavigate={navigate} onSupport={(source,button)=>{navigate('support',button);setSupportSource(source);}}/>}
 {tab==='priorities'&&<ExplainablePriorities company={companies[0]} units={businessUnits} snapshots={diagnosticSnapshots} records={dataWorkspace.state.records} onNavigate={navigate} onCreateGoal={openGoalFromPriority} onCreateAction={openAction} onSupport={(source,button)=>{navigate('support',button);setSupportSource(source);}}/>}
 {tab==='goals'&&<GoalsView goals={goals} actions={actions} source={goalSource} onAdd={addGoal} onMeasure={recordGoalReading} comments={clientComments} onEdit={editGoal}
   scopes={['Todas as unidades',...businessUnits.map(unit=>unit.name)]}
   onCreateAction={(goalId, button)=>openAction({goalId}, button)}/>}
 {tab==='progress'&&<ExecutionProgress actions={actions} goals={goals} warningDays={warningDays} onOpen={openTrackedItem}><GamificationView events={game.events} earned={earned} xp={game.xp} rules={game.rules} onNavigate={navigate}/></ExecutionProgress>}
 {tab==='support'&&<SupportView area={area} requests={area==='management'?supportRequests:supportRequests.filter(item=>item.companyId===companies[0].id)} source={supportSource} companies={companies} companyFilter={supportCompanyFilter} onCompanyFilter={setSupportCompanyFilter} onAssign={assignSupport} onCreate={createSupport} onUpdate={updateSupport}/>}
 {tab==='account'&&<SubscriptionWorkspace area={area} plans={membership.plans} catalog={membership.catalog} subscription={membership.subscription} requests={membership.requests} usage={{units:businessUnits.length,metrics:dataWorkspace.state.records.length}} targetId={focusTarget?.kind==='subscription'?focusTarget.id:undefined} onCreate={membership.create} onReview={membership.review} onPublish={membership.publish} onNavigate={navigate}>
   <XpRulesEditor history={game.ruleHistory} onPublish={(points,reason)=>{if(area!=='management') return false;const published=game.publish(points,reason);if(published) notify({title:'Regra demonstrativa de XP publicada',detail:reason,page:'account'},'management');return published;}}/>
 </SubscriptionWorkspace>}
 {tab==='notifications'&&<NotificationsView notifications={areaNotifications} onRead={markNotification}
   onReadAll={()=>setNotifications(current=>current.map(item=>item.area===area?{...item,read:true}:item))} onOpen={(item,button)=>{markNotification(item.id,true);if(item.target) openTrackedItem(item.target,button);else navigate(item.page,button);}} onRetry={delivery.retry} failNext={delivery.failNext} onFailNext={delivery.setFailNext}/>}
 {tab==='setup'&&<>{setupFromOnboarding&&<section className="insight-panel"><h2>Configuração pelo guia inicial</h2><p>Salve os dados fictícios e retorne à etapa em que parou.</p><button type="button" className="secondary-button" onClick={event=>{setSetupFromOnboarding(false);navigate('onboarding',event.currentTarget);}}>Voltar ao guia inicial</button></section>}<CompanySetup company={companies[0]} details={companyDetails} units={businessUnits} onSave={saveCompany} onSaveUnit={saveBusinessUnit}/><AccessWorkspace units={businessUnits} members={accessMembers} invites={accessInvites} grants={supportGrants} onInvite={inviteAccess} onToggleMember={toggleAccessMember} onGrant={grantSupport} onRevokeGrant={revokeSupport} onRevokeInvite={revokeAccessInvite}/></>}
 {tab==='history'&&<>{area==='management'&&historyCompanyId&&<section className="insight-panel"><h2>Ciclos de {companies.find(item=>item.id===historyCompanyId)?.name}</h2><button type="button" className="secondary-button" onClick={()=>setHistoryCompanyId(null)}>Ver todos os ciclos da carteira</button></section>}<DiagnosticHistory snapshots={area==='management'&&historyCompanyId?diagnosticSnapshots.filter(item=>item.companyId===historyCompanyId):diagnosticSnapshots} onReview={area==='management'?reviewDiagnostic:undefined} onRetry={retryDiagnostic} onOpenReport={(id,button)=>{
   setReportSnapshotId(id);
   navigate('reports',button);
 }}/></>}
 {tab==='integrations'&&<IntegrationWorkspace workspace={dataWorkspace} units={businessUnits} companyName={companies[0].name}/>}
 {tab==='history'&&<AiDiagnosticNotes notes={aiNotes.filter(note=>area==='client'?note.companyId===companies[0].id:!historyCompanyId||note.companyId===historyCompanyId)}/>}
 {tab==='reports'&&<DiagnosticReport snapshots={diagnosticSnapshots} selectedId={reportSnapshotId} onSelect={setReportSnapshotId} onNavigate={navigate}/>}
 {tab==='companies'&&area==='management'&&(selectedCompany
   ? <CompanyProfile onRelationship={button=>{navigate('crm',button);setCrmCompany(selectedCompany.id);}} company={selectedCompany}
       goals={selectedCompany.id===companies[0].id?goals:[]}
       actions={selectedCompany.id===companies[0].id?actions:[]}
       answers={selectedCompany.id===companies[0].id?diagnosticQuestions.map((question,index)=>({dimension:question.dimension,answer:answers[index],evidence:diagnosticEvidence[index]??[]})):[]}
       support={supportRequests.filter(request=>request.companyId===selectedCompany.id)}
       snapshots={diagnosticSnapshots.filter(snapshot=>snapshot.companyId===selectedCompany.id)} assignments={assignments.filter(event=>event.companyId===selectedCompany.id)}
       onHistory={(companyId,button)=>{navigate('history',button);setHistoryCompanyId(companyId);}}
       onSupport={(companyId,button)=>{navigate('support',button);setSupportCompanyFilter(companyId);}}
       onBack={()=>setSelectedCompanyId(null)} onNavigate={navigate} onAssign={assignConsultant}
       comments={comments.filter(comment=>comment.companyId===selectedCompany.id)} onComment={commentOnItem}/>
   : <CompanyPortfolio facts={portfolio} filters={portfolioFilters} onFilters={setPortfolioFilters} onOpen={openCompany}/>)}
 {tab==='consultants'&&area==='management'&&<ConsultantOperations facts={portfolio} requests={supportRequests} capacities={capacities} onCapacity={saveCapacity} onOpen={openCompany} onSupport={navigate}/>}
 {tab==='diagnostic'&&<Questionnaire questions={diagnosticQuestions} questionIndex={questionIndex} answers={answers} evidence={diagnosticEvidence} units={businessUnits}
   onAnswer={answer=>setAnswers(current=>({...current,[questionIndex]:answer}))}
   onEvidence={saveDiagnosticEvidence}
   onBack={()=>setQuestionIndex(Math.max(0,questionIndex-1))}
   onNext={()=>{const next=Math.min(diagnosticQuestions.length,questionIndex+1);setQuestionIndex(next);}}
   onReview={()=>setQuestionIndex(0)} onSaveVersion={saveDiagnosticVersion}/>}
 {tab==='actions'&&<ActionPlanView actions={actions} goals={goals} source={actionSource} scopes={['Todas as unidades',...businessUnits.map(item=>item.name)]} warningDays={warningDays} onWarningDays={setWarningDays} onStatus={setActionStatus} onAdd={addAction} onToggle={toggleAction} onAddEvidence={addActionEvidence} comments={clientComments} onEdit={editAction}/>}
 {selectedDimension&&<DimensionView dimension={selectedDimension} actions={actions} goals={goals} snapshot={diagnosticSnapshots[0]} onNavigate={navigate}/>}
         </div>
       </div>
     </main>
     {area === 'client' && notice && <div inert={mobileMenuOpen}><RewardNotice key={notice} reward={notice} onClose={()=>game.setNotice(null)} /></div>}
   </div>
   </HubEntrance></MotionSystem></ConsultantDirectory.Provider>
 );
}
