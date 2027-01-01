---
title: "06 · Answers from your own data (RAG): expert"
lang: en
track: dotnet-ai
kind: module
doc: expert
slug: 06-rag
part: 2
tags: [dotnet, llm, rag, vector-search, chunking, citations]
versions: ".NET 11; Microsoft.Extensions.AI 11.1; CommunityToolkit.VectorData.InMemory 1.0; Microsoft.ML.Tokenizers 3.0"
status: draft
updated: 2027-01-01
---

# 06 · Answers from your own data (RAG): expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~45 min

The files `FakeChatClient.cs`, `MeaningGenerator.cs` and `Knowledge.cs` are from the section ["Preparation"](basics.en.md#preparation).

## Reference: the knobs

| Stage | What is tuned | Sign of a problem |
|---|---|---|
| reading | PDF, tables, pictures | rubbish in the pieces |
| splitting | size, overlap, heading | a neighboring piece is found |
| vector | the model, what goes into the text | synonyms are not found |
| search | `top`, threshold, filter, hybrid | the needed one is not in the first k |
| reranking | a judge model, how many to keep | the needed one is there but far |
| request | the order of pieces, rules | the source is there, the answer is wrong |
| answer | citations, refusal | fiction |

The library Microsoft.Extensions.DataIngestion assembles the first three stages into a pipeline: reading Markdown and PDF, splitting by headings, enrichment, writing to a store.

> ⚠️ Check: the DataIngestion packages are released only as previews, they were not run here; their API may change.

## Tokens

```csharp
#:package Microsoft.ML.Tokenizers@3.0.0
#:package Microsoft.ML.Tokenizers.Data.O200kBase@3.0.0
using Microsoft.ML.Tokenizers;

Tokenizer tokenizer = TiktokenTokenizer.CreateForEncoding("o200k_base");
foreach (var text in new[] { "Return tea within 30 days", "Верните чай в течение 30 дней", "SN-200-PU-17" })
    Console.WriteLine($"{text.Length,2} characters, {tokenizer.CountTokens(text),2} tokens: {text}");

var longText = string.Join(' ', Enumerable.Repeat("Tea is good.", 100));
var end = tokenizer.GetIndexByTokenCount(longText, 50, out _, out var used);
Console.WriteLine($"the first {used} tokens are {end} characters of {longText.Length}");
```

```text
25 characters,  6 tokens: Return tea within 30 days
29 characters,  8 tokens: Верните чай в течение 30 дней
12 characters,  7 tokens: SN-200-PU-17
the first 50 tokens are 162 characters of 1299
```

The size of a piece and the room in a request are counted in tokens and not in characters: Russian text and article numbers are divided finer than English words. Every family of models has its own vocabulary: `o200k_base` is right for OpenAI models, for others it is an approximation. `GetIndexByTokenCount` finds where to cut.

## Reranking

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:package CommunityToolkit.VectorData.InMemory@1.0.2
#:property PublishAot=false
#:include FakeChatClient.cs
#:include MeaningGenerator.cs
#:include Knowledge.cs
using Microsoft.Extensions.AI;
using IChatClient judge = new FakeChatClient((messages, _) =>
    new(ChatRole.Assistant, messages[^1].Text.Contains("open pack") ? """{"data":3}""" : """{"data":1}"""));
using Knowledge knowledge = new();
await knowledge.AddAsync("refund.md",
    "Return tea and get your money back within 30 days.", "You cannot return an open pack of tea.");

var question = "May I return tea if I have already opened it?";
var found = await knowledge.FindAsync(question, top: 2, threshold: 0);
List<(int Score, Chunk Chunk)> scored = [];
foreach (var chunk in found)
    scored.Add(((await judge.GetResponseAsync<int>(
        $"How well does the text answer the question, from 0 to 3?\nQuestion: {question}\nText: {chunk.Text}")).Result, chunk));
foreach (var (score, chunk) in scored.OrderByDescending(s => s.Score))
    Console.WriteLine($"{score} {chunk.Text}");
```

```text
3 You cannot return an open pack of tea.
1 Return tea and get your money back within 30 days.
```

A vector compares a question and a text separately. **Reranking** reads them together and rates whether the text answers the question: the piece about an open pack rose to the top. So 30–50 candidates are taken by the search, and the model gets the best 3–5. The judge is a language model or a special ranking model, which is cheaper and faster.

## Evaluating the search

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:package CommunityToolkit.VectorData.InMemory@1.0.2
#:property PublishAot=false
#:include MeaningGenerator.cs
#:include Knowledge.cs
using Knowledge knowledge = new();
await knowledge.AddAsync("refund.md", "Return tea and get your money back.");
await knowledge.AddAsync("delivery.md", "The courier delivers a parcel in two days.");
await knowledge.AddAsync("payment.md", "Pay by card or by invoice.");

(string Question, string Expected)[] examples =
[
    ("When will the parcel arrive?", "delivery.md"),
    ("I want a refund", "refund.md"),
    ("Is there an invoice for the courier delivery by parcel?", "payment.md"),
    ("The card does not work", "payment.md"),
];
foreach (var k in new[] { 1, 2 })
{
    var hits = 0;
    foreach (var (question, expected) in examples)
        if ((await knowledge.FindAsync(question, k, 0)).Any(c => c.Source == expected))
            hits++;
    Console.WriteLine($"recall@{k} = {(double)hits / examples.Length:0.00}");
}
```

```text
recall@1 = 0.75
recall@2 = 1.00
```

**Recall in the first k** (recall@k) is the share of questions for which the needed document got into the first k. It is the ceiling of the whole system: what is not among the found, the model will not tell. Questions are taken from real letters. Here the compound question about delivery and an invoice hit the target only from the second place.

## Gotchas

- A model notices the beginning and the end of a long context better: important pieces are placed closer to the question.
- Identical phrases in the footer of every page litter the search: they are removed before splitting.
- "Do not answer outside the sources" does not prevent a model from retelling a source incorrectly.
- Overlapping pieces give almost identical results: repetitions are removed.
- The date of a document matters: without it a model will not understand which rule is newer.
- A cache of answers lives longer than a document: the version of the knowledge base is included in the key.

## Interview questions

<details>
<summary>How does RAG differ from fine-tuning?</summary>


RAG gives facts in the request: it is updated at once, the source is visible. Fine-tuning changes behavior and style, and facts from it cannot be verified.


</details>

<details>
<summary>The answer is wrong. Where to start?</summary>


Look at the found pieces. If the needed one is missing, repair the search; if it is there, the request or the model.


</details>

<details>
<summary>How to choose the size of a piece?</summary>


The smallest one that is clear without its neighbors. Check several sizes on recall@k.


</details>

<details>
<summary>Why an overlap?</summary>


A thought on a border gets entirely into at least one piece. The price is repetitions.


</details>

<details>
<summary>Is it possible to search by small pieces and give large ones?</summary>


Yes, the "small to big" technique: the vector belongs to a sentence, the whole section goes into the request.


</details>

<details>
<summary>How not to show a closed document?</summary>


Permissions are stored with the piece and checked by the search filter. A request in the prompt is not protection.


</details>

<details>
<summary>How to update?</summary>


By an event or a schedule: a hash, replacing all pieces of the document, deleting the disappeared ones.


</details>

<details>
<summary>The model's window is a million tokens. Is RAG needed?</summary>


Often yes: price, delay, permissions and sources. For a small set, no.


</details>

<details>
<summary>How to catch fiction?</summary>


Literal citations with a check, an evaluation "does the answer follow from the sources", a refusal when the search is weak.


</details>

<details>
<summary>The question is in Russian, the documents are in English?</summary>


A multilingual embedding model or a translation of the query; full-text search will not work without a translation.


</details>

<details>
<summary>When to make the search a tool?</summary>


Compound questions, refining searches, questions that need no search.


</details>

## Code review checklist

- Permissions are checked by a filter.
- An empty result does not reach the model.
- Pieces contain a heading, a source and a date.
- References in the answer are checked by code.
- The size of the context is limited in tokens.
- There is a set of questions and a measurement of recall@k.
- The text of documents is marked as data.

## Related materials

- [RAG](../../../llm/modules/07-rag/overview.en.md)
- [Context engineering](../../../llm/modules/12-context-engineering/overview.en.md)
- [LLM evals](../../../llm/modules/10-evals/overview.en.md)

## Sources

- [Microsoft.Extensions.DataIngestion](https://learn.microsoft.com/dotnet/ai/conceptual/medi-library)
- [Use Microsoft.ML.Tokenizers](https://learn.microsoft.com/dotnet/ai/how-to/use-tokenizers)
- [Lost in the Middle](https://arxiv.org/abs/2307.03172)
