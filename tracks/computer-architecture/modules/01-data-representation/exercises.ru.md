---
title: "Упражнения: представление данных"
lang: ru
track: computer-architecture
kind: module
doc: exercises
slug: 01-data-representation
part: 1
tags: [computer-science, computer-architecture, binary, ieee-754, unicode, endianness]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Упражнения: представление данных

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Перевод в систему счисления

**Задача:** переведи неотрицательное число в основание от 2 до 16.

**Ожидаемый результат:**

```text
FF 1010 0
```

<details><summary>Подсказка</summary>

Остатки от деления идут справа налево.

</details>

<details><summary>Решение</summary>

```python
def to_base(n, base):
    digits = "0123456789ABCDEF"
    out = ""
    while True:
        n, r = divmod(n, base)
        out = digits[r] + out
        if n == 0:
            return out

print(to_base(255, 16), to_base(10, 2), to_base(0, 8))
```

```text
FF 1010 0
```

Ноль — особый случай, цикл должен выполниться хотя бы раз.

</details>

## 2. 🟡 Свой кодировщик UTF-8

**Задача:** закодируй одну кодовую точку в байты.

**Ожидаемый результат:**

```text
True
```

<details><summary>Подсказка</summary>

Четыре диапазона из таблицы уровня 3.

</details>

<details><summary>Решение</summary>

```python
def utf8_encode(code):
    if code < 0x80:
        return bytes([code])
    if code < 0x800:
        return bytes([0xC0 | code >> 6, 0x80 | code & 0x3F])
    if code < 0x10000:
        return bytes([0xE0 | code >> 12, 0x80 | code >> 6 & 0x3F, 0x80 | code & 0x3F])
    return bytes([0xF0 | code >> 18, 0x80 | code >> 12 & 0x3F, 0x80 | code >> 6 & 0x3F, 0x80 | code & 0x3F])

print(all(utf8_encode(ord(c)) == c.encode() for c in "Aя€😀"))
```

```text
True
```

Настоящий кодировщик ещё отвергает суррогаты U+D800–U+DFFF.

</details>

## 3. 🔴 Насыщающее сложение

**Задача:** сложение, которое останавливается на границе типа вместо переполнения.

**Ожидаемый результат:**

```text
127 -128 2
```

<details><summary>Подсказка</summary>

Ограничь результат минимумом и максимумом.

</details>

<details><summary>Решение</summary>

```python
def add_saturating(a, b, bits=8):
    low, high = -(1 << bits - 1), (1 << bits - 1) - 1
    return max(low, min(high, a + b))

print(add_saturating(100, 100), add_saturating(-100, -100), add_saturating(5, -3))
```

```text
127 -128 2
```

Такая арифметика используется в обработке звука и изображений.

</details>
