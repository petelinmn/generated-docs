---
title: "Exercises: Ollama"
lang: en
track: llm
kind: library
doc: exercises
slug: ollama
part: 2
tags: [ollama, local-models, quantization, llm-api]
versions: "Ollama (REST API), ollama Python 0.6.5"
status: draft
updated: 2026-12-07
---

# Exercises: Ollama

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Generation speed

**Task:** compute tokens per second from `eval_count=120` and `eval_duration=4_000_000_000`.

**Expected result:** `30.0`.

<details><summary>Hint</summary>

nanoseconds.

</details>

<details><summary>Solution</summary>

```python
print(120 / (4_000_000_000 / 1e9))
```

```text
30.0
```

</details>

## 2. A memory estimate

**Task:** estimate weight size of 7 billion parameters at 4 and 16 bits.

**Expected result:** `3.5` and `14.0` GB.

<details><summary>Hint</summary>

parameters × bits / 8.

</details>

<details><summary>Solution</summary>

```python
for bits in (4, 16):
    print(bits, "bit:", 7e9 * bits / 8 / 1e9, "GB")
```

```text
4 bit: 3.5 GB
16 bit: 14.0 GB
```

</details>

## 3. Join a stream

**Task:** join text from chunks and stop at `done`.

**Expected result:** `Hello`.

<details><summary>Hint</summary>

a loop with `break`.

</details>

<details><summary>Solution</summary>

```python
chunks = [("Hel", False), ("lo", False), ("", True), ("junk", False)]
text = ""
for piece, done in chunks:
    text += piece
    if done:
        break
print(text)
```

```text
Hello
```

</details>
