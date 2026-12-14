// Example: a Blazor Web App with ASP.NET Core Identity.
// Module: blazor/recipes/identity-auth (basics)
// Run: Seed__AdminPassword=<password> dotnet run
using Examples;
using Examples.Components;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddAppIdentity(builder.Configuration.GetConnectionString("Default") ?? "Data Source=identity.db");

var app = builder.Build();
await Ex02_IdentitySetup.SeedAsync(app.Services, app.Configuration["Seed:AdminPassword"]);

app.UseAntiforgery();
app.MapStaticAssets();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.MapAccountEndpoints();
app.Run();
