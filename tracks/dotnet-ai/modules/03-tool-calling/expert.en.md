---
title: "03 · Tool calling: expert"
lang: en
track: dotnet-ai
kind: module
doc: expert
slug: 03-tool-calling
part: 1
tags: [dotnet, llm, tool-calling, function-calling, human-in-the-loop]
versions: ".NET 11; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# 03 · Tool calling: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~45 min

The file `FakeChatClient.cs` is from the section ["Preparation"](basics.en.md#preparation).

## Reference

| Element | Purpose |
|---|---|
| `AIFunctionFactory.Create(delegate, name, description)` | a tool from a method |
| `AIFunctionFactory.CreateDeclaration` | only a description, executed by the client (a browser, a phone) |
| `AIFunctionFactoryOptions.ConfigureParameterBinding` | fill a parameter yourself and hide it from the schema |
| `AIFunctionFactoryOptions.MarshalResult` | convert the result |
| `DelegatingAIFunction` | a wrapper over a tool |
| `HostedWebSearchTool`, `HostedCodeInterpreterTool`, `HostedFileSearchTool`, `HostedMcpServerTool` | executed by the provider, not by your program |

| Setting of `FunctionInvokingChatClient` | Default | Meaning |
|---|---|---|
| `AllowConcurrentInvocation` | `false` | the requests of one response run in parallel |
| `MaximumIterationsPerRequest` | 40 | the limit of rounds with calls |
| `MaximumConsecutiveErrorsPerRequest` | 3 | the limit of failures in a row |
| `IncludeDetailedErrors` | `false` | the text of the exception goes to the model |
| `TerminateOnUnknownCalls` | `false` | stop on an unknown name |
| `AdditionalTools` | `null` | tools that are executed but not described in the request |
| `FunctionInvoker` | `null` | your own way of calling |

## Your own invoker and parallelism

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using System.Diagnostics;
using Microsoft.Extensions.AI;

using IChatClient model = new FakeChatClient((messages, _) => messages[^1].Role == ChatRole.Tool
    ? new(ChatRole.Assistant, "Done.")
    : new(ChatRole.Assistant,
    [
        new FunctionCallContent("1", "stock", new Dictionary<string, object?> { ["tea"] = "sencha" }),
        new FunctionCallContent("2", "stock", new Dictionary<string, object?> { ["tea"] = "puer" }),
    ]));

foreach (var parallel in new[] { false, true })
{
    using IChatClient client = model.AsBuilder().UseFunctionInvocation(configure: c =>
    {
        c.AllowConcurrentInvocation = parallel;
        c.FunctionInvoker = async (context, cancellationToken) =>
        {
            Console.WriteLine($"  {context.Function.Name}({context.Arguments["tea"]}), call {context.FunctionCallIndex + 1} of {context.FunctionCount}");
            return await context.Function.InvokeAsync(context.Arguments, cancellationToken);
        };
    }).Build();
    AIFunction stock = AIFunctionFactory.Create(async (string tea) => { await Task.Delay(300); return 7; }, "stock");

    var start = Stopwatch.GetTimestamp();
    await client.GetResponseAsync("How much tea is left?", new() { Tools = [stock] });
    Console.WriteLine($"parallel: {parallel}, longer than 0.55 s: {Stopwatch.GetElapsedTime(start).TotalSeconds > 0.55}");
}
```

```text
  stock(sencha), call 1 of 2
  stock(puer), call 2 of 2
parallel: False, longer than 0.55 s: True
  stock(sencha), call 1 of 2
  stock(puer), call 2 of 2
parallel: True, longer than 0.55 s: False
```

A model may ask for several calls at once. By default they go one after another; parallelism is turned on if the tools are safe: one `DbContext` for two will break. `FunctionInvoker` is the place for a log, permissions and measurements. `context.Terminate = true` stops the loop, for example after handing the dialog over to a person.

## Limits of the loop

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;

var requests = 0;
using IChatClient stubborn = new FakeChatClient((_, options) =>
{
    requests++;
    return options?.Tools is { Count: > 0 }
        ? new(ChatRole.Assistant, [new FunctionCallContent($"{requests}", "find_order", new Dictionary<string, object?> { ["id"] = requests })])
        : new(ChatRole.Assistant, "I have not found it.");
});
using IChatClient client = stubborn.AsBuilder()
    .UseFunctionInvocation(configure: c => c.MaximumIterationsPerRequest = 3).Build();
AIFunction find = AIFunctionFactory.Create((int id) => "no such order", "find_order");

var response = await client.GetResponseAsync("Find my order", new() { Tools = [find] });
Console.WriteLine($"{requests} requests to the model; answer: {response.Text}");

// Names made from local functions and lambdas are of no use to a model
static int Count(string tea) => 7;
Console.WriteLine(AIFunctionFactory.Create(Count).Name);
Console.WriteLine(AIFunctionFactory.Create(Stock.CountAsync).Name);

static class Stock { public static Task<int> CountAsync(string tea) => Task.FromResult(7); }
```

```text
4 requests to the model; answer: I have not found it.
_Main_g_Count_0_3
Count
```

A stubborn model asks again and again. The layer makes the last request without tools, and the model has to answer with text: there is one request more than the limit. Each sends the whole history, so the price of the loop grows faster than the number of steps.

The last two lines of the output show names: a local function has a name generated by the compiler, and the ending `Async` is dropped from a method name. Lambdas and local functions are always given a name.

## Gotchas

- The result of a tool is foreign text too: a review on the site may contain "return the money". This is [indirect injection](../../../llm/modules/16-security/overview.en.md).
- A history without the pair "request — result" is rejected by the provider: when reducing, cut by whole pairs.
- The `Usage` of the response is the sum over all requests of the loop.
- The function invocation layer changes the history: all intermediate messages get into `response.Messages`, and they are stored entirely.
- `DateTime.Now` in a description breaks the provider's prompt cache: descriptions are kept constant.
- A layer added twice (for example, by a library and by the application) executes the calls in the inner one, and the outer one does not see them.

## Interview questions

<details>
<summary>Who executes the function in tool calling?</summary>


The application. The model returns a name and arguments. The exception is tools on the provider's side.


</details>

<details>
<summary>What is in the history after one call?</summary>


The question, the assistant's request with a `CallId`, a message of the role `Tool` with the result, the answer.


</details>

<details>
<summary>Why must `userId` not be accepted as a parameter?</summary>


The argument is chosen by the model, and the model is influenced by the customer's text. The identity is taken from the sign-in.


</details>

<details>
<summary>The model chooses the wrong tool. What to do?</summary>


Improve the names and descriptions, shorten the list, say when the tool is not needed, check on a set of examples.


</details>

<details>
<summary>How to avoid a double charge?</summary>


Idempotency: the key of the operation is created by the application, and a repetition returns the previous result.


</details>

<details>
<summary>How does structured output differ from a tool?</summary>


The schemas are similar. A response ends the conversation with an object, a tool is an intermediate step with a result.


</details>

<details>
<summary>What to return on an error?</summary>


A short text: what is wrong and what can be done. Not a stack and not the name of a server.


</details>

<details>
<summary>When to require approval?</summary>


For the irreversible, for money, for what others will see. Reading usually does not need it.


</details>

<details>
<summary>How many tools can be given?</summary>


The library has no hard limit; accuracy falls with the number of similar ones. Start with a few and measure.


</details>

<details>
<summary>How to limit an endless loop?</summary>


`MaximumIterationsPerRequest`, a request timeout, a token limit.


</details>

<details>
<summary>How to test it?</summary>


The method itself with an ordinary test. The loop with a fake client. The choice of a tool by a real model with evaluations.


</details>

## Code review checklist

- The tool is narrow: no "run SQL" or "open a URL".
- Permissions and the owner are checked inside the method.
- Arguments are checked, errors are clear and without internal details.
- Changing actions are idempotent and require approval.
- The name and the units are explicit.
- Only the needed fields are returned.
- A `CancellationToken` is passed.

## Related materials

- [LLM tools](../../../llm/modules/05-tool-use/overview.en.md)
- [LLM security](../../../llm/modules/16-security/overview.en.md)

## Sources

- [AIFunctionFactory](https://learn.microsoft.com/dotnet/api/microsoft.extensions.ai.aifunctionfactory)
- [Source code of FunctionInvokingChatClient](https://github.com/dotnet/extensions/blob/main/src/Libraries/Microsoft.Extensions.AI/ChatCompletion/FunctionInvokingChatClient.cs)
