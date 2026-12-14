// Example: the API that the client calls and the streaming page, in one server.
// Module: blazor/10-data-and-http (advanced)
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Examples;

public static class Ex04_Host
{
    private static readonly Product[] Products = [new(1, "Pen"), new(2, "Pencil"), new(3, "Cup")];

    public static async Task<(WebApplication App, Uri Address)> StartAsync()
    {
        var builder = WebApplication.CreateBuilder();
        builder.Logging.ClearProviders();
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        builder.Services.AddRazorComponents();

        var app = builder.Build();
        app.MapGet("/api/products", (string? search) =>
            Products.Where(p => p.Name.Contains(search ?? "", StringComparison.OrdinalIgnoreCase)));
        app.MapGet("/api/products/{id:int}", (int id) =>
            Products.FirstOrDefault(p => p.Id == id) is { } product
                ? Results.Ok(product)
                : Results.NotFound());
        app.MapRazorComponents<Ex04_App>();
        await app.StartAsync();

        var address = app.Services.GetRequiredService<IServer>()
            .Features.Get<IServerAddressesFeature>()!.Addresses.First();
        return (app, new Uri(address));
    }
}
