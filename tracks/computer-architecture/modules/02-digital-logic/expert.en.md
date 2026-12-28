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
updated: 2026-12-28
---

# Digital logic: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**The carry is the bottleneck.** In a ripple-carry adder the top bit waits for all lower ones. Carry-lookahead circuits derive carries from "generate" and "propagate" signals, reducing depth.

A position **generates** a carry if both bits are 1 and **propagates** the incoming one if at least one is 1: `c[i+1] = g[i] OR (p[i] AND c[i])`. For `1111 + 0001` position 0 generates a carry and the others propagate it: the carries are 0, 1, 1, 1, 1.

A **finite state machine** = a state register + combinational transition logic. A processor's control unit is built this way.

An automaton that finds the sequence `101` (with overlaps):

```mermaid
stateDiagram-v2
    [*] --> idle
    idle --> got1: 1
    idle --> idle: 0
    got1 --> got10: 0
    got1 --> got1: 1
    got10 --> got1: 1 (101 found)
    got10 --> idle: 0
```

In the string `1101011` the matches start at positions 1 and 3.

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

| Identity | What it gives |
|---|---|
| `NOT (a AND b) = (NOT a) OR (NOT b)` | De Morgan's law: swapping gates |
| `a XOR b XOR b = a` | a repeated XOR restores the value |

## Gotchas

### Transient glitches

The circuit `a OR NOT a` should always give 1. The inverter switches with a delay:

| Change of `a` | Right after the switch | After settling |
|---|---|---|
| 1 → 0 | `a = 0`, the inverter still gives 0: output **0** | output 1 |

A short false zero appears on the output.

### Carry is not overflow

| Addition (8 bits) | Result | Carry (unsigned) | Overflow (signed) |
|---|---|---|---|
| 127 + 1 | 128 (as signed, −128) | no | yes |
| 255 + 1 | 0 | yes | no |

### Delay limits frequency

With a rough estimate of two gate levels per bit and 10 ps per gate the delay is `(2 × width + 1) × 10` ps:

| Adder width | Delay | Frequency limit |
|---|---|---|
| 8 bits | 170 ps | 5.88 GHz |
| 32 bits | 650 ps | 1.54 GHz |
| 64 bits | 1290 ps | 0.78 GHz |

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
