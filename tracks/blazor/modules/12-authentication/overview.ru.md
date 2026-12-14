---
title: "Blazor: аутентификация и авторизация"
lang: ru
track: blazor
kind: module
doc: overview
slug: 12-authentication
part: 2
levels: [1, 2, 3, 4, 5]
tags: [blazor, authentication, authorization, claims, cookie-auth]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: аутентификация и авторизация

🌐 **Русский** · [English](overview.en.md)

## Коротко

Blazor использует ту же модель пользователя, что и ASP.NET Core: `ClaimsPrincipal`, роли и политики. Компоненты получают состояние аутентификации каскадным значением и показывают разное разным пользователям.

## Ключевые идеи

- `AuthorizeView` — разметка по правам.
- `[Authorize]` на странице и `AuthorizeRouteView` в маршрутизаторе.
- `AddCascadingAuthenticationState()` даёт `Task<AuthenticationState>`.
- Вход и выход по cookie выполняются HTTP-запросом, а не из интерактивного компонента.
- Скрытая кнопка — не защита: права проверяют там, где выполняется действие.

## Минимальный пример

```razor
<AuthorizeView>
    <Authorized>Hello, @context.User.Identity?.Name</Authorized>
    <NotAuthorized>Please sign in</NotAuthorized>
</AuthorizeView>
```

## Когда применять, а когда нет

- ✅ ASP.NET Core Identity или внешний поставщик (OpenID Connect).
- ✅ Политики для правил сложнее «есть роль».
- ❌ Своё хранение паролей без необходимости.
- ❌ Доверять проверкам в WebAssembly.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `AuthorizeView`, `[Authorize]`, роли |
| [2. Продвинутая теория](advanced.ru.md) | маршрутизатор, cookie, свой поставщик состояния |
| [3. Экспертная теория](expert.ru.md) | политики на ресурсах, режимы, подвохи |
| [4. Квиз](quiz.ru.md) и [упражнения](exercises.ru.md) | 10 вопросов и 3 задачи |
| [5. Запускаемые примеры](code/Examples/) | компоненты, сервер и [решения](code/Solutions/) |
| 6. Тесты | `/learn blazor 12 level 6` |

## Связанные материалы

- Пререквизиты: [06 · Маршрутизация](../06-routing-and-navigation/overview.ru.md), [09 · DI и состояние](../09-dependency-injection-and-state/overview.ru.md)
- Дальше: [13 · Ошибки и логирование](../13-error-handling-and-logging/overview.ru.md)
- [JWT-аутентификация в ASP.NET Core](../../../csharp/recipes/jwt-auth/overview.ru.md)
- [Хранение паролей](../../../cryptography/modules/04-password-storage/overview.ru.md)
- [18 · Безопасность в Blazor](../18-security/overview.ru.md)
- [Рецепт: вход с ASP.NET Core Identity](../../recipes/identity-auth/overview.ru.md)
