---
title: "Errors and deadlines: advanced theory"
lang: en
track: grpc-and-protobuf
kind: module
doc: advanced
slug: 05-errors-and-deadlines
part: 1
tags: [grpc, status-codes, deadline, cancellation, error-handling]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Errors and deadlines: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## The richer error model

A code and a string are not enough for validation errors. `google.rpc.Status` carries typed details; in .NET it is the `Grpc.StatusProto` package.

`Program.cs`:

```csharp
using System.Net;
using Greet;
using Google.Protobuf.WellKnownTypes;
using Google.Rpc;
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

try
{
    await new Greeter.GreeterClient(channel).SayHelloAsync(new HelloRequest { Name = "a" });
}
catch (RpcException e)
{
    var status = e.GetRpcStatus()!;
    Console.WriteLine($"{e.StatusCode}: {status.Message}");
    foreach (var v in status.GetDetail<BadRequest>()!.FieldViolations)
        Console.WriteLine($"  {v.Field}: {v.Description}");
}
await app.StopAsync();

class GreeterService : Greeter.GreeterBase
{
    public override Task<HelloReply> SayHello(HelloRequest request, ServerCallContext context) =>
        throw new Google.Rpc.Status
        {
            Code = (int)Code.InvalidArgument,
            Message = "invalid request",
            Details =
            {
                Any.Pack(new BadRequest
                {
                    FieldViolations = { new BadRequest.Types.FieldViolation { Field = "name", Description = "at least 2 characters" } }
                })
            }
        }.ToRpcException();
}
```

```text
InvalidArgument: invalid request
  name: at least 2 characters
```

The model is not supported equally by all languages: check your clients.

## Deadlines along a chain

If service A calls B during its own call, B must get the remaining time and the same cancellation:

```csharp
var reply = await next.GetAsync(request,
    deadline: context.Deadline, cancellationToken: context.CancellationToken);
```

In .NET this can be switched on for the client factory with `EnableCallContextPropagation()`. The fragments of this section were not run.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [gRPC: Status codes](https://grpc.io/docs/guides/status-codes/)
- [gRPC: Error handling](https://grpc.io/docs/guides/error/)
- [gRPC: Deadlines](https://grpc.io/docs/guides/deadlines/)
- [Error handling with gRPC on .NET](https://learn.microsoft.com/en-us/aspnet/core/grpc/error-handling)
- [Deadlines and cancellation in .NET](https://learn.microsoft.com/en-us/aspnet/core/grpc/deadlines-cancellation)
