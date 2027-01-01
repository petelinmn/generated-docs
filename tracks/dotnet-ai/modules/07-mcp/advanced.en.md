---
title: "07 · MCP servers and clients: advanced"
lang: en
track: dotnet-ai
kind: module
doc: advanced
slug: 07-mcp
part: 2
tags: [dotnet, llm, mcp, tool-calling, authorization]
versions: ".NET 11; ModelContextProtocol 2.5; MCP 2026-07-28"
status: draft
updated: 2027-01-01
---

# 07 · MCP servers and clients: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

The file `InMemory.cs` is from the [basics](basics.en.md#the-tools-of-a-server-and-a-model).

## A server over HTTP and permissions

`app.cs`:

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:package ModelContextProtocol.AspNetCore@2.5.0
#:property PublishAot=false
using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;

var builder = WebApplication.CreateSlimBuilder(args);
builder.Logging.ClearProviders();
builder.WebHost.UseUrls("http://127.0.0.1:0");              // a free port
builder.Services.AddAuthentication("demo").AddScheme<AuthenticationSchemeOptions, DemoTokens>("demo", null);
builder.Services.AddAuthorization();
builder.Services.AddMcpServer().WithHttpTransport().AddAuthorizationFilters().WithTools<ShopTools>();

var app = builder.Build();
app.UseAuthentication();
app.UseAuthorization();
app.MapMcp("/mcp").RequireAuthorization();
await app.StartAsync();

foreach (var token in new[] { "anna-token", "olga-token", "wrong" })
{
    try
    {
        await using var client = await McpClient.CreateAsync(new HttpClientTransport(new()
        {
            Endpoint = new($"{app.Urls.First()}/mcp"),
            AdditionalHeaders = new Dictionary<string, string> { ["Authorization"] = $"Bearer {token}" },
        }));
        var tools = string.Join(", ", (await client.ListToolsAsync()).Select(t => t.Name));
        var orders = (TextContentBlock)(await client.CallToolAsync("my_orders")).Content[0];
        Console.WriteLine($"{token}: {tools}; {orders.Text}");
    }
    catch (HttpRequestException error)
    {
        Console.WriteLine($"{token}: {error.StatusCode}");
    }
}
await app.StopAsync();

[McpServerToolType]
sealed class ShopTools
{
    [McpServerTool(Name = "my_orders", ReadOnly = true)]
    public static string MyOrders(ClaimsPrincipal user) => $"orders of {user.Identity!.Name}";

    [McpServerTool(Name = "refund", Destructive = true), Authorize(Roles = "employee")]
    public static string Refund(int id) => $"order {id} refunded";
}

// Two ready tokens instead of a real identity provider
sealed class DemoTokens(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        (string Name, string Role)? person = Request.Headers.Authorization.ToString() switch
        {
            "Bearer anna-token" => ("anna", "customer"),
            "Bearer olga-token" => ("olga", "employee"),
            _ => null,
        };
        if (person is not { } p)
            return Task.FromResult(AuthenticateResult.Fail("unknown token"));
        ClaimsIdentity identity = new([new(ClaimTypes.Name, p.Name), new(ClaimTypes.Role, p.Role)], "demo");
        return Task.FromResult(AuthenticateResult.Success(new(new(identity), "demo")));
    }
}
```

```text
anna-token: my_orders; orders of anna
olga-token: my_orders, refund; orders of olga
wrong: Unauthorized
```

- `MapMcp` publishes the server as an ASP.NET Core address; the sign-in and policies are ordinary.
- The `ClaimsPrincipal` parameter is filled by the library: it is not in the schema of the tool, and a model cannot replace the customer.
- `[Authorize]` together with `AddAuthorizationFilters` hides `refund` from Anna's list and forbids the call.
- Without a right token the client gets 401.

Two ready tokens replace an identity provider here. In production the server checks a JWT issued **exactly for it**, and the client gets the token through OAuth. Passing the same token on to another API is forbidden.

## Resources and prompts

`app.cs`:

```csharp
#:package ModelContextProtocol@2.5.0
#:property PublishAot=false
#:include InMemory.cs
using ModelContextProtocol;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
await using var client = await InMemory.ConnectAsync(new()
{
    ResourceCollection =
    [
        McpServerResource.Create(() => "Tea is returned within 30 days.",
            new() { UriTemplate = "docs://rules/refund", Name = "refund", MimeType = "text/markdown" }),
        McpServerResource.Create((int id) => $"order {id}: on its way",
            new() { UriTemplate = "shop://orders/{id}", Name = "order" }),
    ],
    PromptCollection =
    [
        McpServerPrompt.Create((string topic) => $"Write a polite answer to a customer about: {topic}",
            new() { Name = "polite_answer" }),
    ],
});

foreach (var resource in await client.ListResourcesAsync())
    Console.WriteLine($"resource {resource.Uri}");
foreach (var template in await client.ListResourceTemplatesAsync())
    Console.WriteLine($"template {template.UriTemplate}");

var order = await client.ReadResourceAsync("shop://orders/1042");
Console.WriteLine(((TextResourceContents)order.Contents[0]).Text);

var prompt = await client.GetPromptAsync("polite_answer", new Dictionary<string, object?> { ["topic"] = "a late parcel" });
Console.WriteLine($"{prompt.Messages[0].Role}: {((TextContentBlock)prompt.Messages[0].Content).Text}");
```

```text
resource docs://rules/refund
template shop://orders/{id}
order 1042: on its way
User: Write a polite answer to a customer about: a late parcel
```

A resource with a constant address is visible in the list, one with a parameter in the list of templates. The application puts resources into the model's request itself; prompts are usually shown to the user as commands. Not all clients support both kinds, while almost all support tools.

## Errors

`app.cs`:

```csharp
#:package ModelContextProtocol@2.5.0
#:property PublishAot=false
#:include InMemory.cs
using ModelContextProtocol;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
await using var client = await InMemory.ConnectAsync(new()
{
    ToolCollection =
    [
        McpServerTool.Create(string (int id) => throw new InvalidOperationException("db-17 is silent"), new() { Name = "secret" }),
        McpServerTool.Create(string (int id) => throw new McpException("The number of an order is positive."), new() { Name = "clear" }),
    ],
});

foreach (var name in new[] { "secret", "clear" })
{
    var result = await client.CallToolAsync(name, new Dictionary<string, object?> { ["id"] = -1 });
    Console.WriteLine($"{name}: error {result.IsError}, {((TextContentBlock)result.Content[0]).Text}");
}
try { await client.CallToolAsync("unknown"); }
catch (McpProtocolException error) { Console.WriteLine($"protocol: {error.ErrorCode}"); }
```

```text
secret: error True, An error occurred invoking 'secret'.
clear: error True, An error occurred invoking 'clear': The number of an order is positive.
protocol: InvalidParams
```

The text of an ordinary exception is hidden, the text of an `McpException` is visible to the model. Both errors came as a result with `IsError`, and the model can correct itself. A protocol error — an unknown tool — is an exception: it is an error of the program and not of an argument.

## A question to the user

`app.cs`:

```csharp
#:package ModelContextProtocol@2.5.0
#:property PublishAot=false
#:include InMemory.cs
using ModelContextProtocol;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
var cancelOrder = McpServerTool.Create((RequestContext<CallToolRequestParams> context, int id) =>
{
    if (context.Params!.InputResponses?.TryGetValue("sure", out var response) is true)
    {
        var answer = response.Deserialize(InputResponse.ElicitResultJsonTypeInfo);
        return answer?.Action == "accept" ? $"order {id} is cancelled" : "nothing has been changed";
    }
    if (!context.Server.IsMrtrSupported)
        return "Confirm the cancellation on the site: this program cannot ask questions.";

    throw new InputRequiredException(
        inputRequests: new Dictionary<string, InputRequest>
        {
            ["sure"] = InputRequest.ForElicitation(new() { Message = $"Cancel order {id}?", RequestedSchema = new() }),
        },
        requestState: "waiting");
}, new() { Name = "cancel_order" });

foreach (var decision in new[] { "accept", "decline" })
{
    await using var client = await InMemory.ConnectAsync(new() { ToolCollection = [cancelOrder] }, new()
    {
        Capabilities = new() { Elicitation = new() { Form = new() } },
        Handlers = new()
        {
            ElicitationHandler = (request, _) =>
            {
                Console.WriteLine($"the user sees: {request!.Message} -> {decision}");
                return ValueTask.FromResult(new ElicitResult { Action = decision });
            },
        },
    });
    var result = await client.CallToolAsync("cancel_order", new Dictionary<string, object?> { ["id"] = 1042 });
    Console.WriteLine(((TextContentBlock)result.Content[0]).Text);
}
```

```text
the user sees: Cancel order 1042? -> accept
order 1042 is cancelled
the user sees: Cancel order 1042? -> decline
nothing has been changed
```

The tool interrupted the call, the client showed the question to a person and repeated the call with the answer. The server stored nothing between the calls: the state was returned by the client in `requestState`. That is why it cannot be trusted without a signature if it holds something important. A client without this ability gets a clear text instead of a question.

## Typical mistakes

| Mistake | What it threatens with | The right way |
|---|---|---|
| the customer's name is a parameter of a tool | someone else's orders are read | `ClaimsPrincipal` |
| the server listens on all addresses without a sign-in | access from the network and from foreign browser pages | `127.0.0.1`, `AllowedHosts`, a token |
| the `ReadOnly` hint is taken for protection | someone else's server may lie | approval on the client side |
| an updated server is connected silently | descriptions and behavior have changed | pin the version, a list of allowed tools |

## Related materials

- [MCP](../../../llm/modules/09-mcp/overview.en.md)
- [Claude](../../../claude/overview.en.md)
- [ASP.NET Core](../../../aspnet-core/overview.en.md)

## Sources

- [MCP C# SDK: Transports](https://csharp.sdk.modelcontextprotocol.io/concepts/transports/transports.html)
- [Identity and role propagation](https://csharp.sdk.modelcontextprotocol.io/concepts/identity/identity.html)
- [Multi Round-Trip Requests](https://github.com/modelcontextprotocol/csharp-sdk/blob/main/docs/concepts/mrtr/mrtr.md)
