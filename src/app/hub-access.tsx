import { useState, type FormEvent } from 'react';
import { Check, Clock3, MailPlus, ShieldCheck, UserRound, UserRoundX } from 'lucide-react';
import type { BusinessUnit } from './hub-company-setup';

export type AccessRole = 'Administrador' | 'Gestor' | 'Analista' | 'Visualizador';
export type AccessMember = { id: string; name: string; email: string; role: AccessRole; unitIds: string[]; status: 'Ativa' | 'Suspensa' | 'Revogada' };
export type AccessInvite = { id: string; email: string; role: AccessRole; unitIds: string[]; expiresAt: string; status: 'Pendente' | 'Aceito' | 'Revogado' | 'Expirado'; revocationReason?: string };
export type SupportGrant = { id: string; scope: string; reason: string; expiresAt: string; status: 'Ativo' | 'Revogado' | 'Expirado' };

const roles: AccessRole[] = ['Administrador', 'Gestor', 'Analista', 'Visualizador'];
const today = () => new Date().toISOString().slice(0, 10);
const validDate = (value: string) => /^\d{4}-\d{2}-\d{2}$/.test(value) && value >= today();

export function AccessWorkspace({ units, members, invites, grants, onInvite, onToggleMember, onGrant, onRevokeGrant, onRevokeInvite }: {
  units: BusinessUnit[];
  members: AccessMember[];
  invites: AccessInvite[];
  grants: SupportGrant[];
  onInvite: (invite: Omit<AccessInvite, 'id' | 'status'>) => void | Promise<void>;
  onToggleMember: (id: string) => void;
  onGrant: (grant: Omit<SupportGrant, 'id' | 'status'>) => void | Promise<void>;
  onRevokeGrant: (id: string) => void | Promise<void>;
  onRevokeInvite?: (id: string, reason: string) => void | Promise<void>;
}) {
  const [feedback, setFeedback] = useState('');
  const [form, setForm] = useState<'invite' | 'support'>('invite');
  const [revokingInvite, setRevokingInvite] = useState<string | null>(null);
  async function submitInvite(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const fields = new FormData(event.currentTarget);
    const email = String(fields.get('email') ?? '').trim().toLocaleLowerCase('pt-BR');
    const role = String(fields.get('role') ?? '') as AccessRole;
    const unitIds = fields.getAll('unitIds').map(String);
    const expiresAt = String(fields.get('expiresAt') ?? '');
    if (!/^\S+@\S+\.\S+$/.test(email) || !roles.includes(role) || !unitIds.length || !validDate(expiresAt)) {
      setFeedback('Informe um e-mail válido, uma role, ao menos uma filial e uma validade futura.');
      return;
    }
    await onInvite({ email, role, unitIds, expiresAt });
    event.currentTarget.reset();
    setFeedback(`Convite demonstrativo criado para ${email}.`);
  }
  async function submitRevoke(event: FormEvent<HTMLFormElement>, id: string) {
    event.preventDefault();
    if (!onRevokeInvite) return;
    const reason = String(new FormData(event.currentTarget).get('reason') ?? '').trim();
    if (!reason) { setFeedback('Informe uma justificativa para revogar o convite.'); return; }
    await onRevokeInvite(id, reason);
    setRevokingInvite(null);
    setFeedback('Convite revogado com registro de auditoria.');
  }
  async function submitSupport(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const fields = new FormData(event.currentTarget);
    const scope = String(fields.get('scope') ?? '');
    const reason = String(fields.get('reason') ?? '').trim();
    const expiresAt = String(fields.get('expiresAt') ?? '');
    if (!scope || !reason || !validDate(expiresAt)) {
      setFeedback('Informe o escopo, a justificativa e uma validade futura.');
      return;
    }
    await onGrant({ scope, reason, expiresAt });
    event.currentTarget.reset();
    setFeedback('Acesso temporário de suporte concedido nesta sessão.');
  }
  return <div className="access-workspace">
    <section className="insight-panel access-summary">
      <header className="insight-heading"><div><span className="eyebrow">ACESSO E MENOR PRIVILÉGIO</span><h2>Usuários e suporte temporário</h2><p>Os registros são demonstrativos e ficam vinculados à empresa e às filiais escolhidas.</p></div><ShieldCheck size={25} aria-hidden="true" /></header>
      <div className="access-metrics"><div><strong>{members.filter(item => item.status === 'Ativa').length}</strong><span>usuários ativos</span></div><div><strong>{invites.filter(item => item.status === 'Pendente').length}</strong><span>convites pendentes</span></div><div><strong>{grants.filter(item => item.status === 'Ativo').length}</strong><span>acessos de suporte</span></div></div>
    </section>
    <div className="access-grid">
      <section className="insight-panel"><header className="insight-heading"><div><h2>Equipe da empresa</h2><p>Role e escopo visíveis antes da confirmação.</p></div><UserRound size={20} aria-hidden="true" /></header>
        <ul className="access-list">{members.map(member => <li key={member.id}><span className="access-avatar"><UserRound size={16} /></span><div><strong>{member.name}</strong><small>{member.email} · {member.role}</small><small>{member.unitIds.map(id => units.find(unit => unit.id === id)?.name).filter(Boolean).join(' · ')}</small></div><span className="pill">{member.status}</span>{member.status !== 'Revogada' && <button type="button" className="secondary-button" onClick={() => onToggleMember(member.id)}>{member.status === 'Ativa' ? <><UserRoundX size={14} /> Suspender</> : <><Check size={14} /> Reativar</>}</button>}</li>)}</ul>
        <details className="access-editor" open><summary><MailPlus size={15} /> Convidar usuário</summary><form className="data-form" aria-label="Convidar usuário" onSubmit={submitInvite}><label>E-mail<input name="email" type="email" placeholder="pessoa@empresa.com" required /></label><label>Role<select name="role" defaultValue="Analista">{roles.map(role => <option key={role}>{role}</option>)}</select></label><fieldset><legend>Filiais autorizadas</legend>{units.map(unit => <label className="access-check" key={unit.id}><input name="unitIds" type="checkbox" value={unit.id} defaultChecked={unit.id === 'headquarters'} />{unit.name}</label>)}</fieldset><label>Validade do convite<input name="expiresAt" type="date" min={today()} required /></label><button className="primary-button" type="submit">Criar convite</button></form></details>
        <ul className="access-invites">{invites.map(invite => <li key={invite.id}><Clock3 size={15} /><span><strong>{invite.email}</strong><small>{invite.role} · expira em {invite.expiresAt}</small>{invite.revocationReason && <small>Motivo: {invite.revocationReason}</small>}</span><em>{invite.status}</em>{invite.status === 'Pendente' && onRevokeInvite && <>{revokingInvite === invite.id ? <form className="invite-revoke-form" onSubmit={event => submitRevoke(event, invite.id)}><label>Justificativa<input name="reason" maxLength={1000} required autoFocus /></label><button className="secondary-button" type="submit">Confirmar</button><button className="secondary-button" type="button" onClick={() => setRevokingInvite(null)}>Cancelar</button></form> : <button type="button" className="secondary-button" onClick={() => setRevokingInvite(invite.id)}>Revogar</button>}</>}</li>)}</ul>
      </section>
      <section className="insight-panel"><header className="insight-heading"><div><h2>Suporte iLimit</h2><p>Acesso limitado, justificado e com data de expiração.</p></div><Clock3 size={20} aria-hidden="true" /></header>
        <div className="access-switcher" role="group" aria-label="Tipo de operação"><button type="button" aria-pressed={form === 'invite'} onClick={() => setForm('invite')}>Convites</button><button type="button" aria-pressed={form === 'support'} onClick={() => setForm('support')}>Suporte temporário</button></div>
        {form === 'support' && <form className="data-form access-editor" aria-label="Conceder suporte temporário" onSubmit={submitSupport}><label>Escopo permitido<select name="scope" defaultValue="empresa"><option value="empresa">Empresa inteira</option><option value="estrutura">Estrutura e filiais</option><option value="dados">Dados e integrações</option><option value="governança">Privacidade e governança</option></select></label><label>Justificativa<textarea name="reason" rows={4} maxLength={500} placeholder="Descreva o problema que será investigado." required /></label><label>Expira em<input name="expiresAt" type="date" min={today()} required /></label><button className="primary-button" type="submit">Conceder acesso temporário</button></form>}
        <ul className="support-grants">{grants.map(grant => <li key={grant.id}><div><strong>{grant.scope}</strong><small>{grant.reason}</small><small>Expira em {grant.expiresAt}</small></div><span className="pill">{grant.status}</span>{grant.status === 'Ativo' && <button type="button" className="secondary-button" onClick={() => void onRevokeGrant(grant.id)}>Revogar</button>}</li>)}</ul>
      </section>
    </div>
    <p className="goal-feedback" role="status">{feedback}</p>
  </div>;
}
