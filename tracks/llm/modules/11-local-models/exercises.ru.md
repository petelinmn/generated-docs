---
title: "Упражнения: локальные модели"
lang: ru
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

# Упражнения: локальные модели

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. 🟢 Память весов

**Задача:** напишите `weights_gb(params_billion, bits)`.

**Ожидаемый результат:** `3.5` для 7 и 4.

<details><summary>Подсказка</summary>

Параметры × биты / 8.

</details>

<details><summary>Решение</summary>

```python
def weights_gb(params_billion, bits):
    return params_billion * bits / 8

print(weights_gb(7, 4), weights_gb(7, 16))   # 3.5 14.0
```

</details>

## 2. 🟢 Влезает ли модель

**Задача:** напишите `fits(params_billion, bits, vram_gb, margin=1.2)`, учитывающую запас.

**Ожидаемый результат:** `False` для 7B при 16 битах и 16 ГБ; `True` при 8 битах.

<details><summary>Подсказка</summary>

Умножьте вес на запас.

</details>

<details><summary>Решение</summary>

```python
def fits(params_billion, bits, vram_gb, margin=1.2):
    return params_billion * bits / 8 * margin <= vram_gb

print(fits(7, 16, 16), fits(7, 8, 16))   # False True
```

</details>

## 3. 🟡 Квантизация

**Задача:** реализуйте `quantize` и `dequantize` и найдите максимальную ошибку на `[0.5, -1.0, 0.25]` при 8 битах.

**Ожидаемый результат:** ошибка меньше `0.005`.

<details><summary>Подсказка</summary>

Масштаб — максимум по модулю, делённый на `2**(bits-1)-1`.

</details>

<details><summary>Решение</summary>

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

## 4. 🔴 Сравнение битности

**Задача:** покажите, что ошибка при 4 битах больше, чем при 8.

**Ожидаемый результат:** `True`.

<details><summary>Подсказка</summary>

Посчитайте максимальную ошибку для обеих разрядностей.

</details>

<details><summary>Решение</summary>

```python
def err(v, bits):
    s = max(abs(x) for x in v) / (2 ** (bits - 1) - 1)
    return max(abs(x - round(x / s) * s) for x in v)

v = [0.12, -0.5, 0.33, 0.9, -0.07]
print(err(v, 4) > err(v, 8))   # True
```

</details>
