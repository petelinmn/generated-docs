---
title: "Exercises: 03 · Tool calling"
lang: en
track: dotnet-ai
kind: module
doc: exercises
slug: 03-tool-calling
part: 1
tags: [dotnet, llm, tool-calling, function-calling, human-in-the-loop]
versions: ".NET 11; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# Exercises: 03 · Tool calling

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers. The file `FakeChatClient.cs` is from the section ["Preparation"](basics.en.md#preparation).

## 1. The cost of delivery

**Task:** a tool `delivery_cost` with a city, a weight in grams and an optional urgency. Show the schema and call it twice.

<details>
<summary>Hint</summary>


An optional parameter is an ordinary default value.


</details>

<details>
<summary>Solution</summary>


`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using System.ComponentModel;
using Microsoft.Extensions.AI;

AIFunction shipping = AIFunctionFactory.Create(Delivery.Cost, "delivery_cost");
Console.WriteLine(shipping.JsonSchema);
Console.WriteLine(await shipping.InvokeAsync(new() { ["city"] = "Riga", ["weightGrams"] = 1500 }));
Console.WriteLine(await shipping.InvokeAsync(new() { ["city"] = "Riga", ["weightGrams"] = 1500, ["express"] = true }));

static class Delivery
{
    [Description("The cost of delivery in euros")]
    public static decimal Cost(
        [Description("City in English")] string city,
        [Description("Weight in grams")] int weightGrams,
        [Description("Delivery on the next day")] bool express = false) =>
        (city == "Riga" ? 2m : 5m) + weightGrams / 1000m + (express ? 4m : 0m);
}
```

```text
{"type":"object","properties":{"city":{"description":"City in English","type":"string"},"weightGrams":{"description":"Weight in grams","type":"integer"},"express":{"description":"Delivery on the next day","type":"boolean","default":false}},"required":["city","weightGrams"]}
3.5
7.5
```

`express` is not in `required`, and the default value got into the schema.


</details>

## 2. Clear refusals

**Task:** money may be returned up to 50 €. For other amounts the tool answers so that the model knows what to do.

<details>
<summary>Hint</summary>


Return a string, not an exception.


</details>

<details>
<summary>Solution</summary>


`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;

using IChatClient model = new FakeChatClient((messages, _) => messages[^1].Role == ChatRole.Tool
    ? new(ChatRole.Assistant, $"{((FunctionResultContent)messages[^1].Contents[0]).Result}")
    : new(ChatRole.Assistant, [new FunctionCallContent("1", "refund", new Dictionary<string, object?> { ["amount"] = int.Parse(messages[^1].Text) })]));
using IChatClient client = model.AsBuilder().UseFunctionInvocation().Build();

AIFunction refund = AIFunctionFactory.Create((decimal amount) => amount switch
{
    <= 0 => "Error: the amount must be positive",
    > 50 => "Error: only an employee returns more than 50, offer to call one",
    _ => $"{amount} returned",
}, "refund");
foreach (var amount in new[] { "-1", "20", "500" })
    Console.WriteLine(await client.GetResponseAsync(amount, new() { Tools = [refund] }));
```

```text
Error: the amount must be positive
20 returned
Error: only an employee returns more than 50, offer to call one
```


</details>

## 3. A log of calls

**Task:** record the name, the arguments and the result or the error of every call without changing the tools themselves.

<details>
<summary>Hint</summary>


`FunctionInvoker`.


</details>

<details>
<summary>Solution</summary>


`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;

using IChatClient model = new FakeChatClient((messages, _) => messages[^1].Role == ChatRole.Tool
    ? new(ChatRole.Assistant, "Done.")
    : new(ChatRole.Assistant, [new FunctionCallContent("1", "find_order", new Dictionary<string, object?> { ["id"] = 1042 })]));

List<string> journal = [];
using IChatClient client = model.AsBuilder().UseFunctionInvocation(configure: c =>
    c.FunctionInvoker = async (context, cancellationToken) =>
    {
        var arguments = string.Join(", ", context.Arguments.Select(a => $"{a.Key}={a.Value}"));
        try
        {
            var result = await context.Function.InvokeAsync(context.Arguments, cancellationToken);
            journal.Add($"{context.Function.Name}({arguments}) = {result}");
            return result;
        }
        catch (Exception error)
        {
            journal.Add($"{context.Function.Name}({arguments}) failed: {error.Message}");
            throw;
        }
    }).Build();

await client.GetResponseAsync("?", new() { Tools = [AIFunctionFactory.Create((int id) => "on its way", "find_order")] });
await client.GetResponseAsync("?", new() { Tools = [AIFunctionFactory.Create(string (int id) => throw new TimeoutException("the database is silent"), "find_order")] });
Console.WriteLine(string.Join("\n", journal));
```

```text
find_order(id=1042) = on its way
find_order(id=1042) failed: the database is silent
```


</details>

## 4. Cancellation with approval

**Task:** a console program asks an employee before cancelling an order. Make sure that nothing is cancelled before the answer.

<details>
<summary>Hint</summary>


There may be several approval requests: answer each one.


</details>

<details>
<summary>Solution</summary>


`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;

using IChatClient model = new FakeChatClient((messages, _) => messages[^1].Role == ChatRole.Tool
    ? new(ChatRole.Assistant, "Done.")
    : new(ChatRole.Assistant, [new FunctionCallContent("1", "cancel_order", new Dictionary<string, object?> { ["id"] = 1042 })]));
using IChatClient client = model.AsBuilder().UseFunctionInvocation().Build();

HashSet<int> cancelled = [];
ChatOptions options = new()
{
    Tools = [new ApprovalRequiredAIFunction(AIFunctionFactory.Create((int id) => cancelled.Add(id), "cancel_order"))],
};
List<ChatMessage> history = [new(ChatRole.User, "Cancel order 1042")];
Console.SetIn(new StringReader("yes"));                     // remove this line to answer yourself

var response = await client.GetResponseAsync(history, options);
history.AddMessages(response);
List<AIContent> decisions = [];
foreach (var request in response.Messages.SelectMany(m => m.Contents).OfType<ToolApprovalRequestContent>())
{
    Console.WriteLine($"{((FunctionCallContent)request.ToolCall).Name}? cancelled now: {cancelled.Count}");
    decisions.Add(request.CreateResponse(Console.ReadLine() == "yes"));
}
history.Add(new(ChatRole.User, decisions));
Console.WriteLine($"{await client.GetResponseAsync(history, options)} cancelled: {string.Join(", ", cancelled)}");
```

```text
cancel_order? cancelled now: 0
Done. cancelled: 1042
```


</details>
