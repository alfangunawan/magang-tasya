using System.Security.Claims;

namespace Persada.Pmo.ManagedService.WebApp.Security;

//TODO: to be obsolete
public sealed class CurrentUser
{
    private readonly ILogger<CurrentUser> _logger;

    public Guid UserAccountId { get; private set; } = default!;
    public string FullName { get; private set; } = default!;
    public string Email { get; private set; } = default!;
    public string Role { get; private set; } = default!;
    public string PhoneNumber { get; private set; } = default!;

    public CurrentUser(ILogger<CurrentUser> logger)
    {
        _logger = logger;
    }

    public void SetCurrentUser(ClaimsPrincipal principal)
    {
        string sub = principal.FindFirst("sub")?.Value ?? throw new ArgumentNullException();
        string name = principal.Identity?.Name ?? throw new ArgumentNullException();
        string email = principal.FindFirst("email")?.Value ?? throw new ArgumentNullException();
        string role = principal.FindFirst("role")?.Value ?? throw new ArgumentNullException();
        string phone = principal.FindFirst("phone")?.Value ?? throw new ArgumentNullException();

        UserAccountId = Guid.Parse(sub);
        FullName = name;
        Role = role;
        Email = email;
        PhoneNumber = phone;
    }
}