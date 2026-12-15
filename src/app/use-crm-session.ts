import { createContext, useContext, useState, type Dispatch, type SetStateAction } from 'react';
import { consultants as initialConsultants, type Company } from '@/lib/mock';
import { validDate } from '@/lib/execution';

export const ConsultantDirectory = createContext(initialConsultants);
export const useConsultants = () => useContext(ConsultantDirectory);
export const stages: Company['status'][] = ['Onboarding', 'Em acompanhamento', 'Atenção'];
export const stageColors = ['#a699ff', '#71dbd3', '#f3c65c'];
export type Touchpoint = { id: string; companyId: string; title: string; owner: string; date: string; done: boolean };
type Contact = { id: string; companyId: string; name: string; channel: string };
type Entry = { id: string; companyId: string; message: string };
const normalize = (s: string) => s.trim().toLocaleLowerCase('pt-BR');
export function useCrmSession(companies: Company[], setCompanies: Dispatch<SetStateAction<Company[]>>) {
  const [teams, setTeams] = useState(['Relacionamento', 'Operações']);
  const [members, setMembers] = useState(initialConsultants.map((name, i) => ({ name, team: i === 0 ? 'Relacionamento' : 'Operações' })));
  const [contacts, setContacts] = useState<Contact[]>([]);
  const [events, setEvents] = useState<Entry[]>([]);
  const [agenda, setAgenda] = useState<Touchpoint[]>([
    {id:'retail-review', companyId:'1', title:'Revisar o mix de produtos por filial', owner:initialConsultants[0], date:'2026-12-15', done:false},
    {id:'atlas-return', companyId:'2', title:'Retorno sobre o plano de ação', owner:initialConsultants[1], date:'2026-12-16', done:false},
    {id:'campo-setup', companyId:'3', title:'Acompanhar o primeiro diagnóstico', owner:initialConsultants[0], date:'2026-12-18', done:false},
  ]);
  const roster = members.map(member => member.name);
  function record(companyId: string, message: string) {
    const event = { id:crypto.randomUUID(), companyId, message };
    setEvents(current => [event, ...current]);
  }
  function move(companyId: string, status: Company['status']) {
    const company = companies.find(item => item.id === companyId);
    if (!company || company.status === status || !stages.includes(status)) return;
    setCompanies(current => current.map(item => item.id === companyId ? {...item,status} : item));
    record(companyId, `${company.status} → ${status}`);
  }
  function addAccount(name: string, sector: string, consultant: string) {
    if (!name || !sector || !roster.includes(consultant) || companies.some(c => normalize(c.name) === normalize(name))) return false;
    const company: Company = {id:crypto.randomUUID(), name, sector, consultant, status:'Onboarding'};
    setCompanies(current => [...current, company]);
    record(company.id, 'Empresa adicionada à carteira');
    return true;
  }
  function addTeam(name: string) {
    if (!name || teams.some(t => normalize(t) === normalize(name))) return false;
    setTeams(current => [...current, name]); return true;
  }
  function saveMember(name: string, team: string) {
    if (!name || !teams.includes(team)) return false;
    const existing = members.find(m => normalize(m.name) === normalize(name));
    if (existing?.team === team) return false;
    setMembers(current => existing ? current.map(m => m.name === existing.name ? {...m,team} : m) : [...current,{name,team}]);
    return true;
  }
  function addContact(companyId: string, name: string, channel: string) {
    if (!companies.some(c => c.id === companyId) || !name || !channel) return false;
    const contact = {id:crypto.randomUUID(), companyId, name, channel};
    setContacts(current => [...current,contact]); record(companyId, `Contato adicionado: ${name}`); return true;
  }
  function schedule(item: Omit<Touchpoint,'id'|'done'>) {
    if (!companies.some(c => c.id === item.companyId) || !item.title || !roster.includes(item.owner) || !validDate(item.date)) return false;
    const next = {...item, id:crypto.randomUUID(), done:false};
    setAgenda(current => [...current,next]); record(item.companyId,`Agendado: ${item.title}`); return true;
  }
  function complete(item: Touchpoint) {
    if (item.done) return;
    setAgenda(current => current.map(entry => entry.id === item.id ? {...entry,done:true} : entry));
    record(item.companyId,`Concluído: ${item.title}`);
  }
  return {teams,members,roster,contacts,events,agenda,move,addAccount,addTeam,saveMember,addContact,schedule,complete};
}
export type CrmSession = ReturnType<typeof useCrmSession>;
