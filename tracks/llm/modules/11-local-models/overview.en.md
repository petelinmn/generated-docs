---
title: "Local models"
lang: en
track: llm
kind: module
doc: overview
slug: 11-local-models
part: 2
levels: [1, 2, 3, 4]
tags: [llm,local-models,ollama,llama-cpp,quantization,open-weight,gguf]
versions: "Python 3.12+ (checked on 3.15); stdlib only, no model runtime"
status: draft
updated: 2026-12-07
---

# Local models

🌐 [Русский](overview.ru.md) · **English**

> A local model runs on your hardware: data does not leave, but quality, speed and memory are determined by what you can run.

## In short

**Local models** are open-weight models that you run yourself: through Ollama, llama.cpp and similar runtimes. The gain: privacy, no per-token fee, offline work. The cost: memory and compute are needed, and models that fit ordinary hardware are weaker than the best cloud ones. The key technique is **quantization**: storing weights in fewer bits.

## Key ideas

- **Memory is the main constraint:** weights plus the KV cache must fit.
- **Quantization** reduces memory at the cost of accuracy.
- **Model size** determines quality and requirements.
- **A common interface:** many servers offer an API compatible with cloud ones.
- **Privacy and control** are the main reasons.
- **Licenses** of open-weight models differ: read the terms.
- **Compare on your own data** ([module 10](../10-evals/overview.en.md)).

## Minimal example

```python
def weights_gb(params_billion, bits):
    # weights only; the KV cache and activations come on top
    return params_billion * 1e9 * bits / 8 / 1e9

for bits in (16, 8, 4):
    print(f"7B model at {bits}-bit: {weights_gb(7, bits):.1f} GB")
```

```text
7B model at 16-bit: 14.0 GB
7B model at 8-bit: 7.0 GB
7B model at 4-bit: 3.5 GB
```

For a model of 7 billion parameters the weights take 14 GB at 16 bits and 3.5 GB at 4 bits: quantization decides whether the model fits in video memory. Details are in the [basic theory](basics.en.md).

## When it is needed and when not

| Situation | What to do |
|---|---|
| Sensitive data | a local model |
| The best quality is needed | a cloud model |
| Many simple requests | a local or small model |
| Offline development | a local model |

- ❌ Do not expect the quality of a large model from a small quantized one.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | why, memory, running, client |
| [2. Advanced theory](advanced.en.md) | quantization, KV cache, choosing a model |
| [3. Expert theory](expert.en.md) | reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn llm 11-local-models level 5` |
| 6. Tests | not created yet — `/learn llm 11-local-models level 6` |

## Related materials

- [Inference and model serving](../14a-inference-serving/overview.en.md)
- Before: [01 · How LLMs work](../01-how-llms-work/overview.en.md), [03 · Working with the API](../03-llm-apis/overview.en.md), [10 · Evals](../10-evals/overview.en.md)
- In the Claude track: [The Claude family and model selection](../../../claude/modules/01-models/overview.en.md)
- [Ollama](../../libraries/ollama/overview.en.md)
