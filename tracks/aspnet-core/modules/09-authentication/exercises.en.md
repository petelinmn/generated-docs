---
title: "Exercises: Authentication"
lang: en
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

# Exercises: Authentication

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own before opening the hints. The solutions are under spoilers.

## 1. 🟢 Signing out

**Task:** add `/logout` and show that after it `/me` is unavailable again.

**Expected result:**

```text
200
401
```

<details><summary>Hint</summary>

`SignOutAsync`. Here `401` is more convenient than a redirect: override `OnRedirectToLogin`.

</details>

<details><summary>Solution</summary>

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

Signing out deletes the cookie in the browser. A copy saved beforehand is valid until it expires if there is no server-side session check.

</details>

## 2. 🟡 A constant-time comparison

**Task:** check an API key against its SHA-256 hash without a timing leak.

**Expected result:**

```text
True
False
```

<details><summary>Hint</summary>

`CryptographicOperations.FixedTimeEquals`.

</details>

<details><summary>Solution</summary>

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

A fast hash is suitable only for long random keys. Passwords are hashed with slow algorithms.

</details>

## 3. 🟡 Your own challenge

**Task:** make the API key handler add the header `WWW-Authenticate: ApiKey` to the `401`.

**Expected result:**

```text
401 ApiKey
```

<details><summary>Hint</summary>

Override `HandleChallengeAsync`.

</details>

<details><summary>Solution</summary>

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
