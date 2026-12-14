---
title: "Упражнения: вход с Identity"
lang: ru
track: blazor
kind: recipe
doc: exercises
slug: identity-auth
part: 2
tags: [blazor, aspnet-identity, authentication, authorization, roles, cookie]
versions: ".NET 11, Microsoft.AspNetCore.Identity.EntityFrameworkCore 11.0.1"
status: draft
updated: 2026-12-14
---

# Упражнения: вход с Identity

🌐 **Русский** · [English](exercises.en.md)

> Код решений лежит в [code/solutions/](code/Solutions/).

## 1. 🟡 Политика по тарифу

**Задача:** сделайте политику `PaidPlan`: вошедший пользователь с утверждением `plan` не меньше 2.

**Ожидаемый результат:** `plan=1` и нечисловое значение — отказ, `plan=2` — доступ.

<details><summary>Подсказка</summary>

`IAuthorizationRequirement` и `AuthorizationHandler<T>`.

</details>

<details><summary>Решение</summary>

```csharp
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;

namespace Solutions;

public sealed record PlanRequirement(int MinimumLevel) : IAuthorizationRequirement;

public sealed class PlanHandler : AuthorizationHandler<PlanRequirement>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, PlanRequirement requirement)
    {
        // Not calling Succeed means "not satisfied"; another handler may still succeed.
        if (int.TryParse(context.User.FindFirst("plan")?.Value, out var level) && level >= requirement.MinimumLevel)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}

public static class S01_PlanPolicy
{
    public const string Name = "PaidPlan";

    public static IServiceCollection AddPlanPolicy(this IServiceCollection services)
    {
        services.AddSingleton<IAuthorizationHandler, PlanHandler>();
        services.AddAuthorizationBuilder()
            .AddPolicy(Name, policy => policy.RequireAuthenticatedUser().AddRequirements(new PlanRequirement(2)));
        return services;
    }
}
```

Файл: [`S01_PlanPolicy.cs`](code/Solutions/S01_PlanPolicy.cs).

</details>

## 2. 🟡 Отзыв роли

**Задача:** уберите роль так, чтобы старые сессии перестали действовать.

**Ожидаемый результат:** роли нет, метка изменилась; повторный отзыв возвращает `false`.

<details><summary>Подсказка</summary>

`UpdateSecurityStampAsync`.

</details>

<details><summary>Решение</summary>

```csharp
using Examples;
using Microsoft.AspNetCore.Identity;

namespace Solutions;

public sealed class S02_RoleService(UserManager<AppUser> users)
{
    public async Task<bool> RevokeAsync(string email, string role)
    {
        var user = await users.FindByEmailAsync(email);
        if (user is null || !(await users.RemoveFromRoleAsync(user, role)).Succeeded)
        {
            return false;
        }

        // Roles live in the cookie; a new stamp makes the old cookie invalid at the next check.
        return (await users.UpdateSecurityStampAsync(user)).Succeeded;
    }
}
```

Файл: [`S02_RoleService.cs`](code/Solutions/S02_RoleService.cs).

</details>

## 3. 🟢 Правило пароля

**Задача:** запретите пароль, содержащий часть email до `@`.

**Ожидаемый результат:** `Carol!Passw0rd` для `carol@example.com` отклоняется.

<details><summary>Подсказка</summary>

`IPasswordValidator<AppUser>`, зарегистрированный в DI.

</details>

<details><summary>Решение</summary>

```csharp
using Examples;
using Microsoft.AspNetCore.Identity;

namespace Solutions;

public sealed class S03_PasswordValidator : IPasswordValidator<AppUser>
{
    public Task<IdentityResult> ValidateAsync(UserManager<AppUser> manager, AppUser user, string? password)
    {
        var name = user.Email?.Split('@')[0];
        return Task.FromResult(
            !string.IsNullOrEmpty(name) && password?.Contains(name, StringComparison.OrdinalIgnoreCase) == true
                ? IdentityResult.Failed(new IdentityError
                {
                    Code = "PasswordContainsEmail",
                    Description = "The password must not contain your email name.",
                })
                : IdentityResult.Success);
    }
}
```

Файл: [`S03_PasswordValidator.cs`](code/Solutions/S03_PasswordValidator.cs).

</details>
