-- Embedded in the BusinessDomain migration. Keep this file immutable.
DO $domain$
DECLARE
    table_info record;
    schema_name text;
    external_role text;
BEGIN
    FOR table_info IN
        SELECT schemaname, tablename FROM pg_tables
        WHERE schemaname IN ('hub_client', 'hub_management', 'hub_catalog')
    LOOP
        EXECUTE format('ALTER TABLE %I.%I ENABLE ROW LEVEL SECURITY', table_info.schemaname, table_info.tablename);
        EXECUTE format('ALTER TABLE %I.%I FORCE ROW LEVEL SECURITY', table_info.schemaname, table_info.tablename);
    END LOOP;

    FOREACH schema_name IN ARRAY ARRAY['hub_client', 'hub_management', 'hub_catalog'] LOOP
        EXECUTE format('REVOKE ALL ON SCHEMA %I FROM PUBLIC', schema_name);
        EXECUTE format('REVOKE ALL ON ALL TABLES IN SCHEMA %I FROM PUBLIC', schema_name);
        FOREACH external_role IN ARRAY ARRAY['anon', 'authenticated', 'service_role'] LOOP
            IF EXISTS (SELECT 1 FROM pg_roles WHERE rolname = external_role) THEN
                EXECUTE format('REVOKE ALL ON SCHEMA %I FROM %I', schema_name, external_role);
                EXECUTE format('REVOKE ALL ON ALL TABLES IN SCHEMA %I FROM %I', schema_name, external_role);
            END IF;
        END LOOP;
    END LOOP;
END $domain$;

-- Prepared business tables have no runtime policies or grants until their
-- server-side operations and resource permissions are implemented.
CREATE POLICY workspace_own_active_membership ON hub_management.staff_memberships FOR SELECT
    USING ("UserId"::text = current_setting('app.user_id', true) AND "Status" = 'Active');

CREATE POLICY workspace_member_role ON hub_management.staff_roles FOR SELECT
    USING (EXISTS (
        SELECT 1 FROM hub_management.staff_memberships AS membership
        WHERE membership."OrganizationId" = staff_roles."OrganizationId"
          AND membership."RoleId" = staff_roles."Id"
    ));

CREATE POLICY workspace_member_organization ON hub_management.organizations FOR SELECT
    USING (EXISTS (
        SELECT 1 FROM hub_management.staff_memberships AS membership
        WHERE membership."OrganizationId" = organizations."Id"
    ));
