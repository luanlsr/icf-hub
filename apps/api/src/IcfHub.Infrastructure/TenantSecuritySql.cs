namespace IcfHub.Infrastructure;

public static class TenantSecuritySql
{
    public static string Load() => ReadResource("IcfHub.TenantIsolation.sql");

    public static string LoadBusinessDomain() => ReadResource("IcfHub.BusinessDomain.sql");

    public static string LoadWorkspaceSetup() => ReadResource("IcfHub.WorkspaceSetup.sql");

    private static string ReadResource(string name)
    {
        using var stream = typeof(TenantSecuritySql).Assembly.GetManifestResourceStream(name)
            ?? throw new InvalidOperationException($"Políticas RLS não foram incluídas no assembly: {name}.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    public const string Revert = """
        DROP POLICY IF EXISTS user_self_access ON users;
        ALTER TABLE users DISABLE ROW LEVEL SECURITY;
        DROP POLICY IF EXISTS tenant_isolation_tenants ON tenants;
        ALTER TABLE tenants DISABLE ROW LEVEL SECURITY;
        DROP POLICY IF EXISTS tenant_isolation_business_units ON business_units;
        ALTER TABLE business_units DISABLE ROW LEVEL SECURITY;
        DROP POLICY IF EXISTS tenant_isolation_memberships ON memberships;
        ALTER TABLE memberships DISABLE ROW LEVEL SECURITY;
        DROP POLICY IF EXISTS tenant_isolation_membership_units ON membership_units;
        ALTER TABLE membership_units DISABLE ROW LEVEL SECURITY;
        DROP POLICY IF EXISTS tenant_isolation_access_invitations ON access_invitations;
        ALTER TABLE access_invitations DISABLE ROW LEVEL SECURITY;
        DROP POLICY IF EXISTS tenant_isolation_invitation_unit_scopes ON invitation_unit_scopes;
        ALTER TABLE invitation_unit_scopes DISABLE ROW LEVEL SECURITY;
        DROP POLICY IF EXISTS tenant_isolation_support_access_grants ON support_access_grants;
        ALTER TABLE support_access_grants DISABLE ROW LEVEL SECURITY;
        DROP POLICY IF EXISTS tenant_isolation_audit_entries ON audit_entries;
        ALTER TABLE audit_entries DISABLE ROW LEVEL SECURITY;
        """;
}
