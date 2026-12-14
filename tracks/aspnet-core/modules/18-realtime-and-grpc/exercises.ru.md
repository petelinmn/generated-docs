---
title: "Упражнения: SignalR и gRPC"
lang: ru
track: aspnet-core
kind: module
doc: exercises
slug: 18-realtime-and-grpc
part: 3
tags: [aspnet-core, signalr, grpc, server-sent-events, websockets]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Упражнения: SignalR и gRPC

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 SSE с идентификаторами

**Задача:** отдай два события с `id`, чтобы клиент мог продолжить после обрыва.

**Ожидаемый результат:**

```text
data: news 1
id: 1

data: news 2
id: 2
```

<details><summary>Подсказка</summary>

`SseItem<T>` с `EventId`.

</details>

<details><summary>Решение</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using System.Net.ServerSentEvents;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/feed", () => TypedResults.ServerSentEvents(Feed()));

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine((await http.GetStringAsync("/feed")).Replace("\r", "").TrimEnd());
await app.StopAsync();

static async IAsyncEnumerable<SseItem<string>> Feed()
{
    for (var i = 1; i <= 2; i++)
    {
        await Task.Delay(10);
        yield return new SseItem<string>($"news {i}") { EventId = i.ToString() };
    }
}
```

</details>

## 2. 🟡 Отправка вне хаба

**Задача:** `POST /notify` рассылает сообщение всем клиентам хаба.

**Ожидаемый результат:**

```text
deploy
```

<details><summary>Подсказка</summary>

`IHubContext<T>`.

</details>

<details><summary>Решение</summary>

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

app.MapHub<Notifications>("/n");
app.MapPost("/notify/{text}", (string text, IHubContext<Notifications> hub) => hub.Clients.All.SendAsync("note", text));

await app.StartAsync();
await using var connection = new HubConnectionBuilder().WithUrl(app.Urls.First() + "/n").Build();
var received = new TaskCompletionSource<string>();
connection.On<string>("note", received.SetResult);
await connection.StartAsync();

using var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
await http.PostAsync("/notify/deploy", null);
Console.WriteLine(await received.Task);
await app.StopAsync();

class Notifications : Hub;
```

</details>

## 3. 🟡 Потоковый метод хаба

**Задача:** хаб отдаёт числа по одному, клиент читает `await foreach`.

**Ожидаемый результат:**

```text
1
2
3
```

<details><summary>Подсказка</summary>

Метод хаба возвращает `IAsyncEnumerable<int>`, клиент вызывает `StreamAsync`.

</details>

<details><summary>Решение</summary>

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

app.MapHub<Numbers>("/n");

await app.StartAsync();
await using var connection = new HubConnectionBuilder().WithUrl(app.Urls.First() + "/n").Build();
await connection.StartAsync();
await foreach (var i in connection.StreamAsync<int>("Count", 3))
    Console.WriteLine(i);
await app.StopAsync();

class Numbers : Hub
{
    public async IAsyncEnumerable<int> Count(int to)
    {
        for (var i = 1; i <= Math.Min(to, 100); i++)
        {
            await Task.Delay(10);
            yield return i;
        }
    }
}
```

</details>
