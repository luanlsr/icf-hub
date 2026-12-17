-- Executar APÓS as migrations, em um projeto Supabase dedicado ao ICF Hub.
-- Não contém senha; o administrador deve definir a senha e habilitar LOGIN
-- por canal seguro antes de configurar a connection string no Railway.
-- Não altera auth.users, Storage ou quaisquer tabelas nativas do Supabase.
DO $provision$
DECLARE
    external_role text;
BEGIN
    IF NOT EXISTS (SELECT 1 FROM pg_roles WHERE rolname = 'icfhub_runtime') THEN
        CREATE ROLE icfhub_runtime NOLOGIN NOSUPERUSER NOCREATEDB NOCREATEROLE
            NOREPLICATION NOBYPASSRLS NOINHERIT;
    END IF;
    IF EXISTS (SELECT 1 FROM pg_roles WHERE rolname = 'icfhub_runtime'
        AND (rolsuper OR rolbypassrls OR rolcreatedb OR rolcreaterole OR rolreplication)) THEN
        RAISE EXCEPTION 'icfhub_runtime already exists with unsafe privileges; reconcile before deployment';
    END IF;
    IF EXISTS (SELECT 1 FROM pg_auth_members m JOIN pg_roles r ON r.oid = m.member
        WHERE r.rolname = 'icfhub_runtime') THEN
        RAISE EXCEPTION 'icfhub_runtime must not inherit migration or Supabase roles';
    END IF;
    EXECUTE format('GRANT CONNECT ON DATABASE %I TO icfhub_runtime', current_database());
    -- Prevent direct access through the Supabase Data API or a service key.
    FOREACH external_role IN ARRAY ARRAY['anon', 'authenticated', 'service_role', 'PUBLIC'] LOOP
        IF external_role = 'PUBLIC' OR EXISTS (SELECT 1 FROM pg_roles WHERE rolname = external_role) THEN
            EXECUTE 'REVOKE ALL ON tenants, users, memberships, business_units, membership_units, '
                || 'access_invitations, invitation_unit_scopes, support_access_grants, audit_entries FROM '
                || CASE WHEN external_role = 'PUBLIC' THEN 'PUBLIC' ELSE quote_ident(external_role) END;
        END IF;
    END LOOP;
END $provision$;

GRANT USAGE ON SCHEMA public TO icfhub_runtime;
GRANT SELECT, INSERT, UPDATE, DELETE ON tenants, users, memberships, business_units,
    membership_units, access_invitations, invitation_unit_scopes, support_access_grants TO icfhub_runtime;
REVOKE ALL ON audit_entries FROM icfhub_runtime;
GRANT SELECT, INSERT ON audit_entries TO icfhub_runtime;

GRANT USAGE ON SCHEMA hub_management TO icfhub_runtime;
GRANT SELECT ON hub_management.organizations, hub_management.staff_roles,
    hub_management.staff_memberships TO icfhub_runtime;

-- A store de identidade é global à API e não deve ser exposta na Data API.
-- Aplicar a migration AccountDbContext antes de usar login de produção.
DO $identity$
BEGIN
    IF to_regclass('identity."AspNetUsers"') IS NOT NULL THEN
        GRANT USAGE ON SCHEMA identity TO icfhub_runtime;
        GRANT SELECT, INSERT, UPDATE, DELETE ON identity."AspNetUsers", identity."AspNetRoles",
            identity."AspNetUserClaims", identity."AspNetUserLogins", identity."AspNetUserRoles",
            identity."AspNetUserTokens", identity."AspNetRoleClaims" TO icfhub_runtime;
        GRANT USAGE, SELECT ON ALL SEQUENCES IN SCHEMA identity TO icfhub_runtime;
        IF to_regclass('identity."AccountEmailMessages"') IS NOT NULL THEN
            GRANT SELECT, INSERT ON identity."AccountEmailMessages" TO icfhub_runtime;
        END IF;
    END IF;
END $identity$;

-- A senha NÃO deve entrar no Git, frontend, logs ou nesta migration.
-- Depois de provisionar por canal seguro: ALTER ROLE icfhub_runtime LOGIN;
