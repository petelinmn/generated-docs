---
title: "Упражнения: 07 · MCP-серверы и клиенты"
lang: ru
track: dotnet-ai
kind: module
doc: exercises
slug: 07-mcp
part: 2
tags: [dotnet, llm, mcp, tool-calling, authorization]
versions: ".NET 11; ModelContextProtocol 2.5; MCP 2026-07-28"
status: draft
updated: 2027-01-01
---

# Упражнения: 07 · MCP-серверы и клиенты

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Файл `InMemory.cs` — из [базовой теории](basics.ru.md#инструменты-сервера-и-модель).

## 1. Остаток чая

**Задача:** инструмент `stock` возвращает объект с остатком, а для неизвестного чая — понятную ошибку со списком известных.

<details>
<summary>Подсказка</summary>


`UseStructuredContent` и `McpException`.


</details>

<details>
<summary>Решение</summary>


`app.cs`:

```csharp
#:package ModelContextProtocol@2.5.0
#:property PublishAot=false
#:include InMemory.cs
using ModelContextProtocol;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
Dictionary<string, int> stock = new() { ["sencha"] = 7, ["puer"] = 0 };
await using var client = await InMemory.ConnectAsync(new()
{
    ToolCollection =
    [
        McpServerTool.Create((string tea) => stock.TryGetValue(tea, out var left)
                ? new StockAnswer(tea, left)
                : throw new McpException($"Unknown tea '{tea}'. Known: {string.Join(", ", stock.Keys)}."),
            new() { Name = "stock", ReadOnly = true, UseStructuredContent = true }),
    ],
});
foreach (var tea in new[] { "sencha", "coffee" })
{
    var result = await client.CallToolAsync("stock", new Dictionary<string, object?> { ["tea"] = tea });
    Console.WriteLine(result.IsError is true ? ((TextContentBlock)result.Content[0]).Text : result.StructuredContent?.ToString());
}

record StockAnswer(string Tea, int Left);
```

```text
{"tea":"sencha","left":7}
An error occurred invoking 'stock': Unknown tea 'coffee'. Known: sencha, puer.
```


</details>

## 2. Список разрешённых

**Задача:** чужой сервер предлагает три инструмента. Отдайте модели только два разрешённых по имени.

<details>
<summary>Подсказка</summary>


Фильтруйте результат `ListToolsAsync`. Новый инструмент сервера не должен появиться сам.


</details>

<details>
<summary>Решение</summary>


`app.cs`:

```csharp
#:package ModelContextProtocol@2.5.0
#:property PublishAot=false
#:include InMemory.cs
using ModelContextProtocol;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
McpServerTool Tool(string name, bool readOnly) =>
    McpServerTool.Create(() => "ok", new() { Name = name, ReadOnly = readOnly });
await using var client = await InMemory.ConnectAsync(new()
{
    ToolCollection = [Tool("find_order", true), Tool("stock", true), Tool("delete_order", false)],
});

HashSet<string> allowed = ["find_order", "stock"];
var tools = (await client.ListToolsAsync()).Where(t => allowed.Contains(t.Name)).ToList();
Console.WriteLine(string.Join(", ", tools.Select(t => t.Name)));
```

```text
find_order, stock
```

Список разрешённых надёжнее списка запрещённых: неизвестное закрыто по умолчанию.


</details>

## 3. Два `search`

**Задача:** два сервера предлагают инструмент с одним именем. Подключите оба.

<details>
<summary>Подсказка</summary>


`WithName` меняет имя только у клиента.


</details>

<details>
<summary>Решение</summary>


`app.cs`:

```csharp
#:package ModelContextProtocol@2.5.0
#:property PublishAot=false
#:include InMemory.cs
using ModelContextProtocol;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
await using var delivery = await InMemory.ConnectAsync(new()
    { ToolCollection = [McpServerTool.Create(() => "a parcel", new() { Name = "search" })] });
await using var docs = await InMemory.ConnectAsync(new()
    { ToolCollection = [McpServerTool.Create(() => "a document", new() { Name = "search" })] });

List<McpClientTool> tools =
[
    .. (await delivery.ListToolsAsync()).Select(t => t.WithName($"delivery_{t.Name}")),
    .. (await docs.ListToolsAsync()).Select(t => t.WithName($"docs_{t.Name}")),
];
foreach (var tool in tools)
    Console.WriteLine($"{tool.Name}: {(await tool.CallAsync()).Content.OfType<TextContentBlock>().First().Text}");
```

```text
delivery_search: a parcel
docs_search: a document
```


</details>

## 4. Ход загрузки

**Задача:** загрузка каталога идёт постранично. Покажите клиенту ход работы.

<details>
<summary>Подсказка</summary>


Параметр `IProgress<ProgressNotificationValue>` заполнит библиотека.


</details>

<details>
<summary>Решение</summary>


`app.cs`:

```csharp
#:package ModelContextProtocol@2.5.0
#:property PublishAot=false
#:include InMemory.cs
using ModelContextProtocol;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
var import = McpServerTool.Create(async (IProgress<ProgressNotificationValue> progress, int pages) =>
{
    for (var page = 1; page <= pages; page++)
    {
        await Task.Delay(20);
        progress.Report(new() { Progress = page, Total = pages, Message = $"page {page}" });
    }
    return $"{pages} pages loaded";
}, new() { Name = "import_catalog" });

await using var client = await InMemory.ConnectAsync(new() { ToolCollection = [import] });
var result = await client.CallToolAsync("import_catalog", new Dictionary<string, object?> { ["pages"] = 3 },
    progress: new Printer());
Console.WriteLine(((TextContentBlock)result.Content[0]).Text);

sealed class Printer : IProgress<ProgressNotificationValue>
{
    public void Report(ProgressNotificationValue value) => Console.WriteLine($"{value.Progress} of {value.Total}: {value.Message}");
}
```

```text
1 of 3: page 1
2 of 3: page 2
3 of 3: page 3
3 pages loaded
```


</details>
