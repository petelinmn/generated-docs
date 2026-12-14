---
title: "SignalR and gRPC: basics"
lang: en
track: aspnet-core
kind: module
doc: basics
slug: 18-realtime-and-grpc
part: 3
tags: [aspnet-core, signalr, grpc, server-sent-events, websockets]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# SignalR and gRPC: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** HTTP, `async`/`await` · **Time:** ~1.5 h

## Why you need this

To tell a client about a new event without making it ask every second.

## Server-Sent Events

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/events", () => TypedResults.ServerSentEvents(Events(), eventType: "tick"));

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine((await http.GetStringAsync("/events")).Replace("\r", "").TrimEnd());
await app.StopAsync();

static async IAsyncEnumerable<int> Events()
{
    for (var i = 1; i <= 2; i++)
    {
        await Task.Delay(10);
        yield return i;
    }
}
```

```text
event: tick
data: 1

event: tick
data: 2
```

This is an ordinary HTTP response that does not end. The browser's `EventSource` reconnects by itself.

## A SignalR hub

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

app.MapHub<ChatHub>("/chat");

await app.StartAsync();
await using var connection = new HubConnectionBuilder().WithUrl(app.Urls.First() + "/chat").Build();
var received = new TaskCompletionSource<string>();
connection.On<string>("message", text => received.SetResult(text));
await connection.StartAsync();

await connection.InvokeAsync("Send", "hello");
Console.WriteLine(await received.Task);
Console.WriteLine(await connection.InvokeAsync<int>("Length", "hello"));
await app.StopAsync();

class ChatHub : Hub
{
    public Task Send(string text) => Clients.All.SendAsync("message", text);
    public int Length(string text) => text.Length;
}
```

```text
hello
5
```

SignalR chooses the transport itself: WebSocket, and if it is unavailable SSE or long polling.

## Beginner mistakes

- ❌ Keeping state in hub fields: an instance is created for every call.
- ❌ Subscribing with `On` after messages have already started arriving.

## Related materials

- [Recipe: SignalR](../../../csharp/recipes/signalr-realtime/basics.en.md)

## Sources

- [ASP.NET Core: SignalR introduction](https://learn.microsoft.com/en-us/aspnet/core/signalr/introduction?view=aspnetcore-11.0)
- [ASP.NET Core: Server-sent events](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis/responses?view=aspnetcore-11.0)
