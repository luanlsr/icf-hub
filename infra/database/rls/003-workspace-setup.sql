-- Transaction-local discovery exposes only active associations of the authenticated account.
CREATE POLICY own_workspace_discovery ON public.memberships FOR SELECT
    USING (current_setting('app.workspace_discovery', true) = 'on'
        AND NULLIF(current_setting('app.tenant_id', true), '') IS NULL
        AND "UserId"::text = current_setting('app.user_id', true) AND "Status" = 'Active');

CREATE POLICY own_workspace_tenants ON public.tenants FOR SELECT
    USING (current_setting('app.workspace_discovery', true) = 'on'
        AND NULLIF(current_setting('app.tenant_id', true), '') IS NULL
        AND EXISTS (SELECT 1 FROM public.memberships m
            WHERE m."TenantId" = tenants."Id"
              AND m."UserId"::text = current_setting('app.user_id', true) AND m."Status" = 'Active'));

-- A company administrator may read the profiles of members of that company.
CREATE POLICY tenant_manager_member_profiles ON public.users FOR SELECT
    USING (EXISTS (SELECT 1 FROM public.memberships manager
        WHERE manager."TenantId"::text = current_setting('app.tenant_id', true)
          AND manager."UserId"::text = current_setting('app.user_id', true)
          AND manager."Status" = 'Active' AND manager."Role" IN ('Owner', 'Administrator'))
        AND EXISTS (SELECT 1 FROM public.memberships member
            WHERE member."TenantId"::text = current_setting('app.tenant_id', true) AND member."UserId" = users."Id"));
