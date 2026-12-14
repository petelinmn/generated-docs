---
title: "API security: advanced"
lang: en
track: application-security
kind: module
doc: advanced
slug: 11-api-security
part: 3
tags: [security, application-security, api-security, rate-limiting, owasp]
versions: ".NET 11, OWASP API Security Top 10 2023"
status: draft
updated: 2026-12-14
---

# API security: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Limits

```csharp
builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = 429;
    o.AddPolicy("per-user", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Request.Headers["X-User"].ToString(),
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 3, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 }));
});
app.UseRateLimiter();
app.MapGet("/items", (int? size) => $"size={Math.Clamp(size ?? 20, 1, 100)}").RequireRateLimiting("per-user");
```

Five requests in a row:

```text
alice /items?size=1000000: 200 size=100
alice /items?size=-5: 200 size=1
alice /items: 200 size=20
alice /items: 429
bob /items: 200 size=20
```

The `X-User` header is here only for the demonstration: a client sends anything and gets around the limit. In a real app the key comes from the verified identity, and for anonymous users from the address, taking the proxy into account.

Besides the rate, limit the body size, the length of lists and strings, nesting depth, execution time, the number of concurrent requests and spending on paid external services.

## Administrator functions

Do not rely on nobody knowing the address `/admin/users`. Function permissions are checked like object ones and deny by default.

## Third-party APIs

A partner's answer is external input too: check the schema and size, set a timeout, do not follow redirects blindly and encode values before output.

## Inventory

A list of endpoints, versions and hosts, each with an owner. An old `/v1` without the new checks and a test stand with real data are common entry points. An OpenAPI specification is handy as an inventory, but decide who can see it in production.

## Best practices

- One gateway for sign-in, limits and logs, but object permissions in the service.
- Paging everywhere there are lists.
- `Cache-Control: no-store` for personal data.
- The same answer for "no such user" and "wrong password".

## Common mistakes

- ❌ A limit by IP only: shared addresses punish many, and a botnet gets around it.
- ❌ A limit counter in memory with several instances → ✅ a shared or divided limit.
- ❌ Trusting `X-Forwarded-For` from anyone → ✅ only from your own proxy.

## Related materials

- [Distributed rate limiter](../../../system-design/recipes/distributed-rate-limiter/overview.en.md)

## Sources

- [ASP.NET Core: Rate limiting middleware](https://learn.microsoft.com/en-us/aspnet/core/performance/rate-limit)
- [OWASP API4:2023](https://api-security.owasp.org/editions/2023/en/0xa4-unrestricted-resource-consumption)
