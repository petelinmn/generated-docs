---
title: "Inference and model serving: basics"
lang: en
track: llm
kind: module
doc: basics
slug: 14a-inference-serving
part: 3
tags: [llm, inference, serving, vllm, continuous-batching, kv-cache]
versions: "vLLM (stable docs, December 2026), Python 3.12+"
status: draft
updated: 2026-12-29
---

# Inference and model serving: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [local models](../11-local-models/basics.en.md), [tokens](../01-how-llms-work/basics.en.md) · **Time:** ~1.5 h

## What this module is about

The local models module ran a model for yourself. Here the whole store uses it: support chat, email triage, product descriptions. By the end you understand where queues and delays come from and how an inference server differs from a plain launch.

## Preparation

Python 3.12+. The examples are models of server behaviour in plain Python, no GPU needed.

## The model: a lift and a taxi

A taxi carries one passenger: simple but expensive. A lift takes everybody waiting, and on every floor someone gets off and someone gets on. An inference server is a lift: a floor here is one generation step in which every active request receives a token.

```mermaid
flowchart LR
  Q["queue"] --> S["scheduler"]
  S --> B["batch: active requests"]
  B -->|one token each| B
  B -->|finished| R["response"]
  R -.->|free slot| S
```

## Static and continuous batching

A static batch takes several requests and accepts no new ones until all are done. Continuous batching frees a place at once.

```python
def static_batching(lengths: list[int], batch: int) -> int:
    """Steps when a batch must finish completely before the next one starts."""
    return sum(max(lengths[i:i + batch]) for i in range(0, len(lengths), batch))


def continuous_batching(lengths: list[int], batch: int) -> int:
    """Steps when a finished request is replaced at the next step."""
    queue, running, steps = list(lengths), [], 0
    while queue or running:
        while queue and len(running) < batch:
            running.append(queue.pop(0))
        running = [left - 1 for left in running if left > 1]
        steps += 1
    return steps


lengths = [100, 10, 10, 10, 100, 10, 10, 10]
total = sum(lengths)
for name, fn in [("static", static_batching), ("continuous", continuous_batching)]:
    steps = fn(lengths, 4)
    print(f"{name}: {steps} steps, slot usage {total / (steps * 4):.0%}")
```

```text
static: 200 steps, slot usage 32%
continuous: 110 steps, slot usage 59%
```

In static mode three short answers wait for one long one while their places stay empty. Continuous mode takes a freed place at the very next step and does the same work almost twice as fast. This is a model: it ignores prompt processing and the fact that a step with a larger batch is slightly longer.

## Two phases and two metrics

| Phase | What it does | What limits it | Metric |
|---|---|---|---|
| prefill | reads the whole prompt | compute | TTFT — time to first token |
| decode | generates token by token | memory bandwidth | TPOT — time per token |

A chat user notices TTFT and the speed of appearing text; batch email triage only cares about tokens per second.

## When to use

| Option | Fits | Does not fit |
|---|---|---|
| a provider's API | variable load, no operations team | data must not leave |
| Ollama, llama.cpp | one or two users, CPU or laptop | hundreds of requests |
| inference server (vLLM etc.) | steady GPU load | rare requests |

## Try it yourself

<details>
<summary>Make all lengths equal to 10. How will the modes differ?</summary>

Not at all: both take 20 steps at full load. The gain of continuous batching comes from differing lengths.

</details>

<details>
<summary>Raise the batch size to 8.</summary>

Both modes get faster; in reality the limit is set by KV cache memory.

</details>

## Beginner mistakes

- ❌ Measuring speed with one request → ✅ a load test with real concurrency.
- ❌ Choosing a GPU by the size of the weights → ✅ leave room for the KV cache.
- ❌ A server without an answer length limit → ✅ limit `max_tokens`.

## Summary

- Batching shares the accelerator between requests.
- Continuous batching does not make short ones wait for long ones.
- TTFT and TPOT describe different things.

**Next:** how much memory is needed and how to configure a server — in [advanced theory](advanced.en.md).

## Related materials

- [Local models](../11-local-models/advanced.en.md)

## Sources

- [vLLM documentation](https://docs.vllm.ai/en/stable/)
- [Orca: continuous batching (OSDI '22)](https://www.usenix.org/conference/osdi22/presentation/yu)
