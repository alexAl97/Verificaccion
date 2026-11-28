using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ClientesPromociones.Tests;

public class TestAuthHandler(IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger, UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var identidad = new ClaimsIdentity([new Claim(ClaimTypes.Role, "Admin")], "Test");
        var ticket = new AuthenticationTicket(new ClaimsPrincipal(identidad), "Test");
        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}