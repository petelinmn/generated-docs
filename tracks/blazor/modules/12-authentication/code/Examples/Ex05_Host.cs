// Example: cookie authentication in front of Razor components.
// Module: blazor/12-authentication (advanced)
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Examples;

public static class Ex05_Host
{
    public static async Task<(WebApplication App, Uri Address)> StartAsync()
    {
        var builder = WebApplication.CreateBuilder();
        builder.Logging.ClearProviders();
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie();
        builder.Services.AddAuthorization();
        builder.Services.AddCascadingAuthenticationState();
        builder.Services.AddRazorComponents();

        var app = builder.Build();

        // A demo without a password: never sign users in like this in a real application.
        app.MapGet("/signin/{name}", async (string name, string? role, HttpContext http) =>
        {
            var claims = new List<Claim> { new(ClaimTypes.Name, name) };
            if (role is not null)
            {
                claims.Add(new(ClaimTypes.Role, role));
            }

            await http.SignInAsync(new ClaimsPrincipal(new ClaimsIdentity(claims, "cookie")));
            return Results.Ok();
        });
        app.MapRazorComponents<Ex05_App>();
        await app.StartAsync();

        var address = app.Services.GetRequiredService<IServer>()
            .Features.Get<IServerAddressesFeature>()!.Addresses.First();
        return (app, new Uri(address));
    }
}
