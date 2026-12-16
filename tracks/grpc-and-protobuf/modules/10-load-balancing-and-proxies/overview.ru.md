---
title: "Балансировка и прокси"
lang: ru
track: grpc-and-protobuf
kind: module
doc: overview
slug: 10-load-balancing-and-proxies
part: 2
levels: [1, 2, 3, 4]
tags: [grpc, load-balancing, proxy, envoy, grpc-web, json-transcoding]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Балансировка и прокси

🌐 **Русский** · [English](overview.en.md)

## Коротко

gRPC держит долгоживущее соединение, поэтому балансировка **по соединениям** (L4) не распределяет вызовы. Нужна балансировка **по запросам**: на клиенте или в L7-прокси.

## Ключевые идеи

- Соединение долгоживущее
- L4 не распределяет вызовы
- `pick_first` по умолчанию
- Поток — на одном сервере
- Браузеру нужен посредник

## Минимальный пример

```csharp
using System.Net;
using Greet;
using Grpc.Core;
using Grpc.Net.Client;
using Grpc.Net.Client.Balancer;
using Grpc.Net.Client.Configuration;
using Microsoft.AspNetCore.Server.Kestrel.Core;

// three servers on free ports
var servers = new List<WebApplication>();
foreach (var name in new[] { "a", "b", "c" })
{
    var builder = WebApplication.CreateBuilder(args);
    builder.Logging.ClearProviders();
    builder.WebHost.ConfigureKestrel(k => k.Listen(IPAddress.Loopback, 0, o => o.Protocols = HttpProtocols.Http2));
    builder.Services.AddGrpc();
    builder.Services.AddSingleton(new ServerName(name));
    var app = builder.Build();
    app.MapGrpcService<GreeterService>();
    await app.StartAsync();
    servers.Add(app);
}
var addresses = servers.Select(s => new BalancerAddress("127.0.0.1", new Uri(s.Urls.First()).Port)).ToArray();

var services = new ServiceCollection();
services.AddSingleton<ResolverFactory>(new StaticResolverFactory(_ => addresses));
#pragma warning disable ASP0000   // a small separate container only for the resolver
var provider = services.BuildServiceProvider();
#pragma warning restore ASP0000

async Task Run(LoadBalancingConfig policy)
{
    using var channel = GrpcChannel.ForAddress("static:///greeters", new()
    {
        Credentials = ChannelCredentials.Insecure,
        ServiceProvider = provider,
        ServiceConfig = new ServiceConfig { LoadBalancingConfigs = { policy } }
    });
    await channel.ConnectAsync();
    await Task.Delay(500);                       // let every subchannel connect
    var client = new Greeter.GreeterClient(channel);
    var answers = new List<string>();
    for (var i = 0; i < 6; i++)
        answers.Add((await client.SayHelloAsync(new HelloRequest())).Message);
    Console.WriteLine($"{policy.PolicyName,-12} {string.Join(" ", answers)}");
}

await Run(new PickFirstConfig());
await Run(new RoundRobinConfig());
foreach (var s in servers) await s.StopAsync();

record ServerName(string Value);

class GreeterService(ServerName name) : Greeter.GreeterBase
{
    public override Task<HelloReply> SayHello(HelloRequest request, ServerCallContext context) =>
        Task.FromResult(new HelloReply { Message = name.Value });
}
```

```text
pick_first   a a a a a a
round_robin  c a b c a b
```

## Когда это нужно

- **Клиентская балансировка:** свои клиенты, меньше прыжков.
- **L7-прокси или mesh:** разные языки, централизованные правила.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | две политики на трёх серверах |
| [2. Продвинутая](advanced.ru.md) | L4 и L7, браузер |
| [3. Экспертная](expert.ru.md) | resolver, обновление адресов |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Следующий модуль: формат на проводе](../11-wire-format/overview.ru.md)
- [Kubernetes: Service и балансировка](../../../kubernetes/overview.ru.md)
- [Сети: L4 и L7](../../../networks/overview.ru.md)
- [Архитектура и system design](../../../system-design/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
