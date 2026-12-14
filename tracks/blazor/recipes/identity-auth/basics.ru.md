---
title: "Вход с Identity — минимальное решение"
lang: ru
track: blazor
kind: recipe
doc: basics
slug: identity-auth
part: 2
tags: [blazor, aspnet-identity, authentication, authorization, roles, cookie]
versions: ".NET 11, Microsoft.AspNetCore.Identity.EntityFrameworkCore 11.0.1"
status: draft
updated: 2026-12-14
---

# Вход с Identity — минимальное решение

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

> Пререквизиты: [аутентификация и авторизация](../../modules/12-authentication/basics.ru.md).

## Пакеты и запуск

Нужны `Microsoft.AspNetCore.Identity.EntityFrameworkCore` и провайдер базы, здесь `Microsoft.EntityFrameworkCore.Sqlite`. Берите версию 11.0.1 или новее: в 11.0.0 есть [известная уязвимость](https://github.com/advisories/GHSA-47j5-f64q-w7xc).

Из папки `code/Examples`:

```bash
Seed__AdminPassword='<password>' dotnet run
```

Пароль администратора `admin@example.com` берётся из конфигурации и не хранится в коде. База `identity.db` создаётся при первом запуске.

Готовый шаблон с большим набором страниц даёт `dotnet new blazor --auth Individual`. Этот рецепт — его уменьшенная версия, где видно каждую часть.

## Пользователь и база

**Код:** [`Ex01_Data.cs`](code/Examples/Ex01_Data.cs)

```csharp
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Examples;

public sealed class AppUser : IdentityUser;

public sealed class AppDb(DbContextOptions<AppDb> options) : IdentityDbContext<AppUser>(options);
```

## Сервисы и роль администратора

**Код:** [`Ex02_IdentitySetup.cs`](code/Examples/Ex02_IdentitySetup.cs)

```csharp
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class Ex02_IdentitySetup
{
    public const string AdminRole = "Admin";

    public static IServiceCollection AddAppIdentity(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<AppDb>(options => options.UseSqlite(connectionString));

        services.AddAuthentication(IdentityConstants.ApplicationScheme).AddIdentityCookies();
        services.AddAuthorization();
        services.AddCascadingAuthenticationState();
        services.AddScoped<AuthenticationStateProvider, Ex08_RevalidatingProvider>();

        services.AddIdentityCore<AppUser>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.Password.RequiredLength = 10;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<AppDb>()
            .AddSignInManager();

        services.ConfigureApplicationCookie(options =>
        {
            options.LoginPath = "/login";
            options.AccessDeniedPath = "/denied";
        });

        return services;
    }

    // Creates the database, the role and, when a password is configured, the first administrator.
    public static async Task SeedAsync(IServiceProvider root, string? adminPassword)
    {
        await using var scope = root.CreateAsyncScope();
        var services = scope.ServiceProvider;
        await services.GetRequiredService<AppDb>().Database.EnsureCreatedAsync();

        var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
        if (!await roles.RoleExistsAsync(AdminRole))
        {
            await roles.CreateAsync(new IdentityRole(AdminRole));
        }

        var users = services.GetRequiredService<UserManager<AppUser>>();
        const string email = "admin@example.com";
        if (string.IsNullOrEmpty(adminPassword) || await users.FindByEmailAsync(email) is not null)
        {
            return;
        }

        var admin = new AppUser { UserName = email, Email = email };
        var result = await users.CreateAsync(admin, adminPassword);
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(string.Join(" ", result.Errors.Select(e => e.Description)));
        }

        await users.AddToRoleAsync(admin, AdminRole);
    }
}
```

## Приложение

**Код:** [`Program.cs`](code/Examples/Program.cs)

```csharp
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
```

`Routes` использует `AuthorizeRouteView`:

**Код:** [`Components/Routes.razor`](code/Examples/Components/Routes.razor)

```razor
<Router AppAssembly="typeof(Program).Assembly">
    <Found Context="routeData">
        <AuthorizeRouteView RouteData="routeData" DefaultLayout="typeof(MainLayout)">
            <NotAuthorized>
                <p>You are not allowed to see this page.</p>
            </NotAuthorized>
        </AuthorizeRouteView>
    </Found>
</Router>
```

## Регистрация

**Код:** [`Components/Pages/Ex03_Register.razor`](code/Examples/Components/Pages/Ex03_Register.razor)

```razor
@page "/register"
@inject UserManager<AppUser> Users
@inject SignInManager<AppUser> SignIn
@inject NavigationManager Navigation

<h1>Register</h1>

@foreach (var error in errors)
{
    <p role="alert">@error</p>
}

<EditForm Model="Input" FormName="register" OnValidSubmit="RegisterAsync">
    <DataAnnotationsValidator />
    <ValidationSummary />
    <label>Email <InputText @bind-Value="Input!.Email" /></label>
    <label>Password <InputText type="password" @bind-Value="Input.Password" /></label>
    <button type="submit">Create account</button>
</EditForm>

@code {
    private IEnumerable<string> errors = [];

    [SupplyParameterFromForm]
    private Model? Input { get; set; }

    protected override void OnInitialized() => Input ??= new();

    private async Task RegisterAsync()
    {
        var user = new AppUser { UserName = Input!.Email, Email = Input.Email };
        var result = await Users.CreateAsync(user, Input.Password);
        if (!result.Succeeded)
        {
            errors = result.Errors.Select(e => e.Description);
            return;
        }

        // The cookie can be written only while the HTTP response is being built.
        await SignIn.SignInAsync(user, isPersistent: false);
        Navigation.NavigateTo("profile");
    }

    private sealed class Model
    {
        [Required, EmailAddress]
        public string Email { get; set; } = "";

        [Required]
        public string Password { get; set; } = "";
    }
}
```

Слабый пароль `short` даёт сообщения от Identity: длина не меньше 10, нужны цифра, заглавная буква и неалфавитный символ.

## Защищённые страницы

**Код:** [`Components/Pages/Ex05_Profile.razor`](code/Examples/Components/Pages/Ex05_Profile.razor), [`Components/Pages/Ex06_Admin.razor`](code/Examples/Components/Pages/Ex06_Admin.razor)

```razor
@page "/profile"
@attribute [Authorize]

<h1>Profile</h1>
<p id="name">@name</p>

@code {
    private string? name;

    [CascadingParameter]
    private Task<AuthenticationState> State { get; set; } = default!;

    protected override async Task OnInitializedAsync() => name = (await State).User.Identity?.Name;
}
```

```razor
@page "/admin"
@attribute [Authorize(Roles = Ex02_IdentitySetup.AdminRole)]
@inject UserManager<AppUser> Users

<h1>Users</h1>
<ul id="users">
    @foreach (var email in emails)
    {
        <li @key="email">@email</li>
    }
</ul>

@code {
    private List<string> emails = [];

    protected override async Task OnInitializedAsync() =>
        emails = await Users.Users.OrderBy(u => u.Email).Select(u => u.Email!).ToListAsync();
}
```

## Меню и выход

**Код:** [`Components/Layout/MainLayout.razor`](code/Examples/Components/Layout/MainLayout.razor), [`Ex07_AccountEndpoints.cs`](code/Examples/Ex07_AccountEndpoints.cs)

```razor
@inherits LayoutComponentBase

<nav>
    <a href="">Home</a>
    <AuthorizeView>
        <Authorized>
            <a href="profile">Profile</a>
            <a href="live">Live</a>
            <AuthorizeView Roles="@Ex02_IdentitySetup.AdminRole" Context="adminState">
                <a href="admin">Admin</a>
            </AuthorizeView>
            <form method="post" action="logout">
                <AntiforgeryToken />
                <input type="hidden" name="returnUrl" value="/" />
                <button type="submit">Sign out @context.User.Identity?.Name</button>
            </form>
        </Authorized>
        <NotAuthorized>
            <a href="register">Register</a>
            <a href="login">Sign in</a>
        </NotAuthorized>
    </AuthorizeView>
</nav>
<main>@Body</main>
```

```csharp
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Examples;

public static class Ex07_AccountEndpoints
{
    public static void MapAccountEndpoints(this IEndpointRouteBuilder app) =>
        // Binding a form field makes the framework validate the antiforgery token.
        app.MapPost("/logout", async (SignInManager<AppUser> signIn, [FromForm] string returnUrl) =>
        {
            await signIn.SignOutAsync();
            return TypedResults.LocalRedirect(Ex04_ReturnUrl.Safe(returnUrl));
        }).RequireAuthorization();
}
```

## Что происходит

| Действие | Результат |
|---|---|
| гость открывает `/profile` | переход на `/login?ReturnUrl=%2Fprofile` |
| обычный пользователь открывает `/admin` | переход на `/denied?ReturnUrl=%2Fadmin` |
| регистрация | cookie `.AspNetCore.Identity.Application`: `HttpOnly`, `SameSite=Lax` |
| выход | cookie удалён |
| `POST /logout` без токена защиты от подделки | 400 |

## Ошибки новичка

- Вызывать `SignInManager` из интерактивного компонента: записать cookie уже нельзя.
- Выход обычной ссылкой (GET).
- Пароль администратора в коде.

## Связанные материалы

- [Продвинутое решение](advanced.ru.md)

## Источники

- [Blazor security](https://learn.microsoft.com/aspnet/core/blazor/security/?view=aspnetcore-11.0)
- [Identity on ASP.NET Core](https://learn.microsoft.com/aspnet/core/security/authentication/identity?view=aspnetcore-11.0)
