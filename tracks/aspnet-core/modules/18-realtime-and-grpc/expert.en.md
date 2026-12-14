---
title: "SignalR and gRPC: expert"
lang: en
track: aspnet-core
kind: module
doc: expert
slug: 18-realtime-and-grpc
part: 3
tags: [aspnet-core, signalr, grpc, server-sent-events, websockets]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# SignalR and gRPC: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

After negotiation (`negotiate`) SignalR keeps one connection and passes messages with the JSON or MessagePack protocol. gRPC is HTTP/2: every call is a separate stream, the body is Protobuf messages with a length prefix, the status is in trailers.

```mermaid
sequenceDiagram
    Client->>Hub: negotiate
    Client->>Hub: WebSocket upgrade
    Client->>Hub: invoke Send
    Hub-->>Client: message
```

## Reference

| | SSE | SignalR | gRPC |
|---|---|---|---|
| Direction | server → client | both ways | calls and streams |
| Format | text | JSON, MessagePack | Protobuf |
| From a browser | yes | yes, with a client | only gRPC-Web |
| Reconnection | built into `EventSource` | configurable | your own |

Scaling SignalR: a backplane ([Redis](../../../redis/overview.en.md)) or Azure SignalR Service; without WebSocket sticky sessions are needed. .NET 11 added refreshing authentication on a live connection and cancelling hub method calls with the client's token.

## Gotchas

### An exception in a hub does not reach the client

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

app.MapHub<Failing>("/h");

await app.StartAsync();
await using var connection = new HubConnectionBuilder().WithUrl(app.Urls.First() + "/h").Build();
await connection.StartAsync();
foreach (var method in new[] { "Internal", "Friendly" })
{
    try { await connection.InvokeAsync(method); }
    catch (HubException e) { Console.WriteLine(e.Message.Contains("secret") ? "leaks details" : e.Message.Contains("Name is taken") ? "Name is taken" : "details hidden"); }
}
await app.StopAsync();

class Failing : Hub
{
    public void Internal() => throw new InvalidOperationException("secret");
    public void Friendly() => throw new HubException("Name is taken");
}
```

```text
details hidden
Name is taken
```

Only the text of a `HubException` reaches the client; details of other exceptions are hidden until `EnableDetailedErrors` is turned on.

## Trade-offs and alternatives

- Polling is the simplest and caches well, but is wasteful with frequent events.
- Plain WebSocket gives full control and gives no groups, reconnection or RPC.
- gRPC is faster and stricter than REST but harder to read and debug.

## Interview questions

**1. SSE or WebSocket?**

<details><summary>Answer</summary>

SSE is from the server only, over ordinary HTTP; WebSocket goes both ways.

</details>

**2. What is a hub?**

<details><summary>Answer</summary>

A class with methods the client calls, and access to the clients.

</details>

**3. How long does a hub instance live?**

<details><summary>Answer</summary>

One call.

</details>

**4. How do you scale SignalR?**

<details><summary>Answer</summary>

A backplane or a managed service.

</details>

**5. Why field numbers in Protobuf?**

<details><summary>Answer</summary>

Fields are told apart by them in the binary format; this is the basis of compatibility.

</details>

**6. What kinds of streams are there in gRPC?**

<details><summary>Answer</summary>

Server, client, bidirectional.

</details>

**7. Why does gRPC require HTTP/2?**

<details><summary>Answer</summary>

It needs multiplexing and trailers.

</details>

**8. What is a deadline?**

<details><summary>Answer</summary>

A term after which a call is cancelled on the client and the server.

</details>

**9. Are groups restored after reconnection?**

<details><summary>Answer</summary>

No, you have to join again.

</details>

**10. What does a client see on an exception in a hub?**

<details><summary>Answer</summary>

A general message, except for a `HubException`.

</details>

## Cheat sheet

| Task | Solution |
|---|---|
| an event feed | SSE |
| a chat | SignalR |
| calls between services | gRPC |
| some of the clients | groups |

## Related materials

- [Messaging patterns](../../../rabbitmq/overview.en.md)

## Sources

- [ASP.NET Core: SignalR scaling](https://learn.microsoft.com/en-us/aspnet/core/signalr/scale?view=aspnetcore-11.0)
- [gRPC: Core concepts](https://grpc.io/docs/what-is-grpc/core-concepts/)
