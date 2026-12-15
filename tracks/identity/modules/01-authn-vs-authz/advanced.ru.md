---
title: "Аутентификация и авторизация: продвинутая теория"
lang: ru
track: identity
kind: module
doc: advanced
slug: 01-authn-vs-authz
part: 1
tags: [authentication, authorization, identity, factors, session, token, http-401-403]
versions: ".NET 11, Python 3.14, NIST SP 800-63B-4"
status: draft
updated: 2026-12-15
---

# Аутентификация и авторизация: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Принципал и утверждения

После аутентификации приложение работает не с паролем, а с принципалом: набором утверждений (claims) о субъекте — имя, роль, идентификатор. В .NET это `ClaimsPrincipal`. У анонимного вызывающего принципал тоже есть, но `Identity.IsAuthenticated` ложно. Проверено запуском (ASP.NET Core 11, `TestServer`, учебная схема с заголовком `X-User`):

```csharp
app.MapGet("/public", (ClaimsPrincipal u) => $"authenticated={u.Identity?.IsAuthenticated}");
app.MapGet("/me", (ClaimsPrincipal u) => $"hello {u.Identity?.Name}").RequireAuthorization();
app.MapGet("/admin", () => "secret").RequireAuthorization(p => p.RequireRole("admin"));
```

```text
/public  без заголовка   -> 200 authenticated=False
/public  ada:user        -> 200 authenticated=True
/me      без заголовка   -> 401
/me      ada:user        -> 200 hello ada
/admin   без заголовка   -> 401
/admin   ada:user        -> 403
/admin   root:admin      -> 200 secret
```

Видно разделение ролей: обработчик аутентификации либо установил личность, либо нет (тогда `401`); политика авторизации проверила роль (тогда `403`). Весь код примера — одна программа с `AuthenticationHandler`, который читает заголовок и создаёт `ClaimsIdentity`.

## Уровни гарантий аутентификации

Руководство NIST SP 800-63B-4 вводит три уровня уверенности (authenticator assurance level, AAL):

| Уровень | Смысл (по документу) | Повторная аутентификация |
|---|---|---|
| AAL1 | базовая уверенность, что вызывающий владеет аутентификатором; один фактор допустим | 30 дней всего |
| AAL2 | высокая уверенность, два разных фактора; сервис обязан предложить хотя бы один устойчивый к фишингу вариант | 24 часа всего, 1 час бездействия |
| AAL3 | очень высокая уверенность, устойчивый к фишингу аутентификатор с неизвлекаемым ключом, два фактора | 12 часов всего, 15 минут бездействия |

Чем ценнее ресурс (платёжная операция, административный доступ), тем выше нужен уровень — и тем чаще просят подтверждение заново.

## Где проверять права

Права проверяют на сервере, у ресурса, при каждом обращении: скрытая кнопка не защищает конечную точку. Проверяют не только «роль достаточна», но и «этот объект принадлежит этому субъекту» — иначе получается уязвимость доступа к чужим объектам по идентификатору ([контроль доступа](../../../application-security/modules/05-access-control/basics.ru.md)). Модели прав (роли, атрибуты, отношения) — в [модуле 05](../05-authorization-models/overview.ru.md).

## 404 вместо 403

Если сам факт существования ресурса секретен (чужой профиль, закрытый репозиторий), вместо `403` отвечают `404`: так не раскрывают, что объект есть. Это решение политики, а не правило протокола.

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).
- [ASP.NET Core · аутентификация](../../../aspnet-core/modules/09-authentication/overview.ru.md).

## Источники

- [NIST SP 800-63B-4, разделы 2–3](https://pages.nist.gov/800-63-4/sp800-63b.html)
- [ASP.NET Core: Overview of authentication](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/)
