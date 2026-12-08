---
title: "Представление данных: продвинутая теория"
lang: ru
track: computer-architecture
kind: module
doc: advanced
slug: 01-data-representation
part: 1
tags: [computer-science, computer-architecture, binary, ieee-754, unicode, endianness]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Представление данных: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Числа с плавающей точкой

Большинство десятичных дробей не имеют конечной двоичной записи, поэтому хранится ближайшее значение.

```python
from decimal import Decimal
from math import isclose, fsum

print(0.1 + 0.2, 0.1 + 0.2 == 0.3, isclose(0.1 + 0.2, 0.3))
print(Decimal(0.1))
print(sum([0.1] * 10) == 1.0, fsum([0.1] * 10) == 1.0)
```

```text
0.30000000000000004 False True
0.1000000000000000055511151231257827021181583404541015625
True True
```

## Устройство binary64

1 бит знака, 11 бит порядка со смещением 1023 и 52 бита мантиссы с неявной ведущей единицей.

```python
import struct

def fields(x):
    bits = f"{int.from_bytes(struct.pack('>d', x)):064b}"
    return bits[0], int(bits[1:12], 2) - 1023, bits[12:20] + "..."

print(fields(1.0))
print(fields(-6.0))
print(fields(0.1))
```

```text
('0', 0, '00000000...')
('1', 2, '10000000...')
('0', -4, '10011001...')
```

## Порядок байтов

Little-endian хранит младший байт первым (так работают x86-64 и обычные ARM-системы), в сетевых протоколах принят big-endian.

```python
n = 0x0A0B0C0D
print(n.to_bytes(4, "big").hex(" "))
print(n.to_bytes(4, "little").hex(" "))
print(hex(int.from_bytes(bytes.fromhex("0d0c0b0a"), "little")))
```

```text
0a 0b 0c 0d
0d 0c 0b 0a
0xa0b0c0d
```

```python
import struct

header = struct.pack(">HHI", 0xCAFE, 1, 1024)       # magic, version, length
print(header.hex(" "), len(header))
print(struct.unpack(">HHI", header))
```

```text
ca fe 00 01 00 00 04 00 8
(51966, 1, 1024)
```

## UTF-8

Символ занимает от 1 до 4 байт; ASCII совпадает с самим собой. В UTF-16 символы вне базовой плоскости занимают две единицы.

```python
for ch in "Aя€😀":
    print(f"U+{ord(ch):04X}", ch.encode("utf-8").hex(" "), len(ch.encode("utf-16-le")) // 2)
```

```text
U+0041 41 1
U+044F d1 8f 1
U+20AC e2 82 ac 1
U+1F600 f0 9f 98 80 2
```

## Лучшие практики

- Деньги хранить в целых минимальных единицах или в `decimal`.
- Вещественные сравнивать с допуском.
- Кодировку и порядок байтов указывать явно.

## Частые ошибки

- ❌ `open()` без `encoding` в переносимом коде → ✅ `encoding="utf-8"`.
- ❌ Длину строки считать числом байт → ✅ это число кодовых точек (в Python).

## Сравнение с другими треками

В C# `string` состоит из UTF-16-единиц, поэтому `Length` эмодзи равен 2.

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [Строковые алгоритмы и Unicode](../../../algorithms/modules/13-string-algorithms/overview.ru.md)

## Источники

- [Python: Floating-Point Arithmetic](https://docs.python.org/3/tutorial/floatingpoint.html)
- [Python: struct](https://docs.python.org/3/library/struct.html)
- [RFC 3629: UTF-8](https://www.rfc-editor.org/rfc/rfc3629)
