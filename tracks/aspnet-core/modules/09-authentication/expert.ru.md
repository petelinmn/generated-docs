---
title: "Аутентификация: экспертная теория"
lang: ru
track: aspnet-core
kind: module
doc: expert
slug: 09-authentication
part: 2
tags: [aspnet-core, authentication, cookie, jwt, claims]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Аутентификация: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Middleware аутентификации вызывает `AuthenticateAsync` схемы по умолчанию и кладёт результат в `HttpContext.User`. Отказ в доступе позже превращается в `ChallengeAsync` или `ForbidAsync` той же схемы.

```mermaid
flowchart LR
    R[Request] --> A[AuthenticateAsync] --> U[HttpContext.User] --> Z{Authorization}
    Z -->|anonymous| C[Challenge 401 / redirect]
    Z -->|not allowed| F[Forbid 403]
    Z -->|ok| H[Handler]
```

## Справочник

| Операция | Что делает |
|---|---|
| Authenticate | восстанавливает пользователя из запроса |
| Challenge | просит представиться |
| Forbid | сообщает о запрете |
| SignIn / SignOut | выдаёт или отзывает доказательство (cookie) |

В .NET 11: Identity использует `TimeProvider`; `dotnet user-jwts create --file app.cs` работает с однофайловыми приложениями; появился экспериментальный пакет привязки сессии к устройству; OpenID Connect проверяет `auth_time` при заданном `max_age`.

## Подвохи

### Claim sub «пропал»

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
#:package Microsoft.AspNetCore.Authentication.JwtBearer@11.0.1
// Direct reference lifts a vulnerable transitive version (NU1903).
#:package Microsoft.Bcl.Cryptography@11.0.1
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var key = new SymmetricSecurityKey(RandomNumberGenerator.GetBytes(32));
builder.Services.AddAuthentication().AddJwtBearer(o => o.TokenValidationParameters = new TokenValidationParameters
{
    ValidIssuer = "shop-auth",
    ValidAudience = "shop-api",
    IssuerSigningKey = key,
    NameClaimType = "name",
});
builder.Services.AddAuthorization();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/sub", (ClaimsPrincipal user) =>
    $"sub={user.FindFirstValue("sub") ?? "null"} nameid={user.FindFirstValue(ClaimTypes.NameIdentifier) ?? "null"}").RequireAuthorization();

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
{
    Issuer = "shop-auth",
    Audience = "shop-api",
    Claims = new Dictionary<string, object> { ["sub"] = "42" },
    SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256),
});
http.DefaultRequestHeaders.Authorization = new("Bearer", token);
Console.WriteLine(await http.GetStringAsync("/sub"));
await app.StopAsync();
```

```text
sub=null nameid=42
```

По умолчанию короткие имена JWT переименовываются в длинные типы .NET. Отключается `MapInboundClaims = false`.

### Просроченный токен принят

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
#:package Microsoft.AspNetCore.Authentication.JwtBearer@11.0.1
// Direct reference lifts a vulnerable transitive version (NU1903).
#:package Microsoft.Bcl.Cryptography@11.0.1
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var key = new SymmetricSecurityKey(RandomNumberGenerator.GetBytes(32));
builder.Services.AddAuthentication().AddJwtBearer(o => o.TokenValidationParameters = new TokenValidationParameters
{
    ValidIssuer = "shop-auth",
    ValidAudience = "shop-api",
    IssuerSigningKey = key,
    NameClaimType = "name",
});
builder.Services.AddAuthorization();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/", () => "ok").RequireAuthorization();

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
foreach (var minutes in new[] { 1, 10 })
{
    var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
    {
        Issuer = "shop-auth",
        Audience = "shop-api",
        NotBefore = DateTime.UtcNow.AddHours(-1),
        IssuedAt = DateTime.UtcNow.AddHours(-1),
        Expires = DateTime.UtcNow.AddMinutes(-minutes),
        SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256),
    });
    http.DefaultRequestHeaders.Authorization = new("Bearer", token);
    Console.WriteLine($"expired {minutes} min ago -> {(int)(await http.GetAsync("/")).StatusCode}");
}
await app.StopAsync();
```

```text
expired 1 min ago -> 200
expired 10 min ago -> 401
```

`ClockSkew` по умолчанию равен 5 минутам — это допуск на расхождение часов.

## Компромиссы и альтернативы

- Cookie легко отозвать вместе с серверной сессией, самодостаточный JWT действует до истечения срока.
- Reference-токены требуют запроса к провайдеру на каждый вызов, зато отзываются сразу.
- ASP.NET Core Identity даёт учётные записи и MFA, внешний провайдер снимает ещё и хранение паролей.

## Вопросы с собеседований

**1. Аутентификация и авторизация?**

<details><summary>Ответ</summary>

Кто ты и что тебе можно.

</details>

**2. `401` и `403`?**

<details><summary>Ответ</summary>

Не опознан и опознан без прав.

</details>

**3. Что такое claim?**

<details><summary>Ответ</summary>

Утверждение о субъекте: тип и значение.

</details>

**4. Зашифрован ли JWT?**

<details><summary>Ответ</summary>

Обычный (JWS) только подписан.

</details>

**5. Что проверяет API в токене?**

<details><summary>Ответ</summary>

Подпись, издателя, получателя, срок.

</details>

**6. Как отозвать JWT?**

<details><summary>Ответ</summary>

Короткий срок, список отзыва или смена ключа; сам по себе он не отзывается.

</details>

**7. Что такое `ClockSkew`?**

<details><summary>Ответ</summary>

Допуск по времени, по умолчанию 5 минут.

</details>

**8. Зачем `HttpOnly`?**

<details><summary>Ответ</summary>

Скрипты не прочитают cookie.

</details>

**9. Нужна ли защита от CSRF при bearer-токене в заголовке?**

<details><summary>Ответ</summary>

Браузер не добавляет такой заголовок сам, поэтому классический CSRF не работает; с cookie защита нужна.

</details>

**10. Почему `FindFirstValue("sub")` вернул `null`?**

<details><summary>Ответ</summary>

Имена claims переименованы при приёме.

</details>

## Шпаргалка

| Задача | Решение |
|---|---|
| веб с интерфейсом | `AddCookie` |
| API | `AddJwtBearer` |
| своя схема | `AuthenticationHandler<T>` |
| вход и выход | `SignInAsync`, `SignOutAsync` |

## Связанные материалы

- [Безопасность API](../../../application-security/modules/11-api-security/overview.ru.md)

## Источники

- [ASP.NET Core: Policy schemes](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/policyschemes?view=aspnetcore-11.0)
- [RFC 8725: JWT Best Current Practices](https://www.rfc-editor.org/rfc/rfc8725)
