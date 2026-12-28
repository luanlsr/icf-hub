import { useState, type FormEvent } from 'react';
import { Check, Clock3, MailPlus, ShieldCheck, UserRound, UserRoundX } from 'lucide-react';
import { AccessApiError } from '@/lib/access-api';
import type { BusinessUnit } from './hub-company-setup';

export type AccessRole = 'Administrador' | 'Gestor' | 'Analista' | 'Visualizador';
export type AccessMember = { id: string; name: string; email: string; role: AccessRole; unitIds: string[]; status: 'Ativa' | 'Suspensa' | 'Revogada'; isOwner?: boolean };
export type AccessInvite = { id: string; email: string; role: AccessRole; unitIds: string[]; expiresAt: string; status: 'Pendente' | 'Aceito' | 'Revogado' | 'Expirado'; revocationReason?: string };
export type SupportGrant = { id: string; scope: string; reason: string; expiresAt: string; status: 'Ativo' | 'Revogado' | 'Expirado' };

const roles: AccessRole[] = ['Administrador', 'Gestor', 'Analista', 'Visualizador'];
const today = () => new Date().toISOString().slice(0, 10);
const validDate = (value: string) => /^\d{4}-\d{2}-\d{2}$/.test(value) && value >= today();

export function AccessWorkspace({ units, members, invites, grants, onInvite, onToggleMember, onRemoveMember, onGrant, onRevokeGrant, onRevokeInvite, invitationUrl, accountId, onSessionExpired }: {
  units: BusinessUnit[];
  members: AccessMember[];
  invites: AccessInvite[];
  grants: SupportGrant[];
  onInvite: (invite: Omit<AccessInvite, 'id' | 'status'>) => void | Promise<void>;
  onToggleMember: (id: string) => void | Promise<void>;
  onRemoveMember?: (id: string) => Promise<void>;
  onGrant: (grant: Omit<SupportGrant, 'id' | 'status'>) => void | Promise<void>;
  onRevokeGrant: (id: string) => void | Promise<void>;
  onRevokeInvite?: (id: string, reason: string) => void | Promise<void>;
  invitationUrl?: (id: string) => string;
  accountId?: string;
  onSessionExpired?: () => void;
}) {
  const [feedback, setFeedback] = useState('');
  const [operationError, setOperationError] = useState('');
  const [pending, setPending] = useState(false);
  const [shareLink, setShareLink] = useState<{ id: string; url: string } | null>(null);
  const [form, setForm] = useState<'invite' | 'support'>('invite');
  const [revokingInvite, setRevokingInvite] = useState<string | null>(null);
  const [removingMember, setRemovingMember] = useState<string | null>(null);
  async function perform(operation: () => void | Promise<void>, success: string) {
    if (pending) return false;
    setPending(true);
    setFeedback('');
    setOperationError('');
    try {
      await operation();
      setFeedback(success);
      return true;
    } catch (error) {
      if (error instanceof AccessApiError && error.status === 401 && onSessionExpired) onSessionExpired();
      else setOperationError(error instanceof AccessApiError && error.status === 403
        ? 'Sua conta não tem permissão para esta operação.'
        : 'Não foi possível concluir a operação. Confira os dados e tente novamente.');
      return false;
    } finally {
      setPending(false);
    }
  }

  async function shareInvitation(id: string) {
    if (!invitationUrl) return;
    const link = invitationUrl(id);
    setShareLink({ id, url: link });
    if (!navigator.clipboard) return;
    try {
      await navigator.clipboard.writeText(link);
      setFeedback('Link de convite copiado.');
    } catch {
      setFeedback('Selecione o link abaixo para copiar.');
    }
  }

  async function submitInvite(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const element = event.currentTarget;
    const fields = new FormData(element);
    const email = String(fields.get('email') ?? '').trim().toLocaleLowerCase('pt-BR');
    const role = String(fields.get('role') ?? '') as AccessRole;
    const unitIds = fields.getAll('unitIds').map(String);
    const expiresAt = String(fields.get('expiresAt') ?? '');
    if (!/^\S+@\S+\.\S+$/.test(email) || !roles.includes(role) || !unitIds.length || !validDate(expiresAt)) {
      setFeedback('Informe um e-mail válido, uma role, ao menos uma filial e uma validade futura.');
      return;
    }
    if (invitationUrl && (role === 'Administrador' || role === 'Gestor') && unitIds.length !== units.length) {
      setFeedback('Selecione todas as filiais para Administrador ou Gestor. Para acesso parcial, use Analista ou Visualizador.');
      return;
    }
    if (await perform(() => onInvite({ email, role, unitIds, expiresAt }), `Convite criado para ${email}.`)) element.reset();
  }
  async function submitRevoke(event: FormEvent<HTMLFormElement>, id: string) {
    event.preventDefault();
    if (!onRevokeInvite) return;
    const reason = String(new FormData(event.currentTarget).get('reason') ?? '').trim();
    if (!reason) { setFeedback('Informe uma justificativa para revogar o convite.'); return; }
    if (await perform(() => onRevokeInvite(id, reason), 'Convite revogado.')) setRevokingInvite(null);
  }
  async function submitSupport(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const element = event.currentTarget;
    const fields = new FormData(element);
    const scope = String(fields.get('scope') ?? '');
    const reason = String(fields.get('reason') ?? '').trim();
    const expiresAt = String(fields.get('expiresAt') ?? '');
    if (!scope || !reason || !validDate(expiresAt)) {
      setFeedback('Informe o escopo, a justificativa e uma validade futura.');
      return;
    }
    if (await perform(() => onGrant({ scope, reason, expiresAt }), 'Acesso temporário de suporte concedido.')) element.reset();
  }
  return <div className="access-workspace">
    <section className="insight-panel access-summary">
      <header className="insight-heading"><div><span className="eyebrow">ACESSO E MENOR PRIVILÉGIO</span><h2>Usuários e suporte temporário</h2><p>{invitationUrl ? 'Gerencie os acessos e compartilhe links de convite com os destinatários.' : 'Os registros são demonstrativos e ficam vinculados à empresa e às filiais escolhidas.'}</p></div><ShieldCheck size={25} aria-hidden="true" /></header>
      <div className="access-metrics"><div><strong>{members.filter(item => item.status === 'Ativa').length}</strong><span>usuários ativos</span></div><div><strong>{invites.filter(item => item.status === 'Pendente').length}</strong><span>convites pendentes</span></div><div><strong>{grants.filter(item => item.status === 'Ativo').length}</strong><span>acessos de suporte</span></div></div>
    </section>
    <div className="access-grid">
      <section className="insight-panel"><header className="insight-heading"><div><h2>Equipe da empresa</h2><p>Role e escopo visíveis antes da confirmação.</p></div><UserRound size={20} aria-hidden="true" /></header>
        <ul className="access-list">{members.map(member => <li key={member.id}>
          <span className="access-avatar"><UserRound size={16} /></span>
          <div>
            <strong>{member.name}</strong>
            <small>{member.email} · {member.isOwner ? 'Proprietário' : member.role}</small>
            <small>{member.unitIds.map(id => units.find(unit => unit.id === id)?.name).filter(Boolean).join(' · ')}</small>
          </div>
          <span className="pill">{member.status}</span>
          {member.id !== accountId && !member.isOwner && member.status !== 'Revogada' && <div className="account-actions">
            {removingMember === member.id && onRemoveMember ? <>
              <button type="button" className="secondary-button" disabled={pending}
                onClick={async () => { if (await perform(() => onRemoveMember(member.id), 'Acesso revogado.')) setRemovingMember(null); }}>
                Confirmar remoção
              </button>
              <button type="button" className="secondary-button" disabled={pending} onClick={() => setRemovingMember(null)}>Cancelar</button>
            </> : <>
              <button type="button" className="secondary-button" disabled={pending} onClick={() => void perform(() => onToggleMember(member.id), 'Status de acesso atualizado.')}>
                {member.status === 'Ativa' ? <><UserRoundX size={14} /> Suspender</> : <><Check size={14} /> Reativar</>}
              </button>
              {onRemoveMember && <button type="button" className="secondary-button" disabled={pending} onClick={() => setRemovingMember(member.id)}>Remover acesso</button>}
            </>}
          </div>}
        </li>)}</ul>
        <details className="access-editor" open><summary><MailPlus size={15} /> Convidar usuário</summary><form className="data-form" aria-label="Convidar usuário" onSubmit={submitInvite}><label>E-mail<input name="email" type="email" placeholder="pessoa@empresa.com" required /></label><label>Role<select name="role" defaultValue="Analista">{roles.map(role => <option key={role}>{role}</option>)}</select></label><fieldset><legend>Filiais autorizadas</legend>{units.map(unit => <label className="access-check" key={unit.id}><input name="unitIds" type="checkbox" value={unit.id} defaultChecked={unit.id === 'headquarters'} />{unit.name}</label>)}</fieldset><label>Validade do convite<input name="expiresAt" type="date" min={today()} required /></label><button className="primary-button" type="submit" disabled={pending}>Criar convite</button></form></details>
        <ul className="access-invites">{invites.map(invite => <li key={invite.id}><Clock3 size={15} /><span><strong>{invite.email}</strong><small>{invite.role} · expira em {invite.expiresAt}</small>{invite.revocationReason && <small>Motivo: {invite.revocationReason}</small>}</span><em>{invite.status}</em>{invite.status === 'Pendente' && invitationUrl && <button type="button" className="secondary-button" onClick={() => void shareInvitation(invite.id)}>Copiar link</button>}{invite.status === 'Pendente' && onRevokeInvite && <>{revokingInvite === invite.id ? <form className="invite-revoke-form" onSubmit={event => submitRevoke(event, invite.id)}><label>Justificativa<input name="reason" maxLength={1000} required autoFocus /></label><button className="secondary-button" type="submit" disabled={pending}>Confirmar</button><button className="secondary-button" type="button" onClick={() => setRevokingInvite(null)}>Cancelar</button></form> : <button type="button" className="secondary-button" onClick={() => setRevokingInvite(invite.id)}>Revogar</button>}</>}</li>)}</ul>
        {shareLink && invites.some(item => item.id === shareLink.id && item.status === 'Pendente') && <label className="account-share-link">Link do convite<input readOnly value={shareLink.url} onFocus={event => event.currentTarget.select()} /></label>}
      </section>
      <section className="insight-panel"><header className="insight-heading"><div><h2>Suporte iLimit</h2><p>Acesso limitado, justificado e com data de expiração.</p></div><Clock3 size={20} aria-hidden="true" /></header>
        <div className="access-switcher" role="group" aria-label="Tipo de operação"><button type="button" aria-pressed={form === 'invite'} onClick={() => setForm('invite')}>Convites</button><button type="button" aria-pressed={form === 'support'} onClick={() => setForm('support')}>Suporte temporário</button></div>
        {form === 'support' && <form className="data-form access-editor" aria-label="Conceder suporte temporário" onSubmit={submitSupport}><label>Escopo permitido<select name="scope" defaultValue="empresa"><option value="empresa">Empresa inteira</option><option value="estrutura">Estrutura e filiais</option><option value="dados">Dados e integrações</option><option value="governança">Privacidade e governança</option></select></label><label>Justificativa<textarea name="reason" rows={4} maxLength={500} placeholder="Descreva o problema que será investigado." required /></label><label>Expira em<input name="expiresAt" type="date" min={today()} required /></label><button className="primary-button" type="submit" disabled={pending}>Conceder acesso temporário</button></form>}
        <ul className="support-grants">{grants.map(grant => <li key={grant.id}><div><strong>{grant.scope}</strong><small>{grant.reason}</small><small>Expira em {grant.expiresAt}</small></div><span className="pill">{grant.status}</span>{grant.status === 'Ativo' && <button type="button" className="secondary-button" disabled={pending} onClick={() => void perform(() => onRevokeGrant(grant.id), 'Acesso temporário revogado.')}>Revogar</button>}</li>)}</ul>
      </section>
    </div>
    {operationError && <p className="account-error" role="alert">{operationError}</p>}
    <p className="goal-feedback" role="status">{feedback}</p>
  </div>;
}
