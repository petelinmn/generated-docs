---
title: "Ошибки и дедлайны"
lang: ru
track: grpc-and-protobuf
kind: module
doc: overview
slug: 05-errors-and-deadlines
part: 1
levels: [1, 2, 3, 4]
tags: [grpc, status-codes, deadline, cancellation, error-handling]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Ошибки и дедлайны

🌐 **Русский** · [English](overview.en.md)

## Коротко

Результат вызова — **код статуса** и сообщение; подробности передаются расширенной моделью ошибок. **Deadline** ограничивает время вызова, а его истечение или отмена клиентом доходят до сервера как токен отмены.

## Ключевые идеи

- Коды имеют точный смысл
- Исключения не раскрываются клиенту
- Deadline на каждом вызове
- Отмена распространяется, но не откатывает
- Подробности — в `google.rpc.Status`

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
app.MapGrpcService<GreeterService>();
await app.StartAsync();
using var channel = GrpcChannel.ForAddress(app.Urls.First());
var client = new Greeter.GreeterClient(channel);

foreach (var name in new[] { "", "crash", "slow" })
{
    try
    {
        await client.SayHelloAsync(new HelloRequest { Name = name },
            deadline: DateTime.UtcNow.AddMilliseconds(300));
    }
    catch (RpcException e)
    {
        Console.WriteLine($"'{name}': {e.StatusCode} - {e.Status.Detail}");
    }
}
await GreeterService.Cancelled.Task.WaitAsync(TimeSpan.FromSeconds(5));
await app.StopAsync();

class GreeterService : Greeter.GreeterBase
{
    public static readonly TaskCompletionSource Cancelled = new();

    public override async Task<HelloReply> SayHello(HelloRequest request, ServerCallContext context)
    {
        if (request.Name == "")
            throw new RpcException(new Status(StatusCode.InvalidArgument, "name is required"));
        if (request.Name == "crash")
            throw new InvalidOperationException("connection string: secret");
        try
        {
            await Task.Delay(TimeSpan.FromSeconds(10), context.CancellationToken);
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("server: call cancelled, stop working");
            Cancelled.SetResult();
            throw;
        }
        return new HelloReply();
    }
}
```

```text
'': InvalidArgument - name is required
'crash': Unknown - Exception was thrown by handler.
server: call cancelled, stop working
'slow': DeadlineExceeded -
```

## Когда это нужно

- **Всегда:** deadline и осмысленные коды.
- **Расширенные ошибки:** когда клиенту нужно действовать по деталям.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | статусы, deadline, отмена |
| [2. Продвинутая](advanced.ru.md) | расширенные ошибки, цепочка вызовов |
| [3. Экспертная](expert.ru.md) | передача статуса и срока, смысл отмены |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Следующий модуль: эволюция схемы](../06-schema-evolution/overview.ru.md)
- [Повторы и устойчивость](../09-retries-and-resilience/overview.ru.md)
- [Распределённые системы](../../../distributed-systems/overview.ru.md)
- [ASP.NET Core](../../../aspnet-core/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
