---
title: "Authentication: basics"
lang: en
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

# Authentication: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** HTTP headers and cookies · **Time:** ~1.5 h

## Why you need this

HTTP does not remember who sent a request. An application needs a reliable way to recognise the user in every request.

## Signing in with a cookie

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

`SignInAsync` encrypts and signs the claims and puts them into a cookie. The client can neither read nor change them. Without a cookie a browser request is redirected to the sign-in page, so the first status is `302`. Endpoints that .NET 10+ recognises as API (for example with a JSON body or `TypedResults`) answer `401` without a redirect.

## Claims

A claim is a "type, value" pair: name, identifier, role, email. A `ClaimsPrincipal` can contain several `ClaimsIdentity`. A user is considered signed in if `Identity.IsAuthenticated` is `true`; for that the identity must have an authentication type.

## Beginner mistakes

- ❌ Trusting an `X-User` header from the client → ✅ verifiable evidence.
- ❌ `new ClaimsIdentity(claims)` without a type → the user is not authenticated.
- ❌ Storing passwords yourself in plain text → ✅ [Identity and proper hashing](../../../application-security/overview.en.md).

## Related materials

- [Cryptographic signatures and passwords](../../../cryptography/overview.en.md)

## Sources

- [ASP.NET Core: Authentication overview](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/?view=aspnetcore-11.0)
- [ASP.NET Core: Cookie authentication without Identity](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/cookie?view=aspnetcore-11.0)
