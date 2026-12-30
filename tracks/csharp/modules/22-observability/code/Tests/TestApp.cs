global using Microsoft.AspNetCore.Builder;
global using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Logging;

namespace Tests;

// The in-memory TestServer by default; a real loopback port only where HttpClient must cross the network stack.
internal static class TestApp
{
    public static async Task<WebApplication> StartAsync(
        Action<IServiceCollection> services, Action<WebApplication> configure, bool loopback = false)
    {
        var builder = WebApplication.CreateBuilder();
        if (loopback) builder.WebHost.UseUrls("http://127.0.0.1:0");   // any free port
        else builder.WebHost.UseTestServer();
        builder.Logging.ClearProviders();
        services(builder.Services);
        var app = builder.Build();
        configure(app);
        await app.StartAsync(TestContext.Current.CancellationToken);
        return app;
    }
}
