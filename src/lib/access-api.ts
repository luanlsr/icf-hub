export type AccessApiConfig = { baseUrl: string; tenantId: string };

export type AccessInvitationDto = {
  id: string;
  email: string;
  role: string;
  unitIds: string[];
  expiresAt: string;
  acceptedAt?: string | null;
  acceptedByUserId?: string | null;
  revokedAt?: string | null;
  revokedByUserId?: string | null;
  revocationReason?: string | null;
};

export type AccessMemberDto = { id: string; name: string; email: string; role: string; status: string; unitIds: string[] };
export type AccessUnitDto = { id: string; name: string; location: string; owner: string };
export type SupportGrantDto = { id: string; reason: string; scope: string; expiresAt: string; active: boolean };

const roleToApi: Record<string, string> = {
  Administrador: 'Administrator',
  Gestor: 'Manager',
  Analista: 'Analyst',
  Visualizador: 'Viewer',
};

function configFromEnv(): AccessApiConfig | null {
  const baseUrl = process.env.NEXT_PUBLIC_API_BASE_URL?.trim().replace(/\/$/, '');
  const tenantId = process.env.NEXT_PUBLIC_ICF_TENANT_ID?.trim();
  return baseUrl && tenantId ? { baseUrl, tenantId } : null;
}

export const accessApiConfig = configFromEnv();

async function csrf(config: AccessApiConfig) {
  const response = await fetch(`${config.baseUrl}/api/v1/auth/csrf`, { credentials: 'include', cache: 'no-store' });
  if (!response.ok) throw new Error('Não foi possível obter a proteção CSRF.');
  const data = await response.json() as { token?: string };
  if (!data.token) throw new Error('A API não retornou um token CSRF.');
  return data.token;
}

async function request<T>(config: AccessApiConfig, path: string, init: RequestInit = {}) {
  const method = (init.method ?? 'GET').toUpperCase();
  const headers = new Headers(init.headers);
  headers.set('Accept', 'application/json');
  if (method !== 'GET' && method !== 'HEAD') {
    headers.set('Content-Type', 'application/json');
    headers.set('X-CSRF-TOKEN', await csrf(config));
  }
  const response = await fetch(`${config.baseUrl}${path}`, { ...init, headers, credentials: 'include', cache: 'no-store' });
  if (!response.ok) throw new Error(`A API recusou a operação (${response.status}).`);
  if (response.status === 204) return undefined as T;
  return await response.json() as T;
}

export function listAccessInvitations(config: AccessApiConfig) {
  return request<AccessInvitationDto[]>(config, `/api/v1/tenants/${config.tenantId}/access/invitations`);
}

export function listAccessMembers(config: AccessApiConfig) {
  return request<AccessMemberDto[]>(config, `/api/v1/tenants/${config.tenantId}/access/members`);
}

export function listAccessUnits(config: AccessApiConfig) {
  return request<AccessUnitDto[]>(config, `/api/v1/tenants/${config.tenantId}/units`);
}

export function changeAccessMemberStatus(config: AccessApiConfig, memberId: string, activate: boolean) {
  return request<void>(config, `/api/v1/tenants/${config.tenantId}/access/members/${memberId}/${activate ? 'activate' : 'suspend'}`, { method: 'POST', body: '{}' });
}

export function listSupportGrants(config: AccessApiConfig) {
  return request<SupportGrantDto[]>(config, `/api/v1/tenants/${config.tenantId}/access/support-grants`);
}

export function createSupportGrant(config: AccessApiConfig, input: { reason: string; scope: string; expiresAt: string }) {
  return request<SupportGrantDto>(config, `/api/v1/tenants/${config.tenantId}/access/support-grants`, {
    method: 'POST',
    body: JSON.stringify({ ...input, expiresAt: `${input.expiresAt}T23:59:59.000Z` }),
  });
}

export function revokeSupportGrant(config: AccessApiConfig, grantId: string) {
  return request<void>(config, `/api/v1/tenants/${config.tenantId}/access/support-grants/${grantId}`, { method: 'DELETE' });
}

export function createAccessInvitation(config: AccessApiConfig, input: { email: string; role: string; unitIds: string[]; expiresAt: string }) {
  return request<AccessInvitationDto>(config, `/api/v1/tenants/${config.tenantId}/access/invitations`, {
    method: 'POST',
    body: JSON.stringify({ ...input, role: roleToApi[input.role] ?? input.role, expiresAt: `${input.expiresAt}T23:59:59.000Z` }),
  });
}

export function revokeAccessInvitation(config: AccessApiConfig, invitationId: string, reason: string) {
  return request<void>(config, `/api/v1/tenants/${config.tenantId}/access/invitations/${invitationId}/revoke`, {
    method: 'POST',
    body: JSON.stringify({ reason }),
  });
}
