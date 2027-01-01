---
title: "03 · Tool calling: advanced"
lang: en
track: dotnet-ai
kind: module
doc: advanced
slug: 03-tool-calling
part: 1
tags: [dotnet, llm, tool-calling, function-calling, human-in-the-loop]
versions: ".NET 11; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# 03 · Tool calling: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

The file `FakeChatClient.cs` is from the section ["Preparation"](basics.en.md#preparation).

## Tool errors

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;

using IChatClient model = new FakeChatClient((messages, _) => messages[^1].Role == ChatRole.Tool
    ? new(ChatRole.Assistant, $"the model sees: {((FunctionResultContent)messages[^1].Contents[0]).Result}")
    : new(ChatRole.Assistant, [new FunctionCallContent("1", "find_order", new Dictionary<string, object?> { ["id"] = -5 })]));

AIFunction throws = AIFunctionFactory.Create((int id) =>
    id > 0 ? "ok" : throw new InvalidOperationException("connection to db-17 failed"), "find_order");
AIFunction explains = AIFunctionFactory.Create((int id) =>
    id > 0 ? "ok" : "Error: the number of an order is positive, ask the customer for it", "find_order");

using IChatClient quiet = model.AsBuilder().UseFunctionInvocation().Build();
using IChatClient detailed = model.AsBuilder()
    .UseFunctionInvocation(configure: c => c.IncludeDetailedErrors = true).Build();

Console.WriteLine(await quiet.GetResponseAsync("?", new() { Tools = [throws] }));
Console.WriteLine(await detailed.GetResponseAsync("?", new() { Tools = [throws] }));
Console.WriteLine(await quiet.GetResponseAsync("?", new() { Tools = [explains] }));
```

```text
the model sees: Error: Function failed.
the model sees: Error: Function failed. Exception: connection to db-17 failed
the model sees: Error: the number of an order is positive, ask the customer for it
```

- By default the model sees only "Function failed": the text of an exception may disclose how the system is built.
- `IncludeDetailedErrors` is convenient in development and dangerous in production.
- An expected error is returned as text with a hint on what to do next: the model will correct the argument or ask the customer.

After several failed rounds in a row (`MaximumConsecutiveErrorsPerRequest`, 3 by default) the layer stops trying and throws an exception.

## Human approval

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;

using IChatClient model = new FakeChatClient((messages, _) => messages[^1].Role == ChatRole.Tool
    ? new(ChatRole.Assistant, $"Result: {((FunctionResultContent)messages[^1].Contents[0]).Result}")
    : new(ChatRole.Assistant, [new FunctionCallContent("1", "refund", new Dictionary<string, object?> { ["orderId"] = 1042, ["amount"] = 15 })]));
using IChatClient client = model.AsBuilder().UseFunctionInvocation().Build();

AIFunction refund = AIFunctionFactory.Create(
    (int orderId, decimal amount) => $"{amount} returned for order {orderId}", "refund", "Returns money for an order");
ChatOptions options = new() { Tools = [new ApprovalRequiredAIFunction(refund)] };

foreach (var decision in new[] { true, false })
{
    List<ChatMessage> history = [new(ChatRole.User, "Return the money for order 1042")];
    ChatResponse response = await client.GetResponseAsync(history, options);
    history.AddMessages(response);

    var request = response.Messages.SelectMany(m => m.Contents).OfType<ToolApprovalRequestContent>().Single();
    var call = (FunctionCallContent)request.ToolCall;
    Console.WriteLine($"employee, is it allowed? {call.Name}({call.Arguments!["orderId"]}, {call.Arguments["amount"]}) -> {decision}");

    history.Add(new(ChatRole.User, [request.CreateResponse(decision, decision ? null : "the order is not paid")]));
    Console.WriteLine(await client.GetResponseAsync(history, options));
}
```

```text
employee, is it allowed? refund(1042, 15) -> True
Result: 15 returned for order 1042
employee, is it allowed? refund(1042, 15) -> False
Result: Tool call invocation rejected. the order is not paid
```

`ApprovalRequiredAIFunction` is not executed at once: a `ToolApprovalRequestContent` is returned instead of an answer. The application shows the name and the arguments to an employee, adds the decision to the history and repeats the request. On a refusal the model learns the reason and answers the customer.

Hours may pass between the request and the decision, so the history is stored. The arguments shown are exactly those that will be executed, not a retelling by the model.

## Whose request it is

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;

using IChatClient model = new FakeChatClient((messages, _) => messages[^1].Role == ChatRole.Tool
    ? new(ChatRole.Assistant, $"{((FunctionResultContent)messages[^1].Contents[0]).Result}")
    : new(ChatRole.Assistant, [new FunctionCallContent("1", "find_order", new Dictionary<string, object?> { ["id"] = 1042 })]));
using IChatClient client = model.AsBuilder().UseFunctionInvocation().Build();

foreach (var customer in new[] { "anna", "boris" })         // the name comes from the sign-in, not from the model
{
    OrderTools tools = new(customer);
    Console.WriteLine($"{customer}: {await client.GetResponseAsync("Where is order 1042?", new() { Tools = [.. tools.All] })}");
}

sealed class OrderTools(string customer)
{
    private static readonly (int Id, string Owner, string Status)[] Orders = [(1042, "anna", "on its way")];

    public IEnumerable<AITool> All => [AIFunctionFactory.Create(FindOrder, "find_order")];

    private string FindOrder(int id) =>
        Orders.Where(o => o.Id == id && o.Owner == customer).Select(o => o.Status).FirstOrDefault()
        ?? "no such order";
}
```

```text
anna: on its way
boris: no such order
```

The tools are created per request and know the customer from the sign-in. There is no "customer name" parameter in the schema: the model cannot replace it even if a letter asks for that. Boris gets "no such order", not "someone else's order": the second answer would confirm that the order exists.

Services are taken from the container: a parameter of the type `IServiceProvider` or `AIFunctionArguments` is filled by the library and is not shown in the schema.

## Choosing a tool

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;

using IChatClient model = new FakeChatClient((_, options) => new(ChatRole.Assistant,
    $"mode: {options!.ToolMode switch { null => "default (auto)", RequiredChatToolMode r => $"required {r.RequiredFunctionName ?? "any"}", var m => m.GetType().Name }}"));
AIFunction find = AIFunctionFactory.Create((int id) => "...", "find_order");

foreach (var mode in new ChatToolMode?[] { null, ChatToolMode.None, ChatToolMode.RequireAny, ChatToolMode.RequireSpecific("find_order") })
    Console.WriteLine(await model.GetResponseAsync("?", new() { Tools = [find], ToolMode = mode }));
```

```text
mode: default (auto)
mode: NoneChatToolMode
mode: required any
mode: required find_order
```

| Mode | When |
|---|---|
| default, `Auto` | the model decides itself |
| `None` | the descriptions are visible, calls are forbidden |
| `RequireAny`, `RequireSpecific` | the first step is mandatory; after the call the layer removes the requirement itself |

Every description is a part of every request and costs tokens. With dozens of tools a model makes mistakes more often: pass only those needed by this page or role.

## Typical mistakes

| Mistake | What it threatens with | The right way |
|---|---|---|
| an action repeated when a request is repeated | money returned twice | an idempotency key |
| the whole list of orders in the result | expensive, the context window is full | a page of a few rows |
| permissions checked only in the prompt | bypassed by a letter | a check in the method |
| no timeout in a tool | the request hangs | a `CancellationToken` parameter |

## Related materials

- [LLM tools](../../../llm/modules/05-tool-use/overview.en.md)
- [LLM security](../../../llm/modules/16-security/overview.en.md)

## Sources

- [FunctionInvokingChatClient](https://learn.microsoft.com/dotnet/api/microsoft.extensions.ai.functioninvokingchatclient)
- [ApprovalRequiredAIFunction](https://learn.microsoft.com/dotnet/api/microsoft.extensions.ai.approvalrequiredaifunction)
