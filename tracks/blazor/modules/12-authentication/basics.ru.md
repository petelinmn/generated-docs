---
title: "Blazor: аутентификация — базовая теория"
lang: ru
track: blazor
kind: module
doc: basics
slug: 12-authentication
part: 2
tags: [blazor, authentication, authorization, claims, cookie-auth]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: аутентификация — базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

**Пререквизиты:** [06 · Маршрутизация](../06-routing-and-navigation/basics.ru.md) · **Время:** ~1,5 ч

## Зачем это нужно

Аутентификация отвечает на вопрос «кто это», авторизация — «что ему можно».

## `AuthorizeView`

**Код:** [`Ex01_Greeting.razor`](code/Examples/Ex01_Greeting.razor)

```razor
<AuthorizeView>
    <Authorized><p>Hello, @context.User.Identity?.Name</p></Authorized>
    <NotAuthorized><p>Please sign in</p></NotAuthorized>
</AuthorizeView>

<AuthorizeView Roles="admin">
    <button>delete everything</button>
</AuthorizeView>
```

| Пользователь | Что видно |
|---|---|
| анонимный | `Please sign in` |
| вошедший | `Hello, ann` |
| с ролью `admin` | приветствие и кнопка |

Внутри `Authorized` переменная `context` — это `AuthenticationState`.

## Пользователь в коде

**Код:** [`Ex02_Profile.razor`](code/Examples/Ex02_Profile.razor)

```razor
<p id="user">@name</p>

@code {
    [CascadingParameter] private Task<AuthenticationState>? State { get; set; }

    private string name = "";

    // Not OnInitializedAsync: after sign-in or sign-out a new task arrives as a parameter.
    protected override async Task OnParametersSetAsync()
    {
        var user = (await State!).User;
        name = user.Identity?.IsAuthenticated == true ? user.Identity.Name! : "anonymous";
    }
}
```

Состояние приходит каскадным параметром `Task<AuthenticationState>`, если зарегистрировано `AddCascadingAuthenticationState()`.

## Защищённые страницы

**Код:** [`Ex03_Orders.razor`](code/Examples/Ex03_Orders.razor), [`Ex03_Admin.razor`](code/Examples/Ex03_Admin.razor)

```razor
@page "/orders"
@attribute [Authorize]

<h1>Orders</h1>
<Ex02_Profile />
```

```razor
@page "/admin"
@attribute [Authorize(Roles = "admin")]

<h1>Admin</h1>
```

## Ошибки новичка

- ❌ Читать пользователя в `OnInitializedAsync` и ждать обновления после входа → ✅ `OnParametersSetAsync`: приходит новая задача.
- ❌ Считать `User.Identity.Name` заполненным всегда → ✅ проверяйте `IsAuthenticated`.
- ❌ Защищать только пункт меню → ✅ страницу и действие тоже.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [JWT-аутентификация](../../../csharp/recipes/jwt-auth/overview.ru.md)

## Источники

- [Authentication and authorization](https://learn.microsoft.com/aspnet/core/blazor/security/?view=aspnetcore-11.0)
