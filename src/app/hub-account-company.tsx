import { useEffect, useState } from 'react';
import {
  AccessApiError, changeAccessMemberStatus, createAccessInvitation, createSupportGrant, confirmCommercialLink,
  getAccessTenant, linkIlimit, listAccessInvitations, listAccessMembers, listAccessUnits, listSupportGrants,
  removeAccessMember, revokeAccessInvitation, revokeSupportGrant, unlinkIlimit, type AccessApiConfig, type AccessInvitationDto,
  type AccessMemberDto, type AccessTenant, type AccessUnitDto, type SupportGrantDto,
} from '@/lib/access-api';
import { accountInvitationPath } from '@/lib/account-invitation';
import { AccessWorkspace, type AccessInvite, type AccessMember, type SupportGrant } from './hub-access';
import { AccountSetup } from './hub-account-setup';
import { AccountMetrics } from './hub-account-metrics';
import { ConnectedPrivacy } from './hub-connected-privacy';
import { SharedWork } from './hub-shared-work';
import { AccountMetricImports } from './hub-account-metric-imports';
import { AccountDiagnostics } from './hub-account-diagnostics';
import { SubscriptionWorkspace } from './hub-subscription-workspace';

const roles: Record<string, AccessMember['role']> = {
  Owner: 'Administrador', Administrator: 'Administrador', Manager: 'Gestor',
  Analyst: 'Analista', Viewer: 'Visualizador', Support: 'Visualizador',
};
const portalRoles: Record<string, string> = { ...roles, Owner: 'Proprietário', Support: 'Suporte' };
const memberStatuses: Record<string, AccessMember['status']> = {
  Active: 'Ativa', Suspended: 'Suspensa', Revoked: 'Revogada',
};

function mapInvitation(item: AccessInvitationDto): AccessInvite {
  const expired = new Date(item.expiresAt).getTime() <= Date.now();
  return {
    id: item.id, email: item.email, role: roles[item.role] ?? 'Visualizador', unitIds: item.unitIds,
    expiresAt: item.expiresAt.slice(0, 10), revocationReason: item.revocationReason ?? undefined,
    status: item.revokedAt ? 'Revogado' : item.acceptedAt ? 'Aceito' : expired ? 'Expirado' : 'Pendente',
  };
}

function mapMember(item: AccessMemberDto): AccessMember {
  return { ...item, role: roles[item.role] ?? 'Visualizador', status: memberStatuses[item.status] ?? 'Suspensa', isOwner: item.role === 'Owner' };
}

function mapGrant(item: SupportGrantDto): SupportGrant {
  const expired = new Date(item.expiresAt).getTime() <= Date.now();
  return { ...item, expiresAt: item.expiresAt.slice(0, 10), status: item.active ? 'Ativo' : expired ? 'Expirado' : 'Revogado' };
}

type CompanyState = { tenant: AccessTenant; units: AccessUnitDto[] };
type ManagementState = { invitations: AccessInvite[]; members: AccessMember[]; grants: SupportGrant[] };

export function AccountCompany({ config, accountId, onSessionExpired }: { config: AccessApiConfig; accountId: string; onSessionExpired: () => void }) {
  const { baseUrl, tenantId } = config;
  const [company, setCompany] = useState<CompanyState | null>(null);
  const [management, setManagement] = useState<ManagementState | null>(null);
  const [companyError, setCompanyError] = useState('');
  const [managementError, setManagementError] = useState(false);
  const [revision, setRevision] = useState(0);
  const [metricsRevision, setMetricsRevision] = useState(0);
  const [linkMessage, setLinkMessage] = useState('');

  useEffect(() => {
    let cancelled = false;
    const connection = { baseUrl, tenantId };
    async function loadCompany() {
      let canManageAccess = false;
      try {
        const [tenant, units] = await Promise.all([getAccessTenant(connection), listAccessUnits(connection)]);
        if (!cancelled) setCompany({ tenant, units });
        canManageAccess = tenant.canManageAccess;
      } catch (error) {
        if (cancelled) return;
        setCompany(null);
        setManagement(null);
        if (error instanceof AccessApiError && error.status === 401) onSessionExpired();
        else setCompanyError(error instanceof AccessApiError && [403, 404].includes(error.status)
          ? 'Sua conta ainda não tem acesso a esta empresa. Abra o link de convite recebido.'
          : 'Não foi possível carregar a empresa e as filiais.');
        return;
      }
      if (cancelled || !canManageAccess) return;
      try {
        const [invitations, members, grants] = await Promise.all([
          listAccessInvitations(connection), listAccessMembers(connection), listSupportGrants(connection),
        ]);
        if (!cancelled) setManagement({ invitations: invitations.map(mapInvitation), members: members.map(mapMember), grants: grants.map(mapGrant) });
      } catch (error) {
        if (cancelled) return;
        setManagement(null);
        if (error instanceof AccessApiError && error.status === 401) onSessionExpired();
        else if (!(error instanceof AccessApiError && error.status === 403)) setManagementError(true);
      }
    }
    void loadCompany();
    return () => { cancelled = true; };
  }, [baseUrl, tenantId, revision, onSessionExpired]);

  function retry() {
    setCompanyError('');
    setManagementError(false);
    setRevision(current => current + 1);
  }

  return <>
    <section className="insight-panel account-card">
      <h1>{company?.tenant.name ?? 'Acesso à empresa'}</h1>
      {companyError ? <>
        <p role="alert">{companyError}</p>
        <button className="secondary-button" type="button" onClick={retry}>Tentar novamente</button>
      </> : company ? <>
        <p>{company.tenant.sector} · {portalRoles[company.tenant.role] ?? company.tenant.role}</p>
        {company.tenant.canManageAccess && <div>
          <p>O vínculo permite à equipe iLimit autorizada consultar diagnósticos e acompanhar a empresa.</p>
          <form className="data-form" onSubmit={event => {
            event.preventDefault();
            const fields = new FormData(event.currentTarget);
            void confirmCommercialLink(config, String(fields.get('token'))).then(() => setLinkMessage('Cadastro comercial vinculado com seu consentimento.'))
              .catch(() => setLinkMessage('Convite inválido, expirado ou vínculo já existente.'));
          }}>
            <label>Código de vínculo comercial<input name="token" required minLength={64} maxLength={64} autoComplete="off" /></label>
            <label><input type="checkbox" required /> Autorizo vincular esta empresa ao cadastro comercial da iLimit</label>
            <button>Confirmar vínculo</button>
          </form>
          <button type="button" onClick={() => {
            void linkIlimit(config).then(() => setLinkMessage('Acompanhamento autorizado.'))
              .catch(() => setLinkMessage('Não foi possível autorizar. Um vínculo revogado exige revisão administrativa.'));
          }}>Autorizar acompanhamento pela iLimit</button>
          <button type="button" onClick={() => {
            if (!window.confirm('Revogar o acesso da iLimit à empresa?')) return;
            void unlinkIlimit(config).then(() => setLinkMessage('Acompanhamento revogado.'))
              .catch(() => setLinkMessage('Não foi possível revogar o vínculo.'));
          }}>Revogar acompanhamento</button>
          {linkMessage && <p role="status">{linkMessage}</p>}
        </div>}
        <h2>Filiais autorizadas</h2>
        {company.units.length > 1 && <p>Visão consolidada de {company.units.length} filiais autorizadas.</p>}
        {company.units.length ? <ul className="account-units">{company.units.map(unit => <li key={unit.id}>
          <strong>{unit.name}</strong>{unit.location && <span>{unit.location}</span>}
        </li>)}</ul> : <p>Nenhuma filial disponível para esta conta.</p>}
      </> : <p role="status">Carregando empresa e filiais…</p>}
    </section>
    {company && <AccountMetrics key={metricsRevision} config={config} units={company.units} canWrite={company.tenant.canManageAccess} onSessionExpired={onSessionExpired} />}
    {company && <SubscriptionWorkspace config={config} canManage={company.tenant.canManageAccess} onSessionExpired={onSessionExpired} />}
    {company && <SharedWork config={config} onSessionExpired={onSessionExpired} />}
    {company?.tenant.canManageAccess && <ConnectedPrivacy config={config} units={company.units} onSessionExpired={onSessionExpired} />}
    {company && <AccountDiagnostics config={config} units={company.units} canWrite={company.tenant.canManageAccess} onSessionExpired={onSessionExpired} />}
    {company?.tenant.canManageAccess && <AccountMetricImports config={config} onSessionExpired={onSessionExpired} onConfirmed={() => setMetricsRevision(value => value + 1)} />}
    {company?.tenant.canManageAccess && <AccountSetup config={config} units={company.units} onSessionExpired={onSessionExpired}
      onSetupSaved={setup => setCompany(current => current && {
        ...current, tenant: { ...current.tenant, name: setup.name, sector: setup.sector },
      })}
      onUnitSaved={unit => setCompany(current => {
        if (!current) return current;
        const units = [...current.units.filter(item => item.id !== unit.id), unit].sort((a, b) => a.name.localeCompare(b.name, 'pt-BR'));
        return { ...current, units };
      })}
    />}
    {company && management && <AccessWorkspace
      units={company.units}
      members={management.members}
      invites={management.invitations}
      grants={management.grants}
      accountId={accountId}
      invitationUrl={invitationId => `${window.location.origin}${accountInvitationPath({ kind: 'invite', tenantId, invitationId })}`}
      onInvite={async input => {
        const invitation = mapInvitation(await createAccessInvitation(config, input));
        setManagement(current => current && { ...current, invitations: [invitation, ...current.invitations] });
      }}
      onRevokeInvite={async (id, reason) => {
        await revokeAccessInvitation(config, id, reason);
        setManagement(current => current && { ...current, invitations: current.invitations.map(item => item.id === id ? { ...item, status: 'Revogado' } : item) });
        try {
          const invitations = (await listAccessInvitations(config)).map(mapInvitation);
          setManagement(current => current && { ...current, invitations });
        } catch (error) {
          if (error instanceof AccessApiError && error.status === 401) onSessionExpired();
          else setManagementError(true);
        }
      }}
      onToggleMember={async id => {
        const member = management.members.find(item => item.id === id);
        if (!member || member.id === accountId) return;
        const activate = member.status !== 'Ativa';
        await changeAccessMemberStatus(config, id, activate);
        setManagement(current => current && { ...current, members: current.members.map(item => item.id === id ? { ...item, status: activate ? 'Ativa' : 'Suspensa' } : item) });
      }}
      onRemoveMember={async id => {
        await removeAccessMember(config, id);
        setManagement(current => current && { ...current, members: current.members.map(item =>
          item.id === id ? { ...item, status: 'Revogada' } : item) });
      }}
      onGrant={async input => {
        const grant = mapGrant(await createSupportGrant(config, input));
        setManagement(current => current && { ...current, grants: [grant, ...current.grants] });
      }}
      onRevokeGrant={async id => {
        await revokeSupportGrant(config, id);
        setManagement(current => current && { ...current, grants: current.grants.map(item => item.id === id ? { ...item, status: 'Revogado' } : item) });
      }}
      onSessionExpired={onSessionExpired}
    />}
    {managementError && <p className="account-error" role="alert">Não foi possível carregar os registros administrativos. <button className="secondary-button" type="button" onClick={retry}>Tentar novamente</button></p>}
  </>;
}
