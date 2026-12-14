---
title: "SignalR and gRPC"
lang: en
track: aspnet-core
kind: module
doc: overview
slug: 18-realtime-and-grpc
part: 3
levels: [1, 2, 3, 4]
tags: [aspnet-core, signalr, grpc, server-sent-events, websockets]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# SignalR and gRPC

🌐 [Русский](overview.ru.md) · **English**

## In short

Plain HTTP only answers a request. For updates from the server there are Server-Sent Events (a one-way stream) and SignalR (two-way communication over WebSocket). gRPC is calls by a strict Protocol Buffers contract over HTTP/2, usually between services.

## Key ideas

- SSE is the simplest when the client only needs to receive.
- A SignalR hub calls client methods, and a client calls hub methods.
- Groups deliver a message to some of the clients.
- gRPC generates code from a `.proto` and supports streams.
- Long-lived connections complicate scaling.

## Minimal example

```csharp
app.MapHub<ChatHub>("/chat");

public class ChatHub : Hub
{
    public Task Send(string text) => Clients.All.SendAsync("message", text);
}
```

## When to use it and when not

- ✅ SignalR for chats, notifications, collaboration; gRPC for fast internal calls.
- ❌ For rare updates ordinary polling is enough; gRPC does not work from a browser directly (gRPC-Web is needed).

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | a SignalR hub, a client, SSE |
| [2. Advanced theory](advanced.en.md) | groups, a gRPC service and streams |
| [3. Expert theory](expert.en.md) | scaling, choosing a transport, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn aspnet-core 18-realtime-and-grpc level 5` |
| 6. Tests | not created yet — `/learn aspnet-core 18-realtime-and-grpc level 6` |

## Related materials

- Prerequisites: [04 · Minimal APIs](../04-minimal-apis/overview.en.md), [16 · Kestrel and protocols](../16-kestrel-and-protocols/overview.en.md)
- Recipes: [SignalR](../../../csharp/recipes/signalr-realtime/overview.en.md), [gRPC](../../../csharp/recipes/grpc-service/overview.en.md)
- Next step: [19 · Deployment and observability](../19-deployment-and-observability/overview.en.md)
