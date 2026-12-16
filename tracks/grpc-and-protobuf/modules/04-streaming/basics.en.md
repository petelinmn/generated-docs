---
title: "Streaming: basics"
lang: en
track: grpc-and-protobuf
kind: module
doc: basics
slug: 04-streaming
part: 1
tags: [grpc, streaming, async-streams, backpressure, cancellation]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Streaming: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [The first service](../03-first-service/overview.en.md) · **Time:** ~2 h

The module is about the three kinds of streaming calls and the rules of working with them. The output is copied from a run: .NET SDK 11 with `Grpc.AspNetCore` 2.85 and `Grpc.Tools`, Python with `grpcio` 1.86 and `protobuf` 7.37 (protoc 35.1). Servers listen on a free loopback port.

## The contract

The word `stream` before a type makes a direction streaming:

`streams.proto`:

```protobuf
syntax = "proto3";

package greet.v1;
option csharp_namespace = "Greet";

service Streams {
  rpc Countdown(Number) returns (stream Number);          // server streaming
  rpc Sum(stream Number) returns (Number);                // client streaming
  rpc RunningTotal(stream Number) returns (stream Number); // bidirectional
}

message Number {
  int32 value = 1;
}
```

## The three kinds in C#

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
app.MapGrpcService<StreamsService>();
await app.StartAsync();

using var channel = GrpcChannel.ForAddress(app.Urls.First());
var client = new Streams.StreamsClient(channel);

// 1. one request, many responses
using var countdown = client.Countdown(new Number { Value = 3 });
await foreach (var n in countdown.ResponseStream.ReadAllAsync())
    Console.Write($"{n.Value} ");
Console.WriteLine();

// 2. many requests, one response
using var sum = client.Sum();
foreach (var v in new[] { 1, 2, 3, 4 })
    await sum.RequestStream.WriteAsync(new Number { Value = v });
await sum.RequestStream.CompleteAsync();                 // tells the server "no more requests"
Console.WriteLine($"sum = {(await sum).Value}");

// 3. both directions over one call
using var total = client.RunningTotal();
foreach (var v in new[] { 5, 10, 20 })
{
    await total.RequestStream.WriteAsync(new Number { Value = v });
    await total.ResponseStream.MoveNext(CancellationToken.None);
    Console.WriteLine($"sent {v}, total {total.ResponseStream.Current.Value}");
}
await total.RequestStream.CompleteAsync();
await app.StopAsync();

class StreamsService : Streams.StreamsBase
{
    public override async Task Countdown(Number request, IServerStreamWriter<Number> responses, ServerCallContext context)
    {
        for (var i = request.Value; i > 0; i--)
            await responses.WriteAsync(new Number { Value = i }, context.CancellationToken);
    }

    public override async Task<Number> Sum(IAsyncStreamReader<Number> requests, ServerCallContext context)
    {
        var sum = 0;
        await foreach (var n in requests.ReadAllAsync(context.CancellationToken))
            sum += n.Value;
        return new Number { Value = sum };
    }

    public override async Task RunningTotal(IAsyncStreamReader<Number> requests,
        IServerStreamWriter<Number> responses, ServerCallContext context)
    {
        var total = 0;
        await foreach (var n in requests.ReadAllAsync(context.CancellationToken))
            await responses.WriteAsync(new Number { Value = total += n.Value });
    }
}
```

```text
3 2 1
sum = 10
sent 5, total 5
sent 10, total 15
sent 20, total 35
```

## What to remember

- `stream` makes a direction streaming
- Order is kept
- The client closes its side
- One write at a time
- A deadline covers the whole stream

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [gRPC: Core concepts, RPC life cycle](https://grpc.io/docs/what-is-grpc/core-concepts/)
- [gRPC services with C#: streaming](https://learn.microsoft.com/en-us/aspnet/core/grpc/basics)
- [gRPC performance best practices: streaming](https://learn.microsoft.com/en-us/aspnet/core/grpc/performance)
- [gRPC Python basics](https://grpc.io/docs/languages/python/basics/)
