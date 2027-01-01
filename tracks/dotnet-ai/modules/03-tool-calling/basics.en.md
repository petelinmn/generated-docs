---
title: "03 · Tool calling: basics"
lang: en
track: dotnet-ai
kind: module
doc: basics
slug: 03-tool-calling
part: 1
tags: [dotnet, llm, tool-calling, function-calling, human-in-the-loop]
versions: ".NET 11; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# 03 · Tool calling: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [structured output](../02-prompts-and-structured-output/overview.en.md), [LLM tools](../../../llm/modules/05-tool-use/overview.en.md) · **Time:** ~1 h

## What this module is about

The assistant understands a letter and finds the order number in it ([module 02](../02-prompts-and-structured-output/overview.en.md)) but does not know where the order is: it is not in the training data of the model. The module gives the model the methods of the shop. After it the reader can:

- turn a C# method into a tool;
- explain the loop "request — call — result";
- write a description by which the model chooses correctly.

## Model: an expert by the phone

A model is an expert sitting in a room without a computer. They have a list of phone numbers with notes: "warehouse: how much tea is left", "delivery: where an order is". They cannot open the database but can ask: "call the delivery and ask about 1042". The call is made by a helper behind the door — the program — who brings the answer back.

```mermaid
sequenceDiagram
  participant U as customer
  participant A as application
  participant M as model
  U->>A: where is order 1042?
  A->>M: question + list of tools
  M-->>A: call find_order(1042)
  A->>A: FindOrder(1042)
  A->>M: whole history + result
  M-->>A: on its way, tomorrow
  A-->>U: answer
```

## Preparation

Next to `app.cs` lies the fake client from [module 01](../01-first-chat/overview.en.md). Its function imitates the decision of a model: first it asks for a tool, and having received the result it answers with text.

<details>
<summary>The file `FakeChatClient.cs` is the same as in module 01</summary>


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


</details>

## The first tool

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

- `AIFunctionFactory.Create` reads the signature and `Description` and builds the schema — the second line of the output. This is all the model will know about the method.
- `AsBuilder().UseFunctionInvocation().Build()` wraps the client into a layer that fulfils the requests. Layers are covered in [module 04](../04-pipeline-and-di/overview.en.md).
- The line `C#: FindOrder(1042)` shows that the method was called by the program. `GetResponseAsync` returned only after the second response of the model.

Records and collections are returned as they are: the library will turn them into JSON.

## What happens inside

The same loop without the `UseFunctionInvocation` layer:

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;

using IChatClient model = new FakeChatClient((messages, _) => messages[^1].Role == ChatRole.Tool
    ? new(ChatRole.Assistant, "It is on its way.")
    : new(ChatRole.Assistant, [new FunctionCallContent("call-1", "find_order", new Dictionary<string, object?> { ["id"] = 1042 })]));

AIFunction findOrder = AIFunctionFactory.Create((int id) => $"order {id}: on its way", "find_order");
ChatOptions options = new() { Tools = [findOrder] };
List<ChatMessage> history = [new(ChatRole.User, "Where is order 1042?")];

while (true)
{
    ChatResponse response = await model.GetResponseAsync(history, options);
    history.AddMessages(response);
    var calls = response.Messages.SelectMany(m => m.Contents).OfType<FunctionCallContent>().ToList();
    if (calls.Count == 0)
        break;                                              // the model has answered with text
    foreach (var call in calls)
    {
        object? result = await findOrder.InvokeAsync(new(call.Arguments));
        history.Add(new(ChatRole.Tool, [new FunctionResultContent(call.CallId, result)]));
    }
}

foreach (var message in history)
    Console.WriteLine($"{message.Role,-9} | {string.Join(", ", message.Contents.Select(c => c switch
    {
        FunctionCallContent f => $"call {f.Name}(id={f.Arguments!["id"]})",
        FunctionResultContent r => $"result: {r.Result}",
        _ => c.ToString(),
    }))}");
```

```text
user      | Where is order 1042?
assistant | call find_order(id=1042)
tool      | result: order 1042: on its way
assistant | It is on its way.
```

The history shows four messages: the question, the request, the result, the answer. `CallId` links the result to the request. The model was called twice, and the whole history was passed both times: tools cost time and money. Applications do not write this loop; it is here to show that there is no magic.

## A good description

A model chooses a tool by its name and description, so they are written as a hint for a new colleague:

| Bad | Good |
|---|---|
| `Get`, "gets data" | `find_order`, "finds an order by its number; null if there is none" |
| the parameter `s` | `city`, "city in English" |
| "weight" | `weightGrams`, "weight in grams" |
| ten similar methods | a few with different meanings |

## When to use it

**Suitable:**

- the answer depends on live data: an order, the stock, a price;
- an action at a person's request: cancel, place;
- exact calculations in which a model makes mistakes.

**Not suitable, better take something else:**

- the data is needed in every answer → put it into the request, it is cheaper;
- large texts are needed by meaning → search in documents, [module 06](../06-rag/overview.en.md);
- the sequence is rigid → ordinary code.

| Way | Who decides what to run | Predictability |
|---|---|---|
| code calls the model | the programmer | high |
| tools | the model within the list | medium |
| an agent with many steps, [module 08](../08-agents/overview.en.md) | the model | low |

## Try it yourself

<details>
<summary>Remove `UseFunctionInvocation()`. What will `response.Text` print?</summary>


An empty string: the model's response is a request for a call, there is no text in it.


</details>

<details>
<summary>The model asks for `id = 7`. What will the model see?</summary>


The result `null`. The description "null if there is no such order" explains to it what this means. The fake client will still answer about 1042: its phrase is constant.


</details>

<details>
<summary>Remove the `Description` of the parameter. Will the example break?</summary>


No, the schema will still work. But a real model will have to guess the meaning from the name.


</details>

## Beginner mistakes

- ❌ Thinking that the model runs code → ✅ it only asks.
- ❌ Trusting the arguments → ✅ check them like the input of a web form.
- ❌ Giving a tool "run SQL" → ✅ narrow methods: find an order, learn the stock.
- ❌ Returning a whole table row → ✅ only the needed fields: the rest costs tokens and may be secret.
- ❌ A tool without a permission check → ✅ the customer's name is taken from the sign-in, not from an argument; the example is in the [advanced theory](advanced.en.md).

## Summary

- A tool is a method with a name, a description and a schema.
- The model asks, the program executes and returns the result.
- The quality of the choice depends on the descriptions.

**Next:** the function invocation layer is one of many. How to assemble a cache, a log and retries and connect everything through dependency injection is in [module 04](../04-pipeline-and-di/overview.en.md).

## Related materials

- [LLM tools](../../../llm/modules/05-tool-use/overview.en.md)
- [LLM security](../../../llm/modules/16-security/overview.en.md)

## Sources

- [Use function calling](https://learn.microsoft.com/dotnet/ai/quickstarts/use-function-calling)
- [AI tools overview](https://learn.microsoft.com/dotnet/ai/conceptual/ai-tools)
