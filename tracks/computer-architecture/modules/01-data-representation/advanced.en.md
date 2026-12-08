---
title: "Data representation: advanced"
lang: en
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

# Data representation: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Floating-point numbers

Most decimal fractions have no finite binary form, so the nearest value is stored.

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

## The binary64 layout

1 sign bit, 11 exponent bits with a bias of 1023, and 52 mantissa bits with an implicit leading one.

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

## Byte order

Little-endian stores the low byte first (as x86-64 and typical ARM systems do), network protocols use big-endian.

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

A character takes 1 to 4 bytes; ASCII encodes as itself. In UTF-16 characters outside the basic plane take two units.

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

## Best practices

- Store money in integer minor units or `decimal`.
- Compare floats with a tolerance.
- State encoding and byte order explicitly.

## Common mistakes

- ❌ `open()` without `encoding` in portable code → ✅ `encoding="utf-8"`.
- ❌ Taking string length as byte count → ✅ it counts code points (in Python).

## Comparison with other tracks

In C# a `string` consists of UTF-16 units, so the `Length` of an emoji is 2.

## Related materials

- Next: [expert theory](expert.en.md)
- [String algorithms and Unicode](../../../algorithms/modules/13-string-algorithms/overview.en.md)

## Sources

- [Python: Floating-Point Arithmetic](https://docs.python.org/3/tutorial/floatingpoint.html)
- [Python: struct](https://docs.python.org/3/library/struct.html)
- [RFC 3629: UTF-8](https://www.rfc-editor.org/rfc/rfc3629)
