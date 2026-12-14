---
title: "SignalR и gRPC: экспертная теория"
lang: ru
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

# SignalR и gRPC: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

SignalR после согласования (`negotiate`) держит одно соединение и передаёт сообщения протоколом JSON или MessagePack. gRPC — это HTTP/2: каждый вызов — отдельный поток, тело из сообщений Protobuf с префиксом длины, статус в трейлерах.

```mermaid
sequenceDiagram
    Client->>Hub: negotiate
    Client->>Hub: WebSocket upgrade
    Client->>Hub: invoke Send
    Hub-->>Client: message
```

## Справочник

| | SSE | SignalR | gRPC |
|---|---|---|---|
| Направление | сервер → клиент | в обе стороны | вызовы и потоки |
| Формат | текст | JSON, MessagePack | Protobuf |
| Из браузера | да | да, с клиентом | только gRPC-Web |
| Переподключение | встроено в `EventSource` | настраивается | своё |

Масштабирование SignalR: backplane ([Redis](../../../redis/overview.ru.md)) или Azure SignalR Service; без WebSocket нужны липкие сессии. В .NET 11 появилось обновление аутентификации на живом соединении и отмена вызовов методов хаба токеном клиента.

## Подвохи

### Исключение в хабе не доходит до клиента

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

Клиенту доходит только текст `HubException`; подробности остальных исключений скрыты, пока не включён `EnableDetailedErrors`.

## Компромиссы и альтернативы

- Опрос проще всего и хорошо кэшируется, но расточителен при частых событиях.
- Чистые WebSocket дают полный контроль и не дают групп, переподключения и RPC.
- gRPC быстрее и строже REST, но хуже читается и отлаживается.

## Вопросы с собеседований

**1. SSE или WebSocket?**

<details><summary>Ответ</summary>

SSE — только от сервера, поверх обычного HTTP; WebSocket — в обе стороны.

</details>

**2. Что такое хаб?**

<details><summary>Ответ</summary>

Класс с методами, которые вызывает клиент, и доступом к клиентам.

</details>

**3. Сколько живёт экземпляр хаба?**

<details><summary>Ответ</summary>

Один вызов.

</details>

**4. Как масштабировать SignalR?**

<details><summary>Ответ</summary>

Backplane или управляемый сервис.

</details>

**5. Зачем номера полей в Protobuf?**

<details><summary>Ответ</summary>

По ним различают поля в двоичном формате; это основа совместимости.

</details>

**6. Какие виды потоков в gRPC?**

<details><summary>Ответ</summary>

Серверный, клиентский, двусторонний.

</details>

**7. Почему gRPC требует HTTP/2?**

<details><summary>Ответ</summary>

Нужны мультиплексирование и трейлеры.

</details>

**8. Что такое дедлайн?**

<details><summary>Ответ</summary>

Срок, после которого вызов отменяется на клиенте и сервере.

</details>

**9. Восстанавливаются ли группы после переподключения?**

<details><summary>Ответ</summary>

Нет, нужно вступить заново.

</details>

**10. Что видит клиент при исключении в хабе?**

<details><summary>Ответ</summary>

Общее сообщение, кроме `HubException`.

</details>

## Шпаргалка

| Задача | Решение |
|---|---|
| лента событий | SSE |
| чат | SignalR |
| вызовы между сервисами | gRPC |
| часть клиентов | группы |

## Связанные материалы

- [Паттерны сообщений](../../../rabbitmq/overview.ru.md)

## Источники

- [ASP.NET Core: SignalR scaling](https://learn.microsoft.com/en-us/aspnet/core/signalr/scale?view=aspnetcore-11.0)
- [gRPC: Core concepts](https://grpc.io/docs/what-is-grpc/core-concepts/)
