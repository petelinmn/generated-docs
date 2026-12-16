---
title: "Errors and deadlines: basics"
lang: en
track: grpc-and-protobuf
kind: module
doc: basics
slug: 05-errors-and-deadlines
part: 1
tags: [grpc, status-codes, deadline, cancellation, error-handling]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Errors and deadlines: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [The first service](../03-first-service/overview.en.md) · **Time:** ~2 h

The module is about how to report errors and not wait forever. The output is copied from a run: .NET SDK 11 with `Grpc.AspNetCore` 2.85 and `Grpc.Tools`, Python with `grpcio` 1.86 and `protobuf` 7.37 (protoc 35.1). Servers listen on a free loopback port.

## Statuses and a deadline

The server throws on an empty name, crashes on `crash` and thinks long on `slow`; the client gives a call 300 ms.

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

- An explicit `RpcException` arrives with your code and text.
- An unhandled exception turns into `Unknown`, and its text (it had a "secret" here) is not given to the client.
- An expired deadline gives `DeadlineExceeded`, and the server gets a cancellation and stops working. The server line was printed before the client one: both sides learn about the time independently.

## What to remember

- Codes have an exact meaning
- Exceptions are not disclosed to clients
- A deadline on every call
- Cancellation propagates but does not roll back
- Details go in `google.rpc.Status`

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [gRPC: Status codes](https://grpc.io/docs/guides/status-codes/)
- [gRPC: Error handling](https://grpc.io/docs/guides/error/)
- [gRPC: Deadlines](https://grpc.io/docs/guides/deadlines/)
- [Error handling with gRPC on .NET](https://learn.microsoft.com/en-us/aspnet/core/grpc/error-handling)
- [Deadlines and cancellation in .NET](https://learn.microsoft.com/en-us/aspnet/core/grpc/deadlines-cancellation)
