---
title: "Exercises: Provider SDKs"
lang: en
track: llm
kind: library
doc: exercises
slug: provider-sdks
part: 1
tags: [llm-api, sdk, anthropic, openai, retries]
versions: "anthropic 2.17.0, openai 3.63.0, Python 3.12+"
status: draft
updated: 2026-12-07
---

# Exercises: Provider SDKs

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Unified usage accounting

**Task:** add up `usage` from replies in two formats.

**Expected result:** `(22, 8)`.

<details><summary>Hint</summary>

take whichever field name is present.

</details>

<details><summary>Solution</summary>

```python
def tokens(usage):
    return (usage.get("input_tokens", usage.get("prompt_tokens", 0)),
            usage.get("output_tokens", usage.get("completion_tokens", 0)))

total = [sum(x) for x in zip(tokens({"input_tokens": 12, "output_tokens": 5}),
                             tokens({"prompt_tokens": 10, "completion_tokens": 3}))]
print(tuple(total))
```

```text
(22, 8)
```

</details>

## 2. A fallback provider

**Task:** call the second adapter if the first raised a connection error.

**Expected result:** `backup`.

<details><summary>Hint</summary>

catch only transient errors.

</details>

<details><summary>Solution</summary>

```python
def primary(prompt):
    raise ConnectionError("down")

def backup(prompt):
    return "backup"

def ask(prompt, providers=(primary, backup)):
    for provider in providers:
        try:
            return provider(prompt)
        except ConnectionError:
            continue
    raise RuntimeError("all providers failed")

print(ask("hi"))
```

```text
backup
```

</details>

## 3. Exponential backoff

**Task:** compute delays for 4 attempts with base 0.5 and a 3 second cap.

**Expected result:** `[0.5, 1.0, 2.0, 3]`.

<details><summary>Hint</summary>

`min(cap, base * 2**i)`.

</details>

<details><summary>Solution</summary>

```python
print([min(3, 0.5 * 2**i) for i in range(4)])
```

```text
[0.5, 1.0, 2.0, 3]
```

</details>
