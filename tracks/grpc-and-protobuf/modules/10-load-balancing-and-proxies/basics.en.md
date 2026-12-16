---
title: "Load balancing and proxies: basics"
lang: en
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

# Load balancing and proxies: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [RPC and gRPC](../01-rpc-and-grpc-intro/overview.en.md), [Retries and resilience](../09-retries-and-resilience/overview.en.md) · **Time:** ~2 h

The module is about spreading calls and access from a browser. The output is copied from a run: .NET SDK 11 with `Grpc.AspNetCore` 2.85 and `Grpc.Tools`, Python with `grpcio` 1.86 and `protobuf` 7.37 (protoc 35.1). Servers listen on a free loopback port.

## pick_first against round_robin

Three servers, six calls, two client policies:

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

`pick_first` (the default) sent everything to one server; `round_robin` alternates (which server starts the cycle varies between runs).

## What to remember

- A connection is long-lived
- L4 does not spread calls
- `pick_first` by default
- A stream is on one server
- A browser needs an intermediary

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [gRPC Load Balancing](https://grpc.io/blog/grpc-load-balancing/)
- [gRPC client-side load balancing (.NET)](https://learn.microsoft.com/en-us/aspnet/core/grpc/loadbalancing)
- [gRPC-Web in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/grpc/grpcweb)
- [gRPC JSON transcoding](https://learn.microsoft.com/en-us/aspnet/core/grpc/json-transcoding)
- [Envoy: gRPC](https://www.envoyproxy.io/docs/envoy/latest/intro/arch_overview/other_protocols/grpc)
