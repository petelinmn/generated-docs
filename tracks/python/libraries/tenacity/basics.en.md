---
title: "Tenacity: basics"
lang: en
track: python
kind: library
doc: basics
slug: tenacity
part: 2
tags: [tenacity,retry,backoff,resilience]
versions: "tenacity 9.2.1, Python 3.15"
status: draft
updated: 2026-12-24
---

# Tenacity: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [06 · Exceptions](../../modules/06-exceptions-and-context-managers/basics.en.md), [10 · Decorators](../../modules/10-decorators-and-closures/basics.en.md) · **Time:** ~1 h

## What this library is about

Calls over the network and to external services sometimes fail for temporary reasons: the network blinked, a service is overloaded, a database is restarting. A second later the same request usually goes through. Home-made `for attempt in range(3)` loops with `try/except` and `sleep` quickly become clumsy and error-prone: a limit forgotten, something that must not be repeated is repeated, the pause is the same for everyone. Tenacity moves the retry policy into a decorator ([module 10](../../modules/10-decorators-and-closures/basics.en.md)): how many times, how long to wait, which errors to retry.

By the end the reader can:

- limit the number of attempts and choose the pauses between them;
- retry only temporary errors, not any;
- decide what the calling code sees after the last failure;
- test a retry policy without real waiting.

## How retries work

An analogy: a call to a busy service. The first time you could not get through — you waited and dialled again; no luck — wait longer. After several attempts it is reasonable to stop and report that there is no connection. If you hear "no such number exists", calling back is pointless. Tenacity encodes exactly these rules: **when to stop**, **how long to wait**, **what counts as a reason to retry**.

```mermaid
flowchart TD
    A["Call the function"] --> B{"Exception?"}
    B -->|no| C["Return the result"]
    B -->|yes| D{"Retry this error?"}
    D -->|no| E["Propagate at once"]
    D -->|yes| F{"Attempt limit exhausted?"}
    F -->|yes| G["RetryError or the original exception"]
    F -->|no| H["Pause (wait)"]
    H --> A
```

New terms:

- **Transient error** — a failure that passes by itself: a dropped connection, a 503 response, a timeout.
- **Permanent error** — a retry will not help: an invalid request (400), no rights (403), a bug in the code.
- **Exponential backoff** — pauses grow (0.5 → 1 → 2 → 4 seconds) so as not to finish off an overloaded service with frequent requests.
- **Idempotency** — repeating a request does not change the result; only such operations are safe to retry.

Installation: `pip install tenacity`. The examples were run on Python 3.15.2, tenacity 9.2.1.

## Installation

```console
uv add tenacity
```

## retry and limiting attempts

```python
from tenacity import retry, stop_after_attempt, wait_fixed

calls = {"n": 0}


@retry(stop=stop_after_attempt(3), wait=wait_fixed(0))
def flaky() -> str:
    calls["n"] += 1
    if calls["n"] < 3:
        raise ConnectionError("down")
    return "ok"


print(flaky(), calls)
```

```text
ok {'n': 3}
```

- `stop_after_attempt(3)` — at most three attempts (the call + two retries).
- `wait_fixed(0)` — the pause between attempts (zero here for a fast example; in real code — seconds).
- Without `stop` the decorator retries **forever**, without `wait` — with no pauses.

## What the caller sees

```python
from tenacity import RetryError, retry, stop_after_attempt, wait_none


@retry(stop=stop_after_attempt(2), wait=wait_none())
def bad() -> None:
    raise ValueError("x")


@retry(stop=stop_after_attempt(2), wait=wait_none(), reraise=True)
def bad_reraise() -> None:
    raise ValueError("x")


try:
    bad()
except RetryError as e:
    print("RetryError, last error:", repr(e.last_attempt.exception()), "attempt", e.last_attempt.attempt_number)

try:
    bad_reraise()
except ValueError as e:
    print("original error:", e)
```

```text
RetryError, last error: ValueError('x') attempt 2
original error: x
```

By default `RetryError` is raised after the last attempt; the function's error is in `last_attempt`. With `reraise=True` the caller gets the original exception — usually more convenient, since existing `except` clauses keep working.

## Which errors to retry

```python
from tenacity import RetryError, retry, retry_if_exception_type, retry_if_result, stop_after_attempt, wait_none


@retry(retry=retry_if_exception_type(KeyError), stop=stop_after_attempt(3), wait=wait_none())
def only_key() -> None:
    raise ValueError("not in the retry list")


try:
    only_key()
except ValueError as e:
    print("not retried:", e, "| attempts:", only_key.statistics["attempt_number"])


@retry(retry=retry_if_result(lambda r: r is None), stop=stop_after_attempt(3), wait=wait_none())
def poll() -> None:
    return None


try:
    poll()
except RetryError as e:
    print("gave up, last result:", e.last_attempt.result())
```

```text
not retried: not in the retry list | attempts: 1
gave up, last result: None
```

Without `retry=` any exception is retried — including bugs like `TypeError`. Retry **only** temporary errors: `retry_if_exception_type((ConnectionError, TimeoutError))`. `retry_if_result` retries on a value (polling "is it ready").

## A scenario: a reliable call to an external API

A client from the [httpx library](../httpx/overview.en.md) calls an external service. Network failures and `5xx` responses must be retried with a growing pause, and `4xx` not: an invalid request will not become valid. The pauses in the example are collected in a list instead of real waiting (the `sleep=` parameter), so the example is fast and deterministic.

```python
import httpx
from tenacity import (
    RetryCallState, retry, retry_if_exception, stop_after_attempt, wait_exponential,
)

waits: list[float] = []                       # collect pauses instead of really sleeping
calls = {"n": 0}


def server(request: httpx.Request) -> httpx.Response:
    calls["n"] += 1
    path = request.url.path
    if path == "/flaky":
        return httpx.Response(503) if calls["n"] < 4 else httpx.Response(200, json={"ok": True})
    return httpx.Response(400, json={"error": "bad request"})


client = httpx.Client(base_url="https://api.example.com", transport=httpx.MockTransport(server))


def transient(exc: BaseException) -> bool:
    """Retry network failures and 5xx; never retry 4xx - the request itself is wrong."""
    if isinstance(exc, httpx.TransportError):
        return True
    return isinstance(exc, httpx.HTTPStatusError) and exc.response.status_code >= 500


def log_attempt(state: RetryCallState) -> None:
    print(f"attempt {state.attempt_number} failed, next pause {state.next_action.sleep}s")


@retry(
    retry=retry_if_exception(transient),
    stop=stop_after_attempt(5),
    wait=wait_exponential(multiplier=0.5, max=4),
    before_sleep=log_attempt,
    sleep=waits.append,
    reraise=True,
)
def fetch(path: str) -> dict:
    r = client.get(path)
    r.raise_for_status()
    return r.json()


print(fetch("/flaky"), "after", calls["n"], "calls")
calls["n"] = 0
try:
    fetch("/bad")
except httpx.HTTPStatusError as e:
    print("not retried:", e.response.status_code, "calls:", calls["n"])
print("pauses:", waits)
```

```text
attempt 1 failed, next pause 0.5s
attempt 2 failed, next pause 1.0s
attempt 3 failed, next pause 2.0s
{'ok': True} after 4 calls
not retried: 400 calls: 1
pauses: [0.5, 1.0, 2.0]
```

### Walkthrough

- The first three calls to `/flaky` returned `503`, the fourth `200`: the function returned data after 4 calls. The calling code noticed nothing but a delay.
- The pauses `0.5, 1.0, 2.0` are the result of `wait_exponential(multiplier=0.5, max=4)`: each is twice the previous, with a ceiling of 4 seconds. If all five attempts failed, the pauses would be `0.5, 1.0, 2.0, 4.0` (checked by a separate run).
- `/bad` returned `400`: the `transient` predicate said "do not retry", the exception came out at once, and there was one call to the server.
- `before_sleep=log_attempt` is called before every pause and receives the attempt state (`attempt_number`, `next_action.sleep`): this is how the retry history gets into the log.
- `reraise=True` gives the caller the original `HTTPStatusError` rather than the `RetryError` wrapper: existing `except httpx.HTTPStatusError` keep working.
- The `transient` predicate is an ordinary function: the "what to retry" policy can be tested separately from the network.

## Which retries are harmful

A retry is not free insurance. First, it **multiplies load**: if a service is overloaded and a thousand clients repeat requests without pauses, they finish it off. So pauses grow, and in large systems random spread is added (`wait_random_exponential`) so that clients do not hit in the same second. Second, a retry is **unsafe for operations with side effects**: if `POST /pay` reached the server but the response was lost, a retry will charge twice; such calls are retried only with an idempotency key. Third, **retrying programming errors is pointless**: without `retry=` the decorator repeats any exception, and a `TypeError` caused by a bug will be tried all five times before showing itself (checked: 5 attempts).

A general time limit is also needed: five attempts with 30-second pauses turn a failure into a two-minute wait. For a time limit there is `stop_after_delay`, and `stop_after_attempt(3) | stop_after_delay(10)` stops on whichever condition comes first. A web request handler usually should not wait more than a couple of seconds: the user will leave sooner, and retries are better moved to a background task.

## How to test a retry policy

Retries are code that fires rarely and at an inconvenient time, so it must be checked in advance. Real pauses in tests are unacceptable: five attempts with an exponential pause would stretch a test by seconds. The way from the scenario is to pass `sleep=` your own function that records the pause instead of waiting: the test is fast, and the list of pauses can be compared with the expected one. The second technique is an "unreliable" stand-in for a server that fails a given number of times and then answers successfully (like `/flaky` with `MockTransport`): this checks that the function finally returns a result and that the number of calls matches the expected.

The boundaries of the policy are checked separately. A test "after the limit the caller sees the original exception" protects against an accidental change of `reraise`. A test "a 400 error is not retried" protects against a widening of the predicate that would quietly turn every client error into five requests to the server. Such checks are cheap, while errors in a retry policy are usually found during an outage, when they are hardest to fix.

Finally, retries need to be seen at work. Recording every attempt (`before_sleep`) with the counter and the pause makes it possible to notice that a service is "ailing": if retries show up in the log more and more often, it is a sign of trouble before a complete failure. Well-tuned retries hide failures from the user but not from developers.

One question remains: where to put retries. The rule: on the narrowest call that can temporarily break (one API call), not on the whole business operation. If a function with several steps having side effects is wrapped with a retry, on a failure at the last step the preceding ones are repeated too. Besides, retries should not be nested: three levels of three attempts make nine calls to an already ailing service, and the waiting grows multiplicatively.

The overall design rule: a retry is a decision that the failure is temporary and that it is safe to repeat exactly this operation. If there is no certainty in either, it is better to show the error at once.

## When to use what

| Situation | Solution | Why |
|---|---|---|
| a call to an external API over the network | tenacity: retry temporary errors | failures are brief |
| a 4xx response, a validation error | do not retry | the request is invalid, a retry is useless |
| the operation is not idempotent | an idempotency key or no retry | otherwise duplicates |
| a service is persistently unavailable | a circuit breaker | retries only add load |
| the retry is needed in the background, not in a request | a task queue ([recipe](../../recipes/background-tasks/overview.en.md)) | the user does not wait |
| a ready client already has retries | its own settings | do not duplicate |

Comparison: in C# the analogue is Polly ([material](../../../csharp/libraries/polly/overview.en.md)) with retry and circuit-breaker strategies; in Tenacity the policy is set with the decorator's parameters.

## Try it yourself

1. Let all five attempts fail with `ConnectionError`. What pauses and how many calls?
2. Remove `reraise=True`. What does the calling code get after the last failure?
3. Remove `retry=`. How many times will a function that raises `TypeError` be tried?
4. Why did `/bad` call the server only once in the scenario?

<details>
<summary>Answers</summary>

1. Pauses `[0.5, 1.0, 2.0, 4.0]`, five calls (one fewer pause than attempts: after the last there is nothing to wait for).
2. `RetryError`, containing the last attempt (`e.last_attempt.exception()`).
3. Five times: without a predicate any exception is repeated, including programming errors.
4. The `transient` predicate returned `False` for code 400, so no retry was scheduled and the exception came out at once.

</details>

## Summary

- `@retry` turns an unreliable call into a reliable one: the policy is set with `stop`, `wait`, `retry`.
- Only temporary errors are retried; the `retry=` predicate separates a network failure from an invalid request.
- Pauses grow exponentially and are capped; the number of attempts and the total time are limited.
- `reraise=True` keeps the original exception; `before_sleep` writes the retry history.
- A retry is safe only for idempotent operations.

**Next:** the [advanced level](advanced.en.md) covers asynchronous retries, combining stop conditions and tests; the call itself is made by [httpx](../httpx/overview.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [httpx](../httpx/overview.en.md)
- Analogues: [C#: Polly](../../../csharp/libraries/polly/overview.en.md)

## Sources

- [Tenacity: documentation](https://tenacity.readthedocs.io/en/latest/)
- [Tenacity: API Reference](https://tenacity.readthedocs.io/en/latest/api.html)
- [Tenacity on GitHub: README](https://github.com/jd/tenacity)
