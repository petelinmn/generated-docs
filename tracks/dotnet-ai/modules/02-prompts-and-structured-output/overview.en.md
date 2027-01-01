---
title: "02 · Prompts and structured output"
lang: en
track: dotnet-ai
kind: module
doc: overview
slug: 02-prompts-and-structured-output
part: 1
levels: [1, 2, 3, 4]
tags: [dotnet, llm, prompt-engineering, structured-output, json-schema]
versions: ".NET 11; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# 02 · Prompts and structured output

🌐 [Русский](overview.ru.md) · **English**

> A prompt is an instruction for a model. Structured output is a C# object instead of text: the library passes the schema and parses the JSON itself.

## In brief

The module is about explaining the rules to a model and getting a response that is convenient for a program.

## Key ideas

- Rules go into the system message, the data of a person goes separately and in explicit boundaries.
- `GetResponseAsync<T>` passes the schema of the type to the model and returns an object.
- The names of fields, `Description` and enumerations are part of the instruction too.
- A schema guarantees the form but not the truth: values are checked by code.
- A validation error is returned to the model with a request to correct it.

## Minimal example

The file `FakeChatClient.cs` from the section "Preparation" of the [basics](basics.en.md) is needed.

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using System.ComponentModel;
using Microsoft.Extensions.AI;

using IChatClient client = new FakeChatClient((_, _) =>
    new(ChatRole.Assistant, """{"topic":"Delivery","orderId":1042,"summary":"The order is late"}"""));

ChatResponse<Ticket> response = await client.GetResponseAsync<Ticket>(
    "Sort the letter: The tea is late. Order 1042.");

Ticket ticket = response.Result;
Console.WriteLine(ticket);
if (ticket is { Topic: Topic.Delivery, OrderId: int id })
    Console.WriteLine($"check the delivery of order {id}");

[Description("A letter of a customer, sorted")]
record Ticket(
    Topic Topic,
    [property: Description("The number of the order; null if the letter has none")] int? OrderId,
    [property: Description("One sentence for an employee")] string Summary);

enum Topic { Delivery, Refund, Other }
```

```text
Ticket { Topic = Delivery, OrderId = 1042, Summary = The order is late }
check the delivery of order 1042
```

## When to use it and when not

| Task | Choice |
|---|---|
| data from a letter, classification | structured output |
| text for a person | an ordinary response |
| parsing a strict format (CSV, an ISO date) | an ordinary parser |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | the system prompt, data in a request, a response as a C# type |
| [2. Advanced](advanced.en.md) | examples in a prompt, validation and retry, designing the type, storing prompts |
| [3. Expert](expert.en.md) | the schema inside, the JSON generator, strict parsing, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn dotnet-ai 02-prompts-and-structured-output level 5` |
| 6. Tests | not created yet — `/learn dotnet-ai 02-prompts-and-structured-output level 6` |

## Related materials

- [Prompt engineering](../../../llm/modules/02-prompt-engineering/overview.en.md)
- [Structured output of LLMs](../../../llm/modules/04-structured-output/overview.en.md)
- [Reflection and source generators](../../../csharp/modules/20-reflection-and-source-generators/overview.en.md)
