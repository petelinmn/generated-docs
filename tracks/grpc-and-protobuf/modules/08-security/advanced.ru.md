---
title: "Безопасность: продвинутая теория"
lang: ru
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

# Безопасность: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Кто есть кто

| Средство | Удостоверяет | Где |
|---|---|---|
| TLS | сервер | канал |
| mTLS | сервер и клиентский сервис | канал |
| токен (JWT и другие) | пользователя или приложение | метаданные каждого вызова |

mTLS и токен не заменяют друг друга: первый говорит «какой сервис», второй — «от чьего имени».

## Авторизация в ASP.NET Core

Обычные `[Authorize]` и политики работают на сервисе и методах:

```csharp
builder.Services.AddAuthentication().AddJwtBearer();
builder.Services.AddAuthorization();
// ...
[Authorize(Policy = "orders.read")]
public override Task<OrderReply> GetOrder(OrderRequest request, ServerCallContext context) { ... }
```

Этот фрагмент не запускался.

## Токен на клиенте

`CallCredentials.FromInterceptor` добавляет токен к каждому вызову. По незашифрованному каналу учётные данные по умолчанию не отправляются.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [gRPC: Authentication](https://grpc.io/docs/guides/auth/)
- [Security considerations in gRPC for ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/grpc/security)
- [Authentication and authorization in gRPC for ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/grpc/authn-and-authz)
- [Certificate authentication in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/certauth)
