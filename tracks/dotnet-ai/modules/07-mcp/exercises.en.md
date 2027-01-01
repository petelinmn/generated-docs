---
title: "Exercises: 07 · MCP servers and clients"
lang: en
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

# Exercises: 07 · MCP servers and clients

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers. The file `InMemory.cs` is from the [basics](basics.en.md#the-tools-of-a-server-and-a-model).

## 1. The stock of tea

**Task:** the tool `stock` returns an object with the stock, and for an unknown tea a clear error with the list of known ones.

<details>
<summary>Hint</summary>


`UseStructuredContent` and `McpException`.


</details>

<details>
<summary>Solution</summary>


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

## 2. A list of allowed tools

**Task:** someone else's server offers three tools. Give the model only two allowed by name.

<details>
<summary>Hint</summary>


Filter the result of `ListToolsAsync`. A new tool of the server must not appear by itself.


</details>

<details>
<summary>Solution</summary>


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

A list of allowed is more reliable than a list of forbidden: the unknown is closed by default.


</details>

## 3. Two `search` tools

**Task:** two servers offer a tool with the same name. Connect both.

<details>
<summary>Hint</summary>


`WithName` changes the name only at the client.


</details>

<details>
<summary>Solution</summary>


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

## 4. The progress of a load

**Task:** a catalog is loaded page by page. Show the progress to the client.

<details>
<summary>Hint</summary>


The parameter `IProgress<ProgressNotificationValue>` will be filled by the library.


</details>

<details>
<summary>Solution</summary>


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
