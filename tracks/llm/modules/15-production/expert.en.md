---
title: "LLMs in production: expert"
lang: en
track: llm
kind: module
doc: expert
slug: 15-production
part: 3
tags: [llm,production,cost,latency,observability,guardrails,fallback,reliability]
versions: "Python 3.12+ (checked on 3.15); stdlib only"
status: draft
updated: 2026-12-03
---

# LLMs in production: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). Limits, prices and capabilities depend on the provider.

## Reference

| Area | What to consider |
|---|---|
| Cost | input and output tokens, prefix cache, choosing model size |
| Latency | time to first token, total time, streaming, percentiles |
| Reliability | timeouts, retries with jitter, fallback models, idempotency |
| Limits | requests and tokens per minute, queues, limiting concurrency |
| Observability | structured logs, metrics, tracing of calls and agent steps |
| Security | tool rights, data redaction, confirmations |
| Quality | eval in CI, monitoring on live data, user feedback |
| Rollout | gradual, with rollback, prompt versioning |

## Internals

- The nearest-rank percentile: `k = ceil(p/100 · n)`, the k-th in ascending order; in the example p95 of 10 values is the largest.
- A budget checks `spent + cost > limit` before charging: an overrun is impossible, unlike a check afterwards.
- A fallback chain tries models in order and accumulates the reasons for failure.

## Gotchas

### 1. The mean hides the tail

Verified: a mean of 1.85 s with p95 of 9.5 s.

### 2. A percentile on a small sample

On 10 measurements p95 equals the maximum; conclusions about the tail need more data.

### 3. Blocking before spending

Verified: the third charge was rejected, the spent amount stayed at 0.8.

### 4. A fallback model is a different model

Its answers may differ in format and quality.

### 5. Logs as a leak

Prompt texts and keys in logs are a frequent cause of leaks.

## Trade-offs and alternatives

- **Cheaper or better:** a small model for simple tasks, a large one for hard ones (routing).
- **Streaming or a whole answer:** responsiveness against simplicity.
- **Strict guardrails or flexibility:** security against false positives.
- **Your own layer or a gateway:** provider independence against maintenance.

## Interview questions

<details><summary>1. How to protect against unexpected spending?</summary>

A budget that refuses before spending, plus limits per user and per request.

→ [Basics](basics.en.md#cost)

</details>

<details><summary>2. Why is mean latency deceptive?</summary>

It hides the tail; in the example the mean is 1.85 s, p95 is 9.5 s.

→ [Basics](basics.en.md#latency)

</details>

<details><summary>3. What is p95?</summary>

The value below which 95% of measurements lie; it shows the tail.

→ [Basics](basics.en.md#latency)

</details>

<details><summary>4. What must not go into logs?</summary>

Prompt texts with personal data, keys and secrets.

→ [Basics](basics.en.md#logs)

</details>

<details><summary>5. Why a fallback model?</summary>

Availability on failure or a slow primary; an eval is needed on it too.

→ [Advanced theory](advanced.en.md#fallback-models)

</details>

<details><summary>6. What goes first: retries or a fallback model?</summary>

Retries with backoff, then the fallback.

→ [Advanced theory](advanced.en.md#fallback-models)

</details>

<details><summary>7. What can simple guardrails do?</summary>

Catch the obvious (for example email addresses); they do not fully protect against injection.

→ [Advanced theory](advanced.en.md#guardrails)

</details>

<details><summary>8. How to roll out prompt changes?</summary>

An eval in CI, gradual rollout, the ability to roll back.

→ [Advanced theory](advanced.en.md#rollout)

</details>

<details><summary>9. Gotcha: can a percentile on a small sample be trusted?</summary>

A percentile on a small sample is noisy: a sufficient sample is needed.

→ [Expert theory](expert.en.md#gotchas)

</details>

<details><summary>10. What to monitor in production?</summary>

Cost, latency percentiles, errors, refusal rate, quality on live data.

→ [Expert theory](expert.en.md#reference)

</details>

## Related materials

- Before: [basics](basics.en.md), [advanced theory](advanced.en.md)
- In the Claude track: [Deployment and production](../../../claude/modules/17-production/overview.en.md)

## Sources

- [Rate limits — Anthropic](https://docs.anthropic.com/en/api/rate-limits)
- [Site Reliability Engineering: Monitoring Distributed Systems — Google](https://sre.google/sre-book/monitoring-distributed-systems/)
- [OWASP Top 10 for LLM Applications](https://owasp.org/www-project-top-10-for-large-language-model-applications/)
