---
title: "Errors and deadlines"
lang: en
track: grpc-and-protobuf
kind: module
doc: overview
slug: 05-errors-and-deadlines
part: 1
levels: [1, 2, 3, 4]
tags: [grpc, status-codes, deadline, cancellation, error-handling]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Errors and deadlines

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

The result of a call is a **status code** and a message; details are sent with the richer error model. A **deadline** limits the time of a call, and its expiry or a cancellation by the client reaches the server as a cancellation token.

## Key ideas

- Codes have an exact meaning
- Exceptions are not disclosed to clients
- A deadline on every call
- Cancellation propagates but does not roll back
- Details go in `google.rpc.Status`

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

## When you need this

- **Always:** deadlines and meaningful codes.
- **Richer errors:** when the client must act on details.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | statuses, deadline, cancellation |
| [2. Advanced](advanced.en.md) | richer errors, a chain of calls |
| [3. Expert](expert.en.md) | status and time transfer, the meaning of cancellation |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Next module: schema evolution](../06-schema-evolution/overview.en.md)
- [Retries and resilience](../09-retries-and-resilience/overview.en.md)
- [Distributed systems](../../../distributed-systems/overview.en.md)
- [ASP.NET Core](../../../aspnet-core/overview.en.md)
- [Track glossary](../../glossary.en.md)
