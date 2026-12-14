---
title: "Контроль доступа: базовая теория"
lang: ru
track: application-security
kind: module
doc: basics
slug: 05-access-control
part: 1
tags: [security, application-security, authorization, idor, mass-assignment]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Контроль доступа: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** HTTP, веб-приложение с входом · **Время:** ~1,5 ч

## Зачем это нужно

Пользователь открывает `/orders/1` и видит свой заказ. Он меняет адрес на `/orders/2`. Что увидит? Если чужой заказ — это IDOR (insecure direct object reference), прямая ссылка на объект без проверки прав.

## Аутентификация и авторизация

| | Вопрос | Отказ |
|---|---|---|
| аутентификация | кто это? | `401 Unauthorized` |
| авторизация | можно ли ему? | `403 Forbidden` или `404 Not Found` |

`404` вместо `403` не раскрывает, существует ли чужой объект.

## Проверка объекта

```csharp
app.MapGet("/unsafe/{id}", (int id) => orders.TryGetValue(id, out var o) ? Results.Ok(o) : Results.NotFound());
app.MapGet("/orders/{id}", (int id, ClaimsPrincipal user) =>
    orders.TryGetValue(id, out var o) && o.Owner == user.Identity!.Name ? Results.Ok(o) : Results.NotFound());
```

Алиса запрашивает заказ Боба по обоим адресам, затем свой:

```text
alice /unsafe/2: 200 {"id":2,"owner":"bob","total":99}
alice /orders/2: 404
alice /orders/1: 200 {"id":1,"owner":"alice","total":10}
```

Оба обработчика требуют входа. Отличает их только сравнение владельца.

В базе данных владельца удобнее включать в сам запрос:

```sql
SELECT total FROM orders WHERE id = @id AND owner_id = @userId;
```

## Откуда берётся личность

Имя пользователя, его роль и арендатора бери из проверенной сессии или токена, а не из параметров запроса, скрытых полей или заголовков, которые клиент может прислать сам.

## Ошибки новичка

- ❌ Прятать кнопку «Удалить» и не проверять на сервере → ✅ проверка на сервере.
- ❌ `GET /orders?userId=5` с доверием к `userId` → ✅ брать пользователя из сессии.
- ❌ Считать GUID в адресе защитой → ✅ проверять права: адреса утекают через логи и ссылки.

## Связанные материалы

- [JWT в ASP.NET Core](../../../csharp/recipes/jwt-auth/overview.ru.md)
- [Аутентификация в Blazor](../../../blazor/modules/12-authentication/overview.ru.md)

## Источники

- [OWASP: A01 Broken Access Control](https://owasp.org/Top10/2025/A01_2025-Broken_Access_Control/)
- [OWASP: IDOR Prevention Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Insecure_Direct_Object_Reference_Prevention_Cheat_Sheet.html)
