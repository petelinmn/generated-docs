---
title: "06 · Answers from your own data (RAG): advanced"
lang: en
track: dotnet-ai
kind: module
doc: advanced
slug: 06-rag
part: 2
tags: [dotnet, llm, rag, vector-search, chunking, citations]
versions: ".NET 11; Microsoft.Extensions.AI 11.1; CommunityToolkit.VectorData.InMemory 1.0; Microsoft.ML.Tokenizers 3.0"
status: draft
updated: 2027-01-01
---

# 06 · Answers from your own data (RAG): advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

The files `FakeChatClient.cs`, `MeaningGenerator.cs` and `Knowledge.cs` are from the section ["Preparation"](basics.en.md#preparation).

## An honest "I do not know"

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:package CommunityToolkit.VectorData.InMemory@1.0.2
#:property PublishAot=false
#:include FakeChatClient.cs
#:include MeaningGenerator.cs
#:include Knowledge.cs
using Microsoft.Extensions.AI;
using IChatClient model = new FakeChatClient((_, _) => new(ChatRole.Assistant, "the model has answered"));
using Knowledge knowledge = new();
await knowledge.AddAsync("delivery.md", "The courier delivers a parcel in two days.");

foreach (var question in new[] { "When will the parcel arrive?", "Do you sell cups?" })
{
    var found = await knowledge.FindAsync(question);
    Console.WriteLine($"{question} -> {(found.Count == 0
        ? "I do not know. Shall I call an employee?"
        : await model.GetResponseAsync(question))}");
}
```

```text
When will the parcel arrive? -> the model has answered
Do you sell cups? -> I do not know. Shall I call an employee?
```

If the search gave nothing, the model is not called: it cannot answer from emptiness but can make things up. This is both cheaper and more reliable than a request in the prompt. Questions without an answer are recorded: they show which document is missing.

## Verifiable citations

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:package CommunityToolkit.VectorData.InMemory@1.0.2
#:property PublishAot=false
#:include FakeChatClient.cs
#:include MeaningGenerator.cs
#:include Knowledge.cs
using Microsoft.Extensions.AI;
using IChatClient model = new FakeChatClient((_, _) => new(ChatRole.Assistant, """
    {"text":"Tea is returned within 30 days, delivery is free.",
     "citations":[{"id":"refund.md#1","quote":"return tea within 30 days"},
                  {"id":"delivery.md#1","quote":"delivery is free"}]}
    """));
using Knowledge knowledge = new();
await knowledge.AddAsync("refund.md", "You can return tea within 30 days and get your money back.");
await knowledge.AddAsync("delivery.md", "The courier delivers a parcel in two days.");

var found = await knowledge.FindAsync("Is it possible to return the tea, and is the delivery free?", threshold: 0);
var answer = (await model.GetResponseAsync<Answer>("...")).Result;
foreach (var citation in answer.Citations)
{
    var source = found.Find(chunk => chunk.Id == citation.Id);
    var real = source?.Text.Contains(citation.Quote, StringComparison.OrdinalIgnoreCase) ?? false;
    Console.WriteLine($"{(real ? "confirmed" : "INVENTED "),-9} {citation.Id}: '{citation.Quote}'");
}

record Answer(string Text, Citation[] Citations);
record Citation(string Id, string Quote);
```

```text
confirmed refund.md#1: 'return tea within 30 days'
INVENTED  delivery.md#1: 'delivery is free'
```

The model returns the identifier of a piece and a literal quotation; the code checks that the quotation is there. The invented statement about free delivery is caught. The comparison is literal: a model could have changed the case or spaces, so they are normalized before comparing.

## A question from a dialog

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:package CommunityToolkit.VectorData.InMemory@1.0.2
#:property PublishAot=false
#:include FakeChatClient.cs
#:include MeaningGenerator.cs
#:include Knowledge.cs
using Microsoft.Extensions.AI;
using IChatClient model = new FakeChatClient((messages, _) =>
    new(ChatRole.Assistant, "How long does the courier delivery of a parcel take?"));
using Knowledge knowledge = new();
await knowledge.AddAsync("delivery.md", "The courier delivers a parcel in two days.");

List<ChatMessage> history =
[
    new(ChatRole.User, "Do you have courier delivery?"), new(ChatRole.Assistant, "Yes, we do."),
    new(ChatRole.User, "And how long does it take?"),
];
Console.WriteLine($"as it is:  {(await knowledge.FindAsync(history[^1].Text)).Count} found");

var standalone = await model.GetResponseAsync(
[
    .. history,
    new(ChatRole.User, "Rewrite my last question so that it is clear without the dialog. Return only the question."),
]);
Console.WriteLine($"rewritten: {(await knowledge.FindAsync(standalone.Text)).Count} found: {standalone.Text}");
```

```text
as it is:  0 found
rewritten: 1 found: How long does the courier delivery of a parcel take?
```

"And how long does it take?" does not contain the subject, and the search is empty. A cheap model rewrites the question as a standalone one, and only it goes to the search. The ordinary history is passed to the model for the answer.

## Search as a tool

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:package CommunityToolkit.VectorData.InMemory@1.0.2
#:property PublishAot=false
#:include FakeChatClient.cs
#:include MeaningGenerator.cs
#:include Knowledge.cs
using Microsoft.Extensions.AI;
using System.ComponentModel;

using Knowledge knowledge = new();
await knowledge.AddAsync("refund.md", "You can return tea within 30 days and get your money back.");
await knowledge.AddAsync("delivery.md", "The courier delivers a parcel in two days.");

Queue<string> queries = new(["return the money", "courier for the parcel"]);
using IChatClient client = new FakeChatClient((messages, _) => queries.TryDequeue(out var query)
        ? new(ChatRole.Assistant, [new FunctionCallContent(query, "search_docs", new Dictionary<string, object?> { ["query"] = query })])
        : new(ChatRole.Assistant, "Return the tea within 30 days, a courier will take the parcel."))
    .AsBuilder().UseFunctionInvocation().Build();

[Description("Searches the rules of the shop; call it several times with different queries if needed")]
async Task<object> SearchDocs([Description("A short query in English")] string query)
{
    var found = await knowledge.FindAsync(query, top: 1);
    Console.WriteLine($"  search '{query}': {string.Join(", ", found.Select(c => c.Id))}");
    return found.Select(c => new { c.Id, c.Text });
}

Console.WriteLine(await client.GetResponseAsync("How do I return the tea, and who will take it?",
    new() { Tools = [AIFunctionFactory.Create(SearchDocs, "search_docs")] }));
```

```text
  search 'return the money': refund.md#1
  search 'courier for the parcel': delivery.md#1
Return the tea within 30 days, a courier will take the parcel.
```

Here the model decides itself whether to search, what to search for and how many times. Suitable for complex questions of several parts.

| | Search before the model | Search by a tool |
|---|---|---|
| calls of the model | one | two and more |
| an unnecessary search | always | when needed |
| a compound question | weak | good |
| predictability | high | lower |

## Typical mistakes

| Mistake | What it threatens with | The right way |
|---|---|---|
| no permission filter | employee instructions shown to a customer | permissions as a field of a piece and a filter |
| an old version of a document in the store | two contradictory answers | delete together with the replacement |
| a table cut row by row | numbers without headings | repeat the header |
| instructions inside a document are executed | foreign text controls the model | "this is data", a check of the result |

## Related materials

- [RAG](../../../llm/modules/07-rag/overview.en.md)
- [Context engineering](../../../llm/modules/12-context-engineering/overview.en.md)
- [LLM evals](../../../llm/modules/10-evals/overview.en.md)

## Sources

- [Implement RAG using vector search in a .NET app](https://learn.microsoft.com/dotnet/ai/vector-stores/tutorial-vector-search)
- [Process custom data for AI (data ingestion)](https://learn.microsoft.com/dotnet/ai/conceptual/data-ingestion)
