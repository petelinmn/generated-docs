---
title: "06 · Answers from your own data (RAG)"
lang: en
track: dotnet-ai
kind: module
doc: overview
slug: 06-rag
part: 2
levels: [1, 2, 3, 4]
tags: [dotnet, llm, rag, vector-search, chunking, citations]
versions: ".NET 11; Microsoft.Extensions.AI 11.1; CommunityToolkit.VectorData.InMemory 1.0; Microsoft.ML.Tokenizers 3.0"
status: draft
updated: 2027-01-01
---

# 06 · Answers from your own data (RAG)

🌐 [Русский](overview.ru.md) · **English**

> RAG (retrieval-augmented generation) is to find suitable pieces of documents first and then ask a model to answer only from them and name the sources.

## In brief

The module joins vector search and a language model: the assistant answers by the rules of the shop and not from the model's memory.

## Key ideas

- A model does not know your documents; the needed pieces are put into the request.
- Documents are divided into pieces in advance: a section or a few sentences.
- Sources are numbered, and the references in the answer are checked by code.
- Nothing found means an honest refusal without calling the model.
- A bad answer more often starts with a bad search: it is measured separately.

## Minimal example

The files `FakeChatClient.cs`, `MeaningGenerator.cs` and `Knowledge.cs` from the section "Preparation" of the [basics](basics.en.md) are needed.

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
{
    Console.WriteLine($"--- the model receives\n{messages[^1].Text}\n---");
    return new(ChatRole.Assistant, "You can return tea within 30 days [1].");
});
using Knowledge knowledge = new();
await knowledge.AddAsync("refund.md", "You can return tea within 30 days and get your money back.");
await knowledge.AddAsync("delivery.md", "The courier delivers a parcel in two days.");

var question = "How do I get my money back?";
List<Chunk> found = await knowledge.FindAsync(question);

var sources = string.Join("\n", found.Select((chunk, i) => $"[{i + 1}] {chunk.Text}"));
ChatResponse response = await model.GetResponseAsync(
[
    new(ChatRole.System, """
        Answer only from the sources. After every statement put the number of its source, like [1].
        If the sources have no answer, say that you do not know.
        """),
    new(ChatRole.User, $"<sources>\n{sources}\n</sources>\n\nQuestion: {question}"),
]);

Console.WriteLine(response.Text);
for (var i = 0; i < found.Count; i++)
    Console.WriteLine($"[{i + 1}] {found[i].Source}");
```

```text
--- the model receives
<sources>
[1] You can return tea within 30 days and get your money back.
</sources>

Question: How do I get my money back?
---
You can return tea within 30 days [1].
[1] refund.md
```

## When to use it and when not

| Task | Choice |
|---|---|
| answers from a large help system | RAG |
| ten pages of help | put them into the request entirely |
| live data: an order, the stock | a tool |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | a search and an answer from what is found, splitting documents, sources |
| [2. Advanced](advanced.en.md) | an honest refusal, verifiable citations, a question in a dialog, search as a tool |
| [3. Expert](expert.en.md) | reference, counting tokens, reranking, evaluating the search, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn dotnet-ai 06-rag level 5` |
| 6. Tests | not created yet — `/learn dotnet-ai 06-rag level 6` |

## Related materials

- [RAG](../../../llm/modules/07-rag/overview.en.md)
- [Context engineering](../../../llm/modules/12-context-engineering/overview.en.md)
- [LLM evals](../../../llm/modules/10-evals/overview.en.md)
