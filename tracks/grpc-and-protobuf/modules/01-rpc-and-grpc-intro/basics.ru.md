---
title: "RPC и gRPC: базовая теория"
lang: ru
track: grpc-and-protobuf
kind: module
doc: basics
slug: 01-rpc-and-grpc-intro
part: 1
tags: [rpc, grpc, protobuf, http2, rest]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# RPC и gRPC: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Сети](../../../networks/overview.ru.md) · **Время:** ~2 ч

Модуль о том, что такое RPC, что именно gRPC передаёт по сети и когда он лучше REST. Вывод скопирован из запуска: .NET SDK 11 с `Grpc.AspNetCore` 2.85 и `Grpc.Tools`, Python с `grpcio` 1.86 и `protobuf` 7.37 (protoc 35.1). Серверы слушают свободный порт на loopback.

## Что такое RPC

Удалённый вызов процедуры выглядит в коде как вызов метода, но выполняется на другой машине. Отличия от локального вызова никуда не исчезают: сеть может задержать или потерять ответ, поэтому нужны таймауты и обработка ошибок.

## Из чего состоит gRPC

| Часть | Что делает |
|---|---|
| Protocol Buffers | описывает сообщения и сервисы, кодирует данные |
| Генератор кода | создаёт классы сообщений, заготовку сервера и клиент (stub) |
| HTTP/2 | транспорт: много параллельных вызовов в одном соединении, потоки в обе стороны |

## Как выглядит вызов на проводе

Сервис из одного метода:

`greet.proto`:

```protobuf
syntax = "proto3";

package greet.v1;
option csharp_namespace = "Greet";

service Greeter {
  rpc SayHello(HelloRequest) returns (HelloReply);
}

message HelloRequest {
  string name = 1;
}

message HelloReply {
  string message = 1;
}
```

Сервер на ASP.NET Core печатает, что именно к нему пришло:

```csharp
using System.Net;
using Greet;
using Grpc.Core;
using Grpc.Net.Client;
using Microsoft.AspNetCore.Server.Kestrel.Core;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.WebHost.ConfigureKestrel(k => k.Listen(IPAddress.Loopback, 0, o => o.Protocols = HttpProtocols.Http2));
builder.Services.AddGrpc();
var app = builder.Build();
app.Use(async (http, next) =>              // look at the raw HTTP request
{
    var r = http.Request;
    Console.WriteLine($"{r.Protocol} {r.Method} {r.Path}");
    Console.WriteLine($"content-type: {r.ContentType}");
    await next();
});
app.MapGrpcService<GreeterService>();
await app.StartAsync();

using var channel = GrpcChannel.ForAddress(app.Urls.First());
var client = new Greeter.GreeterClient(channel);
var reply = await client.SayHelloAsync(new HelloRequest { Name = "Ann" });
Console.WriteLine(reply.Message);
await app.StopAsync();

class GreeterService : Greeter.GreeterBase
{
    public override Task<HelloReply> SayHello(HelloRequest request, ServerCallContext context) =>
        Task.FromResult(new HelloReply { Message = $"Hello, {request.Name}" });
}
```

```text
HTTP/2 POST /greet.v1.Greeter/SayHello
content-type: application/grpc
Hello, Ann
```

Это обычный HTTP/2-запрос: метод всегда `POST`, путь — `/пакет.Сервис/Метод`.

## Что запомнить

- Контракт сначала: `.proto`
- Транспорт — HTTP/2
- Сообщения бинарные и компактные
- Удалённый вызов может не дойти: нужны deadline
- Браузеру нужен посредник

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [gRPC: Introduction](https://grpc.io/docs/what-is-grpc/introduction/)
- [gRPC: Core concepts](https://grpc.io/docs/what-is-grpc/core-concepts/)
- [gRPC over HTTP/2](https://github.com/grpc/grpc/blob/master/doc/PROTOCOL-HTTP2.md)
- [Compare gRPC services with HTTP APIs](https://learn.microsoft.com/en-us/aspnet/core/grpc/comparison)
