---
title: "Working with LLM APIs: expert"
lang: en
track: llm
kind: module
doc: expert
slug: 03-llm-apis
part: 1
tags: [llm,api,rest,streaming,sse,rate-limit,retry,backoff,token-cost]
versions: "Python 3.12+ (checked on 3.15); provider-neutral, no network calls"
status: draft
updated: 2026-12-03
---

# Working with LLM APIs: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). Fields, limits and prices depend on the provider and API version: consult the documentation.

## Reference

| Topic | What matters |
|---|---|
| Authentication | a key in a header; the format depends on the provider |
| Roles | `user`, `assistant`, the system message |
| Answer limit | `max_tokens` or an analog; the stop reason comes in the response |
| Stop sequences | interrupt generation |
| Streaming | SSE; event types depend on the provider |
| Errors | 4xx — client, 429 — limit, 5xx — server |
| Idempotency | needed for safe retries |
| Structured output | a schema in the request or tools; checking is still needed |
| Token usage | returned in the response: the basis of accounting |

## Internals

- A request is JSON over HTTPS; the answer is whole or an SSE stream ([MDN](https://developer.mozilla.org/en-US/docs/Web/API/Server-sent_events/Using_server-sent_events)).
- A stream is parsed line by line; a blank line ends an event.
- A retry with jitter spreads clients over time (verified in the example: the delays differ).

## Gotchas

### 1. Provider-specific fields

The same code for two providers breaks on the system message (verified: `system` is in one request and absent from the other).

### 2. A retry without idempotency

Retrying a state-changing request may perform the action twice.

### 3. The answer is cut off silently

If `max_tokens` is hit the text just stops: check the stop reason.

### 4. Cost grows nonlinearly

20 turns cost 3.59 times more than 20 single ones (illustrative prices).

## Trade-offs and alternatives

- **An SDK against HTTP:** convenience against control.
- **Your own wrapper against a gateway library:** provider independence against maintaining a layer.
- **A stream against a whole answer:** responsiveness against simplicity.

## Interview questions

<details><summary>1. Why are LLM APIs "stateless"?</summary>

The server does not store the dialogue: the client sends the whole history each time.

→ [Basics](basics.en.md#stateless)

</details>

<details><summary>2. How do the Anthropic and OpenAI styles differ in the system message?</summary>

In the Anthropic Messages API it is a separate field, in OpenAI Chat Completions the first message.

→ [Basics](basics.en.md#request-shape)

</details>

<details><summary>3. How do you retry requests on 429?</summary>

With exponential backoff and jitter, respecting `retry-after`, with an attempt limit.

→ [Advanced theory](advanced.en.md#retries-and-limits)

</details>

<details><summary>4. Which errors should not be retried?</summary>

Client errors such as 400 and 401.

→ [Advanced theory](advanced.en.md#retries-and-limits)

</details>

<details><summary>5. What is SSE?</summary>

An event stream over HTTP: `data:` lines separated by blank lines; used to deliver streaming output.

→ [Advanced theory](advanced.en.md#streaming)

</details>

<details><summary>6. Why does a dialogue get more expensive faster than the number of turns?</summary>

The history is sent again; in the example 20 turns cost 3.59 times more than 20 single-turn requests.

→ [Advanced theory](advanced.en.md#cost)

</details>

<details><summary>7. Where should an API key be kept?</summary>

In an environment variable or a secrets manager; call the API from a server.

→ [Basics](basics.en.md#keys-and-security)

</details>

<details><summary>8. Why pass `sleep` as a parameter?</summary>

So a test does not wait and checks the retry logic deterministically.

→ [Advanced theory](advanced.en.md#retries-and-limits)

</details>

<details><summary>9. How do you test code that calls an LLM?</summary>

Replace the client with a stub; mark integration tests and skip them without a key.

→ [Advanced theory](advanced.en.md#best-practices)

</details>

<details><summary>10. Why jitter?</summary>

So clients do not retry at the same moment and create a load peak.

→ [Advanced theory](advanced.en.md#retries-and-limits)

</details>

## Related materials

- Before: [basics](basics.en.md), [advanced theory](advanced.en.md)
- In the Claude track: [Messages API](../../../claude/modules/02-messages-api/overview.en.md)

## Sources

- [Messages API — Anthropic](https://docs.anthropic.com/en/api/messages)
- [Rate limits — Anthropic](https://docs.anthropic.com/en/api/rate-limits)
- [Server-sent events — MDN](https://developer.mozilla.org/en-US/docs/Web/API/Server-sent_events/Using_server-sent_events)
