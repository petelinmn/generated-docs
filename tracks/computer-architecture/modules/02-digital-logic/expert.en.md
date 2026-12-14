---
title: "Digital logic: expert"
lang: en
track: computer-architecture
kind: module
doc: expert
slug: 02-digital-logic
part: 1
tags: [computer-science, computer-architecture, logic-gates, adder, flip-flop, finite-state-machine]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Digital logic: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**The carry is the bottleneck.** In a ripple-carry adder the top bit waits for all lower ones. Carry-lookahead circuits derive carries from "generate" and "propagate" signals, reducing depth.

```python
def carries(x, y, width=4):
    g = [x >> i & y >> i & 1 for i in range(width)]            # generate
    p = [(x >> i | y >> i) & 1 for i in range(width)]          # propagate
    c = [0]
    for i in range(width):
        c.append(g[i] | (p[i] & c[i]))
    return c

print(carries(0b1111, 0b0001))
```

```text
[0, 1, 1, 1, 1]
```

A **finite state machine** = a state register + combinational transition logic. A processor's control unit is built this way.

```python
TABLE = {("idle", "1"): "got1", ("got1", "0"): "got10", ("got10", "1"): "got1"}

def detect_101(bits):
    state, found = "idle", []
    for i, b in enumerate(bits):
        if state == "got10" and b == "1":
            found.append(i - 2)
        state = TABLE.get((state, b), "got1" if b == "1" else "idle")
    return found

print(detect_101("1101011"))
```

```text
[1, 3]
```

## Reference

| Gate | Outputs 1 when |
|---|---|
| NOT | input is 0 |
| AND | both are 1 |
| OR | at least one is 1 |
| XOR | inputs differ |
| NAND | not both 1 |
| NOR | both are 0 |

| Block | Kind | Role |
|---|---|---|
| adder, ALU | combinational | computation |
| multiplexer | combinational | source selection |
| decoder | combinational | register or instruction selection |
| flip-flop, register | sequential | storage |
| counter | sequential | next instruction number |

```python
from itertools import product

print(all((not (a and b)) == ((not a) or (not b)) for a, b in product([False, True], repeat=2)))
print(all((a ^ b ^ b) == a for a, b in product(range(16), repeat=2)))
```

```text
True
True
```

## Gotchas

### Transient glitches

```python
def signal_over_time(a_changes_to):
    not_a_old = 1 - (1 - a_changes_to)       # the inverter still shows the old value
    transient = a_changes_to | not_a_old
    settled = a_changes_to | (1 - a_changes_to)
    return transient, settled

print(signal_over_time(0), "-> a short 0 appears on a circuit that should always output 1")
```

```text
(0, 1) -> a short 0 appears on a circuit that should always output 1
```

### Carry is not overflow

```python
def overflow(a, b, width=8):
    mask, sign = (1 << width) - 1, 1 << (width - 1)
    r = (a + b) & mask
    return {"result": r, "carry": a + b > mask, "signed_overflow": bool(~(a ^ b) & (a ^ r) & sign)}

print(overflow(127, 1))
print(overflow(255, 1))
```

```text
{'result': 128, 'carry': False, 'signed_overflow': True}
{'result': 0, 'carry': True, 'signed_overflow': False}
```

### Delay limits frequency

```python
def ripple_delay(width, gate_ps=10):
    return (2 * width + 1) * gate_ps       # roughly two gate levels per bit

for width in (8, 32, 64):
    ps = ripple_delay(width)
    print(width, ps, "ps ->", round(1000 / ps, 2), "GHz max")
```

```text
8 170 ps -> 5.88 GHz max
32 650 ps -> 1.54 GHz max
64 1290 ps -> 0.78 GHz max
```

The numbers are illustrative: real delays depend on the technology.

### An asynchronous input

If a signal changes near a clock edge, a flip-flop may become metastable. External signals are passed through a chain of synchronizer flip-flops.

## Trade-offs and alternatives

- **Speed or area:** fast adders need more gates and power.
- **Frequency or path length:** a long circuit is cut into stages by registers — that is pipelining.
- **Dedicated circuit or software:** hardware is faster but inflexible.

## Interview questions

**1. Why is NAND universal?**

<details><summary>Answer</summary>

NOT, AND and OR can be built from it.

</details>

**2. Half adder vs full adder?**

<details><summary>Answer</summary>

The full one accepts a carry in.

</details>

**3. Combinational vs sequential?**

<details><summary>Answer</summary>

The latter has state.

</details>

**4. How is subtraction done with an adder?**

<details><summary>Answer</summary>

Add the inverted second operand and 1.

</details>

**5. What is the critical path?**

<details><summary>Answer</summary>

The slowest chain between registers.

</details>

**6. Flip-flop vs latch?**

<details><summary>Answer</summary>

A flip-flop reacts to an edge, a latch to a level.

</details>

**7. What does a decoder do?**

<details><summary>Answer</summary>

Turns `n` bits into one of `2ⁿ` outputs.

</details>

**8. How is signed overflow detected?**

<details><summary>Answer</summary>

Operands of one sign produce a result of the other.

</details>

**9. What is metastability?**

<details><summary>Answer</summary>

An undefined flip-flop state caused by violating setup time.

</details>

**10. How many functions of two variables exist?**

<details><summary>Answer</summary>

16\.

</details>

## Cheat sheet

| Identity | Expression |
|---|---|
| De Morgan | `¬(a∧b) = ¬a∨¬b` |
| XOR twice | `a⊕b⊕b = a` |
| sum | `a⊕b⊕c` |
| carry | `ab ∨ c(a⊕b)` |

## Related materials

- [XOR in symmetric encryption](../../../cryptography/modules/03-symmetric-encryption/overview.en.md)
- [Boolean logic](../../../theory-of-computation/overview.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [Nand2Tetris: Course](https://www.nand2tetris.org/course)
