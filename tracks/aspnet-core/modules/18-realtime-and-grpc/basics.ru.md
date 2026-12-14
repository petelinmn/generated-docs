---
title: "SignalR и gRPC: базовая теория"
lang: ru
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

# SignalR и gRPC: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** HTTP, `async`/`await` · **Время:** ~1,5 ч

## Зачем это нужно

Сообщить клиенту о новом событии, не заставляя его спрашивать каждую секунду.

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

Это обычный HTTP-ответ, который не заканчивается. Браузерный `EventSource` сам переподключается.

## Хаб SignalR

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

SignalR выбирает транспорт сам: WebSocket, а если он недоступен — SSE или long polling.

## Ошибки новичка

- ❌ Хранить состояние в полях хаба: экземпляр создаётся на каждый вызов.
- ❌ Подписаться через `On` после того, как сообщения уже начали приходить.

## Связанные материалы

- [Рецепт: SignalR](../../../csharp/recipes/signalr-realtime/basics.ru.md)

## Источники

- [ASP.NET Core: SignalR introduction](https://learn.microsoft.com/en-us/aspnet/core/signalr/introduction?view=aspnetcore-11.0)
- [ASP.NET Core: Server-sent events](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis/responses?view=aspnetcore-11.0)
