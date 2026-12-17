// Task 03: each problem is shown on the original code and checked on the fixed one.
using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Options;
using Old = Review.Orders;
using New = Review.Orders.Fixed;

public class OrdersApiTests
{
    // Signs the request in from the X-User and X-Role headers
    private sealed class TestAuth(
        IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder)
        : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
    {
        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            if (!Request.Headers.TryGetValue("X-User", out var user))
            {
                return Task.FromResult(AuthenticateResult.NoResult());
            }
            var claims = new List<Claim> { new(ClaimTypes.Name, user.ToString()) };
            if (Request.Headers.TryGetValue("X-Role", out var role))
            {
                claims.Add(new Claim(ClaimTypes.Role, role.ToString()));
            }
            var identity = new ClaimsIdentity(claims, "Test");
            return Task.FromResult(AuthenticateResult.Success(
                new AuthenticationTicket(new ClaimsPrincipal(identity), "Test")));
        }
    }

    private static async Task<HttpClient> Start(Action<WebApplication> map)
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Logging.ClearProviders();
        builder.Services.AddAuthentication("Test").AddScheme<AuthenticationSchemeOptions, TestAuth>("Test", null);
        builder.Services.AddAuthorization();
        var app = builder.Build();
        app.UseAuthentication();
        app.UseAuthorization();
        map(app);
        await app.StartAsync();
        return app.GetTestClient();
    }

    private static Task<HttpClient> Original() => Start(app => Old.OrdersApi.MapOrders(app,
        new Old.OrderStore([new(1, "ann", 10m), new(2, "bob", 20m)])));

    private static Task<HttpClient> Fixed() => Start(app => New.OrdersApi.MapOrders(app,
        new New.OrderStore([new(1, "ann", 10m), new(2, "bob", 20m)])));

    private static HttpRequestMessage Request(HttpMethod method, string path, string? user = null, string? role = null)
    {
        var request = new HttpRequestMessage(method, path);
        if (user is not null)
        {
            request.Headers.Add("X-User", user);
        }
        if (role is not null)
        {
            request.Headers.Add("X-Role", role);
        }
        return request;
    }

    [Fact]
    public async Task The_list_is_open_to_everyone_and_shows_all_orders()
    {
        var anonymous = await (await Original()).SendAsync(Request(HttpMethod.Get, "/orders"));
        Assert.Equal(HttpStatusCode.OK, anonymous.StatusCode);

        var response = await (await Fixed()).SendAsync(Request(HttpMethod.Get, "/orders"));
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);

        var own = await (await Fixed()).SendAsync(Request(HttpMethod.Get, "/orders", "ann"));
        var orders = await own.Content.ReadFromJsonAsync<New.Order[]>();
        Assert.Equal(["ann"], orders!.Select(o => o.Owner));
    }

    [Fact]
    public async Task Anyone_can_read_someone_elses_order()
    {
        var stolen = await (await Original()).SendAsync(Request(HttpMethod.Get, "/orders/2", "ann"));
        Assert.Equal(HttpStatusCode.OK, stolen.StatusCode);

        var client = await Fixed();
        Assert.Equal(HttpStatusCode.NotFound, (await client.SendAsync(Request(HttpMethod.Get, "/orders/2", "ann"))).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.SendAsync(Request(HttpMethod.Get, "/orders/2", "bob"))).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.SendAsync(Request(HttpMethod.Get, "/orders/2", "ann", "Admin"))).StatusCode);
    }

    [Fact]
    public async Task The_role_name_does_not_match_and_anonymous_gets_403()
    {
        var original = await Original();
        var admin = await original.SendAsync(Request(HttpMethod.Delete, "/orders/1", "root", "Admin"));
        Assert.Equal(HttpStatusCode.Forbidden, admin.StatusCode);

        var anonymous = await original.SendAsync(Request(HttpMethod.Delete, "/orders/2"));
        Assert.Equal(HttpStatusCode.Forbidden, anonymous.StatusCode);

        var client = await Fixed();
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.SendAsync(Request(HttpMethod.Delete, "/orders/2"))).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.SendAsync(Request(HttpMethod.Delete, "/orders/2", "bob"))).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await client.SendAsync(Request(HttpMethod.Delete, "/orders/2", "root", "Admin"))).StatusCode);
    }
}
