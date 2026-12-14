---
title: "Контроль доступа: продвинутая теория"
lang: ru
track: application-security
kind: module
doc: advanced
slug: 05-access-control
part: 1
tags: [security, application-security, authorization, idor, mass-assignment]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Контроль доступа: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Модели доступа

| Модель | Решение зависит от | Пример |
|---|---|---|
| RBAC | роли пользователя | `admin` видит отчёты |
| ABAC | атрибутов пользователя, объекта и окружения | сотрудник отдела видит документы отдела |
| ReBAC | связей между объектами | редактор папки редактирует файлы в ней |

Роли отвечают на вопрос «что вообще можно», но почти никогда — «можно ли именно этот объект».

## Отказ по умолчанию

В ASP.NET Core fallback policy действует на конечные точки без своих требований:

```csharp
builder.Services.AddAuthorizationBuilder()
    .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build())
    .AddPolicy("admin", p => p.RequireRole("admin"));
app.MapGet("/admin", () => "admin").RequireAuthorization("admin");
app.MapGet("/forgotten", () => "no attribute here");
```

```text
alice /admin: 403
anonymous /forgotten: 401
```

Забытый атрибут теперь не открывает конечную точку всем. Открытые адреса помечают явно: `AllowAnonymous()`.

## Проверка по ресурсу

Когда решение зависит от объекта, его сначала загружают, а затем спрашивают `IAuthorizationService.AuthorizeAsync(user, order, "policy")`. Правило живёт в обработчике `AuthorizationHandler<TRequirement, TResource>` и тестируется отдельно.

## Массовое присваивание

Если тело запроса привязывается прямо к модели, клиент может задать любое её поле:

```csharp
app.MapPost("/users", (User u) => $"name={u.Name} admin={u.IsAdmin}");
app.MapPost("/users-dto", (NewUser u) => $"name={u.Name}");
app.MapPost("/users-strict", (StrictUser u) => $"name={u.Name}");

class User { public string Name { get; set; } = ""; public bool IsAdmin { get; set; } }
record NewUser(string Name);
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
record StrictUser(string Name);
```

Всем трём прислано `{"name":"eve","isAdmin":true}`:

```text
POST /users: 200 name=eve admin=True
POST /users-dto: 200 name=eve
POST /users-strict: 400
```

Первый вариант сделал пользователя администратором. DTO только с разрешёнными полями — основная защита; отклонение лишних полей помогает замечать атаки и опечатки.

## Лучшие практики

- Запрет по умолчанию и одно место для правил.
- Фильтруй списки в запросе к базе, а не после выборки.
- Отдельные DTO для входа и выхода: лишние поля утекают и в ответах.
- Тест «чужой пользователь получает отказ» для каждой конечной точки с объектом.
- Отказы в доступе пиши в лог и следи за всплесками.

## Частые ошибки

- ❌ Проверять права при чтении, но не при изменении и удалении → ✅ проверять все операции.
- ❌ Защитить страницу, но не API под ней → ✅ проверка там, где данные.
- ❌ Доверять роли в токене после её отзыва → ✅ короткий срок жизни или проверка по базе.

## Связанные материалы

- [Identity в Blazor: роли и claims](../../../blazor/recipes/identity-auth/overview.ru.md)
- [PostgreSQL: безопасность](../../../postgresql/modules/13-security/overview.ru.md)

## Источники

- [ASP.NET Core: Resource-based authorization](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/resourcebased)
- [OWASP: Authorization Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Authorization_Cheat_Sheet.html)
- [OWASP: Mass Assignment Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Mass_Assignment_Cheat_Sheet.html)
