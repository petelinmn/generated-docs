---
title: "Blazor: аутентификация — экспертная теория"
lang: ru
track: blazor
kind: module
doc: expert
slug: 12-authentication
part: 2
tags: [blazor, authentication, authorization, claims, cookie-auth]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: аутентификация — экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

## Под капотом

`AuthenticationStateProvider` — источник `ClaimsPrincipal`. `CascadingAuthenticationState` передаёт задачу вниз и обновляет её по событию; `AuthorizeView` вызывает `IAuthorizationService` с ролями или политикой.

| Режим | Откуда пользователь |
|---|---|
| Static SSR | `HttpContext.User` |
| Interactive Server | зафиксирован при создании circuit-а; поставщик шаблона периодически перепроверяет |
| WebAssembly | состояние сериализуется с сервера (`AddAuthenticationStateSerialization` и `AddAuthenticationStateDeserialization`) |

## Решение по объекту

**Код:** [`Documents.cs`](code/Examples/Documents.cs), [`Ex04_Document.razor`](code/Examples/Ex04_Document.razor)

```csharp
using Microsoft.AspNetCore.Authorization;

namespace Examples;

public sealed record Document(string Title, string Owner);

public sealed class OwnerRequirement : IAuthorizationRequirement;

public sealed class OwnerHandler : AuthorizationHandler<OwnerRequirement, Document>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context, OwnerRequirement requirement, Document resource)
    {
        if (context.User.Identity?.Name == resource.Owner)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
```

```razor
@inject IAuthorizationService Authorization

<AuthorizeView Policy="Owner" Resource="Item">
    <Authorized><button @onclick="() => DeleteAsync(context)">delete</button></Authorized>
    <NotAuthorized><span>read only</span></NotAuthorized>
</AuthorizeView>
<p id="status">@status</p>

@code {
    [Parameter, EditorRequired] public Document Item { get; set; } = default!;

    private string status = "";

    private async Task DeleteAsync(AuthenticationState state)
    {
        // Hiding the button is not protection: the rights may have changed since the render.
        var result = await Authorization.AuthorizeAsync(state.User, Item, "Owner");
        status = result.Succeeded ? "deleted" : "forbidden";
    }
}
```

Политика регистрируется так:

```csharp
builder.Services.AddAuthorizationCore(o =>
    o.AddPolicy("Owner", p => p.AddRequirements(new OwnerRequirement())));
builder.Services.AddSingleton<IAuthorizationHandler, OwnerHandler>();
```

## Справочник

| Средство | Назначение |
|---|---|
| `AuthorizeView` (`Roles`, `Policy`, `Resource`, `Context`) | разметка по правам |
| `[Authorize]` | защита страницы |
| `AuthorizeRouteView` | проверка при маршрутизации |
| `AddCascadingAuthenticationState` | каскад состояния |
| `AuthenticationStateProvider` | источник пользователя |
| `IAuthorizationService` | проверка в коде |
| `IAuthorizationHandler`, `IAuthorizationRequirement` | свои правила |

## Подвохи

### Подвох: WebAssembly можно изменить

Всё, что проверяется в браузере, пользователь может обойти. API обязан проверять права сам.

### Подвох: отозванные права живут в circuit

Роль сняли в базе, а открытая вкладка всё ещё считает пользователя администратором. Нужна перепроверка (revalidating provider) и проверка при действии. В .NET 11 circuit может получать обновлённого пользователя без переподключения.

### Подвох: `[Authorize]` на компоненте, который не страница

Атрибут действует для маршрутизируемых компонентов. Вложенный компонент защищают `AuthorizeView` и проверки в коде.

### Подвох: роли и тип claim

Роль читается из claim того типа, который указан в `ClaimsIdentity`. Внешний поставщик может присылать `role` или `groups` — проверьте настройки сопоставления.

## Компромиссы и альтернативы

- **Cookie или токены.** Для Blazor Web App на одном домене cookie проще и безопаснее; токены нужны для сторонних API.
- **BFF.** Токены остаются на сервере, браузер держит только cookie.

## Вопросы с собеседований

**1. Чем аутентификация отличается от авторизации?**

<details><summary>Ответ</summary>

Установление личности против проверки прав.

</details>

**2. Почему нельзя войти из интерактивного компонента?**

<details><summary>Ответ</summary>

Cookie ставится только в HTTP-ответе.

</details>

**3. Как получить пользователя в компоненте?**

<details><summary>Ответ</summary>

Каскадный `Task<AuthenticationState>`.

</details>

**4. Защищает ли `AuthorizeView`?**

<details><summary>Ответ</summary>

Только скрывает разметку.

</details>

**5. Как выразить «только владелец»?**

<details><summary>Ответ</summary>

Политика с обработчиком, получающим ресурс.

</details>

**6. Что делает `AuthorizeRouteView`?**

<details><summary>Ответ</summary>

Проверяет `[Authorize]` при маршрутизации.

</details>

**7. Как WebAssembly узнаёт пользователя?**

<details><summary>Ответ</summary>

Из сериализованного с сервера состояния.

</details>

**8. Что будет после снятия роли?**

<details><summary>Ответ</summary>

Открытый circuit узнает только после перепроверки.

</details>

**9. Зачем `authenticationType`?**

<details><summary>Ответ</summary>

Без него `IsAuthenticated` равен `false`.

</details>

**10. Где проверять права в WebAssembly-приложении?**

<details><summary>Ответ</summary>

На API.

</details>

## Связанные материалы

- Дальше: [13 · Ошибки и логирование](../13-error-handling-and-logging/expert.ru.md)
- [JWT-аутентификация](../../../csharp/recipes/jwt-auth/overview.ru.md)

## Источники

- [Security](https://learn.microsoft.com/aspnet/core/blazor/security/?view=aspnetcore-11.0)
- [Resource-based authorization](https://learn.microsoft.com/aspnet/core/security/authorization/resourcebased?view=aspnetcore-11.0)
