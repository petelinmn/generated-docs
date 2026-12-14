---
title: "Exercises: sign-in with Identity"
lang: en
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

# Exercises: sign-in with Identity

🌐 [Русский](exercises.ru.md) · **English**

> The solution code is in [code/solutions/](code/Solutions/).

## 1. 🟡 A plan policy

**Task:** make a `PaidPlan` policy: a signed-in user with a `plan` claim of at least 2.

**Expected result:** `plan=1` and a non-numeric value are refused, `plan=2` is allowed.

<details><summary>Hint</summary>

`IAuthorizationRequirement` and `AuthorizationHandler<T>`.

</details>

<details><summary>Solution</summary>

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

File: [`S01_PlanPolicy.cs`](code/Solutions/S01_PlanPolicy.cs).

</details>

## 2. 🟡 Revoking a role

**Task:** remove a role so that old sessions stop working.

**Expected result:** the role is gone, the stamp changed; a repeated revocation returns `false`.

<details><summary>Hint</summary>

`UpdateSecurityStampAsync`.

</details>

<details><summary>Solution</summary>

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

File: [`S02_RoleService.cs`](code/Solutions/S02_RoleService.cs).

</details>

## 3. 🟢 A password rule

**Task:** forbid a password that contains the part of the email before `@`.

**Expected result:** `Carol!Passw0rd` for `carol@example.com` is rejected.

<details><summary>Hint</summary>

`IPasswordValidator<AppUser>` registered in DI.

</details>

<details><summary>Solution</summary>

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

File: [`S03_PasswordValidator.cs`](code/Solutions/S03_PasswordValidator.cs).

</details>
