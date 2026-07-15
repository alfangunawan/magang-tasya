namespace Persada.Pmo.ManagedService.WebApp.Security;

public sealed class CookieStorage
{
    private const string CookieName = "AccessToken";

    private readonly IHttpContextAccessor _httpContextAccessor;

    public CookieStorage(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public void SetToken(string token)
    {
        HttpContext? context = _httpContextAccessor.HttpContext;

        if (context is null)
            return;

        CookieOptions options = new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.None,
            Path = "/",
            Expires = DateTime.UtcNow.AddDays(7)
        };

        context.Response.Cookies.Append(CookieName, token, options);
    }

    public string? GetToken()
    {
        HttpContext? context = _httpContextAccessor.HttpContext;

        if (context is null)
            return null;

        if (context.Request.Cookies.TryGetValue(CookieName, out string? token))
            return token;

        return null;
    }

    public void DeleteToken()
    {
        HttpContext? context = _httpContextAccessor.HttpContext;

        if (context is null)
            return;

        CookieOptions options = new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.None,
            Path = "/",
            Expires = DateTime.UtcNow.AddDays(-1)
        };

        context.Response.Cookies.Delete(CookieName, options);
    }
}
