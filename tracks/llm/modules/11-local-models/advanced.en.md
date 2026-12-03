---
title: "Local models: advanced"
lang: en
track: llm
kind: module
doc: advanced
slug: 11-local-models
part: 2
tags: [llm,local-models,ollama,llama-cpp,quantization,open-weight,gguf]
versions: "Python 3.12+ (checked on 3.15); stdlib only, no model runtime"
status: draft
updated: 2026-12-03
---

# Local models: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md).

## Quantization

Quantization replaces floating-point numbers with integers of lower width and a scale. A toy version on five weights:

```python
def quantize(values, bits=8):
    scale = max(abs(v) for v in values) / (2 ** (bits - 1) - 1)
    return [round(v / scale) for v in values], scale

def dequantize(q, scale):
    return [x * scale for x in q]

weights = [0.12, -0.5, 0.33, 0.9, -0.07]
for bits in (8, 4):
    q, s = quantize(weights, bits)
    back = dequantize(q, s)
    err = max(abs(a - b) for a, b in zip(weights, back))
    print(f"{bits}-bit ints={q} max error={err:.4f}")
```

```text
8-bit ints=[17, -71, 47, 127, -10] max error=0.0031
4-bit ints=[1, -4, 3, 7, -1] max error=0.0586
```

At 8 bits the maximum error is 0.0031, at 4 bits 0.0586: fewer bits mean less memory but a larger error. Real schemes are smarter (scale per group of weights, accounting for importance) but the principle is the same. A common rule: moderate quantization (for example 8 or 4–5 bits) often gives a small quality loss, but check on your task ([module 10](../10-evals/overview.en.md)).

## The KV cache

For each context token, attention keys and values are stored ([module 01](../01-how-llms-work/expert.en.md#internals)); memory grows with the context length and the number of simultaneous requests. A long context on local hardware quickly hits memory.

## Choosing a model

| Criterion | What to look at |
|---|---|
| Size | whether memory suffices with a margin |
| Task | general chat, code, embeddings |
| Language | quality in the needed languages |
| Context | maximum length and memory cost |
| License | whether your use is allowed |
| Quality | run your own eval |

## Performance

Generation speed is limited by memory bandwidth and compute; quantized models are usually faster because of less data. Parallel requests share resources.

## Best practices

- Start with a small model and go up in size when quality is lacking.
- Compare candidates on your own set.
- Pin the model version and quantization.
- Keep a compatible interface so you can switch to the cloud.

## Common mistakes

- ❌ Comparing by reviews, not by your data → ✅ an eval.
- ❌ Changing quantization without rechecking → ✅ rerun the eval.

## Related materials

- Before: [basics](basics.en.md)
- Next: [expert theory](expert.en.md)

## Sources

- [llama.cpp repository](https://github.com/ggml-org/llama.cpp)
- [Quantization — Hugging Face documentation](https://huggingface.co/docs/optimum/concept_guides/quantization)
