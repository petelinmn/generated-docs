---
title: "Tenacity: expert"
lang: en
track: python
kind: library
doc: expert
slug: tenacity
part: 2
tags: [tenacity,retry,backoff,resilience]
versions: "tenacity 9.2.1, Python 3.15"
status: draft
updated: 2026-12-04
---

# Tenacity: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). The examples were run on Python 3.15.2, tenacity 9.2.1.

## Reference

| `stop` strategy | When to stop |
|---|---|
| `stop_after_attempt(n)` | after n attempts |
| `stop_after_delay(s)` | s seconds after the start |
| `stop_before_delay(s)` | if the next wait would go past s |
| `stop_never` | never (the default) |
| `stop_when_event_set(event)` | on a `threading.Event` |
| `a \| b` | on any condition (`stop_any`); `stop_all` — on all |

| `wait` strategy | The pause |
|---|---|
| `wait_none()` | none (the default) |
| `wait_fixed(s)` | constant |
| `wait_random(min, max)` | random |
| `wait_incrementing(start, increment, max)` | linear growth |
| `wait_exponential(multiplier, max, min, exp_base)` | exponential |
| `wait_random_exponential(multiplier, max)` | random within the exponential |
| `wait_exponential_jitter(initial, max, exp_base, jitter)` | exponential + uniform jitter |
| `wait_chain(...)` | one strategy per attempt in turn |
| `a + b` | the sum of waits |

| `retry` condition | Retry if |
|---|---|
| `retry_if_exception_type(types)` | an exception of this type |
| `retry_if_not_exception_type(types)` | an exception not of this type |
| `retry_unless_exception_type(types)` | until an exception of this type appears |
| `retry_if_exception(pred)` | a predicate on the exception |
| `retry_if_exception_cause_type(types)` | the cause (`__cause__`) is of this type |
| `retry_if_result(pred)` / `retry_if_not_result(pred)` | a predicate on the result |
| `retry_if_exception_message(...)`, `retry_if_not_exception_message(...)` | by the error text |
| `retry_any(...)`, `retry_all(...)`, `a \| b`, `a & b` | combinations |

| `retry`/`Retrying` parameter | Purpose |
|---|---|
| `reraise` | raise the original error instead of `RetryError` |
| `retry_error_callback` | return a value instead of `RetryError` |
| `before`, `after`, `before_sleep` | callbacks |
| `sleep` | the sleep function (substituted in tests) |
| `retry_error_cls` | your own final error class |

## Internals

The decorator creates a `Retrying` (or `AsyncRetrying`) object and calls the function in a loop. After each attempt a `RetryCallState` is built (number, result or error, time). The sequence: function → `retry(state)` decides whether to retry → `stop(state)` decides whether to give up → `wait(state)` computes the pause → `before_sleep` → `sleep` → the next attempt. That is why `stop_after_delay` will not interrupt an attempt already running.

```python
from tenacity import RetryError, retry, stop_after_attempt, wait_none


@retry(stop=stop_after_attempt(2), wait=wait_none())
def g() -> None:
    raise KeyError("k")


try:
    g()
except RetryError as e:
    print(type(e).__name__, "| cause:", repr(e.__cause__))
```

```text
RetryError | cause: KeyError('k')
```

`RetryError` is linked to the original error through `__cause__`. Strategies are plain callables `state -> value`: you can write your own as a function.

## Gotchas

- **Non-idempotent operations.** The request went through, the response was lost, a retry performs the action a second time. Use idempotency keys or retry only reads.
- **`@retry` with no parameters** retries forever and any errors, including bugs.
- **Nested retries** multiply attempts: 3 × 3 = 9 requests; retry at one level.
- **`stop_after_delay`** is checked between attempts: a long attempt still runs to the end; also limit the call timeout.
- **Retries without jitter** produce a storm of requests on a mass failure (thundering herd).
- **A blocking wait.** A synchronous `@retry` calls `time.sleep` and blocks the thread; in async code use an async function, otherwise the event loop is blocked.
- **Secrets in logs:** `before_sleep_log` writes the exception texts.

## Trade-offs and alternatives

- **A hand-written loop**: zero dependencies, but the logic of waits and conditions is rewritten each time.
- **`backoff`**: a similar library with decorators.
- **Built-in client retries** (`httpx.HTTPTransport(retries=…)`, urllib3 `Retry`): only for connection errors; for the rest you need tenacity.
- **A circuit breaker** is a separate pattern: retries cure short failures, a breaker protects from long ones.

## Interview questions

<details><summary>1. What does `@retry` with no arguments do?</summary>

It retries the function on **any** exception, with no limit on attempts and no pause. You almost always need to set `stop` and `wait`.

→ [basics](basics.en.md#retry-and-limiting-attempts)

</details>

<details><summary>2. What does the function raise when attempts run out?</summary>

`RetryError` with the last attempt in `last_attempt`; with `reraise=True` — the original exception.

→ [basics](basics.en.md#what-the-caller-sees)

</details>

<details><summary>3. How do you retry only certain errors?</summary>

`retry=retry_if_exception_type(...)`; other errors propagate at once, without retries.

→ [basics](basics.en.md#which-errors-to-retry)

</details>

<details><summary>4. Why jitter in an exponential wait?</summary>

So many clients do not retry at the same moment (thundering herd): a random addition spreads the attempts over time.

→ [advanced](advanced.en.md#exponential-backoff-and-jitter)

</details>

<details><summary>5. How do you retry on a result rather than an error?</summary>

`retry_if_result(predicate)`; when attempts run out — `RetryError` (or `retry_error_callback`).

→ [basics](basics.en.md#which-errors-to-retry)

</details>

<details><summary>6. How do you test code with retries without waiting?</summary>

`wait_none()` in tests or a fake `sleep=` in `Retrying`; check `statistics`.

→ [advanced](advanced.en.md#tests-without-real-sleeps)

</details>

<details><summary>7. Does `@retry` work with async functions?</summary>

Yes: the decorator picks the variant itself (`AsyncRetrying`) and uses `asyncio.sleep`.

→ [advanced](advanced.en.md#async)

</details>

<details><summary>8. What must not be retried carelessly?</summary>

Non-idempotent operations (a payment, creating an order) — a retry after a lost response doubles the effect; use idempotency keys.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>9. What is `TryAgain`?</summary>

A signal exception: "retry", regardless of `retry=`; used inside a function for custom logic.

→ [advanced](advanced.en.md#the-retrying-block-and-callbacks)

</details>

<details><summary>10. Why is tenacity better than a hand-written loop?</summary>

Declarative conditions, composable strategies, async, logging and statistics out of the box; a loop means fewer dependencies for a simple case.

→ [expert](expert.en.md#trade-offs-and-alternatives)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [httpx](../httpx/overview.en.md)
- Analogues: [C#: Polly](../../../csharp/libraries/polly/overview.en.md)

## Sources

- [Tenacity: API Reference](https://tenacity.readthedocs.io/en/latest/api.html)
- [Tenacity: documentation](https://tenacity.readthedocs.io/en/latest/)
- [AWS: Exponential Backoff And Jitter](https://aws.amazon.com/blogs/architecture/exponential-backoff-and-jitter/)
- [httpx: Transports (retries)](https://www.python-httpx.org/advanced/transports/)
