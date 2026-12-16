---
title: "Load balancing and proxies"
lang: en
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

# Load balancing and proxies

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

gRPC keeps a long-lived connection, so balancing **by connections** (L4) does not spread calls. Balancing **by requests** is needed: on the client or in an L7 proxy.

## Key ideas

- A connection is long-lived
- L4 does not spread calls
- `pick_first` by default
- A stream is on one server
- A browser needs an intermediary

## Minimal example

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

## When you need this

- **Client-side balancing:** your own clients, fewer hops.
- **An L7 proxy or mesh:** different languages, central rules.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | two policies on three servers |
| [2. Advanced](advanced.en.md) | L4 and L7, a browser |
| [3. Expert](expert.en.md) | resolver, address updates |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Next module: the wire format](../11-wire-format/overview.en.md)
- [Kubernetes: Services and balancing](../../../kubernetes/overview.en.md)
- [Networks: L4 and L7](../../../networks/overview.en.md)
- [Architecture and system design](../../../system-design/overview.en.md)
- [Track glossary](../../glossary.en.md)
