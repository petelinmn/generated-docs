---
title: "Inference and model serving"
lang: en
track: llm
kind: module
doc: overview
slug: 14a-inference-serving
part: 3
levels: [1, 2, 3, 4]
tags: [llm, inference, serving, vllm, continuous-batching, kv-cache]
versions: "vLLM (stable docs, December 2026), Python 3.12+"
status: draft
updated: 2026-12-29
---

# Inference and model serving

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Running a model for one person and serving a hundred concurrent requests are different tasks. An inference server (vLLM, SGLang, TensorRT-LLM and others) shares an expensive accelerator between requests: it batches them at every step and spends KV cache memory sparingly.

## Key ideas

- Generation goes one token at a time; a step for many requests costs little more than a step for one.
- Continuous batching puts a new request in place of a finished one.
- Memory is shared by weights and the KV cache; the cache grows with the number and length of requests.
- Latency is described by time to first token and time per token.
- Throughput and latency pull against each other.
- Self-hosting does not always pay off: compare with an API.

## Minimal example

```bash
vllm serve Qwen/Qwen2.5-1.5B-Instruct
# OpenAI-compatible API on http://localhost:8000/v1
```

> ⚠️ Check: the command comes from the vLLM documentation and was not run — it needs a GPU.

## When to use and when not

- ✅ Steady high load, data requirements, your own or fine-tuned model.
- ✅ Control over version and latency is needed.
- ❌ Rare requests: the GPU idles and still has to be paid for.
- ❌ One user on a laptop — [Ollama](../11-local-models/overview.en.md) is simpler.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | what an inference server does, batching, metrics |
| [2. Advanced](advanced.en.md) | KV cache memory, vLLM parameters, scaling |
| [3. Expert](expert.en.md) | mechanisms, reference, gotchas |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn llm 14a-inference-serving level 5` |
| 6. Tests | not generated yet — `/learn llm 14a-inference-serving level 6` |

## Related materials

- Prerequisites: [11 · Local models](../11-local-models/overview.en.md), [13 · Inside the transformer](../13-transformer-internals/overview.en.md)
- Next: [15 · LLMs in production](../15-production/overview.en.md)
