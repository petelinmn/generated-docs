---
title: "07 · MCP-серверы и клиенты: базовая теория"
lang: ru
track: dotnet-ai
kind: module
doc: basics
slug: 07-mcp
part: 2
tags: [dotnet, llm, mcp, tool-calling, authorization]
versions: ".NET 11; ModelContextProtocol 2.5; MCP 2026-07-28"
status: draft
updated: 2027-01-01
---

# 07 · MCP-серверы и клиенты: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [вызов инструментов](../03-tool-calling/overview.ru.md), [протокол MCP](../../../llm/modules/09-mcp/overview.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Помощник на сайте умеет искать заказ. Теперь того же хотят сотрудники в своём редакторе и бот в рабочем чате. Писать инструмент трижды не хочется. Протокол MCP отделяет инструменты от приложения: сервер один, а подключается к нему кто угодно. После модуля читатель умеет:

- написать MCP-сервер на C#;
- подключиться к нему и вызвать инструмент;
- отдать инструменты сервера модели.

## Модель: розетка

До розеток каждый прибор подключали своими проводами. Розетка — договор: завод делает вилку, строитель — розетку, и они подходят друг другу. MCP — такая розетка между приложением с моделью и источником возможностей.

```mermaid
flowchart LR
  subgraph app["приложение"]
    M["модель"] --- C1["клиент MCP"]
    M --- C2["клиент MCP"]
  end
  C1 -- stdio --> S1["сервер заказов"]
  C2 -- HTTP --> S2["сервер доставки"]
```

Сервер предлагает три вида возможностей:

| Вид | Кто решает использовать | Пример |
|---|---|---|
| инструмент (tool) | модель | найти заказ |
| ресурс (resource) | приложение | текст правил возврата |
| промпт (prompt) | пользователь | «написать вежливый ответ» |

## Сервер

Создайте папку и два файла в ней.

`server.cs`:

```csharp
#:package ModelContextProtocol@2.5.0
#:package Microsoft.Extensions.Hosting@11.0.0
#:property PublishAot=false
using System.ComponentModel;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;

var builder = Host.CreateApplicationBuilder(args);
builder.Logging.AddConsole(o => o.LogToStandardErrorThreshold = LogLevel.Trace);   // stdout belongs to the protocol
builder.Services.AddMcpServer().WithStdioServerTransport().WithTools<OrderTools>();
await builder.Build().RunAsync();

[McpServerToolType]
public sealed class OrderTools
{
    [McpServerTool(Name = "find_order", ReadOnly = true), Description("Finds an order of the shop by its number")]
    public static string FindOrder([Description("The number, for example 1042")] int id) =>
        id == 1042 ? "on its way, arrives tomorrow" : "no such order";
}
```

- `[McpServerTool]` помечает метод, `Description` описывает его модели — как в [модуле 03](../03-tool-calling/overview.ru.md).
- `WithStdioServerTransport` означает: сервер общается через стандартный ввод и вывод. Поэтому **печатать в консоль нельзя**: журнал отправлен в поток ошибок.

## Клиент

`client.cs`:

```csharp
#:package ModelContextProtocol@2.5.0
#:property PublishAot=false
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

await using McpClient client = await McpClient.CreateAsync(new StdioClientTransport(new()
{
    Name = "tea shop",
    Command = "dotnet",
    Arguments = ["server/server.dll"],                      // the client starts the server itself
}));

foreach (McpClientTool tool in await client.ListToolsAsync())
    Console.WriteLine($"{tool.Name}: {tool.Description}");

CallToolResult result = await client.CallToolAsync("find_order", new Dictionary<string, object?> { ["id"] = 1042 });
Console.WriteLine(result.Content.OfType<TextContentBlock>().First().Text);
```

```bash
dotnet build server.cs -o server -v quiet > build.log   # once after every change of the server
dotnet run client.cs
```

```text
find_order: Finds an order of the shop by its number
on its way, arrives tomorrow
```

- Первая команда собирает сервер, вторая запускает клиента.
- Клиент сам запустил сервер как дочерний процесс и остановит его при `DisposeAsync`.
- `ListToolsAsync` спросил, что сервер умеет; `CallToolAsync` вызвал инструмент без всякой модели. Так удобно проверять сервер.

Тот же сервер подключается к готовым программам: в настройках Visual Studio Code, Claude Code и других указывают ту же команду запуска.

## Инструменты сервера и модель

В этом примере сервер и клиент живут в одном процессе. Понадобятся два вспомогательных файла.

<details>
<summary>Файлы `FakeChatClient.cs` (из модуля 01) и `InMemory.cs`</summary>


`FakeChatClient.cs`:

```csharp
using System.Runtime.CompilerServices;
using Microsoft.Extensions.AI;

/// <summary>A model without a network: the answer is computed by your function.</summary>
public sealed class FakeChatClient(Func<IList<ChatMessage>, ChatOptions?, ChatMessage> reply) : IChatClient
{
    public Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default) =>
        Task.FromResult(new ChatResponse(reply([.. messages], options)));

    public async IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var message = reply([.. messages], options);
        if (message.Text.Length == 0)                       // a tool call comes in one piece
        {
            yield return new ChatResponseUpdate(message.Role, message.Contents);
            yield break;
        }
        foreach (var word in message.Text.Split(' '))
        {
            await Task.Delay(1, cancellationToken);
            yield return new ChatResponseUpdate(ChatRole.Assistant, word + " ");
        }
    }

    public object? GetService(Type serviceType, object? serviceKey = null) =>
        serviceKey is null && serviceType.IsInstanceOfType(this) ? this : null;

    public void Dispose() { }
}
```

`InMemory.cs`:

```csharp
using System.IO.Pipelines;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;

/// <summary>A server and a client in one process: convenient for examples and tests.</summary>
public static class InMemory
{
    public static async Task<McpClient> ConnectAsync(McpServerOptions server, McpClientOptions? client = null)
    {
        Pipe toServer = new(), toClient = new();
        var running = McpServer.Create(new StreamServerTransport(
            toServer.Reader.AsStream(), toClient.Writer.AsStream()), server);
        _ = running.RunAsync();
        return await McpClient.CreateAsync(new StreamClientTransport(
            toServer.Writer.AsStream(), toClient.Reader.AsStream()), client);
    }
}
```


</details>

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:package ModelContextProtocol@2.5.0
#:property PublishAot=false
#:include FakeChatClient.cs
#:include InMemory.cs
using Microsoft.Extensions.AI;
using ModelContextProtocol.Client;
using ModelContextProtocol.Server;

await using McpClient mcp = await InMemory.ConnectAsync(new()
{
    ToolCollection = [McpServerTool.Create((int id) => "on its way", new() { Name = "find_order", Description = "Finds an order" })],
});
IList<McpClientTool> tools = await mcp.ListToolsAsync();

using IChatClient client = new FakeChatClient((messages, options) => messages[^1].Role == ChatRole.Tool
        ? new(ChatRole.Assistant, "The order is on its way.")
        : new(ChatRole.Assistant, [new FunctionCallContent("1", options!.Tools![0].Name, new Dictionary<string, object?> { ["id"] = 1042 })]))
    .AsBuilder().UseFunctionInvocation().Build();

ChatResponse response = await client.GetResponseAsync("Where is order 1042?", new() { Tools = [.. tools] });
Console.WriteLine(response.Text);
Console.WriteLine(tools[0] is AIFunction);
```

```text
The order is on its way.
True
```

`McpClientTool` наследует `AIFunction`, поэтому цикл вызова из модуля 03 работает без изменений. Модель просит `find_order`, слой вызывает инструмент, клиент MCP передаёт вызов серверу.

## Когда использовать

**Подходит:**

- одни и те же возможности нужны нескольким приложениям или командам;
- хочется подключить готовый сервер: GitHub, базу, браузер;
- инструменты выпускает другая команда по своему графику.

**Не подходит, лучше взять другое:**

- одно приложение, свой код → `AIFunctionFactory`: быстрее и без второго процесса;
- вызывает не модель, а программа → REST;
- большой поток данных → прямой доступ к хранилищу.

| | `AIFunction` | MCP stdio | MCP HTTP |
|---|---|---|---|
| где выполняется | в процессе | дочерний процесс | удалённый сервер |
| кому доступен | приложению | пользователю компьютера | многим |
| вход и права | приложение | права пользователя | токен |

## Попробуйте сами

<details>
<summary>Добавьте в `FindOrder` строку `Console.WriteLine("hi")`. Что будет с клиентом?</summary>


В поток протокола попадёт посторонняя строка. Клиент её, скорее всего, пропустит, но полагаться на это нельзя: вывод принадлежит протоколу.


</details>

<details>
<summary>Запросите заказ 7. Это ошибка?</summary>


Нет, инструмент вернёт «no such order»: обычный результат, понятный модели.


</details>

<details>
<summary>Остановите клиента. Что станет с сервером?</summary>


Он завершится: поток ввода закрыт. Дочерний процесс живёт, пока жив клиент.


</details>

## Ошибки новичка

- ❌ `Console.WriteLine` в stdio-сервере → ✅ журнал в поток ошибок.
- ❌ Отдать через MCP всё API магазина → ✅ несколько инструментов под задачи.
- ❌ Подключить первый найденный сервер → ✅ проверить автора: он выполняется с вашими правами.
- ❌ Создавать клиента на каждый вызов → ✅ один клиент на время работы.

## Итоги

- Сервер публикует возможности, клиент их находит и вызывает.
- Инструменты сервера подходят `IChatClient` без переделки.
- stdio — для своего компьютера, HTTP — для многих.

**Дальше:** инструментов всё больше, а помощник по-прежнему отвечает на один вопрос за раз. Как дать ему задачу, роль и память — [модуль 08](../08-agents/overview.ru.md).

## Связанные материалы

- [MCP](../../../llm/modules/09-mcp/overview.ru.md)
- [Claude](../../../claude/overview.ru.md)
- [ASP.NET Core](../../../aspnet-core/overview.ru.md)

## Источники

- [Get started with .NET AI and MCP](https://learn.microsoft.com/dotnet/ai/get-started-mcp)
- [MCP C# SDK: Getting started](https://csharp.sdk.modelcontextprotocol.io/concepts/getting-started.html)
