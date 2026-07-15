using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using Persada.Pmo.ManagedService.Core.Extensions;

namespace Persada.Pmo.ManagedService.WebApp.Security;

public sealed class WhoIAm
{
    public const string RoleDeveloper = "developer";
    public const string RoleManager = "manager";
    public const string RoleAdmin = "admin";
    public const string RoleSupervisor = "supervisor";
    public const string RoleTechnician = "technician";
    public const string RoleGuest = "guest";

    public const string AcgManagedService = "managed_service";
    public const string AcgIspAcquisition = "isp_acquisition";

    private readonly AuthenticationStateProvider _authStateProvider;
    private ClaimsPrincipal? _cachedUser;

    public WhoIAm(AuthenticationStateProvider authStateProvider)
    {
        _authStateProvider = authStateProvider;
    }

    public Task<bool> AmIDeveloper() => IsInRoleAsync(RoleDeveloper);
    public Task<bool> AmIManager() => IsInRoleAsync(RoleManager);
    public Task<bool> AmIAdmin() => IsInRoleAsync(RoleAdmin);
    public Task<bool> AmISupervisor() => IsInRoleAsync(RoleSupervisor);
    public Task<bool> AmITechnician() => IsInRoleAsync(RoleTechnician);
    public Task<bool> AmIGuest() => IsInRoleAsync(RoleGuest);

    public async Task<bool> AmIFm()
    {
        bool isTechnician = await IsInRoleAsync(RoleTechnician);
        bool isManagedService = await HasAccessGroupAsync(AcgManagedService);

        return isTechnician && isManagedService;
    }

    public async Task<Guid> GetUserAccountIdAsync()
    {
        ClaimsPrincipal user = await GetUserAsync();

        return Guid.TryParse(user.FindFirst("sub")?.Value, out Guid userAccountId)
            ? userAccountId
            : Guid.Empty;
    }

    public async Task<string?> GetMyNameAsync()
    {
        ClaimsPrincipal user = await GetUserAsync();
        return user.FindFirst("name")?.Value;
    }

    public async Task<string?> GetMyEmailAsync()
    {
        ClaimsPrincipal user = await GetUserAsync();
        return user.FindFirst("email")?.Value;
    }

    public async Task<string?> GetMyRoleAsync()
    {
        ClaimsPrincipal user = await GetUserAsync();
        return user.FindFirst("role")?.Value;
    }

    public async Task<string?> GetMyScopeAsync()
    {
        ClaimsPrincipal user = await GetUserAsync();
        return user.FindFirst("scope")?.Value;
    }

    public async Task<string?> GetMyPhoneNumberAsync()
    {
        ClaimsPrincipal user = await GetUserAsync();
        return user.FindFirst("phone")?.Value;
    }

    public async Task<string[]> GetMyAccessGroupsAsync()
    {
        ClaimsPrincipal user = await GetUserAsync();
        string? acg  = user.FindFirst("acg")?.Value;

        if (acg.IsEmptyString())
            return [];

        return acg!.Split(';',
            StringSplitOptions.RemoveEmptyEntries |
            StringSplitOptions.TrimEntries);
    }

    public async Task<string[]> GetPermissionsAsync()
    {
        ClaimsPrincipal user = await GetUserAsync();
        string? acl  = user.FindFirst("acl")?.Value;

        if (acl.IsEmptyString())
            return [];

        return acl!.Split(';',
            StringSplitOptions.RemoveEmptyEntries |
            StringSplitOptions.TrimEntries);
    }

    public async Task<bool> HasAccessGroupAsync(string accessGroup)
    {
        string[] accessGroups = await GetMyAccessGroupsAsync();

        return accessGroups.Contains(
            accessGroup,
            StringComparer.OrdinalIgnoreCase);
    }

    public async Task<bool> HasPermissionAsync(string permission)
    {
        string[] permissions = await GetPermissionsAsync();

        return permissions.Contains(
            permission,
            StringComparer.OrdinalIgnoreCase);
    }

    public async Task<Guid?> GetRefIdAsync()
    {
        ClaimsPrincipal user = await GetUserAsync();

        return Guid.TryParse(user.FindFirst("refid")?.Value, out Guid refId)
            ? refId
            : null;
    }

    private async Task<bool> IsInRoleAsync(string role)
    {
        ClaimsPrincipal user = await GetUserAsync();
        return user.Identity?.IsAuthenticated == true && user.IsInRole(role);
    }

    private async Task<ClaimsPrincipal> GetUserAsync()
    {
        if (_cachedUser is not null)
            return _cachedUser;

        AuthenticationState authState = await _authStateProvider.GetAuthenticationStateAsync();
        _cachedUser = authState.User;

        return _cachedUser;
    }
}