---
title: "RPC и gRPC"
lang: ru
track: grpc-and-protobuf
kind: module
doc: overview
slug: 01-rpc-and-grpc-intro
part: 1
levels: [1, 2, 3, 4]
tags: [rpc, grpc, protobuf, http2, rest]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# RPC и gRPC

🌐 **Русский** · [English](overview.en.md)

## Коротко

**gRPC** — фреймворк удалённых вызовов: методы и сообщения описываются в `.proto`, из него генерируются клиент и сервер, а по сети идут бинарные сообщения protobuf поверх **HTTP/2**.

## Ключевые идеи

- Контракт сначала: `.proto`
- Транспорт — HTTP/2
- Сообщения бинарные и компактные
- Удалённый вызов может не дойти: нужны deadline
- Браузеру нужен посредник

## Минимальный пример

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

## Когда это нужно

- **Подходит:** сервис-сервис, потоки, несколько языков.
- **Не лучший выбор:** публичный API для браузеров и неизвестных клиентов.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | что такое RPC, из чего состоит gRPC, вызов на проводе |
| [2. Продвинутая](advanced.ru.md) | размер сообщений, сравнение с REST |
| [3. Экспертная](expert.ru.md) | отображение на HTTP/2, виды вызовов |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Следующий модуль: Protocol Buffers](../02-protobuf-basics/overview.ru.md)
- [ASP.NET Core](../../../aspnet-core/overview.ru.md)
- [Архитектура и system design](../../../system-design/overview.ru.md)
- [Распределённые системы](../../../distributed-systems/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
