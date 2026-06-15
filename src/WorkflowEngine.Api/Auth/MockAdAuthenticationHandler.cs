using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using WorkflowEngine.Domain.Abstractions;

namespace WorkflowEngine.Api.Auth;

/// <summary>
/// Simulates Windows/AD integrated authentication. The signed-in user is supplied via the
/// <c>X-AD-User</c> header (sAMAccountName); the directory service resolves the principal
/// and AD group memberships, which become role claims for policy-based RBAC.
/// </summary>
public class MockAdAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public const string SchemeName = "MockAd";
    public const string UserHeader = "X-AD-User";

    private readonly IUserDirectory _directory;

    public MockAdAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        IUserDirectory directory) : base(options, logger, encoder)
    {
        _directory = directory;
    }

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue(UserHeader, out var values) || string.IsNullOrWhiteSpace(values))
        {
            return AuthenticateResult.NoResult(); // anonymous; authz layer decides
        }

        var userName = values.ToString();
        var user = await _directory.FindByUserNameAsync(userName);
        if (user is null)
        {
            return AuthenticateResult.Fail($"Unknown directory user '{userName}'.");
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, user.UserName),
            new("displayName", user.DisplayName)
        };
        claims.AddRange(user.Groups.Select(g => new Claim(ClaimTypes.Role, g)));

        var identity = new ClaimsIdentity(claims, SchemeName);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, SchemeName);
        return AuthenticateResult.Success(ticket);
    }
}
