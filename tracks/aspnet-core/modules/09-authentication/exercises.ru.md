---
title: "Упражнения: аутентификации"
lang: ru
track: aspnet-core
kind: module
doc: exercises
slug: 09-authentication
part: 2
tags: [aspnet-core, authentication, cookie, jwt, claims]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Упражнения: аутентификации

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Выход

**Задача:** добавь `/logout` и покажи, что после него `/me` снова недоступен.

**Ожидаемый результат:**

```text
200
401
```

<details><summary>Подсказка</summary>

`SignOutAsync`. Здесь `401` удобнее перенаправления: переопредели `OnRedirectToLogin`.

</details>

<details><summary>Решение</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddAuthentication().AddCookie(o => o.Events.OnRedirectToLogin = c => { c.Response.StatusCode = 401; return Task.CompletedTask; });
builder.Services.AddAuthorization();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapPost("/login", (HttpContext c) => c.SignInAsync(new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.Name, "ann")], "Cookies"))));
app.MapPost("/logout", (HttpContext c) => c.SignOutAsync());
app.MapGet("/me", (ClaimsPrincipal u) => u.Identity!.Name).RequireAuthorization();

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
await http.PostAsync("/login", null);
Console.WriteLine((int)(await http.GetAsync("/me")).StatusCode);
await http.PostAsync("/logout", null);
Console.WriteLine((int)(await http.GetAsync("/me")).StatusCode);
await app.StopAsync();
```

Выход удаляет cookie в браузере. Копия, сохранённая заранее, действует до истечения срока, если нет серверной проверки сессии.

</details>

## 2. 🟡 Постоянное по времени сравнение

**Задача:** проверь API-ключ по SHA-256 хешу без утечки по времени.

**Ожидаемый результат:**

```text
True
False
```

<details><summary>Подсказка</summary>

`CryptographicOperations.FixedTimeEquals`.

</details>

<details><summary>Решение</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using System.Security.Cryptography;
using System.Text;

var stored = SHA256.HashData(Encoding.UTF8.GetBytes("demo-key"));
bool Check(string key) => CryptographicOperations.FixedTimeEquals(stored, SHA256.HashData(Encoding.UTF8.GetBytes(key)));

Console.WriteLine(Check("demo-key"));
Console.WriteLine(Check("demo-kez"));
```

Быстрый хеш годится только для длинных случайных ключей. Пароли хешируют медленными алгоритмами.

</details>

## 3. 🟡 Свой challenge

**Задача:** пусть обработчик API-ключа добавляет к `401` заголовок `WWW-Authenticate: ApiKey`.

**Ожидаемый результат:**

```text
401 ApiKey
```

<details><summary>Подсказка</summary>

Переопредели `HandleChallengeAsync`.

</details>

<details><summary>Решение</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddAuthentication("ApiKey").AddScheme<AuthenticationSchemeOptions, Challenger>("ApiKey", null);
builder.Services.AddAuthorization();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/", () => "ok").RequireAuthorization();

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
var r = await http.GetAsync("/");
Console.WriteLine($"{(int)r.StatusCode} {r.Headers.WwwAuthenticate}");
await app.StopAsync();

class Challenger(Microsoft.Extensions.Options.IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, System.Text.Encodings.Web.UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync() => Task.FromResult(AuthenticateResult.NoResult());

    protected override Task HandleChallengeAsync(AuthenticationProperties properties)
    {
        Response.StatusCode = 401;
        Response.Headers.WWWAuthenticate = "ApiKey";
        return Task.CompletedTask;
    }
}
```

</details>
