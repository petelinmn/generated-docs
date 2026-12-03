---
title: "Local models: expert"
lang: en
track: llm
kind: module
doc: expert
slug: 11-local-models
part: 2
tags: [llm,local-models,ollama,llama-cpp,quantization,open-weight,gguf]
versions: "Python 3.12+ (checked on 3.15); stdlib only, no model runtime"
status: draft
updated: 2026-12-03
---

# Local models: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). Tools and formats change quickly: consult the documentation.

## Reference

| Topic | What matters |
|---|---|
| Memory | weights + KV cache + activations + a margin |
| Quantization | bits per weight, scale, loss of accuracy |
| Formats | GGUF for llama.cpp; other runtimes use their own |
| Servers | Ollama (manager), llama.cpp (runtime), high-throughput servers |
| Interface | often compatible with cloud chat APIs |
| License | the terms of use of open-weight models differ |
| Evaluation | your own eval instead of general leaderboards |

## Internals

- Quantization stores integers and a scale, and values are restored during computation: like `dequantize` in the example.
- The error depends on the width and on the weight distribution: one large weight enlarges the scale and the error of the others.
- Generation speed is usually limited by memory, not compute: every token reads all the weights.

## Gotchas

### 1. Weights are not all the memory

Verified: the calculation gives only weights; the KV cache grows with context.

### 2. An outlier increases the error

In the example the scale is set by the largest-magnitude weight `0.9`: the larger it is, the coarser the quantization step for the rest.

### 3. Interface compatibility is partial

A compatible route does not guarantee support for all cloud parameters: check.

### 4. Leaderboards do not replace an eval

A model that is best on a general leaderboard may be worse on your task.

## Trade-offs and alternatives

- **Local or cloud:** control and privacy against quality and simplicity.
- **More bits or fewer:** quality against memory and speed.
- **One large model or several small:** quality against price and speed.

## Interview questions

<details><summary>1. Why run a model locally?</summary>

Privacy, version control, offline work and no per-token fee.

→ [Basics](basics.en.md#why)

</details>

<details><summary>2. How to estimate memory for weights?</summary>

Parameters × bits / 8; for 7 billion at 4 bits, 3.5 GB.

→ [Basics](basics.en.md#how-much-memory-is-needed)

</details>

<details><summary>3. What else takes memory?</summary>

The KV cache and activations, growing with context.

→ [Advanced theory](advanced.en.md#the-kv-cache)

</details>

<details><summary>4. What is quantization?</summary>

Storing weights in fewer bits with a scale; less memory, more error.

→ [Advanced theory](advanced.en.md#quantization)

</details>

<details><summary>5. What is GGUF?</summary>

A model file format used by llama.cpp.

→ [Basics](basics.en.md#how-they-are-run)

</details>

<details><summary>6. How does Ollama differ from llama.cpp?</summary>

Ollama is a model manager and server, llama.cpp is a runtime on which such tools are built.

→ [Basics](basics.en.md#how-they-are-run)

</details>

<details><summary>7. Gotcha: the weights fit — so the model will run?</summary>

No: the KV cache and a margin are also needed.

→ [Expert theory](expert.en.md#gotchas)

</details>

<details><summary>8. How to choose a model?</summary>

By memory, task, language, license and your own eval.

→ [Advanced theory](advanced.en.md#choosing-a-model)

</details>

<details><summary>9. How to switch between a local and a cloud model?</summary>

Through a compatible interface: the address and model change.

→ [Basics](basics.en.md#the-client)

</details>

<details><summary>10. Why recheck when changing quantization?</summary>

Quality on your task may change.

→ [Advanced theory](advanced.en.md#common-mistakes)

</details>

## Related materials

- Before: [basics](basics.en.md), [advanced theory](advanced.en.md)
- Next: [12 · Context engineering](../12-context-engineering/overview.en.md)

## Sources

- [llama.cpp repository](https://github.com/ggml-org/llama.cpp)
- [Ollama documentation](https://github.com/ollama/ollama/tree/main/docs)
