---
title: "Вход с Identity — готовое к работе решение"
lang: ru
track: blazor
kind: recipe
doc: advanced
slug: identity-auth
part: 2
tags: [blazor, aspnet-identity, authentication, authorization, roles, cookie]
versions: ".NET 11, Microsoft.AspNetCore.Identity.EntityFrameworkCore 11.0.1"
status: draft
updated: 2026-12-14
---

# Вход с Identity — готовое к работе решение

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

## Вход с блокировкой

**Код:** [`Components/Pages/Ex04_Login.razor`](code/Examples/Components/Pages/Ex04_Login.razor)

```razor
@page "/login"
@inject SignInManager<AppUser> SignIn
@inject NavigationManager Navigation

<h1>Sign in</h1>

@if (message is not null)
{
    <p role="alert">@message</p>
}

<EditForm Model="Input" FormName="login" OnValidSubmit="SignInAsync">
    <DataAnnotationsValidator />
    <ValidationSummary />
    <label>Email <InputText @bind-Value="Input!.Email" /></label>
    <label>Password <InputText type="password" @bind-Value="Input.Password" /></label>
    <label><InputCheckbox @bind-Value="Input.Remember" /> Remember me</label>
    <button type="submit">Sign in</button>
</EditForm>

@code {
    private string? message;

    [SupplyParameterFromForm]
    private Model? Input { get; set; }

    [SupplyParameterFromQuery]
    private string? ReturnUrl { get; set; }

    protected override void OnInitialized() => Input ??= new();

    private async Task SignInAsync()
    {
        var result = await SignIn.PasswordSignInAsync(
            Input!.Email, Input.Password, Input.Remember, lockoutOnFailure: true);

        if (result.Succeeded)
        {
            Navigation.NavigateTo(Ex04_ReturnUrl.Safe(ReturnUrl));
            return;
        }

        // One message for an unknown user and a wrong password: do not reveal which accounts exist.
        message = result.IsLockedOut ? "Too many attempts. Try again later." : "Wrong email or password.";
    }

    private sealed class Model
    {
        [Required, EmailAddress]
        public string Email { get; set; } = "";

        [Required]
        public string Password { get; set; } = "";

        public bool Remember { get; set; }
    }
}
```

При пяти неудачных попытках подряд учётная запись блокируется на 5 минут: пятая неудача уже отвечает «Too many attempts», и верный пароль в это время тоже не принимается.

Неизвестный email и неверный пароль дают одно сообщение. Но регистрация в этом примере всё равно отвечает «Email is already taken»: чтобы не раскрывать существование учётных записей, регистрацию проводят через письмо с подтверждением.

## Адрес возврата

**Код:** [`Ex04_ReturnUrl.cs`](code/Examples/Ex04_ReturnUrl.cs)

```csharp
namespace Examples;

public static class Ex04_ReturnUrl
{
    public static string Safe(string? url) =>
        url is ['/', ..] and not ['/', '/' or '\\', ..] ? url : "/";
}
```

`?ReturnUrl=https://evil.example/` приводит на `/`, `?ReturnUrl=/profile` — на `/profile`.

## Интерактивные страницы

**Код:** [`Components/Pages/Ex09_Live.razor`](code/Examples/Components/Pages/Ex09_Live.razor)

```razor
@page "/live"
@attribute [Authorize]
@rendermode InteractiveServer

<h1>Live</h1>
<AuthorizeView>
    <Authorized>
        <p id="who">Signed in as @context.User.Identity?.Name</p>
        <button @onclick="() => clicks++">Clicked @clicks</button>
    </Authorized>
    <NotAuthorized>
        <p id="expired">Your session is no longer valid.</p>
    </NotAuthorized>
</AuthorizeView>

@code {
    private int clicks;
}
```

Соединение (circuit) живёт долго и само не замечает, что права изменились. Поставщик состояния перепроверяет метку безопасности:

**Код:** [`Ex08_RevalidatingProvider.cs`](code/Examples/Ex08_RevalidatingProvider.cs)

```csharp
using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace Examples;

public sealed class Ex08_RevalidatingProvider(
    ILoggerFactory loggerFactory,
    IServiceScopeFactory scopeFactory,
    IOptions<IdentityOptions> options,
    IConfiguration configuration)
    : RevalidatingServerAuthenticationStateProvider(loggerFactory)
{
    protected override TimeSpan RevalidationInterval =>
        TimeSpan.FromSeconds(configuration.GetValue("RevalidationSeconds", 1800));

    protected override async Task<bool> ValidateAuthenticationStateAsync(
        AuthenticationState state, CancellationToken cancellationToken)
    {
        // A new scope gives a fresh DbContext, so the data is not the cached one of the circuit.
        await using var scope = scopeFactory.CreateAsyncScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var user = await users.GetUserAsync(state.User);
        if (user is null)
        {
            return false;
        }

        var cookieStamp = state.User.FindFirstValue(options.Value.ClaimsIdentity.SecurityStampClaimType);
        return cookieStamp == await users.GetSecurityStampAsync(user);
    }
}
```

Проверка с `RevalidationSeconds=5`: метку пользователя изменили в базе, и через несколько секунд открытая страница показала «Your session is no longer valid». А обычный HTTP-запрос `/profile` тем же cookie всё ещё проходил: cookie перепроверяется раз в `SecurityStampValidatorOptions.ValidationInterval`, по умолчанию 30 минут.

## Значения по умолчанию

| Параметр | По умолчанию | В рецепте |
|---|---|---|
| длина пароля | 6 | 10 |
| попыток до блокировки | 5 | 5 |
| срок блокировки | 5 минут | 5 минут |
| уникальный email | нет | да |
| обязательное подтверждение | нет | нет |
| срок cookie | 14 дней, скользящий | 14 дней |
| проверка метки cookie | 30 минут | 30 минут |

Без «Remember me» cookie сеансовый: он не имеет даты окончания в браузере.

## Лучшие практики

- Сервер — единственное место проверки прав: `AuthorizeView` только прячет разметку.
- Проверяйте права и в обработчиках действий, и в сервисах.
- За HTTPS ставьте `CookieSecurePolicy.Always`.
- Подтверждайте email, если он даёт какие-то права.

## Частые ошибки

- `lockoutOnFailure: false`: перебор паролей не ограничен.
- Изменить роль и ждать, что она подействует сразу.
- `RedirectAsync` на любой адрес из запроса.

## Связанные материалы

- [Экспертное решение](expert.ru.md)
- [18 · Безопасность](../../modules/18-security/advanced.ru.md)

## Источники

- [Identity configuration](https://learn.microsoft.com/aspnet/core/security/authentication/identity-configuration?view=aspnetcore-11.0)
- [Preventing open redirects](https://learn.microsoft.com/aspnet/core/security/preventing-open-redirects?view=aspnetcore-11.0)
- [Blazor authentication state](https://learn.microsoft.com/aspnet/core/blazor/security/authentication-state?view=aspnetcore-11.0)
