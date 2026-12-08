---
title: "Digital logic: advanced"
lang: en
track: computer-architecture
kind: module
doc: advanced
slug: 02-digital-logic
part: 1
tags: [computer-science, computer-architecture, logic-gates, adder, flip-flop, finite-state-machine]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Digital logic: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Multiplexer and decoder

A multiplexer picks one input according to a control signal; a decoder activates exactly one output by number.

```python
def mux(select, a, b):
    return (a & (1 - select)) | (b & select)

def decoder(x1, x0):
    return [int((x1, x0) == (hi, lo)) for hi in (0, 1) for lo in (0, 1)]

print(mux(0, 1, 0), mux(1, 1, 0))
print(decoder(1, 0))
```

```text
1 0
[0, 0, 1, 0]
```

## Arithmetic logic unit

The ALU performs the selected operation and sets flags. Subtraction is addition of the inverse plus one.

```python
def alu(op, a, b, width=8):
    mask = (1 << width) - 1
    result = {"add": a + b, "sub": a + (~b & mask) + 1, "and": a & b, "or": a | b}[op]
    out = result & mask
    flags = {"zero": out == 0, "carry": result > mask, "negative": bool(out >> (width - 1))}
    return out, flags

print(alu("add", 200, 100))
print(alu("sub", 5, 5))
```

```text
(44, {'zero': False, 'carry': True, 'negative': False})
(0, {'zero': True, 'carry': True, 'negative': False})
```

## Latch

Two NOR gates fed back into each other store a bit: that is memory.

```python
def nor(a, b):
    return int(not (a or b))

def sr_latch(s, r, q=0):
    not_q = 1 - q
    for _ in range(4):                  # let the feedback settle
        q = nor(r, not_q)
        not_q = nor(s, q)
    return q

q = sr_latch(s=1, r=0)
print(q, sr_latch(0, 0, q), sr_latch(0, 1, q), sr_latch(0, 0, 0))
```

```text
1 1 0 0
```

## Flip-flop and register

A flip-flop changes only on a clock edge, so all state updates at the same moment.

```python
class Register:
    def __init__(self):
        self.value, self._previous_clock = 0, 0

    def tick(self, clock, data):
        if clock and not self._previous_clock:      # rising edge only
            self.value = data
        self._previous_clock = clock
        return self.value

r = Register()
print([r.tick(c, d) for c, d in [(0, 5), (1, 5), (1, 9), (0, 9), (1, 9)]])
```

```text
[0, 5, 5, 5, 9]
```

## Best practices

- Keep apart what is computed combinationally and what is stored.
- Test circuits by exhausting the truth table.
- Remember the flags: carry and signed overflow differ.

## Common mistakes

- ❌ The forbidden S=1, R=1 input of an SR latch → ✅ use a D flip-flop.
- ❌ Reading an output before signals settle → ✅ wait for the clock.

## Comparison with other tracks

FPGAs let you build your own circuit; Verilog and VHDL describe exactly these elements.

## Related materials

- Next: [expert theory](expert.en.md)
- [Bit operations](../01-data-representation/overview.en.md)

## Sources

- [Nand2Tetris: Course](https://www.nand2tetris.org/course)
