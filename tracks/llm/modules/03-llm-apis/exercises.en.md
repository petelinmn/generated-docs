---
title: "Exercises: working with LLM APIs"
lang: en
track: llm
kind: module
doc: exercises
slug: 03-llm-apis
part: 1
tags: [llm,api,rest,streaming,sse,rate-limit,retry,backoff,token-cost]
versions: "Python 3.12+ (checked on 3.15); provider-neutral, no network calls"
status: draft
updated: 2026-12-03
---

# Exercises: working with LLM APIs

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. Rely on the [advanced theory](advanced.en.md).

## 1. 🟢 A key from the environment

**Task:** write `get_key(env)` that reads `LLM_API_KEY` and raises `RuntimeError` if there is no key.

**Expected result:** the message `LLM_API_KEY is not set` and the value `k`.

<details><summary>Hint</summary>

Accept the environment dictionary as a parameter so the function is easy to test.

</details>

<details><summary>Solution</summary>

```python
import os

def get_key(env=os.environ):
    key = env.get("LLM_API_KEY")
    if not key:
        raise RuntimeError("LLM_API_KEY is not set")
    return key

try: get_key({})
except RuntimeError as e: print(e)             # LLM_API_KEY is not set
print(get_key({"LLM_API_KEY": "k"}))           # k
```

</details>

## 2. 🟢 Dialogue history

**Task:** write `append_turn(history, user, answer)` that returns a new history.

**Expected result:** after two turns there are 4 messages, the last one is `ok`.

<details><summary>Hint</summary>

Do not mutate the original list: return a new one.

</details>

<details><summary>Solution</summary>

```python
def append_turn(history, user, answer):
    return history + [{"role": "user", "content": user}, {"role": "assistant", "content": answer}]

h = []
h = append_turn(h, "hi", "hello"); h = append_turn(h, "bye", "ok")
print(len(h), h[-1]["content"])   # 4 ok
```

</details>

## 3. 🟡 Which errors to retry

**Task:** implement `should_retry(status)`: retry 429 and 5xx.

**Expected result:** for 400, 401, 429, 500, 503 — `False, False, True, True, True`.

<details><summary>Hint</summary>

The 5xx range is `500 <= status < 600`.

</details>

<details><summary>Solution</summary>

```python
def should_retry(status):
    return status == 429 or 500 <= status < 600

print([should_retry(s) for s in (400, 401, 429, 500, 503)])   # [False, False, True, True, True]
```

</details>

## 4. 🔴 Exponential delay with a cap

**Task:** implement `backoff(n, base, cap)` without randomness: `min(cap, base * 2**n)`; add full jitter as a separate function and explain why "wait plus randomness" beats pure exponential.

**Expected result:** for `n=0..6`, `base=1`, `cap=30` — `1, 2, 4, 8, 16, 30, 30`.

<details><summary>Hint</summary>

Jitter is `random.uniform(0, backoff(n))`; pass the seed as a parameter.

</details>

<details><summary>Solution</summary>

```python
def backoff(n, base=1.0, cap=30.0):
    return min(cap, base * 2 ** n)

print([backoff(n) for n in range(7)])   # [1.0, 2.0, 4.0, 8.0, 16.0, 30.0, 30.0]
```

Randomness spreads the retries of many clients over time, pure exponential makes them retry in sync.

</details>
