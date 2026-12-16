---
title: "Балансировка и прокси: базовая теория"
lang: ru
track: grpc-and-protobuf
kind: module
doc: basics
slug: 10-load-balancing-and-proxies
part: 2
tags: [grpc, load-balancing, proxy, envoy, grpc-web, json-transcoding]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Балансировка и прокси: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [RPC и gRPC](../01-rpc-and-grpc-intro/overview.ru.md), [Повторы и устойчивость](../09-retries-and-resilience/overview.ru.md) · **Время:** ~2 ч

Модуль о распределении вызовов и доступе из браузера. Вывод скопирован из запуска: .NET SDK 11 с `Grpc.AspNetCore` 2.85 и `Grpc.Tools`, Python с `grpcio` 1.86 и `protobuf` 7.37 (protoc 35.1). Серверы слушают свободный порт на loopback.

## pick_first против round_robin

Три сервера, шесть вызовов, две политики клиента:

`Program.cs`:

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

`pick_first` (по умолчанию) отправил всё на один сервер; `round_robin` чередует (с какого сервера начнётся круг, от запуска к запуску меняется).

## Что запомнить

- Соединение долгоживущее
- L4 не распределяет вызовы
- `pick_first` по умолчанию
- Поток — на одном сервере
- Браузеру нужен посредник

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [gRPC Load Balancing](https://grpc.io/blog/grpc-load-balancing/)
- [gRPC client-side load balancing (.NET)](https://learn.microsoft.com/en-us/aspnet/core/grpc/loadbalancing)
- [gRPC-Web in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/grpc/grpcweb)
- [gRPC JSON transcoding](https://learn.microsoft.com/en-us/aspnet/core/grpc/json-transcoding)
- [Envoy: gRPC](https://www.envoyproxy.io/docs/envoy/latest/intro/arch_overview/other_protocols/grpc)
