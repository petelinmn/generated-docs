---
title: "06 · Answers from your own data (RAG): basics"
lang: en
track: dotnet-ai
kind: module
doc: basics
slug: 06-rag
part: 2
tags: [dotnet, llm, rag, vector-search, chunking, citations]
versions: ".NET 11; Microsoft.Extensions.AI 11.1; CommunityToolkit.VectorData.InMemory 1.0; Microsoft.ML.Tokenizers 3.0"
status: draft
updated: 2027-01-01
---

# 06 · Answers from your own data (RAG): basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [embeddings and search](../05-embeddings-and-vector-search/overview.en.md), [RAG](../../../llm/modules/07-rag/overview.en.md) · **Time:** ~1 h

## What this module is about

To the question "may I return an open pack" a model will answer confidently — and most likely by the rules of some other shop. The right answer lies in a document that the search from [module 05](../05-embeddings-and-vector-search/overview.en.md) can find. What remains is to join them. After the module the reader can:

- split a document into pieces;
- find the pieces for a question and pass them to a model;
- show the customer where the answer comes from.

## Model: an open-book exam

Without a book a student recalls and sometimes makes things up. With an open book they read the needed page and answer from it. Finding the page is the job of the search, retelling it clearly is the job of the model. If the wrong page is open, even the best student will not help.

```mermaid
flowchart TB
  subgraph before["in advance"]
    D["documents"] --> C["pieces"] --> V[("vectors")]
  end
  subgraph ask["at a question"]
    Q["question"] --> S["search"] --> P["pieces + question"] --> M["model"] --> A["answer [1]"]
  end
  V --> S
```

## Preparation

Three files lie next to `app.cs`. The first two are the fake model from [module 01](../01-first-chat/overview.en.md) and the vector generator from module 05.

<details>
<summary>The files `FakeChatClient.cs` and `MeaningGenerator.cs`</summary>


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

`MeaningGenerator.cs`:

```csharp
using Microsoft.Extensions.AI;

/// <summary>A model without a network: four "meanings", a vector counts the words of each one.</summary>
public sealed class MeaningGenerator : IEmbeddingGenerator<string, Embedding<float>>
{
    private static readonly string[][] Meanings =
    [
        ["deliver", "arriv", "parcel", "courier", "late", "ship"],
        ["return", "refund", "money", "back"],
        ["tea", "sencha", "puer", "brew", "leaf"],
        ["pay", "card", "invoice", "price"],
    ];

    public int Texts { get; private set; }                  // how many texts have been sent to the model

    public Task<GeneratedEmbeddings<Embedding<float>>> GenerateAsync(IEnumerable<string> values,
        EmbeddingGenerationOptions? options = null, CancellationToken cancellationToken = default)
    {
        GeneratedEmbeddings<Embedding<float>> result = [];
        foreach (var text in values)
        {
            Texts++;
            var words = text.ToLowerInvariant().Split([' ', '.', ',', '?', '!'], StringSplitOptions.RemoveEmptyEntries);
            result.Add(new(Array.ConvertAll(Meanings,
                starts => 0.1f + words.Count(word => starts.Any(word.StartsWith)))));
        }
        return Task.FromResult(result);
    }

    public object? GetService(Type serviceType, object? serviceKey = null) =>
        serviceKey is null && serviceType.IsInstanceOfType(this) ? this : null;

    public void Dispose() { }
}
```


</details>

The third one hides the vector store behind two methods: add the texts of a document and find the suitable ones.

`Knowledge.cs`:

```csharp
using CommunityToolkit.VectorData.InMemory;
using Microsoft.Extensions.VectorData;

public sealed class Chunk
{
    [VectorStoreKey] public string Id { get; set; } = "";
    [VectorStoreData] public string Source { get; set; } = "";
    [VectorStoreData] public string Text { get; set; } = "";
    [VectorStoreVector(4, DistanceFunction = DistanceFunction.CosineSimilarity)] public string Embedding => Text;
}

/// <summary>Pieces of the shop's documents with a search by meaning.</summary>
public sealed class Knowledge : IDisposable
{
    private readonly InMemoryVectorStore _store = new(new() { EmbeddingGenerator = new MeaningGenerator() });

    public async Task AddAsync(string source, params IEnumerable<string> texts)
    {
        var chunks = _store.GetCollection<string, Chunk>("chunks");
        await chunks.EnsureCollectionExistsAsync();
        await chunks.UpsertAsync(texts.Select((text, i) => new Chunk { Id = $"{source}#{i + 1}", Source = source, Text = text }));
    }

    public async Task<List<Chunk>> FindAsync(string question, int top = 2, double threshold = 0.75)
    {
        List<Chunk> found = [];
        await foreach (var result in _store.GetCollection<string, Chunk>("chunks")
            .SearchAsync(question, top, new() { ScoreThreshold = threshold }))
            found.Add(result.Record);
        return found;
    }

    public void Dispose() => _store.Dispose();
}
```

## A question and an answer from the sources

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

- The search found one piece: the second one was cut off by the threshold 0.75.
- The pieces are numbered and lie inside tags; the question comes after them.
- The system message demands to answer **only** from the sources and allows "I do not know". Without it the model will complete the answer from memory.
- The number `[1]` turns into the name of a document, and the customer can open it.

The answer of the fake model is written in advance. A real one will compose it itself, but the request to it will be exactly this.

## Splitting documents

A whole document as one vector is a bad idea: the meaning of ten topics is averaged. A piece that is too small loses the context.

```csharp
var document = """
    # Returns
    Tea may be returned within 30 days. The pack must be closed.
    # Delivery
    A courier delivers in two days. On holidays delivery takes longer. The courier calls in advance.
    """;

foreach (var chunk in Splitter.Split(document, maximum: 75))
    Console.WriteLine($"{chunk.Length,3} | {chunk}");

static class Splitter
{
    /// <summary>Cuts by headings, then by sentences; every piece starts with its heading.</summary>
    public static IEnumerable<string> Split(string markdown, int maximum)
    {
        foreach (var section in markdown.Split("# ", StringSplitOptions.RemoveEmptyEntries))
        {
            var lines = section.Split('\n', 2);
            var heading = lines[0].Trim();
            var piece = "";
            foreach (var sentence in lines[1].Split(". ", StringSplitOptions.RemoveEmptyEntries))
            {
                var text = sentence.Trim().TrimEnd('.') + ".";
                if (piece.Length > 0 && heading.Length + 2 + piece.Length + text.Length > maximum)
                {
                    yield return $"{heading}: {piece.Trim()}";
                    piece = "";
                }
                piece += text + " ";
            }
            yield return $"{heading}: {piece.Trim()}";
        }
    }
}
```

```text
 69 | Returns: Tea may be returned within 30 days. The pack must be closed.
 41 | Delivery: A courier delivers in two days.
 74 | Delivery: On holidays delivery takes longer. The courier calls in advance.
```

The document is divided by headings, and a long section by sentences. The heading is repeated in every piece: without it "On holidays delivery takes longer" is still clear, but "within 30 days" is not. In practice a piece is 200–800 tokens; the exact number is chosen by measuring.

## When to use it

**Suitable:**

- help, rules, instructions, a support knowledge base;
- documents change more often than a model can be trained;
- an answer needs a source.

**Not suitable, better take something else:**

- a question to a table: "how much was sold" → an SQL query through a tool;
- everything fits into the request → pass it entirely, the search will not make mistakes;
- a style or a format is needed → examples in the prompt.

| Way to give knowledge | Updating | The source is visible | Price of a question |
|---|---|---|---|
| the whole text in the request | at once | yes | high |
| RAG | after recalculating the vectors | yes | low |
| fine-tuning a model | days | no | low, but an expensive preparation |

## Try it yourself

<details>
<summary>Ask "Do you sell cups?". What will get into the sources?</summary>


Nothing: the threshold is not passed, and the list is empty. The model will receive a question without sources; the right behavior for this case is in the [advanced theory](advanced.en.md).


</details>

<details>
<summary>Set `threshold: 0`. What will change in the request?</summary>


The source `[2]` about delivery will appear. Extra text costs money and distracts the model.


</details>

<details>
<summary>Split the document with `maximum: 200`. How many pieces will there be?</summary>


Two: one per section.


</details>

## Beginner mistakes

- ❌ Cutting the text every 500 characters → ✅ by sections and sentences.
- ❌ Twenty pieces "just in case" → ✅ a few best ones.
- ❌ Editing the prompt when the answer is wrong → ✅ look at what the search found first.
- ❌ Trusting the number of a source → ✅ check that there was such a piece.

## Summary

- RAG: find, put into the request, answer from what is found.
- Pieces follow the meaning and carry a heading.
- Sources are numbered and shown.

**Next:** the search in documents is useful not only to this application. How to give it to any assistant through a common protocol is in [module 07](../07-mcp/overview.en.md).

## Related materials

- [RAG](../../../llm/modules/07-rag/overview.en.md)
- [Context engineering](../../../llm/modules/12-context-engineering/overview.en.md)
- [LLM evals](../../../llm/modules/10-evals/overview.en.md)

## Sources

- [Retrieval-augmented generation (RAG)](https://learn.microsoft.com/dotnet/ai/conceptual/rag)
- [Data ingestion](https://learn.microsoft.com/dotnet/ai/conceptual/data-ingestion)
