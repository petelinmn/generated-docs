---
title: "RPC and gRPC: basics"
lang: en
track: grpc-and-protobuf
kind: module
doc: basics
slug: 01-rpc-and-grpc-intro
part: 1
tags: [rpc, grpc, protobuf, http2, rest]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# RPC and gRPC: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Networks](../../../networks/overview.en.md) · **Time:** ~2 h

The module is about what RPC is, what exactly gRPC sends over the network and when it is better than REST. The output is copied from a run: .NET SDK 11 with `Grpc.AspNetCore` 2.85 and `Grpc.Tools`, Python with `grpcio` 1.86 and `protobuf` 7.37 (protoc 35.1). Servers listen on a free loopback port.

## What RPC is

A remote procedure call looks like a method call in code but runs on another machine. The differences from a local call do not disappear: the network can delay or lose the reply, so timeouts and error handling are needed.

## What gRPC consists of

| Part | What it does |
|---|---|
| Protocol Buffers | describes messages and services, encodes data |
| Code generator | creates message classes, a server base and a client (stub) |
| HTTP/2 | the transport: many parallel calls in one connection, streams in both directions |

## What a call looks like on the wire

A service with one method:

`greet.proto`:

```protobuf
syntax = "proto3";

package greet.v1;
option csharp_namespace = "Greet";

service Greeter {
  rpc SayHello(HelloRequest) returns (HelloReply);
}

message HelloRequest {
  string name = 1;
}

message HelloReply {
  string message = 1;
}
```

An ASP.NET Core server prints what exactly arrived:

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

It is an ordinary HTTP/2 request: the method is always `POST`, the path is `/package.Service/Method`.

## What to remember

- Contract first: `.proto`
- The transport is HTTP/2
- Messages are binary and compact
- A remote call may not arrive: set deadlines
- A browser needs an intermediary

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [gRPC: Introduction](https://grpc.io/docs/what-is-grpc/introduction/)
- [gRPC: Core concepts](https://grpc.io/docs/what-is-grpc/core-concepts/)
- [gRPC over HTTP/2](https://github.com/grpc/grpc/blob/master/doc/PROTOCOL-HTTP2.md)
- [Compare gRPC services with HTTP APIs](https://learn.microsoft.com/en-us/aspnet/core/grpc/comparison)
