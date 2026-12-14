---
title: "Аутентификация: базовая теория"
lang: ru
track: aspnet-core
kind: module
doc: basics
slug: 09-authentication
part: 2
tags: [aspnet-core, authentication, cookie, jwt, claims]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Аутентификация: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** HTTP-заголовки и cookie · **Время:** ~1,5 ч

## Зачем это нужно

HTTP не помнит, кто прислал запрос. Приложению нужен надёжный способ узнавать пользователя в каждом запросе.

## Вход через cookie

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddAuthentication().AddCookie();
builder.Services.AddAuthorization();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapPost("/login/{name}", async (string name, HttpContext context) =>
{
    // Teaching code: a real application verifies the password first.
    var identity = new ClaimsIdentity([new Claim(ClaimTypes.Name, name)], "Cookies");
    await context.SignInAsync(new ClaimsPrincipal(identity));
});
app.MapGet("/me", (ClaimsPrincipal user) => $"I am {user.Identity!.Name}").RequireAuthorization();

await app.StartAsync();
var handler = new HttpClientHandler { AllowAutoRedirect = false };
var http = new HttpClient(handler) { BaseAddress = new Uri(app.Urls.First()) };

Console.WriteLine((int)(await http.GetAsync("/me")).StatusCode);
var login = await http.PostAsync("/login/ann", null);
var cookie = login.Headers.GetValues("Set-Cookie").First();
Console.WriteLine($"{cookie.Split('=')[0]}; httponly={cookie.Contains("httponly")}");
Console.WriteLine(await http.GetStringAsync("/me"));
await app.StopAsync();
```

```text
302
.AspNetCore.Cookies; httponly=True
I am ann
```

`SignInAsync` шифрует и подписывает claims и кладёт их в cookie. Клиент не может их прочитать или изменить. Без cookie браузерный запрос перенаправляется на страницу входа, поэтому первый код — `302`. Конечные точки, которые .NET 10+ распознаёт как API (например, с JSON-телом или `TypedResults`), отвечают `401` без перенаправления.

## Claims

Claim — пара «тип, значение»: имя, идентификатор, роль, email. `ClaimsPrincipal` может содержать несколько `ClaimsIdentity`. Пользователь считается вошедшим, если `Identity.IsAuthenticated` равен `true` — для этого у identity должен быть указан тип аутентификации.

## Ошибки новичка

- ❌ Доверять заголовку `X-User` от клиента → ✅ проверяемое доказательство.
- ❌ `new ClaimsIdentity(claims)` без типа → пользователь не аутентифицирован.
- ❌ Хранить пароли самому в открытом виде → ✅ [Identity и правильное хеширование](../../../application-security/overview.ru.md).

## Связанные материалы

- [Криптографические подписи и пароли](../../../cryptography/overview.ru.md)

## Источники

- [ASP.NET Core: Authentication overview](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/?view=aspnetcore-11.0)
- [ASP.NET Core: Cookie authentication without Identity](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/cookie?view=aspnetcore-11.0)
