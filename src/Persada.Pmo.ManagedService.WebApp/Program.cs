using System.IdentityModel.Tokens.Jwt;
using System.Globalization;
using System.Reflection;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.HttpOverrides;
using Havit.Blazor.Components.Web;
using Havit.Blazor.Components.Web.Bootstrap;
using Scalar.AspNetCore;
using QuestPDF.Infrastructure;
using Persada.Pmo.ManagedService.Core;
using Persada.Pmo.ManagedService.WebApp.Components;
using Persada.Pmo.ManagedService.WebApp.Extensions;
using Persada.Pmo.ManagedService.WebApp.Security;
using Persada.Pmo.ManagedService.WebApp.Services;

var assembly = Assembly.GetExecutingAssembly();
var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;

QuestPDF.Settings.License = LicenseType.Community;

var culture = new CultureInfo("en-US");

CultureInfo.DefaultThreadCurrentCulture = culture;
CultureInfo.DefaultThreadCurrentUICulture = culture;

builder.AddServiceDefaults();

builder.Services.AddCoreServices();
builder.Services.AddMediaPipeline(configuration);
builder.Services.AddDapper(configuration);
builder.Services.AddRepository();

builder.Services.Configure<AccessTokenOptions>(configuration
    .GetSection(AccessTokenOptions.SectionName));
builder.Services.AddSingleton<AccessTokenProvider>();

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<CookieStorage>();
builder.Services.AddScoped<CurrentUser>();
builder.Services.AddScoped<Authenticator>();
builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthenticationStateProvider>();
builder.Services.AddScoped<WhoIAm>();
builder.Services.AddCascadingAuthenticationState();

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(
        JwtBearerDefaults.AuthenticationScheme,
        options =>
        {
            // Disable WS-Federation-style claim
            JwtSecurityTokenHandler.DefaultMapInboundClaims = false;

            options.Events = new JwtBearerEvents
            {
                OnMessageReceived = context =>
                {
                    if (context.Request.Cookies.TryGetValue(
                        "AccessToken",
                        out string? token))
                    {
                        context.Token = token;
                    }

                    return Task.CompletedTask;
                }
            };

            options.RequireHttpsMetadata = true;
            options.SaveToken = true;

            AccessTokenOptions accessTokenOptions = configuration
                .GetSection(AccessTokenOptions.SectionName)
                .Get<AccessTokenOptions>()!;

            options.TokenValidationParameters = AccessTokenValidator
                .GetTokenValidationParameters(accessTokenOptions);
        })
    .AddScheme<AuthenticationSchemeOptions, ApiKeyAuthenticationHandler>(
        "ApiKey",
        _ => { });

builder.Services.AddAuthorization(options =>
{
    AccessControl.AddPolicies(options);
    
    options.AddPolicy("ApiKey", policy =>
    {
        policy.AddAuthenticationSchemes("ApiKey");
        policy.RequireAuthenticatedUser();
    });
});

builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-Custom-CSRF-Token";
});

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders =
        ForwardedHeaders.XForwardedFor |
        ForwardedHeaders.XForwardedProto;

    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();

    string[] proxies = builder.Configuration
        .GetSection("ForwardedHeaders:KnownProxies")
        .Get<string[]>() ?? Array.Empty<string>();

    foreach (string proxy in proxies)
    {
        options.KnownProxies.Add(System.Net.IPAddress.Parse(proxy));
    }
});

if (builder.Environment.IsProduction())
{
    builder.Services.AddDataProtection()
        .PersistKeysToFileSystem(new DirectoryInfo("/var/dpkeys"))
        .SetApplicationName("persada-pmo-managed-service");
}

builder.Services.AddOpenApi();
builder.Services.AddEndpointDefinitions(assembly);

builder.Services.AddHxServices();
builder.Services.AddHxMessenger();
builder.Services.AddHxMessageBoxHost();

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// WebApp only services
builder.Services.AddScoped<ManageTaskStateService>();
builder.Services.AddScoped<AccordionFilterStateService>();

var app = builder.Build();

app.UseForwardedHeaders();
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.UseEndpointDefinitions();
app.MapDefaultEndpoints();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
