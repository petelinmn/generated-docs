---
title: "07 · MCP servers and clients: basics"
lang: en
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

# 07 · MCP servers and clients: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [tool calling](../03-tool-calling/overview.en.md), [the MCP protocol](../../../llm/modules/09-mcp/overview.en.md) · **Time:** ~1 h

## What this module is about

The assistant on the site can find an order. Now the employees want the same in their editor, and so does a bot in the work chat. Nobody wants to write the tool three times. The MCP protocol separates tools from an application: there is one server, and anyone connects to it. After the module the reader can:

- write an MCP server in C#;
- connect to it and call a tool;
- give the tools of a server to a model.

## Model: a power socket

Before sockets every appliance was connected with its own wires. A socket is an agreement: a factory makes the plug, a builder makes the socket, and they fit each other. MCP is such a socket between an application with a model and a source of capabilities.

```mermaid
flowchart LR
  subgraph app["application"]
    M["model"] --- C1["MCP client"]
    M --- C2["MCP client"]
  end
  C1 -- stdio --> S1["orders server"]
  C2 -- HTTP --> S2["delivery server"]
```

A server offers three kinds of capabilities:

| Kind | Who decides to use it | Example |
|---|---|---|
| a tool | the model | find an order |
| a resource | the application | the text of the return rules |
| a prompt | the user | "write a polite answer" |

## The server

Create a folder and two files in it.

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

- `[McpServerTool]` marks a method, `Description` describes it to the model, as in [module 03](../03-tool-calling/overview.en.md).
- `WithStdioServerTransport` means that the server talks through standard input and output. That is why **printing to the console is forbidden**: the log is sent to the error stream.

## The client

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

- The first command builds the server, the second one runs the client.
- The client started the server itself as a child process and will stop it on `DisposeAsync`.
- `ListToolsAsync` asked what the server can do; `CallToolAsync` called a tool without any model. This is a convenient way to check a server.

The same server is connected to ready-made programs: the settings of Visual Studio Code, Claude Code and others take the same start command.

## The tools of a server and a model

In this example the server and the client live in one process. Two helper files are needed.

<details>
<summary>The files `FakeChatClient.cs` (from module 01) and `InMemory.cs`</summary>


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

`McpClientTool` inherits `AIFunction`, so the call loop from module 03 works unchanged. The model asks for `find_order`, the layer calls the tool, the MCP client passes the call to the server.

## When to use it

**Suitable:**

- the same capabilities are needed by several applications or teams;
- you want to connect a ready-made server: GitHub, a database, a browser;
- the tools are released by another team on its own schedule.

**Not suitable, better take something else:**

- one application, your own code → `AIFunctionFactory`: faster and without a second process;
- the caller is a program and not a model → REST;
- a large stream of data → direct access to the storage.

| | `AIFunction` | MCP stdio | MCP HTTP |
|---|---|---|---|
| where it runs | in the process | a child process | a remote server |
| who can use it | the application | the user of the computer | many |
| sign-in and permissions | the application | the user's permissions | a token |

## Try it yourself

<details>
<summary>Add the line `Console.WriteLine("hi")` to `FindOrder`. What will happen to the client?</summary>


A foreign line will get into the protocol stream. The client will most likely skip it, but this cannot be relied upon: the output belongs to the protocol.


</details>

<details>
<summary>Request order 7. Is it an error?</summary>


No, the tool will return "no such order": an ordinary result that a model understands.


</details>

<details>
<summary>Stop the client. What will happen to the server?</summary>


It will finish: the input stream is closed. The child process lives as long as the client does.


</details>

## Beginner mistakes

- ❌ `Console.WriteLine` in a stdio server → ✅ the log goes to the error stream.
- ❌ Giving the whole API of the shop through MCP → ✅ a few tools made for tasks.
- ❌ Connecting the first server found → ✅ check the author: it runs with your permissions.
- ❌ Creating a client for every call → ✅ one client for the whole time of work.

## Summary

- A server publishes capabilities, a client finds and calls them.
- The tools of a server suit `IChatClient` without changes.
- stdio is for your own computer, HTTP is for many.

**Next:** there are more and more tools, but the assistant still answers one question at a time. How to give it a task, a role and a memory is in [module 08](../08-agents/overview.en.md).

## Related materials

- [MCP](../../../llm/modules/09-mcp/overview.en.md)
- [Claude](../../../claude/overview.en.md)
- [ASP.NET Core](../../../aspnet-core/overview.en.md)

## Sources

- [Get started with .NET AI and MCP](https://learn.microsoft.com/dotnet/ai/get-started-mcp)
- [MCP C# SDK: Getting started](https://csharp.sdk.modelcontextprotocol.io/concepts/getting-started.html)
