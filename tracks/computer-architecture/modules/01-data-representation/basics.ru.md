---
title: "Представление данных: базовая теория"
lang: ru
track: computer-architecture
kind: module
doc: basics
slug: 01-data-representation
part: 1
tags: [computer-science, computer-architecture, binary, ieee-754, unicode, endianness]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Представление данных: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** базовое программирование · **Время:** ~1 ч

## Зачем это нужно

Процессор и память не знают о типах. Один и тот же байт `0xE2` — это 226, −30 или часть символа `€`, в зависимости от того, как его читают.

## Системы счисления

```python
n = 202
print(bin(n), oct(n), hex(n))
print(int("11001010", 2), int("ca", 16))
print(f"{n:08b}", f"{n:02X}")
```

```text
0b11001010 0o312 0xca
202 202
11001010 CA
```

## Дополнительный код

Старший бит имеет отрицательный вес: в 8 битах это −128. Поэтому сложение одинаково для чисел со знаком и без.

```python
def encode(x, bits=8):
    return format(x & ((1 << bits) - 1), f"0{bits}b")

def decode(s):
    value = int(s, 2)
    return value - (1 << len(s)) if s[0] == "1" else value

print(encode(5), encode(-5), encode(-128))
print(decode("11111011"), decode("01111111"))
```

```text
00000101 11111011 10000000
-5 127
```

## Переполнение

В 32 битах после максимального значения следует минимальное. Целые Python расширяются сами, а в C# и Java фиксированы.

```python
def wrap_int32(x):
    return (x + 2**31) % 2**32 - 2**31

print(wrap_int32(2**31 - 1 + 1))
print(2**31 - 1 + 1)                 # Python integers do not overflow
```

```text
-2147483648
2147483648
```

## Битовые флаги

```python
READ, WRITE, EXEC = 4, 2, 1
mode = READ | WRITE
print(mode, bool(mode & WRITE), bool(mode & EXEC))
mode &= ~WRITE
print(mode)
```

```text
6 True False
4
```

## Ошибки новичка

- ❌ Считать, что `int` бесконечен в любом языке → ✅ проверять диапазон типа.
- ❌ Путать значение и его запись → ✅ `0xff` и `255` — одно число.
- ❌ Считать диапазон симметричным → ✅ у `int8` он от −128 до 127.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Цифровая логика](../../overview.ru.md)

## Источники

- [Python: int.to_bytes](https://docs.python.org/3/library/stdtypes.html#int.to_bytes)
- [Python: Bitwise operations on integer types](https://docs.python.org/3/library/stdtypes.html#bitwise-operations-on-integer-types)
