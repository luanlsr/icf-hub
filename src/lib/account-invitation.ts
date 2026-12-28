export type AccountInvitation = { kind: 'invite'; tenantId: string; invitationId: string };

export const accountIdPattern = /^[0-9a-f]{8}(?:-[0-9a-f]{4}){3}-[0-9a-f]{12}$/i;
const storageKey = 'icf-hub:pending-invitation';
const continuationLifetime = 24 * 60 * 60 * 1000;

export function parseAccountInvitation(params: URLSearchParams): AccountInvitation | null {
  const tenantId = params.get('tenantId');
  const invitationId = params.get('invitationId');
  if (!tenantId || !invitationId || !accountIdPattern.test(tenantId) || !accountIdPattern.test(invitationId)) return null;
  return { kind: 'invite', tenantId, invitationId };
}

export function accountInvitationPath({ tenantId, invitationId }: AccountInvitation) {
  return `/cliente#convite?${new URLSearchParams({ tenantId, invitationId })}`;
}

export function rememberAccountInvitation(invitation: AccountInvitation) {
  try {
    window.localStorage.setItem(storageKey, JSON.stringify({
      path: accountInvitationPath(invitation),
      until: Date.now() + continuationLifetime,
    }));
  } catch { /* O link original continua disponível quando o navegador bloqueia o armazenamento. */ }
}

export function pendingAccountInvitation(): AccountInvitation | null {
  try {
    const stored = window.localStorage.getItem(storageKey);
    if (!stored) return null;
    const record = JSON.parse(stored);
    const prefix = '/cliente#convite?';
    if (typeof record?.path === 'string' && record.path.startsWith(prefix) &&
      Number.isFinite(record.until) && record.until > Date.now()) {
      const invitation = parseAccountInvitation(new URLSearchParams(record.path.slice(prefix.length)));
      if (invitation) return invitation;
    }
    window.localStorage.removeItem(storageKey);
  } catch { /* Conteúdo inválido ou armazenamento indisponível. */ }
  return null;
}

export function forgetAccountInvitation(invitation: AccountInvitation) {
  const pending = pendingAccountInvitation();
  if (pending?.tenantId !== invitation.tenantId || pending.invitationId !== invitation.invitationId) return;
  try {
    window.localStorage.removeItem(storageKey);
  } catch { /* O aceite na API continua sendo a referência. */ }
}
