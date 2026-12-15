-- Aplicado pela migration TenantIsolation. Manter imutável após publicação.
-- O filtro abre a transação, define o contexto candidato e valida membership
-- antes de executar a ação. O bootstrap usa UUID gerado pelo servidor.
-- O backend define app.tenant_id/app.user_id com set_config(..., true).
-- A role de runtime deve ser NOSUPERUSER NOBYPASSRLS e distinta da migração.
-- O usuário icfhub do Compose é apenas desenvolvimento e NÃO prova RLS.
-- Nomes de coluna abaixo correspondem às migrations atuais do EF Core.

ALTER TABLE tenants ENABLE ROW LEVEL SECURITY;
ALTER TABLE business_units ENABLE ROW LEVEL SECURITY;
ALTER TABLE memberships ENABLE ROW LEVEL SECURITY;
ALTER TABLE membership_units ENABLE ROW LEVEL SECURITY;
ALTER TABLE access_invitations ENABLE ROW LEVEL SECURITY;
ALTER TABLE invitation_unit_scopes ENABLE ROW LEVEL SECURITY;
ALTER TABLE support_access_grants ENABLE ROW LEVEL SECURITY;
ALTER TABLE audit_entries ENABLE ROW LEVEL SECURITY;
ALTER TABLE users ENABLE ROW LEVEL SECURITY;

ALTER TABLE tenants FORCE ROW LEVEL SECURITY;
ALTER TABLE business_units FORCE ROW LEVEL SECURITY;
ALTER TABLE memberships FORCE ROW LEVEL SECURITY;
ALTER TABLE membership_units FORCE ROW LEVEL SECURITY;
ALTER TABLE access_invitations FORCE ROW LEVEL SECURITY;
ALTER TABLE invitation_unit_scopes FORCE ROW LEVEL SECURITY;
ALTER TABLE support_access_grants FORCE ROW LEVEL SECURITY;
ALTER TABLE audit_entries FORCE ROW LEVEL SECURITY;
ALTER TABLE users FORCE ROW LEVEL SECURITY;

CREATE POLICY user_self_access ON users
  USING ("Id"::text = current_setting('app.user_id', true))
  WITH CHECK ("Id"::text = current_setting('app.user_id', true));

CREATE POLICY tenant_isolation_tenants ON tenants
  USING ("Id"::text = current_setting('app.tenant_id', true))
  WITH CHECK ("Id"::text = current_setting('app.tenant_id', true));

CREATE POLICY tenant_isolation_business_units ON business_units
  USING ("TenantId"::text = current_setting('app.tenant_id', true))
  WITH CHECK ("TenantId"::text = current_setting('app.tenant_id', true));

CREATE POLICY tenant_isolation_memberships ON memberships
  USING ("TenantId"::text = current_setting('app.tenant_id', true))
  WITH CHECK ("TenantId"::text = current_setting('app.tenant_id', true));

CREATE POLICY tenant_isolation_membership_units ON membership_units
  USING ("TenantId"::text = current_setting('app.tenant_id', true))
  WITH CHECK ("TenantId"::text = current_setting('app.tenant_id', true));

CREATE POLICY tenant_isolation_access_invitations ON access_invitations
  USING ("TenantId"::text = current_setting('app.tenant_id', true))
  WITH CHECK ("TenantId"::text = current_setting('app.tenant_id', true));

CREATE POLICY tenant_isolation_invitation_unit_scopes ON invitation_unit_scopes
  USING ("TenantId"::text = current_setting('app.tenant_id', true))
  WITH CHECK ("TenantId"::text = current_setting('app.tenant_id', true));

CREATE POLICY tenant_isolation_support_access_grants ON support_access_grants
  USING ("TenantId"::text = current_setting('app.tenant_id', true))
  WITH CHECK ("TenantId"::text = current_setting('app.tenant_id', true));

CREATE POLICY tenant_isolation_audit_entries ON audit_entries
  USING ("TenantId"::text = current_setting('app.tenant_id', true))
  WITH CHECK ("TenantId"::text = current_setting('app.tenant_id', true));

-- Estas policies não substituem autorização por role/escopo no servidor.
-- Restringir privilégios da role runtime sobre audit_entries a INSERT/SELECT.
