---
title: "RPC and gRPC"
lang: en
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

# RPC and gRPC

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

**gRPC** is a remote procedure call framework: methods and messages are described in `.proto`, a client and a server are generated from it, and binary protobuf messages travel over **HTTP/2**.

## Key ideas

- Contract first: `.proto`
- The transport is HTTP/2
- Messages are binary and compact
- A remote call may not arrive: set deadlines
- A browser needs an intermediary

## Minimal example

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

## When you need this

- **Fits:** service to service, streams, several languages.
- **Not the best:** a public API for browsers and unknown clients.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | what RPC is, the parts of gRPC, a call on the wire |
| [2. Advanced](advanced.en.md) | message size, comparison with REST |
| [3. Expert](expert.en.md) | the mapping to HTTP/2, kinds of calls |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Next module: Protocol Buffers](../02-protobuf-basics/overview.en.md)
- [ASP.NET Core](../../../aspnet-core/overview.en.md)
- [Architecture and system design](../../../system-design/overview.en.md)
- [Distributed systems](../../../distributed-systems/overview.en.md)
- [Track glossary](../../glossary.en.md)
