---
title: "Упражнения: Ollama"
lang: ru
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

# Упражнения: Ollama

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Скорость генерации

**Задача:** посчитайте токены в секунду по `eval_count=120` и `eval_duration=4_000_000_000`.

**Ожидаемый результат:** `30.0`.

<details><summary>Подсказка</summary>

наносекунды.

</details>

<details><summary>Решение</summary>

```python
print(120 / (4_000_000_000 / 1e9))
```

```text
30.0
```

</details>

## 2. Оценка памяти

**Задача:** оцените объём весов 7 млрд параметров при 4 и 16 битах.

**Ожидаемый результат:** `3.5` и `14.0` ГБ.

<details><summary>Подсказка</summary>

параметры × биты / 8.

</details>

<details><summary>Решение</summary>

```python
for bits in (4, 16):
    print(bits, "bit:", 7e9 * bits / 8 / 1e9, "GB")
```

```text
4 bit: 3.5 GB
16 bit: 14.0 GB
```

</details>

## 3. Склейка стрима

**Задача:** соберите текст из кусков и остановитесь на `done`.

**Ожидаемый результат:** `Hello`.

<details><summary>Подсказка</summary>

цикл с `break`.

</details>

<details><summary>Решение</summary>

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
