---
title: "Упражнения: аутентификация и авторизация"
lang: ru
track: blazor
kind: module
doc: exercises
slug: 12-authentication
part: 2
tags: [blazor, authentication, authorization, claims, cookie-auth]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Упражнения: аутентификация и авторизация

🌐 **Русский** · [English](exercises.en.md)

> Код решений лежит в [code/solutions/](code/Solutions/).

## 1. 🟢 Меню по правам

**Задача:** гость видит «войти», пользователь — «заказы», `admin` или `manager` — «отчёты».

**Ожидаемый результат:** у менеджера три ссылки.

<details><summary>Подсказка</summary>

Вложенным `AuthorizeView` задайте `Context`.

</details>

<details><summary>Решение</summary>

```razor
<nav>
    <a href="">Home</a>
    <AuthorizeView>
        <Authorized>
            <a href="orders">Orders</a>
        </Authorized>
        <NotAuthorized>
            <a href="account/login">Sign in</a>
        </NotAuthorized>
    </AuthorizeView>
    <AuthorizeView Roles="admin,manager" Context="staff">
        <a href="reports">Reports</a>
    </AuthorizeView>
</nav>
```

Файл: [`S01_Menu.razor`](code/Solutions/S01_Menu.razor).

</details>

## 2. 🟡 Политика по возрасту

**Задача:** требование «не младше N лет» по claim `age`.

**Ожидаемый результат:** 17 — отказ, 18 — успех.

<details><summary>Подсказка</summary>

Класс может быть и требованием, и обработчиком.

</details>

<details><summary>Решение</summary>

```csharp
using Microsoft.AspNetCore.Authorization;

namespace Solutions;

public sealed class AgeRequirement(int minimum) : AuthorizationHandler<AgeRequirement>, IAuthorizationRequirement
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context, AgeRequirement requirement)
    {
        if (int.TryParse(context.User.FindFirst("age")?.Value, out var age) && age >= minimum)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
```

Файл: [`AgeRequirement.cs`](code/Solutions/AgeRequirement.cs).

</details>

## 3. 🟡 Сессия с ограниченным сроком

**Задача:** поставщик состояния, после срока считающий пользователя анонимом.

**Ожидаемый результат:** время берётся из `TimeProvider`.

<details><summary>Подсказка</summary>

Сравнивайте в `GetAuthenticationStateAsync`.

</details>

<details><summary>Решение</summary>

```csharp
using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;

namespace Solutions;

public sealed class ExpiringAuthStateProvider(TimeProvider time) : AuthenticationStateProvider
{
    private static readonly ClaimsPrincipal Anonymous = new(new ClaimsIdentity());

    private ClaimsPrincipal user = Anonymous;
    private DateTimeOffset expires;

    public override Task<AuthenticationState> GetAuthenticationStateAsync() =>
        Task.FromResult(new AuthenticationState(time.GetUtcNow() < expires ? user : Anonymous));

    public void SignIn(string name, TimeSpan lifetime)
    {
        user = new ClaimsPrincipal(new ClaimsIdentity([new(ClaimTypes.Name, name)], "expiring"));
        expires = time.GetUtcNow() + lifetime;
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }
}
```

Файл: [`ExpiringAuthStateProvider.cs`](code/Solutions/ExpiringAuthStateProvider.cs).

</details>
