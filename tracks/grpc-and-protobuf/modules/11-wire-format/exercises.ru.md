---
title: "Упражнения: формат на проводе"
lang: ru
track: grpc-and-protobuf
kind: module
doc: exercises
slug: 11-wire-format
part: 3
tags: [protobuf, wire-format, varint, zigzag, http2, framing]
status: draft
updated: 2026-12-16
---

# Упражнения: формат на проводе

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Закодируйте

Каков varint числа 300?

<details><summary>Подсказка</summary>

7 бит на байт, младшие первыми.

</details>

<details><summary>Решение</summary>

`ac 02`: 300 = 0b10_0101100.

</details>

## 2. Тег

Тег поля 16 типа 0 — сколько байт?

<details><summary>Подсказка</summary>

`16 << 3`.

</details>

<details><summary>Решение</summary>

128, то есть два байта `80 01`: поэтому номера 1–15 дешевле.

</details>

## 3. Декодер

Напишите чтение varint.

<details><summary>Подсказка</summary>

Сдвиг на 7.

</details>

<details><summary>Решение</summary>

```python
def read(data):
    result = shift = 0
    for byte in data:
        result |= (byte & 0x7F) << shift
        shift += 7
        if not byte & 0x80:
            return result
```

</details>
