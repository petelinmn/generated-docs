---
title: "07 · MCP servers and clients"
lang: en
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

# 07 · MCP servers and clients

🌐 [Русский](overview.ru.md) · **English**

> MCP (Model Context Protocol) is a common protocol by which any application with a model connects someone else's tools, documents and prompt templates.

## In brief

The module is about giving the tools of the shop to any assistant and connecting the tools of others.

## Key ideas

- A server publishes tools, resources and prompts; a client lives inside the application with a model.
- `McpClientTool` is an `AIFunction`: the tools of a server are immediately suitable for `IChatClient`.
- stdio is a server as a child process, HTTP is a server for many.
- Permissions are checked by the server from the caller's identity, not by the model.
- Someone else's server is someone else's code and text: it is trusted deliberately.

## Minimal example

The server and the client are two files.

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

## When to use it and when not

| Task | Choice |
|---|---|
| different applications need the tools | MCP |
| only this application needs the tool | an in-process `AIFunction` |
| an ordinary program calls a service | REST or gRPC |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | a server with a tool, a client, the server's tools in `IChatClient` |
| [2. Advanced](advanced.en.md) | HTTP and permissions, resources and prompts, errors, a question to the user |
| [3. Expert](expert.en.md) | reference, sessions and protocol versions, filters, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn dotnet-ai 07-mcp level 5` |
| 6. Tests | not created yet — `/learn dotnet-ai 07-mcp level 6` |

## Related materials

- [MCP](../../../llm/modules/09-mcp/overview.en.md)
- [Claude](../../../claude/overview.en.md)
- [ASP.NET Core](../../../aspnet-core/overview.en.md)
