---
title: "Exercises: Inference and model serving"
lang: en
track: llm
kind: module
doc: exercises
slug: 14a-inference-serving
part: 3
tags: [llm, inference, serving, vllm, continuous-batching, kv-cache]
versions: "vLLM (stable docs, December 2026), Python 3.12+"
status: draft
updated: 2026-12-29
---

# Exercises: Inference and model serving

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Response latency

**Task:** compute latency from a TTFT of 0.5 s, a TPOT of 20 ms and 201 output tokens.

**Expected result:** 4.5 s.

<details><summary>Hint</summary>

The first token is part of TTFT.

</details>

<details><summary>Solution</summary>

```python
def latency(ttft: float, tpot: float, output_tokens: int) -> float:
    return ttft + tpot * (output_tokens - 1)


print(latency(0.5, 0.02, 201))  # 4.5
```

</details>

## 2. 🟡 How many requests fit

**Task:** from free memory, bytes per token and length find the number of concurrent requests.

**Expected result:** 24 for 24 GiB, 131072 bytes and 8192 tokens.

<details><summary>Hint</summary>

Integer division.

</details>

<details><summary>Solution</summary>

```python
def max_requests(free_gib: int, bytes_per_token: int, tokens: int) -> int:
    return free_gib * 2**30 // (bytes_per_token * tokens)


print(max_requests(24, 131072, 8192))  # 24
```

This is a lower estimate: block-wise caching and varying request lengths allow more.

</details>

## 3. 🔴 A simulator with a queue

**Task:** for continuous batching find the step at which each request finished.

**Expected result:** `[3, 1, 2]` for lengths `[3, 1, 1]` and batch 2.

<details><summary>Hint</summary>

Keep "number, remaining" pairs.

</details>

<details><summary>Solution</summary>

```python
def finish_steps(lengths: list[int], batch: int) -> list[int]:
    queue, running, done, step = list(enumerate(lengths)), [], [0] * len(lengths), 0
    while queue or running:
        while queue and len(running) < batch:
            running.append(queue.pop(0))
        step += 1
        running = [(i, left - 1) for i, left in running]
        for i, left in running:
            if left == 0:
                done[i] = step
        running = [(i, left) for i, left in running if left]
    return done


print(finish_steps([3, 1, 1], 2))  # [3, 1, 2]
```

</details>
