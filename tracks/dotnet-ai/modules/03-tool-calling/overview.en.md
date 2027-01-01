---
title: "03 · Tool calling"
lang: en
track: dotnet-ai
kind: module
doc: overview
slug: 03-tool-calling
part: 1
levels: [1, 2, 3, 4]
tags: [dotnet, llm, tool-calling, function-calling, human-in-the-loop]
versions: ".NET 11; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# 03 · Tool calling

🌐 [Русский](overview.ru.md) · **English**

> A tool is a C# method that a model may ask to run. The model chooses the method and the arguments; the program calls it.

## In brief

The module is about giving a model access to the data and actions of the shop without giving it control.

## Key ideas

- `AIFunctionFactory.Create` turns a method into a tool: a name, a description, a schema of parameters.
- The model runs nothing: it returns a request for a call.
- `UseFunctionInvocation` fulfils the requests and returns the results to the model until text comes.
- Arguments from a model are unchecked input.
- Dangerous actions are approved by a person: `ApprovalRequiredAIFunction`.

## Minimal example

The file `FakeChatClient.cs` from the section "Preparation" of the [basics](basics.en.md) is needed.

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using System.ComponentModel;
using Microsoft.Extensions.AI;

using IChatClient model = new FakeChatClient((messages, _) =>
{
    if (messages[^1].Role == ChatRole.Tool)                 // the result has arrived: answer the customer
        return new(ChatRole.Assistant, "Order 1042 is on its way, it will arrive tomorrow.");
    return new(ChatRole.Assistant,
        [new FunctionCallContent("call-1", "find_order", new Dictionary<string, object?> { ["id"] = 1042 })]);
});
using IChatClient client = model.AsBuilder().UseFunctionInvocation().Build();

AIFunction findOrder = AIFunctionFactory.Create(Shop.FindOrder, "find_order");
Console.WriteLine($"{findOrder.Name}: {findOrder.Description}");
Console.WriteLine(findOrder.JsonSchema);

ChatResponse response = await client.GetResponseAsync("Where is order 1042?", new() { Tools = [findOrder] });
Console.WriteLine(response.Text);

static class Shop
{
    [Description("Finds an order of the shop by its number; returns null if there is no such order")]
    public static Order? FindOrder([Description("The number of the order, for example 1042")] int id)
    {
        Console.WriteLine($"  C#: FindOrder({id})");
        return id == 1042 ? new(id, "on its way", new(2027, 3, 2)) : null;
    }
}

record Order(int Id, string Status, DateOnly Arrives);
```

```text
find_order: Finds an order of the shop by its number; returns null if there is no such order
{"type":"object","properties":{"id":{"description":"The number of the order, for example 1042","type":"integer"}},"required":["id"]}
  C#: FindOrder(1042)
Order 1042 is on its way, it will arrive tomorrow.
```

## When to use it and when not

| Task | Choice |
|---|---|
| the model needs live data or an action | a tool |
| the data is always needed | put it into the request at once |
| the order of steps is known in advance | ordinary code with model calls inside |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | `AIFunction`, parameter descriptions, the call loop |
| [2. Advanced](advanced.en.md) | tool errors, human approval, whose request it is, choosing a tool |
| [3. Expert](expert.en.md) | reference, your own invoker, parallelism, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn dotnet-ai 03-tool-calling level 5` |
| 6. Tests | not created yet — `/learn dotnet-ai 03-tool-calling level 6` |

## Related materials

- [LLM tools](../../../llm/modules/05-tool-use/overview.en.md)
- [LLM security](../../../llm/modules/16-security/overview.en.md)
