// Example: a dashboard fed by a background service.
// Module: blazor/recipes/realtime-dashboard (basics)
// Run: dotnet run, then open / and /stream
using Examples;
using Examples.Components;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<Ex01_MetricsFeed>();
builder.Services.AddSingleton<Ex04_ChannelFeed>();
builder.Services.AddHostedService<Ex02_Producer>();

var app = builder.Build();
app.UseAntiforgery();
app.MapStaticAssets();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
// Shows that subscriptions are released when pages are closed.
app.MapGet("/stats", (Ex01_MetricsFeed events, Ex04_ChannelFeed channels) =>
    new { events = events.Subscribers, channels = channels.Subscribers });
app.Run();
