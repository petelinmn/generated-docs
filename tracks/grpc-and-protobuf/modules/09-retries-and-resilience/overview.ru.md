---
title: "Повторы и устойчивость"
lang: ru
track: grpc-and-protobuf
kind: module
doc: overview
slug: 09-retries-and-resilience
part: 2
levels: [1, 2, 3, 4]
tags: [grpc, retry, hedging, health-check, idempotency]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Повторы и устойчивость

🌐 **Русский** · [English](overview.en.md)

## Коротко

Клиент может сам повторять неудачные вызовы по **retry policy** или отправлять запасные копии (**hedging**). Стандартный **health checking** сообщает, готов ли сервер принимать запросы.

## Ключевые идеи

- Повторы задаются на канале
- Только идемпотентное
- Deadline ограничивает всё
- Повторять на одном уровне
- Health отражает готовность

## Минимальный пример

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

## Когда это нужно

- **Повторы:** временные сбои и идемпотентные вызовы.
- **Hedging:** чувствительные к задержке чтения.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | повторы и health на примере |
| [2. Продвинутая](advanced.ru.md) | безопасность повторов, hedging |
| [3. Экспертная](expert.ru.md) | умножение повторов, протокол здоровья, keepalive |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Следующий модуль: балансировка и прокси](../10-load-balancing-and-proxies/overview.ru.md)
- [Распределённые системы: таймауты и повторы](../../../distributed-systems/overview.ru.md)
- [Архитектура и system design](../../../system-design/overview.ru.md)
- [Kubernetes: пробы](../../../kubernetes/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
