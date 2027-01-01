---
title: "12 · Production: expert"
lang: en
track: dotnet-ai
kind: module
doc: expert
slug: 12-production
part: 3
tags: [dotnet, llm, cost, observability, rate-limiting, local-models]
versions: ".NET 11; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# 12 · Production: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~50 min

## The provider's prompt cache

A provider keeps the processed beginning of a request and charges less for it when it matches. It has to match **exactly and from the very start**, so the order of the parts decides everything:

1. descriptions of tools;
2. the system prompt;
3. constant documents;
4. the history;
5. the new question.

A date and the customer's name in the first line of the system prompt reset the cache. They are moved to the end. Tools are passed in a constant order: a dictionary with another order is another request. `UsageDetails.CachedInputTokenCount` shows how many tokens were taken from the cache. The minimum length, the lifetime and the price of writing differ between providers.

Do not confuse it with `UseDistributedCache`: that returns a ready answer and does not call the model.

## Changing a model

Models become outdated and are switched off on the provider's schedule. The order:

1. Pin a version with a date so that a change does not happen by itself.
2. Run the example set on the new one, compare quality, price, time.
3. Correct the prompt: tricks for the old model may hinder the new one.
4. Check tools and answer schemas.
5. Release to 5%, watch the metrics and marks, widen.
6. Keep the old one available until the end of its term.

Embeddings cannot be changed this way: vectors of different models are not comparable, and the whole index is built anew next to the old one.

## Analysing cases

| Sign | Where to look | A frequent reason |
|---|---|---|
| the bill grew, the requests are as many | input tokens per request | a long history, the prompt cache was reset by an edit |
| the bill grew, the answers are as many | model calls per question | a loop of tools, retries |
| a slow first word | time by steps of a trace | search, checking the question, a cold local model |
| many 429 | tokens per minute | a burst; a queue and a reserve are needed |
| quality fell without a deployment | `gen_ai.response.model` | the provider changed the version |
| answers are cut | `FinishReason = Length` | `MaxOutputTokens` is small |

## Capacity

A provider limits both requests and tokens per minute. With 40 dialogs a minute and 3,000 tokens per question 120,000 tokens a minute are needed; three times more is planned for a burst. Background tasks (summaries, labelling) are separated from the chat: a quota of their own or the batch mode, which is cheaper and answers later.

A call holds a connection but not a thread: a server on async withstands thousands of waiting dialogs. Simultaneous requests to the model have to be limited and not threads.

## Reference: what to record

| Field | What for |
|---|---|
| `gen_ai.request.model`, `gen_ai.response.model` | what was asked for and what answered |
| `gen_ai.usage.input_tokens`, `output_tokens` | the price |
| the prompt version | comparison |
| the feature, the experiment group | a breakdown |
| the time to the first word | the feeling of speed |
| `FinishReason` | cuts and filters |
| document ids | analysing wrong answers |
| the customer's mark | quality |

The customer's id is not put into **metrics**: there are too many values. Its place is in a trace.

## Gotchas

- **`Usage` in streaming** comes with the last piece: on a cancellation it is absent, and the money is charged.
- **An agent multiplies the price:** one question is five to ten requests with a growing history.
- **A test environment with a real key** spends money unnoticed: a separate key and a limit.
- **Automatic retries inside the provider's SDK** together with yours give nine attempts instead of three.
- **Compression of a server response** delays streaming: it is turned off for `text/event-stream`.

## Interview questions

<details>
<summary>Why does a long dialog get more expensive faster than the number of questions grows?</summary>

The whole history is sent with every question: the sum grows roughly as the square of the number of turns.

</details>

<details>
<summary>How to lower the price without changing the model?</summary>

Shorten the history, put the constant part first for the prompt cache, remove superfluous tools and documents, limit the answer.

</details>

<details>
<summary>How does a prompt cache differ from a cache of answers?</summary>

The first makes processing the beginning cheaper, and the model answers anew; the second returns an old answer.

</details>

<details>
<summary>Which timeout to set?</summary>

Seconds for the first word, a separate one for a pause between words, a big one overall.

</details>

<details>
<summary>The provider is unavailable. What to do?</summary>

A retry with a wait, a fallback provider before the first word, then an honest answer and a handover to an employee.

</details>

<details>
<summary>Quality fell, the code did not change. Where to start?</summary>

Compare `gen_ai.response.model` before and after, run the example set.

</details>

<details>
<summary>When is your own model more profitable?</summary>

Data must not be given away, or the load is constant and high and the task is narrow.

</details>

<details>
<summary>How to limit the spending of one customer?</summary>

A limiter by their id before the call to the model and a daily limit of tokens.

</details>

<details>
<summary>Why is the experiment group chosen by a hash and not at random?</summary>

A customer has to see one version in all requests.

</details>

<details>
<summary>What has to be recorded to analyse a wrong answer?</summary>

The versions of the prompt and the model, the found documents, the tool calls.

</details>

## Code review checklist

- Limits are checked before a request.
- The model name and prices are in settings, the version is pinned.
- The `CancellationToken` is passed down to the provider.
- Retries are limited and do not add up with the SDK's retries.
- A trace has the prompt version, tokens and the feature, and no personal data.
- The constant part of a request comes first.
- There is a fallback path and a clear refusal.

## Related materials

- [Pipeline and dependency injection](../04-pipeline-and-di/overview.en.md)
- [Evaluation and testing](../10-evaluation-and-testing/overview.en.md)
- [LLM in production](../../../llm/modules/15-production/overview.en.md)
- [Observability](../../../observability/overview.en.md)

## Sources

- [OpenTelemetry: generative AI semantic conventions](https://opentelemetry.io/docs/specs/semconv/gen-ai/)
- [UsageDetails](https://learn.microsoft.com/dotnet/api/microsoft.extensions.ai.usagedetails)
- [OpenTelemetryChatClient](https://learn.microsoft.com/dotnet/api/microsoft.extensions.ai.opentelemetrychatclient)
