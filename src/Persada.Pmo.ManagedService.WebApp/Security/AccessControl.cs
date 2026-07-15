using Microsoft.AspNetCore.Authorization;

namespace Persada.Pmo.ManagedService.WebApp.Security;

public static class AccessControl
{
    public static void AddPolicies(AuthorizationOptions options)
    {
        options.AddPolicy(RbacPolicy.RoleDeveloper, policy =>
        {
            policy.RequireClaim("role", "developer");
        });

        options.AddPolicy(RbacPolicy.RoleManager, policy =>
        {
            policy.RequireClaim("role", "manager");
        });

        options.AddPolicy(RbacPolicy.HasElevatedPrivilege, policy =>
        {
            policy.RequireAssertion(context =>
            {
                string? role = context.User.FindFirst("role")?.Value;

                if (role == "developer")
                    return true;

                if (role == "manager")
                    return true;

                if (role == "admin")
                    return true;

                return false;
            });
        });

        options.AddPolicy(RbacPolicy.CanCreateTask, policy =>
        {
            policy.RequireClaim("role", "developer", "manager", "admin");
        });

        options.AddPolicy(RbacPolicy.CanManageMaster, policy =>
        {
            policy.RequireClaim("role", "developer", "manager", "admin");
        });

        options.AddPolicy(RbacPolicy.CanCloseTask, policy =>
        {
            policy.RequireClaim("role", "developer", "manager", "admin");
        });

        options.AddPolicy(RbacPolicy.CanReviewPm, policy =>
        {
            policy.RequireClaim("role", "developer", "manager", "admin", "supervisor");
        });

        options.AddPolicy(RbacPolicy.CanAcknowledgeTC, policy =>
        {
            policy.RequireAssertion(context =>
            {
                string? role = context.User.FindFirst("role")?.Value;
                string? acl = context.User.FindFirst("acl")?.Value;

                string[] permissions = acl?.Split(';',
                        StringSplitOptions.RemoveEmptyEntries |
                        StringSplitOptions.TrimEntries) ?? [];

                if (role == "developer")
                    return true;

                return permissions.Contains("can_acknowledge_tc");
            });
        });

        options.AddPolicy(RbacPolicy.CanGrantPermission, policy =>
        {
            policy.RequireAssertion(context =>
            {
                string? role = context.User.FindFirst("role")?.Value;
                string? acl = context.User.FindFirst("acl")?.Value;

                string[] permissions = acl?.Split(';',
                        StringSplitOptions.RemoveEmptyEntries |
                        StringSplitOptions.TrimEntries) ?? [];

                if (role == "developer")
                    return true;

                return permissions.Contains("can_grant_permission");
            });
        });

        options.AddPolicy(RbacPolicy.CanAddUser, policy =>
        {
            policy.RequireAssertion(context =>
            {
                string? role = context.User.FindFirst("role")?.Value;
                string? acl = context.User.FindFirst("acl")?.Value;

                string[] permissions = acl?.Split(';',
                        StringSplitOptions.RemoveEmptyEntries |
                        StringSplitOptions.TrimEntries) ?? [];

                if (role == "developer")
                    return true;

                return permissions.Contains("can_add_user");
            });
        });

        options.AddPolicy(RbacPolicy.CanAddIspMaster, policy =>
        {
            policy.RequireAssertion(context =>
            {
                string? role = context.User.FindFirst("role")?.Value;
                string? acl = context.User.FindFirst("acl")?.Value;

                string[] permissions = acl?.Split(';',
                        StringSplitOptions.RemoveEmptyEntries |
                        StringSplitOptions.TrimEntries) ?? [];

                if (role == "developer")
                    return true;

                return permissions.Contains("can_add_isp_master");
            });
        });

        options.AddPolicy(RbacPolicy.CanEditIspMaster, policy =>
        {
            policy.RequireAssertion(context =>
            {
                string? role = context.User.FindFirst("role")?.Value;
                string? acl = context.User.FindFirst("acl")?.Value;

                string[] permissions = acl?.Split(';',
                        StringSplitOptions.RemoveEmptyEntries |
                        StringSplitOptions.TrimEntries) ?? [];

                if (role == "developer")
                    return true;

                return permissions.Contains("can_edit_isp_master");
            });
        });

        options.AddPolicy(RbacPolicy.CanAddAreaMaster, policy =>
        {
            policy.RequireAssertion(context =>
            {
                string? role = context.User.FindFirst("role")?.Value;
                string? acl = context.User.FindFirst("acl")?.Value;

                string[] permissions = acl?.Split(';',
                        StringSplitOptions.RemoveEmptyEntries |
                        StringSplitOptions.TrimEntries) ?? [];

                if (role == "developer")
                    return true;

                return permissions.Contains("can_add_area_master");
            });
        });

        options.AddPolicy(RbacPolicy.CanEditAreaMaster, policy =>
        {
            policy.RequireAssertion(context =>
            {
                string? role = context.User.FindFirst("role")?.Value;
                string? acl = context.User.FindFirst("acl")?.Value;

                string[] permissions = acl?.Split(';',
                        StringSplitOptions.RemoveEmptyEntries |
                        StringSplitOptions.TrimEntries) ?? [];

                if (role == "developer")
                    return true;

                return permissions.Contains("can_edit_area_master");
            });
        });

        options.AddPolicy(RbacPolicy.CanAddUser, policy =>
        {
            policy.RequireAssertion(context =>
            {
                string? role = context.User.FindFirst("role")?.Value;
                string? acl = context.User.FindFirst("acl")?.Value;

                string[] permissions = acl?.Split(';',
                        StringSplitOptions.RemoveEmptyEntries |
                        StringSplitOptions.TrimEntries) ?? [];

                if (role == "developer")
                    return true;

                return permissions.Contains("can_add_user");
            });
        });

        options.AddPolicy(RbacPolicy.CanEditUser, policy =>
        {
            policy.RequireAssertion(context =>
            {
                string? role = context.User.FindFirst("role")?.Value;
                string? acl = context.User.FindFirst("acl")?.Value;

                string[] permissions = acl?.Split(';',
                        StringSplitOptions.RemoveEmptyEntries |
                        StringSplitOptions.TrimEntries) ?? [];

                if (role == "developer")
                    return true;

                return permissions.Contains("can_edit_user");
            });
        });

        options.AddPolicy(RbacPolicy.ManagedServiceAccess, policy =>
        {
            policy.RequireAssertion(context =>
            {
                string? role = context.User.FindFirst("role")?.Value;
                string? acg = context.User.FindFirst("acg")?.Value;

                string[] accessGroups = acg?.Split(';',
                        StringSplitOptions.RemoveEmptyEntries |
                        StringSplitOptions.TrimEntries) ?? [];

                if (role == "guest")
                    return false;

                if (role == "developer")
                    return true;

                return accessGroups.Contains("managed_service");
            });
        });

        options.AddPolicy(RbacPolicy.IspAcquisitionAccess, policy =>
        {
            policy.RequireAssertion(context =>
            {
                string? role = context.User.FindFirst("role")?.Value;
                string? acg = context.User.FindFirst("acg")?.Value;

                string[] accessGroups = acg?.Split(';',
                        StringSplitOptions.RemoveEmptyEntries |
                        StringSplitOptions.TrimEntries) ?? [];

                if (role == "guest")
                    return false;

                if (role == "developer")
                    return true;

                return accessGroups.Contains("isp_acquisition");
            });
        });

        options.AddPolicy(RbacPolicy.ViewOnlyIspAcquisition, policy =>
        {
            policy.RequireAssertion(context =>
            {
                string? acg = context.User.FindFirst("acg")?.Value;
                string? role = context.User.FindFirst("role")?.Value;
                string? refId = context.User.FindFirst("refid")?.Value;

                string[] accessGroups = acg?.Split(';',
                        StringSplitOptions.RemoveEmptyEntries |
                        StringSplitOptions.TrimEntries) ?? [];

                return role == "guest"
                    && accessGroups.Contains("isp_acquisition")
                    && Guid.TryParse(refId, out _);
            });
        });

        options.AddPolicy(RbacPolicy.UserManagementAccess, policy =>
        {
            policy.RequireAssertion(context =>
            {
                string? role = context.User.FindFirst("role")?.Value;
                string? acg = context.User.FindFirst("acg")?.Value;

                string[] accessGroups = acg?.Split(';',
                        StringSplitOptions.RemoveEmptyEntries |
                        StringSplitOptions.TrimEntries) ?? [];

                if (role == "developer")
                    return true;

                if (role == "manager" || role == "admin")
                {
                    if (accessGroups.Length > 0)
                        return true;

                    return false;
                }
                else
                    return false;
            });
        });

        options.AddPolicy(RbacPolicy.CanManagePmChecklist, policy =>
        {
            policy.RequireAssertion(context =>
            {
                string? role = context.User.FindFirst("role")?.Value;
                string? acl = context.User.FindFirst("acl")?.Value;

                string[] permissions = acl?.Split(';',
                        StringSplitOptions.RemoveEmptyEntries |
                        StringSplitOptions.TrimEntries) ?? [];

                if (role == "developer")
                    return true;

                return permissions.Contains("can_manage_pm_checklist");
            });
        });
    }
}