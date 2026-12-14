---
title: "Blazor: аутентификация — продвинутая теория"
lang: ru
track: blazor
kind: module
doc: advanced
slug: 12-authentication
part: 2
tags: [blazor, authentication, authorization, claims, cookie-auth]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: аутентификация — продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

## Маршрутизатор с проверкой прав

**Код:** [`Ex03_Routes.razor`](code/Examples/Ex03_Routes.razor)

```razor
<Router AppAssembly="typeof(Ex03_Routes).Assembly">
    <Found Context="routeData">
        <AuthorizeRouteView RouteData="routeData">
            <NotAuthorized>
                <p id="denied">@(context.User.Identity?.IsAuthenticated == true ? "No access" : "Sign in first")</p>
            </NotAuthorized>
        </AuthorizeRouteView>
    </Found>
</Router>
```

`AuthorizeRouteView` учитывает `[Authorize]` при переходах внутри приложения.

## Cookie-аутентификация

**Код:** [`Ex05_App.razor`](code/Examples/Ex05_App.razor), [`Ex05_Host.cs`](code/Examples/Ex05_Host.cs)

```razor
<!DOCTYPE html>
<html lang="en">
<body>
    <Ex03_Routes />
</body>
</html>
```

```csharp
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
```

Что отвечает этот сервер:

| Запрос | Ответ |
|---|---|
| `/orders` без входа | 302 на `/Account/Login?ReturnUrl=%2Forders` |
| `/orders` после входа | 200, страница с именем |
| `/admin` без роли | 302 на `/Account/AccessDenied?…` |
| `/admin` с ролью `admin` | 200 |

При запросе страницы права проверяет middleware ещё до отрисовки компонента. Cookie ставится в ответе на HTTP-запрос, поэтому формы входа делают статическими (так устроен шаблон с Identity).

## Свой поставщик состояния

**Код:** [`MemoryAuthStateProvider.cs`](code/Examples/MemoryAuthStateProvider.cs)

```csharp
using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;

namespace Examples;

public sealed class MemoryAuthStateProvider : AuthenticationStateProvider
{
    private ClaimsPrincipal user = new(new ClaimsIdentity());

    public override Task<AuthenticationState> GetAuthenticationStateAsync() =>
        Task.FromResult(new AuthenticationState(user));

    public void SignIn(string name, params string[] roles)
    {
        var claims = roles.Select(r => new Claim(ClaimTypes.Role, r))
            .Prepend(new Claim(ClaimTypes.Name, name));
        // The authentication type is what makes IsAuthenticated true.
        user = new ClaimsPrincipal(new ClaimsIdentity(claims, "memory"));
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }

    public void SignOut()
    {
        user = new ClaimsPrincipal(new ClaimsIdentity());
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }
}
```

`NotifyAuthenticationStateChanged` обновляет `AuthorizeView` и каскадный параметр. Пустой `ClaimsIdentity` без типа аутентификации означает «аноним».

## Лучшие практики

- Используйте ASP.NET Core Identity или OpenID Connect.
- Правила описывайте политиками с именами.
- Выход — POST-запросом.
- Права повторно проверяйте в сервисе, выполняющем действие.

## Частые ошибки

- ❌ `SignInAsync` из интерактивного компонента → ✅ ответ уже отправлен; нужен HTTP-запрос.
- ❌ `IHttpContextAccessor` в circuit → ✅ `AuthenticationStateProvider`.
- ❌ Свой поставщик без `authenticationType` → ✅ пользователь останется анонимом.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [Хранение паролей](../../../cryptography/modules/04-password-storage/overview.ru.md)

## Источники

- [Server-side security](https://learn.microsoft.com/aspnet/core/blazor/security/?view=aspnetcore-11.0)
- [Authentication state](https://learn.microsoft.com/aspnet/core/blazor/security/authentication-state?view=aspnetcore-11.0)
