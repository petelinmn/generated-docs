---
title: "Kestrel and protocols"
lang: en
track: aspnet-core
kind: module
doc: overview
slug: 16-kestrel-and-protocols
part: 3
levels: [1, 2, 3, 4]
tags: [aspnet-core, kestrel, http2, http3, reverse-proxy]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Kestrel and protocols

🌐 [Русский](overview.ru.md) · **English**

## In short

Kestrel is the built-in web server of ASP.NET Core. It accepts connections, parses HTTP and passes the request to the pipeline. It works on its own or behind a reverse proxy.

## Key ideas

- Addresses are set by configuration, environment variables or code.
- HTTP/1.1, HTTP/2 and HTTP/3 are supported.
- The server has limits on the body, headers and time.
- Behind a proxy you need to set up forwarded headers.
- Those headers may be trusted only from a known proxy.

## Minimal example

```csharp
builder.WebHost.ConfigureKestrel(o => o.Limits.MaxRequestBodySize = 1_000_000);
```

## When to use it and when not

- ✅ Kestrel as the application server, always by default.
- ❌ Do not change limits without a reason: the defaults protect against abuse.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | what Kestrel is, addresses, HTTPS |
| [2. Advanced theory](advanced.en.md) | protocols, limits, running behind a proxy |
| [3. Expert theory](expert.en.md) | default values, header gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn aspnet-core 16-kestrel-and-protocols level 5` |
| 6. Tests | not created yet — `/learn aspnet-core 16-kestrel-and-protocols level 6` |

## Related materials

- Prerequisites: [01 · Hosting](../01-hosting/overview.en.md), [computer networks](../../../networks/overview.en.md)
- Security: [cryptography and TLS](../../../cryptography/overview.en.md)
- Next step: [17 · Performance and Native AOT](../17-performance-and-aot/overview.en.md)
