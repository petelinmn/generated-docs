---
title: "Ошибки и дедлайны: базовая теория"
lang: ru
track: grpc-and-protobuf
kind: module
doc: basics
slug: 05-errors-and-deadlines
part: 1
tags: [grpc, status-codes, deadline, cancellation, error-handling]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Ошибки и дедлайны: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Первый сервис](../03-first-service/overview.ru.md) · **Время:** ~2 ч

Модуль о том, как сообщать об ошибках и не ждать вечно. Вывод скопирован из запуска: .NET SDK 11 с `Grpc.AspNetCore` 2.85 и `Grpc.Tools`, Python с `grpcio` 1.86 и `protobuf` 7.37 (protoc 35.1). Серверы слушают свободный порт на loopback.

## Статусы и deadline

Сервер бросает ошибку на пустом имени, падает на `crash` и долго думает на `slow`; клиент даёт вызову 300 мс.

`Program.cs`:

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

- Явный `RpcException` доходит с вашим кодом и текстом.
- Необработанное исключение превращается в `Unknown`, а его текст (здесь в нём был «секрет») клиенту не отдаётся.
- Истёкший deadline даёт `DeadlineExceeded`, а сервер получает отмену и прекращает работу. Строка сервера напечаталась раньше строки клиента: обе стороны узнают о сроке независимо.

## Что запомнить

- Коды имеют точный смысл
- Исключения не раскрываются клиенту
- Deadline на каждом вызове
- Отмена распространяется, но не откатывает
- Подробности — в `google.rpc.Status`

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [gRPC: Status codes](https://grpc.io/docs/guides/status-codes/)
- [gRPC: Error handling](https://grpc.io/docs/guides/error/)
- [gRPC: Deadlines](https://grpc.io/docs/guides/deadlines/)
- [Error handling with gRPC on .NET](https://learn.microsoft.com/en-us/aspnet/core/grpc/error-handling)
- [Deadlines and cancellation in .NET](https://learn.microsoft.com/en-us/aspnet/core/grpc/deadlines-cancellation)
