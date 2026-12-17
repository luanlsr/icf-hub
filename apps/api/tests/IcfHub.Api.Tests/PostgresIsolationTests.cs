using IcfHub.Api;
using IcfHub.Application;
using IcfHub.Domain;
using IcfHub.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace IcfHub.Api.Tests;

[CollectionDefinition("Postgres", DisableParallelization = true)]
public sealed class PostgresCollection : ICollectionFixture<PostgresFixture> { }

public sealed class PostgresFactAttribute : FactAttribute
{
    public PostgresFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("ICFHUB_TEST_POSTGRES")))
            Skip = "Configure ICFHUB_TEST_POSTGRES para o PostgreSQL isolado de testes.";
    }
}

public sealed class PostgresFixture : IAsyncLifetime
{
    public Guid TenantA { get; } = Guid.NewGuid();
    public Guid TenantB { get; } = Guid.NewGuid();
    public Guid UserA { get; } = Guid.NewGuid();
    public Guid UserB { get; } = Guid.NewGuid();
    public Guid UnitA { get; } = Guid.NewGuid();
    public Guid UnitB { get; } = Guid.NewGuid();
    private string adminConnection = string.Empty;
    public NpgsqlDataSource Runtime { get; private set; } = null!;
    internal string RuntimeConnectionString { get; private set; } = string.Empty;

    public AppDbContext Admin() => new(new DbContextOptionsBuilder<AppDbContext>().UseNpgsql(adminConnection).Options);
    public AppDbContext App() => new(new DbContextOptionsBuilder<AppDbContext>().UseNpgsql(Runtime).Options);

    public async Task InitializeAsync()
    {
        var supplied = Environment.GetEnvironmentVariable("ICFHUB_TEST_POSTGRES");
        if (string.IsNullOrWhiteSpace(supplied)) return;
        var builder = new NpgsqlConnectionStringBuilder(supplied);
        if (builder.Database != "icfhub_security_tests" || builder.Username != "icfhub_test_admin")
            throw new InvalidOperationException("Testes só podem modificar icfhub_security_tests com icfhub_test_admin.");
        adminConnection = builder.ConnectionString;
        await using var db = Admin();
        await db.Database.MigrateAsync();
        await using var accounts = new AccountDbContext(new DbContextOptionsBuilder<AccountDbContext>()
            .UseNpgsql(adminConnection, options => options.MigrationsHistoryTable("__EFMigrationsHistory", "identity")).Options);
        await accounts.Database.MigrateAsync();
        await db.Database.ExecuteSqlRawAsync("""
            DO $test$ BEGIN
              IF NOT EXISTS (SELECT 1 FROM pg_roles WHERE rolname = 'icfhub_test_runtime') THEN
                CREATE ROLE icfhub_test_runtime LOGIN PASSWORD 'local-runtime-test-only' NOSUPERUSER NOBYPASSRLS;
              END IF;
            END $test$;
            GRANT CONNECT ON DATABASE icfhub_security_tests TO icfhub_test_runtime;
            GRANT USAGE ON SCHEMA public TO icfhub_test_runtime;
            GRANT SELECT, INSERT, UPDATE, DELETE ON tenants, users, memberships, business_units,
              membership_units, access_invitations, invitation_unit_scopes, support_access_grants TO icfhub_test_runtime;
            GRANT SELECT, INSERT ON audit_entries TO icfhub_test_runtime;
            GRANT USAGE ON SCHEMA identity TO icfhub_test_runtime;
            GRANT USAGE ON SCHEMA hub_management TO icfhub_test_runtime;
            GRANT SELECT ON hub_management.organizations, hub_management.staff_roles,
              hub_management.staff_memberships TO icfhub_test_runtime;
            GRANT SELECT, INSERT, UPDATE, DELETE ON ALL TABLES IN SCHEMA identity TO icfhub_test_runtime;
            GRANT USAGE, SELECT ON ALL SEQUENCES IN SCHEMA identity TO icfhub_test_runtime;
            """);
        var tenantA = new Tenant(TenantA, "Empresa A fictícia", "Varejo");
        var tenantB = new Tenant(TenantB, "Empresa B fictícia", "Serviços");
        var member = new Membership(TenantA, UserA, MembershipRole.Viewer);
        member.UnitScopes.Add(new MembershipUnit(TenantA, UserA, UnitA));
        tenantA.Memberships.Add(member);
        tenantB.Memberships.Add(new Membership(TenantB, UserB, MembershipRole.Owner));
        tenantA.Units.Add(new BusinessUnit(UnitA, TenantA, "Matriz A", "Fictícia", "Responsável A"));
        tenantB.Units.Add(new BusinessUnit(UnitB, TenantB, "Matriz B", "Fictícia", "Responsável B"));
        db.Tenants.AddRange(tenantA, tenantB);
        db.Users.AddRange(new UserAccount(UserA, $"{UserA}@example.test", "Usuário A"), new UserAccount(UserB, $"{UserB}@example.test", "Usuário B"));
        foreach (var pair in new[] { (TenantA, UserA, UnitA), (TenantB, UserB, UnitB) })
        {
            var invitation = new AccessInvitation(Guid.NewGuid(), pair.Item1, "convite@example.test", MembershipRole.Viewer, DateTimeOffset.UtcNow.AddDays(1));
            invitation.UnitScopes.Add(new InvitationUnitScope(invitation.Id, pair.Item1, pair.Item3));
            db.AccessInvitations.Add(invitation);
            db.SupportAccessGrants.Add(new SupportAccessGrant(Guid.NewGuid(), pair.Item1, pair.Item2, "Teste fictício", "Diagnóstico", DateTimeOffset.UtcNow.AddHours(1)));
            db.AuditEntries.Add(new AuditEntry(Guid.NewGuid(), pair.Item1, pair.Item2, "test.seed", "tenant", pair.Item1.ToString(), null, null, null, null));
        }
        await db.SaveChangesAsync();
        builder.Username = "icfhub_test_runtime";
        builder.Password = "local-runtime-test-only";
        builder.MaxPoolSize = 1;
        // Test the transaction boundary even without the pool's normal reset safeguard.
        builder.NoResetOnClose = true;
        RuntimeConnectionString = builder.ConnectionString;
        Runtime = NpgsqlDataSource.Create(RuntimeConnectionString);
    }

    public async Task DisposeAsync()
    {
        if (Runtime is not null) await Runtime.DisposeAsync();
    }
}

[Trait("Category", "PostgresIntegration")]
[Collection("Postgres")]
public sealed class PostgresIsolationTests(PostgresFixture fixture)
{
    [PostgresFact]
    public async Task Supabase_runtime_provisioning_is_repeatable_and_preserves_least_privilege()
    {
        await using var admin = fixture.Admin();
        var sql = await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "supabase-provision-runtime.sql"));
        await admin.Database.ExecuteSqlRawAsync(sql);
        await admin.Database.ExecuteSqlRawAsync(sql);
        await admin.Database.OpenConnectionAsync();
        await using var command = admin.Database.GetDbConnection().CreateCommand();
        command.CommandText = """
            SELECT count(*) FROM pg_roles WHERE rolname = 'icfhub_runtime'
              AND NOT rolsuper AND NOT rolbypassrls AND NOT rolcreatedb AND NOT rolcreaterole
              AND NOT rolreplication AND NOT rolinherit
              AND has_table_privilege('icfhub_runtime', 'tenants', 'SELECT')
              AND has_table_privilege('icfhub_runtime', 'audit_entries', 'INSERT')
              AND NOT has_table_privilege('icfhub_runtime', 'audit_entries', 'DELETE')
              AND NOT has_table_privilege('icfhub_runtime', 'audit_entries', 'UPDATE')
              AND has_table_privilege('icfhub_runtime', 'hub_management.staff_memberships', 'SELECT')
              AND NOT has_table_privilege('icfhub_runtime', 'hub_management.staff_memberships', 'INSERT')
              AND NOT has_table_privilege('icfhub_runtime', 'hub_management.opportunities', 'SELECT')
              AND NOT has_schema_privilege('icfhub_runtime', 'hub_client', 'USAGE')
              AND NOT has_table_privilege('icfhub_runtime', 'tenants', 'TRUNCATE');
            """;
        Assert.Equal(1L, await command.ExecuteScalarAsync());
    }

    [PostgresFact]
    public async Task Business_tables_force_rls_and_client_references_keep_the_tenant()
    {
        await using var db = fixture.Admin();
        var tables = await db.Database.SqlQueryRaw<long>("""
            SELECT count(*) AS "Value" FROM pg_class c
            JOIN pg_namespace n ON n.oid = c.relnamespace
            WHERE n.nspname IN ('hub_client', 'hub_management', 'hub_catalog') AND c.relkind = 'r'
            """).SingleAsync();
        var unsecured = await db.Database.SqlQueryRaw<long>("""
            SELECT count(*) AS "Value" FROM pg_class c
            JOIN pg_namespace n ON n.oid = c.relnamespace
            WHERE n.nspname IN ('hub_client', 'hub_management', 'hub_catalog') AND c.relkind = 'r'
              AND NOT (c.relrowsecurity AND c.relforcerowsecurity)
            """).SingleAsync();
        Assert.True(tables > 0);
        Assert.Equal(0L, unsecured);

        db.Set<Goal>().Add(new Goal
        {
            TenantId = fixture.TenantA, UnitId = fixture.UnitB, Title = "Meta fictícia",
            Status = "Teste", PeriodStart = new DateOnly(2026, 1, 1)
        });
        var error = await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        Assert.Equal(PostgresErrorCodes.ForeignKeyViolation, Assert.IsType<PostgresException>(error.InnerException).SqlState);
    }

    [PostgresFact]
    public async Task Request_scope_rejects_administrative_database_credentials()
    {
        await using var db = fixture.Admin();
        await using var scope = new PostgresRequestDataScope(db);
        var error = await Assert.ThrowsAsync<PostgresException>(() => scope.BeginAsync(fixture.TenantA, fixture.UserA, default));
        Assert.Equal(PostgresErrorCodes.InsufficientPrivilege, error.SqlState);
    }

    [PostgresFact]
    public async Task Runtime_is_neither_superuser_nor_owner_and_rls_is_forced_on_all_tables()
    {
        await using var connection = await fixture.Runtime.OpenConnectionAsync();
        await using var command = new NpgsqlCommand("""
            SELECT count(*) FROM pg_roles WHERE rolname = current_user AND NOT rolsuper AND NOT rolbypassrls;
            """, connection);
        Assert.Equal(1L, await command.ExecuteScalarAsync());
        command.CommandText = """
            SELECT count(*) FROM pg_class WHERE relname IN ('tenants','users','memberships','business_units',
              'membership_units','access_invitations','invitation_unit_scopes','support_access_grants','audit_entries')
              AND relrowsecurity AND relforcerowsecurity AND relowner <> (SELECT oid FROM pg_roles WHERE rolname = current_user);
            """;
        Assert.Equal(9L, await command.ExecuteScalarAsync());
    }

    [PostgresFact]
    public async Task Missing_context_denies_all_tenant_and_identity_reads()
    {
        await using var db = fixture.App();
        Assert.Empty(await db.Tenants.ToListAsync());
        Assert.Empty(await db.Users.ToListAsync());
        Assert.Empty(await db.BusinessUnits.ToListAsync());
    }

    [PostgresFact]
    public async Task Tenant_scope_hides_other_tenant_in_every_table_and_preserves_unit_scope()
    {
        await using var db = fixture.App();
        await using var scope = new PostgresRequestDataScope(db);
        await scope.BeginAsync(fixture.TenantA, fixture.UserA, default);
        Assert.Contains(await db.Tenants.ToListAsync(), item => item.Id == fixture.TenantA);
        Assert.DoesNotContain(await db.Tenants.ToListAsync(), item => item.Id == fixture.TenantB);
        Assert.All(await db.BusinessUnits.ToListAsync(), item => Assert.Equal(fixture.TenantA, item.TenantId));
        Assert.All(await db.Memberships.ToListAsync(), item => Assert.Equal(fixture.TenantA, item.TenantId));
        Assert.All(await db.MembershipUnits.ToListAsync(), item => Assert.Equal(fixture.TenantA, item.TenantId));
        Assert.All(await db.AccessInvitations.ToListAsync(), item => Assert.Equal(fixture.TenantA, item.TenantId));
        Assert.All(await db.InvitationUnitScopes.ToListAsync(), item => Assert.Equal(fixture.TenantA, item.TenantId));
        Assert.All(await db.SupportAccessGrants.ToListAsync(), item => Assert.Equal(fixture.TenantA, item.TenantId));
        Assert.All(await db.AuditEntries.ToListAsync(), item => Assert.Equal(fixture.TenantA, item.TenantId));
        Assert.Single(await db.Users.ToListAsync(), item => item.Id == fixture.UserA);
        var membership = await new AccessService(new EfAccessRepository(db)).RequireMembershipAsync(fixture.TenantA, fixture.UserA, default);
        Assert.True(AccessPolicy.CanAccessUnit(membership, fixture.UnitA));
        Assert.False(AccessPolicy.CanAccessUnit(membership, fixture.UnitB));
    }

    [PostgresFact]
    public async Task Rls_rejects_foreign_tenant_insert()
    {
        await using var db = fixture.App();
        await using var scope = new PostgresRequestDataScope(db);
        await scope.BeginAsync(fixture.TenantA, fixture.UserA, default);
        db.BusinessUnits.Add(new BusinessUnit(Guid.NewGuid(), fixture.TenantB, "Intrusão fictícia", "Teste", "Teste"));
        var error = await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        Assert.Equal(PostgresErrorCodes.InsufficientPrivilege, Assert.IsType<PostgresException>(error.InnerException).SqlState);
    }

    [PostgresFact]
    public async Task Database_rejects_unit_reference_from_another_tenant()
    {
        await using var db = fixture.App();
        await using var scope = new PostgresRequestDataScope(db);
        await scope.BeginAsync(fixture.TenantA, fixture.UserA, default);
        db.MembershipUnits.Add(new MembershipUnit(fixture.TenantA, fixture.UserA, fixture.UnitB));
        var error = await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        Assert.Equal(PostgresErrorCodes.ForeignKeyViolation, Assert.IsType<PostgresException>(error.InnerException).SqlState);
    }

    [PostgresFact]
    public async Task Bootstrap_and_audit_commit_together_and_reuse_existing_identity()
    {
        Guid tenantId;
        await using (var db = fixture.App())
        {
            await using var scope = new PostgresRequestDataScope(db);
            await scope.BeginAsync(null, fixture.UserA, default);
            var tenant = await new AccessService(new EfAccessRepository(db)).CreateTenantAsync(fixture.UserA, $"{fixture.UserA}@example.test", "Bootstrap fictício", "Varejo", default);
            tenantId = tenant.Id;
            await new AuditService(new EfAuditWriter(db)).RecordAsync(tenant.Id, fixture.UserA, "tenant.created", "tenant", tenant.Id.ToString(), new(null, null, "test"), null, default);
            await scope.CommitAsync(default);
        }
        await using var admin = fixture.Admin();
        Assert.True(await admin.Tenants.AnyAsync(item => item.Id == tenantId));
        Assert.True(await admin.AuditEntries.AnyAsync(item => item.TenantId == tenantId));
        Assert.True(await admin.Memberships.AnyAsync(item => item.TenantId == tenantId && item.UserId == fixture.UserA));
        Assert.Equal(1, await admin.Users.CountAsync(item => item.Id == fixture.UserA));
    }

    [PostgresFact]
    public async Task Audit_failure_rolls_back_already_saved_business_changes()
    {
        Guid tenantId;
        await using (var db = fixture.App())
        {
            await using var scope = new PostgresRequestDataScope(db);
            await scope.BeginAsync(null, fixture.UserA, default);
            var tenant = await new AccessService(new EfAccessRepository(db)).CreateTenantAsync(fixture.UserA, $"{fixture.UserA}@example.test", "Rollback fictício", "Varejo", default);
            tenantId = tenant.Id;
            await Assert.ThrowsAsync<DbUpdateException>(() => new AuditService(new EfAuditWriter(db)).RecordAsync(
                tenant.Id, fixture.UserA, new string('x', 121), "tenant", tenant.Id.ToString(), new(null, null, "test"), null, default));
        }
        await using var admin = fixture.Admin();
        Assert.False(await admin.Tenants.AnyAsync(item => item.Id == tenantId));
        Assert.False(await admin.Memberships.AnyAsync(item => item.TenantId == tenantId));
        Assert.False(await admin.AuditEntries.AnyAsync(item => item.TenantId == tenantId));
    }

    [PostgresFact]
    public async Task Pooled_connection_does_not_leak_transaction_context()
    {
        int firstPid;
        await using (var db = fixture.App())
        {
            await using var scope = new PostgresRequestDataScope(db);
            await scope.BeginAsync(fixture.TenantA, fixture.UserA, default);
            firstPid = await BackendPid(db);
            await scope.CommitAsync(default);
        }
        await using var next = fixture.App();
        await next.Database.OpenConnectionAsync();
        Assert.Equal(firstPid, await BackendPid(next));
        Assert.Empty(await next.Tenants.ToListAsync());
        Assert.Empty(await next.Users.ToListAsync());
    }

    [PostgresFact]
    public async Task Real_request_filter_denies_nonmember_before_action()
    {
        await using var db = fixture.App();
        var route = new RouteData();
        route.Values["tenantId"] = fixture.TenantB;
        var action = new ActionContext(new DefaultHttpContext(), route, new ActionDescriptor(), new ModelStateDictionary());
        var context = new ActionExecutingContext(action, new List<IFilterMetadata>(), new Dictionary<string, object?>(), new object());
        var filter = new TenantRequestFilter(new TestUser(fixture.UserA), new AccessService(new EfAccessRepository(db)), new PostgresRequestDataScope(db));
        await filter.OnActionExecutionAsync(context, () => throw new Exception("Ação não deve executar."));
        Assert.Equal(403, Assert.IsType<StatusCodeResult>(context.Result).StatusCode);
        Assert.Null(db.Database.CurrentTransaction);
    }

    [PostgresFact]
    public async Task Audit_log_cannot_be_updated_or_deleted_by_runtime_role()
    {
        await using var db = fixture.App();
        await using var scope = new PostgresRequestDataScope(db);
        await scope.BeginAsync(fixture.TenantA, fixture.UserA, default);
        var error = await Assert.ThrowsAsync<PostgresException>(() => db.Database.ExecuteSqlRawAsync("DELETE FROM audit_entries"));
        Assert.Equal(PostgresErrorCodes.InsufficientPrivilege, error.SqlState);
    }

    private static async Task<int> BackendPid(AppDbContext db)
    {
        await using var command = db.Database.GetDbConnection().CreateCommand();
        command.CommandText = "SELECT pg_backend_pid()";
        return (int)(await command.ExecuteScalarAsync())!;
    }

    private sealed record TestUser(Guid UserId) : ICurrentUserContext
    {
        public bool IsAuthenticated => true;
    }
}
