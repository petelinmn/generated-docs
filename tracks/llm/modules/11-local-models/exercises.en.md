---
title: "Exercises: local models"
lang: en
track: llm
kind: module
doc: exercises
slug: 11-local-models
part: 2
tags: [llm,local-models,ollama,llama-cpp,quantization,open-weight,gguf]
versions: "Python 3.12+ (checked on 3.15); stdlib only, no model runtime"
status: draft
updated: 2026-12-03
---

# Exercises: local models

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers.

## 1. 🟢 Weight memory

**Task:** write `weights_gb(params_billion, bits)`.

**Expected result:** `3.5` for 7 and 4.

<details><summary>Hint</summary>

Parameters × bits / 8.

</details>

<details><summary>Solution</summary>

```python
def weights_gb(params_billion, bits):
    return params_billion * bits / 8

print(weights_gb(7, 4), weights_gb(7, 16))   # 3.5 14.0
```

</details>

## 2. 🟢 Does the model fit

**Task:** write `fits(params_billion, bits, vram_gb, margin=1.2)` accounting for a margin.

**Expected result:** `False` for 7B at 16 bits and 16 GB; `True` at 8 bits.

<details><summary>Hint</summary>

Multiply the weight by the margin.

</details>

<details><summary>Solution</summary>

```python
def fits(params_billion, bits, vram_gb, margin=1.2):
    return params_billion * bits / 8 * margin <= vram_gb

print(fits(7, 16, 16), fits(7, 8, 16))   # False True
```

</details>

## 3. 🟡 Quantization

**Task:** implement `quantize` and `dequantize` and find the maximum error on `[0.5, -1.0, 0.25]` at 8 bits.

**Expected result:** the error is below `0.005`.

<details><summary>Hint</summary>

The scale is the max magnitude divided by `2**(bits-1)-1`.

</details>

<details><summary>Solution</summary>

```python
def quantize(v, bits=8):
    s = max(abs(x) for x in v) / (2 ** (bits - 1) - 1)
    return [round(x / s) for x in v], s

v = [0.5, -1.0, 0.25]
q, s = quantize(v)
err = max(abs(a - b * s) for a, b in zip(v, q))
print(q, err < 0.005)   # [64, -127, 32] True
```

</details>

## 4. 🔴 Comparing bit widths

**Task:** show that the error at 4 bits is larger than at 8.

**Expected result:** `True`.

<details><summary>Hint</summary>

Compute the maximum error for both widths.

</details>

<details><summary>Solution</summary>

```python
def err(v, bits):
    s = max(abs(x) for x in v) / (2 ** (bits - 1) - 1)
    return max(abs(x - round(x / s) * s) for x in v)

v = [0.12, -0.5, 0.33, 0.9, -0.07]
print(err(v, 4) > err(v, 8))   # True
```

</details>
