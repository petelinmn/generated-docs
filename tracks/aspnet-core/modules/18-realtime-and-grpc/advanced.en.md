---
title: "SignalR and gRPC: advanced"
lang: en
track: aspnet-core
kind: module
doc: advanced
slug: 18-realtime-and-grpc
part: 3
tags: [aspnet-core, signalr, grpc, server-sent-events, websockets]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# SignalR and gRPC: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Groups

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
#:package Microsoft.AspNetCore.SignalR.Client@11.0.1
using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.SignalR.Client;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddSignalR();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapHub<Rooms>("/rooms");

await app.StartAsync();
var log = new System.Collections.Concurrent.ConcurrentQueue<string>();
var clients = new List<HubConnection>();
foreach (var (name, room) in new[] { ("ann", "a"), ("bob", "a"), ("eve", "b") })
{
    var connection = new HubConnectionBuilder().WithUrl(app.Urls.First() + "/rooms").Build();
    connection.On<string>("message", text => log.Enqueue($"{name} got {text}"));
    await connection.StartAsync();
    await connection.InvokeAsync("Join", room);
    clients.Add(connection);
}

await clients[0].InvokeAsync("Say", "a", "hi");
await Task.Delay(500);
foreach (var line in log.Order()) Console.WriteLine(line);
foreach (var connection in clients) await connection.DisposeAsync();
await app.StopAsync();

class Rooms : Hub
{
    public Task Join(string room) => Groups.AddToGroupAsync(Context.ConnectionId, room);
    public Task Say(string room, string text) => Clients.Group(room).SendAsync("message", text);
}
```

```text
ann got hi
bob got hi
```

Membership in a group belongs to a connection and is lost on reconnection. Your code checks the right to join a group.

## gRPC

The contract is described in `greet.proto`:

```proto
syntax = "proto3";

option csharp_namespace = "Demo";

service Greeter {
  rpc SayHello (HelloRequest) returns (HelloReply);
  rpc Countdown (CountRequest) returns (stream HelloReply);
}

message HelloRequest { string name = 1; }
message CountRequest { int32 from = 1; }
message HelloReply { string message = 1; }
```

In the project: the `Grpc.AspNetCore` and `Grpc.Net.Client` packages (2.85.0) and `<Protobuf Include="greet.proto" GrpcServices="Both" />`. A service derives from the generated class:

```csharp
class GreeterService : Greeter.GreeterBase
{
    public override Task<HelloReply> SayHello(HelloRequest request, ServerCallContext context)
    {
        if (request.Name.Length == 0)
            throw new RpcException(new Status(StatusCode.InvalidArgument, "name is required"));
        return Task.FromResult(new HelloReply { Message = $"Hello, {request.Name}" });
    }

    public override async Task Countdown(CountRequest request, IServerStreamWriter<HelloReply> responseStream, ServerCallContext context)
    {
        for (var i = request.From; i > 0; i--)
            await responseStream.WriteAsync(new HelloReply { Message = i.ToString() }, context.CancellationToken);
    }
}
```

Registration and calls (`app` listens with HTTP/2):

```csharp
builder.Services.AddGrpc();
app.MapGrpcService<GreeterService>();

using var channel = GrpcChannel.ForAddress(address);
var client = new Greeter.GreeterClient(channel);

var reply = await client.SayHelloAsync(new HelloRequest { Name = "Ann" });
Console.WriteLine(reply.Message);

using var call = client.Countdown(new CountRequest { From = 3 });
await foreach (var item in call.ResponseStream.ReadAllAsync())
    Console.WriteLine(item.Message);

try { await client.SayHelloAsync(new HelloRequest()); }
catch (RpcException e) { Console.WriteLine($"{e.StatusCode}: {e.Status.Detail}"); }
```

```text
Hello, Ann
3
2
1
InvalidArgument: name is required
```

gRPC errors are status codes, not HTTP codes. There are unary calls and three kinds of streams: server, client, bidirectional.

## Best practices

- Deadlines for gRPC calls.
- Field numbers in a `.proto` are not changed or reused.
- Authorization on hubs and methods.

## Common mistakes

- ❌ Several instances of SignalR without a backplane: not everyone sees the messages.
- ❌ gRPC through a proxy that cannot do HTTP/2.

## Related materials

- [Recipe: gRPC](../../../csharp/recipes/grpc-service/basics.en.md)

## Sources

- [ASP.NET Core: gRPC services](https://learn.microsoft.com/en-us/aspnet/core/grpc/aspnetcore?view=aspnetcore-11.0)
- [ASP.NET Core: SignalR groups](https://learn.microsoft.com/en-us/aspnet/core/signalr/groups?view=aspnetcore-11.0)
