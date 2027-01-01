---
title: "07 · MCP-серверы и клиенты"
lang: ru
track: dotnet-ai
kind: module
doc: overview
slug: 07-mcp
part: 2
levels: [1, 2, 3, 4]
tags: [dotnet, llm, mcp, tool-calling, authorization]
versions: ".NET 11; ModelContextProtocol 2.5; MCP 2026-07-28"
status: draft
updated: 2027-01-01
---

# 07 · MCP-серверы и клиенты

🌐 **Русский** · [English](overview.en.md)

> MCP (Model Context Protocol) — общий протокол, по которому любое приложение с моделью подключает чужие инструменты, документы и заготовки промптов.

## Коротко

Модуль о том, как отдать инструменты магазина любому помощнику и как подключить чужие.

## Ключевые идеи

- Сервер публикует инструменты, ресурсы и промпты; клиент живёт внутри приложения с моделью.
- `McpClientTool` — это `AIFunction`: инструменты сервера сразу годятся для `IChatClient`.
- stdio — сервер как дочерний процесс, HTTP — сервер для многих.
- Права проверяет сервер по личности вызывающего, а не модель.
- Чужой сервер — чужой код и чужой текст: доверяют ему осознанно.

## Минимальный пример

Сервер и клиент — два файла.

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

## Когда использовать и когда нет

| Задача | Выбор |
|---|---|
| инструменты нужны разным приложениям | MCP |
| инструмент нужен только этому приложению | `AIFunction` в процессе |
| обычная программа вызывает сервис | REST или gRPC |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | сервер с инструментом, клиент, инструменты сервера в `IChatClient` |
| [2. Продвинутая теория](advanced.ru.md) | HTTP и права, ресурсы и промпты, ошибки, вопрос пользователю |
| [3. Экспертная теория](expert.ru.md) | справочник, сеансы и версии протокола, фильтры, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn dotnet-ai 07-mcp level 5` |
| 6. Тесты | пока не создан — `/learn dotnet-ai 07-mcp level 6` |

## Связанные материалы

- [MCP](../../../llm/modules/09-mcp/overview.ru.md)
- [Claude](../../../claude/overview.ru.md)
- [ASP.NET Core](../../../aspnet-core/overview.ru.md)
