---
title: "Ошибки и дедлайны: продвинутая теория"
lang: ru
track: grpc-and-protobuf
kind: module
doc: advanced
slug: 05-errors-and-deadlines
part: 1
tags: [grpc, status-codes, deadline, cancellation, error-handling]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Ошибки и дедлайны: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Расширенная модель ошибок

Кода и строки мало для ошибок валидации. `google.rpc.Status` несёт типизированные подробности; в .NET это пакет `Grpc.StatusProto`.

`Program.cs`:

```csharp
using System.Net;
using Greet;
using Google.Protobuf.WellKnownTypes;
using Google.Rpc;
using Grpc.Core;
using Grpc.Net.Client;
using Microsoft.AspNetCore.Server.Kestrel.Core;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.WebHost.ConfigureKestrel(k => k.Listen(IPAddress.Loopback, 0, o => o.Protocols = HttpProtocols.Http2));
builder.Services.AddGrpc();
var app = builder.Build();
app.MapGrpcService<GreeterService>();
await app.StartAsync();
using var channel = GrpcChannel.ForAddress(app.Urls.First());

try
{
    await new Greeter.GreeterClient(channel).SayHelloAsync(new HelloRequest { Name = "a" });
}
catch (RpcException e)
{
    var status = e.GetRpcStatus()!;
    Console.WriteLine($"{e.StatusCode}: {status.Message}");
    foreach (var v in status.GetDetail<BadRequest>()!.FieldViolations)
        Console.WriteLine($"  {v.Field}: {v.Description}");
}
await app.StopAsync();

class GreeterService : Greeter.GreeterBase
{
    public override Task<HelloReply> SayHello(HelloRequest request, ServerCallContext context) =>
        throw new Google.Rpc.Status
        {
            Code = (int)Code.InvalidArgument,
            Message = "invalid request",
            Details =
            {
                Any.Pack(new BadRequest
                {
                    FieldViolations = { new BadRequest.Types.FieldViolation { Field = "name", Description = "at least 2 characters" } }
                })
            }
        }.ToRpcException();
}
```

```text
InvalidArgument: invalid request
  name: at least 2 characters
```

Модель поддерживается не всеми языками одинаково: проверьте клиентов.

## Дедлайны по цепочке

Если сервис A вызывает B в ходе своего вызова, B должен получить остаток времени и ту же отмену:

```csharp
var reply = await next.GetAsync(request,
    deadline: context.Deadline, cancellationToken: context.CancellationToken);
```

В .NET это можно включить для фабрики клиентов методом `EnableCallContextPropagation()`. Фрагменты этого раздела не запускались.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [gRPC: Status codes](https://grpc.io/docs/guides/status-codes/)
- [gRPC: Error handling](https://grpc.io/docs/guides/error/)
- [gRPC: Deadlines](https://grpc.io/docs/guides/deadlines/)
- [Error handling with gRPC on .NET](https://learn.microsoft.com/en-us/aspnet/core/grpc/error-handling)
- [Deadlines and cancellation in .NET](https://learn.microsoft.com/en-us/aspnet/core/grpc/deadlines-cancellation)
