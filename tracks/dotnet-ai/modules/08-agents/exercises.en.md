---
title: "Exercises: 08 · Agents"
lang: en
track: dotnet-ai
kind: module
doc: exercises
slug: 08-agents
part: 2
tags: [dotnet, llm, ai-agents, agent-framework, agent-memory]
versions: ".NET 11; Microsoft Agent Framework 1.29; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# Exercises: 08 · Agents

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers. The file `FakeChatClient.cs` is from the section ["Preparation"](basics.en.md#preparation).

## 1. Dialogs of customers

**Task:** one agent holds the dialogs of several customers; between messages a session lies in a store.

<details>
<summary>Hint</summary>


Load or create, run, save.


</details>

<details>
<summary>Solution</summary>


`app.cs`:

```csharp
#:package Microsoft.Agents.AI@1.29.0
#:package Microsoft.Extensions.AI@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using System.Text.Json;

Dictionary<string, string> store = [];
AIAgent agent = new FakeChatClient((messages, _) => new(ChatRole.Assistant, $"you have written {messages.Count(m => m.Role == ChatRole.User)} time(s)"))
    .AsAIAgent();
foreach (var customer in new[] { "anna", "boris", "anna" })
    Console.WriteLine($"{customer}: {await AskAsync(customer, "Hello")}");

async Task<string> AskAsync(string customer, string text)
{
    var session = store.TryGetValue(customer, out var saved)
        ? await agent.DeserializeSessionAsync(JsonElement.Parse(saved))
        : await agent.CreateSessionAsync();
    var answer = await agent.RunAsync(text, session);
    store[customer] = (await agent.SerializeSessionAsync(session)).GetRawText();
    return answer.Text;
}
```

```text
anna: you have written 1 time(s)
boris: you have written 1 time(s)
anna: you have written 2 time(s)
```


</details>

## 2. An agent with an object in the answer

**Task:** an agent analyzes a letter and returns the topic, the urgency and a draft of the answer in a typed form.

<details>
<summary>Hint</summary>


`RunAsync<T>`.


</details>

<details>
<summary>Solution</summary>


`app.cs`:

```csharp
#:package Microsoft.Agents.AI@1.29.0
#:package Microsoft.Extensions.AI@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
AIAgent agent = new FakeChatClient((_, _) =>
        new(ChatRole.Assistant, """{"topic":"delivery","urgent":true,"reply":"The courier will call you today."}"""))
    .AsAIAgent(instructions: "You sort letters.");
Letter letter = (await agent.RunAsync<Letter>("Where is my parcel?! I have been waiting for a week!")).Result;
Console.WriteLine($"{(letter.Urgent ? "URGENT " : "")}{letter.Topic}: {letter.Reply}");

record Letter(string Topic, bool Urgent, string Reply);
```

```text
URGENT delivery: The courier will call you today.
```


</details>

## 3. No card numbers

**Task:** in the agent's answers a card number is replaced by asterisks except for the last four digits.

<details>
<summary>Hint</summary>


`Use` with a function that has access to the inner agent.


</details>

<details>
<summary>Solution</summary>


`app.cs`:

```csharp
#:package Microsoft.Agents.AI@1.29.0
#:package Microsoft.Extensions.AI@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
AIAgent agent = new FakeChatClient((_, _) => new(ChatRole.Assistant, "Paid with card 4111 1111 1111 1111."))
    .AsAIAgent()
    .AsBuilder()
    .Use(async (messages, session, options, inner, cancellationToken) =>
    {
        var response = await inner.RunAsync(messages, session, options, cancellationToken);
        foreach (var text in response.Messages.SelectMany(m => m.Contents).OfType<TextContent>())
            text.Text = System.Text.RegularExpressions.Regex.Replace(text.Text, @"\d{4}( ?\d{4}){2} ?(\d{4})", "**** $2");
        return response;
    }, null)
    .Build();
Console.WriteLine(await agent.RunAsync("How did I pay?"));
```

```text
Paid with card **** 1111.
```

The second parameter is the streaming handler. There a number may come in different pieces, so a buffer is needed.


</details>

## 4. A dispatcher

**Task:** a dispatcher passes a compound question to two specialists and joins the answers.

<details>
<summary>Hint</summary>


The specialists are tools through `AsAIFunction`.


</details>

<details>
<summary>Solution</summary>


`app.cs`:

```csharp
#:package Microsoft.Agents.AI@1.29.0
#:package Microsoft.Extensions.AI@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
AIAgent Specialist(string name, string answer) =>
    new FakeChatClient((_, _) => new(ChatRole.Assistant, answer)).AsAIAgent(name: name, description: $"Knows everything about {name}");
AITool[] specialists = [Specialist("delivery", "The courier comes tomorrow.").AsAIFunction(), Specialist("refund", "The money comes in 5 days.").AsAIFunction()];

AIAgent dispatcher = new FakeChatClient((messages, options) =>
    {
        if (messages[^1].Role == ChatRole.Tool)
            return new(ChatRole.Assistant, string.Join(" ", messages.SelectMany(m => m.Contents).OfType<FunctionResultContent>().Select(r => r.Result)));
        return new(ChatRole.Assistant, [.. options!.Tools!.Select((t, i) =>
            (AIContent)new FunctionCallContent($"{i}", t.Name, new Dictionary<string, object?> { ["query"] = messages[^1].Text }))]);
    }).AsAIAgent(name: "dispatcher", tools: specialists);
Console.WriteLine(await dispatcher.RunAsync("When is the courier, and when is my money?"));
```

```text
The courier comes tomorrow. The money comes in 5 days.
```


</details>
