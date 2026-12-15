---
title: "Реализация в .NET: экспертная теория"
lang: ru
track: identity
kind: module
doc: expert
slug: 11-implementation-in-dotnet
part: 3
tags: [aspnet-core, jwt-bearer, authorization-policy, aspnet-core-identity, password-hasher, openid-connect-client, claims]
versions: ".NET 11, ASP.NET Core 11, Microsoft.AspNetCore.Authentication.JwtBearer 11.x"
status: draft
updated: 2026-12-15
---

# Реализация в .NET: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

**Конвейер.** `UseAuthentication` создаёт `ClaimsPrincipal` из запроса (обработчик схемы читает заголовок `Authorization`, проверяет токен); `UseAuthorization` применяет требования эндпойнта. Порядок обязателен: аутентификация раньше авторизации. Нет аутентификации → вызов отвергается как `401` (challenge); аутентифицирован, но не прошёл политику → `403` (forbid). Проверено запуском.

**Сопоставление утверждений.** По умолчанию обработчик JWT переименовывает входящие утверждения в типы .NET (`sub` → длинный URI). `MapInboundClaims = false` оставляет имена из токена; тогда укажите `NameClaimType`/`RoleClaimType`, иначе `Identity.Name` и `RequireRole` не найдут значения. Проверено: с `NameClaimType = "sub"` `/me` ответил `hello ada`.

**Политики.** Требование + обработчик; в готовом виде — `RequireAuthenticatedUser`, `RequireClaim`, `RequireRole`. Эндпойнт без атрибута доступен всем (проверено: `/public`).

**ASP.NET Core Identity.** Хранит пользователей, пароли и роли в хранилище; `PasswordHasher` формата V3 — PBKDF2 (HMAC-SHA512) с солью и числом итераций в самом хэше. Проверено: маркер формата `1`, `100000` итераций, 61 байт (заголовок 13 + соль 16 + ключ 32). Неверный пароль → `Failed`.

**Клиент OpenID Connect.** Обработчик создаёт `state`/`nonce`, использует PKCE, проверяет ID-токен и создаёт cookie-сессию приложения ([OpenID Connect](../07-openid-connect/expert.ru.md)).

> ⚠️ Проверить: фрагмент клиента OpenID Connect не запускался (нужен работающий провайдер; в этой среде нет Docker). Имена параметров сверьте с документацией ASP.NET Core.

## Справочник

| Задача | Средство |
|---|---|
| проверка JWT | `AddJwtBearer` + `TokenValidationParameters` |
| вход пользователя через провайдера | `AddOpenIdConnect` + `AddCookie` |
| требование к эндпойнту | `RequireAuthorization("Policy")` |
| роль / утверждение | `RequireRole`, `RequireClaim` |
| пароли | `PasswordHasher<TUser>` / ASP.NET Core Identity |
| имена утверждений | `MapInboundClaims = false`, `NameClaimType`, `RoleClaimType` |

## Подвохи

### Подвох 1. Порядок middleware

`UseAuthorization` перед `UseAuthentication` не увидит пользователя; все запросы с требованиями получат отказ.

### Подвох 2. Переименованные утверждения

Без `MapInboundClaims = false` `sub`/`role` превращаются в длинные URI, и `RequireRole("admin")` не срабатывает без настройки.

### Подвох 3. 401 против 403

Нет или неверный токен → 401; токен верный, прав нет → 403 (проверено: `/orders, no scope 403`).

### Подвох 4. `ValidAudience` забыт

Без проверки получателя токен для другого сервиса принимается; проверено: `wrong audience 401`.

### Подвох 5. Эндпойнт без политики

Если не указать `RequireAuthorization`, эндпойнт открыт; задайте политику по умолчанию (`FallbackPolicy`) для закрытого по умолчанию API.

### Подвох 6. Секрет клиента в коде

Секреты — из конфигурации и хранилища секретов, не из репозитория.

## Чек-лист code review

- [ ] Аутентификация подключена раньше авторизации; схема и политики заданы явно.
- [ ] Проверяются издатель, получатель, срок, алгоритм (белый список); `ClockSkew` задан.
- [ ] Имена утверждений согласованы (`NameClaimType`, `RoleClaimType`).
- [ ] По умолчанию доступ закрыт (`FallbackPolicy`), открытые эндпойнты помечены явно.
- [ ] Проверка принадлежности объекта — в коде/запросе, не только роли.
- [ ] Секреты из конфигурации; для cookie `Secure`, `HttpOnly`, `SameSite`.
- [ ] Пароли — `PasswordHasher`/Identity, а не собственные хэши.

## Вопросы с собеседований

**1. В каком порядке подключают аутентификацию и авторизацию?**

<details><summary>Ответ</summary>

`UseAuthentication`, затем `UseAuthorization`.

</details>

**2. Когда 401, а когда 403?**

<details><summary>Ответ</summary>

401 — не аутентифицирован или токен неверен; 403 — аутентифицирован, но прав нет.

</details>

**3. (Подвох) (Подвох) Почему `RequireRole("admin")` не срабатывает при валидном токене с `role: admin`?**

<details><summary>Ответ</summary>

Из-за переименования утверждений или неверного `RoleClaimType`; задайте `MapInboundClaims = false` и `RoleClaimType = "role"`.

</details>

**4. Как закрыть API по умолчанию?**

<details><summary>Ответ</summary>

`FallbackPolicy` с `RequireAuthenticatedUser`, открытые эндпойнты — `AllowAnonymous`.

</details>

**5. Чем политика лучше проверки роли в коде?**

<details><summary>Ответ</summary>

Требования описаны в одном месте, переиспользуются, тестируются; можно добавлять обработчики с логикой.

</details>

**6. Как ASP.NET Core Identity хранит пароль?**

<details><summary>Ответ</summary>

Хэш PBKDF2 (HMAC-SHA512) с солью и числом итераций в формате V3; проверено: 100000 итераций.

</details>

**7. (Подвох) (Подвох) Что даёт `ClockSkew` по умолчанию?**

<details><summary>Ответ</summary>

Пять минут допуска к сроку токена; задайте явно.

</details>

**8. Как приложение входит через OIDC-провайдера?**

<details><summary>Ответ</summary>

Обработчик OIDC + cookie-сессия: код + PKCE, проверка ID-токена, создание cookie.

</details>

**9. Где хранить секрет клиента?**

<details><summary>Ответ</summary>

В конфигурации/хранилище секретов, не в коде.

</details>

**10. (Подвох) (Подвох) Достаточно ли `[Authorize(Roles="editor")]` для изменения документа?**

<details><summary>Ответ</summary>

Нет: нужна проверка принадлежности объекта (IDOR).

</details>

## Шпаргалка

```text
AddAuthentication → AddJwtBearer(TokenValidationParameters)
UseAuthentication → UseAuthorization
401: нет/неверный токен   403: нет прав
MapInboundClaims=false + NameClaimType/RoleClaimType
FallbackPolicy: закрыто по умолчанию
```

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [ASP.NET Core · аутентификация](../../../aspnet-core/modules/09-authentication/expert.ru.md), [авторизация](../../../aspnet-core/modules/10-authorization/expert.ru.md)

## Источники

- [ASP.NET Core: JWT bearer authentication](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/)
- [ASP.NET Core: Policy-based authorization](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/policies)
- [ASP.NET Core: Introduction to Identity](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity)
- [PasswordHasher source (aspnetcore)](https://github.com/dotnet/aspnetcore/blob/main/src/Identity/Extensions.Core/src/PasswordHasher.cs)
