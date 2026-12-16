---
title: "Повторы и устойчивость: базовая теория"
lang: ru
track: grpc-and-protobuf
kind: module
doc: basics
slug: 09-retries-and-resilience
part: 2
tags: [grpc, retry, hedging, health-check, idempotency]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Повторы и устойчивость: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Ошибки и дедлайны](../05-errors-and-deadlines/overview.ru.md) · **Время:** ~2 ч

Модуль о временных отказах и готовности сервиса. Вывод скопирован из запуска: .NET SDK 11 с `Grpc.AspNetCore` 2.85 и `Grpc.Tools`, Python с `grpcio` 1.86 и `protobuf` 7.37 (protoc 35.1). Серверы слушают свободный порт на loopback.

## Повторы и проверка здоровья

Сервер дважды отвечает `Unavailable` на `flaky` и всегда — на `broken`. Клиенту задана политика из четырёх попыток.

`Program.cs`:

```csharp
using System.Net;
using Greet;
using Grpc.Core;
using Grpc.Health.V1;
using Grpc.Net.Client.Configuration;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Grpc.Net.Client;
using Microsoft.AspNetCore.Server.Kestrel.Core;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.WebHost.ConfigureKestrel(k => k.Listen(IPAddress.Loopback, 0, o => o.Protocols = HttpProtocols.Http2));
builder.Services.AddGrpc();
var ready = true;
builder.Services.AddGrpcHealthChecks().AddCheck("database",
    () => ready ? HealthCheckResult.Healthy() : HealthCheckResult.Unhealthy());
builder.Services.Configure<HealthCheckPublisherOptions>(o =>
{
    o.Delay = TimeSpan.Zero;
    o.Period = TimeSpan.FromSeconds(1);
});
var app = builder.Build();
app.MapGrpcService<GreeterService>();
app.MapGrpcHealthChecksService();
await app.StartAsync();

var retry = new MethodConfig
{
    Names = { MethodName.Default },
    RetryPolicy = new RetryPolicy
    {
        MaxAttempts = 4,
        InitialBackoff = TimeSpan.FromMilliseconds(50),
        MaxBackoff = TimeSpan.FromMilliseconds(500),
        BackoffMultiplier = 2,
        RetryableStatusCodes = { StatusCode.Unavailable }
    }
};
using var channel = GrpcChannel.ForAddress(app.Urls.First(),
    new() { ServiceConfig = new ServiceConfig { MethodConfigs = { retry } } });
var client = new Greeter.GreeterClient(channel);

var reply = await client.SayHelloAsync(new HelloRequest { Name = "flaky" });
Console.WriteLine($"client: {reply.Message}");

try { await client.SayHelloAsync(new HelloRequest { Name = "broken" }); }
catch (RpcException e) { Console.WriteLine($"client: {e.StatusCode} after all attempts"); }

var health = new Health.HealthClient(channel);
await Task.Delay(1500);
Console.WriteLine((await health.CheckAsync(new HealthCheckRequest())).Status);
ready = false;
await Task.Delay(1500);
Console.WriteLine((await health.CheckAsync(new HealthCheckRequest())).Status);
await app.StopAsync();

class GreeterService : Greeter.GreeterBase
{
    private static int _flaky;

    public override Task<HelloReply> SayHello(HelloRequest request, ServerCallContext context)
    {
        var previous = context.RequestHeaders.GetValue("grpc-previous-rpc-attempts") ?? "0";
        Console.WriteLine($"server: {request.Name}, previous attempts = {previous}");
        if (request.Name == "broken" || Interlocked.Increment(ref _flaky) < 3)
            throw new RpcException(new Status(StatusCode.Unavailable, "try again"));
        return Task.FromResult(new HelloReply { Message = "done" });
    }
}
```

```text
server: flaky, previous attempts = 0
server: flaky, previous attempts = 1
server: flaky, previous attempts = 2
client: done
server: broken, previous attempts = 0
server: broken, previous attempts = 1
server: broken, previous attempts = 2
server: broken, previous attempts = 3
client: Unavailable after all attempts
Serving
NotServing
```

- Код вызова не знает о повторах: они заданы на канале.
- `grpc-previous-rpc-attempts` говорит серверу, какая это попытка.
- Health-сервис меняет ответ на `NotServing`, когда проверка не проходит.

## Что запомнить

- Повторы задаются на канале
- Только идемпотентное
- Deadline ограничивает всё
- Повторять на одном уровне
- Health отражает готовность

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [gRPC: Retry](https://grpc.io/docs/guides/retry/)
- [gRPC: Request hedging](https://grpc.io/docs/guides/request-hedging/)
- [gRPC: Health checking](https://grpc.io/docs/guides/health-checking/)
- [Transient fault handling with gRPC retries (.NET)](https://learn.microsoft.com/en-us/aspnet/core/grpc/retries)
- [gRPC health checks in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/grpc/health-checks)
