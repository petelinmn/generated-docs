---
title: "Security: advanced theory"
lang: en
track: grpc-and-protobuf
kind: module
doc: advanced
slug: 08-security
part: 2
tags: [grpc, tls, mtls, authentication, authorization]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Security: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Who is who

| Means | Identifies | Where |
|---|---|---|
| TLS | the server | the channel |
| mTLS | the server and the client service | the channel |
| a token (JWT and others) | a user or an application | metadata of each call |

mTLS and a token do not replace each other: the first says "which service", the second "on whose behalf".

## Authorization in ASP.NET Core

Ordinary `[Authorize]` and policies work on a service and its methods:

```csharp
builder.Services.AddAuthentication().AddJwtBearer();
builder.Services.AddAuthorization();
// ...
[Authorize(Policy = "orders.read")]
public override Task<OrderReply> GetOrder(OrderRequest request, ServerCallContext context) { ... }
```

This fragment was not run.

## A token on the client

`CallCredentials.FromInterceptor` adds a token to every call. Over an unencrypted channel credentials are not sent by default.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [gRPC: Authentication](https://grpc.io/docs/guides/auth/)
- [Security considerations in gRPC for ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/grpc/security)
- [Authentication and authorization in gRPC for ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/grpc/authn-and-authz)
- [Certificate authentication in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/certauth)
