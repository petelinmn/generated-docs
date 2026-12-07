---
title: "Provider SDKs: expert"
lang: en
track: llm
kind: library
doc: expert
slug: provider-sdks
part: 1
tags: [llm-api, sdk, anthropic, openai, retries]
versions: "anthropic 2.17.0, openai 3.63.0, Python 3.12+"
status: draft
updated: 2026-12-07
---

# Provider SDKs: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md).

## Client settings

| Setting | Purpose |
|---|---|
| `api_key` | the key, otherwise from the environment |
| `base_url` | another address: a gateway, a local server |
| `max_retries` | retry count, 2 by default |
| `timeout` | request timeout |
| `default_headers` | headers for all requests |
| `http_client` | your own HTTP client: a proxy, a test transport |

`client.with_options(...)` changes settings for a single call.

## Exceptions

| Class | When |
|---|---|
| `APIConnectionError`, `APITimeoutError` | network, timeout |
| `BadRequestError` (400) | an invalid request |
| `AuthenticationError` (401), `PermissionDeniedError` (403) | key and rights |
| `NotFoundError` (404) | no such model or resource |
| `RateLimitError` (429) | a limit |
| `InternalServerError` (5xx) | a server-side failure |

The common base of replies with a status code is `APIStatusError`. Log the `request_id` for support requests.

## Gotchas

- SDK retries **multiply** with your own: 3 of yours × 3 SDK attempts = 9 requests.
- A retry after a timeout may bill the generation twice.
- `usage` fields are named differently: `input_tokens` and `prompt_tokens`.
- The same prompt behaves differently on another model — switching providers needs evals.
- Response objects are pydantic models: use `model_dump()` for JSON.

## Trade-offs

| Approach | Pros | Cons |
|---|---|---|
| SDK directly | every feature at once | tied to the provider |
| Own adapter | control and testability | maintained by hand |
| Aggregator | many providers | lags behind new features, one more dependency |

## Interview questions

<details><summary>1. Where do system instructions go in the two providers?</summary>

`system` and `instructions`.

→ [basics](basics.en.md#one-request-in-two-sdks)

</details>

<details><summary>2. What is an "OpenAI-compatible" server?</summary>

It mimics the request format, usually partially.

→ [basics](basics.en.md#chat-completions)

</details>

<details><summary>3. What does the SDK retry itself?</summary>

Transient errors, not a 400.

→ [advanced](advanced.en.md#retries-and-timeouts)

</details>

<details><summary>4. Why an adapter?</summary>

To keep provider differences in one place and ease testing.

→ [advanced](advanced.en.md#a-thin-adapter)

</details>

<details><summary>5. How to stay within limits in bulk processing?</summary>

Cap concurrency with a semaphore.

→ [advanced](advanced.en.md#concurrent-requests)

</details>

<details><summary>6. How to change the timeout for one request?</summary>

`with_options(timeout=...)`.

→ [expert](expert.en.md#client-settings)

</details>

<details><summary>7. What is the base class of HTTP status errors?</summary>

`APIStatusError`.

→ [expert](expert.en.md#exceptions)

</details>

<details><summary>8. Why are your own retries on top of the SDK risky?</summary>

Attempts multiply.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>9. Why may a retry after a timeout cost twice?</summary>

The first request may have completed on the server.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>10. The downside of aggregators?</summary>

They lag behind new provider features.

→ [expert](expert.en.md#trade-offs)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [03 · Working with APIs](../../modules/03-llm-apis/overview.en.md)
- [15 · LLMs in production](../../modules/15-production/overview.en.md)
- [Anthropic SDK](../../../claude/libraries/anthropic-sdk/overview.en.md)
- [05 · Tool use](../../modules/05-tool-use/overview.en.md)

## Sources

- [Anthropic Python SDK](https://github.com/anthropics/anthropic-sdk-python)
- [OpenAI Python SDK](https://github.com/openai/openai-python)
- [Anthropic API errors](https://platform.claude.com/docs/en/api/errors)
- [OpenAI error codes](https://platform.openai.com/docs/guides/error-codes)
- [OpenAI Responses API](https://platform.openai.com/docs/api-reference/responses)
