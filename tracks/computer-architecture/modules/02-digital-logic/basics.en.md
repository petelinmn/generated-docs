---
title: "Digital logic: basics"
lang: en
track: computer-architecture
kind: module
doc: basics
slug: 02-digital-logic
part: 1
tags: [computer-science, computer-architecture, logic-gates, adder, flip-flop, finite-state-machine]
versions: "Python 3.15"
status: draft
updated: 2026-12-28
---

# Digital logic: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [binary numbers](../01-data-representation/basics.en.md) · **Time:** ~1 h

## What this module is about

In [module 01](../01-data-representation/basics.en.md) numbers were strings of bits. The module shows how circuits perform operations on bits and remember them. By the end of the module the reader can:

- explain logic gates and express any of them through `NAND`;
- build an adder and an arithmetic-logic unit from gates;
- understand how gates form memory.

## The model: logic from switches, a computer from logic

A **transistor** is a controllable switch; several transistors make a **gate**, an element that gives an output bit from input bits: `AND`, `OR`, `NOT`, `XOR`, `NAND`. The analogy is a construction set of one kind of brick: `NAND` (not-AND) is enough to build the rest. A **full adder** adds two bits and a carry, a chain of them adds numbers (the carry “ripples” from bit to bit); adding inversion of the second operand gives subtraction in two's complement. If the output of a gate is fed back into the input of another one the result is a **latch**, a circuit with memory: it remembers one bit while there is power. So gates form **combinational** logic (the output depends only on the input) and **sequential** logic (with memory).

```mermaid
flowchart LR
  A["bit a"] --> FA["full adder"]
  B["bit b"] --> FA
  C["carry in"] --> FA
  FA --> S["sum bit"]
  FA --> CO["carry out → next adder"]
```

## Why it matters

This is the lowest abstraction level a programmer can still comfortably follow: transistors form gates, gates form everything else.

## Gates

All basic operations can be expressed through NAND (not-AND).

| Gate | Built from NAND |
|---|---|
| NOT a | NAND(a, a) |
| a AND b | NOT NAND(a, b) |
| a OR b | NAND(NOT a, NOT b) |
| a XOR b | AND(OR(a, b), NAND(a, b)) |

| a | b | AND | OR | XOR |
|---|---|---|---|---|
| 0 | 0 | 0 | 0 | 0 |
| 0 | 1 | 0 | 1 | 1 |
| 1 | 0 | 0 | 1 | 1 |
| 1 | 1 | 1 | 1 | 0 |

## The adder

A full adder sums two bits and a carry. A chain of eight adds bytes; the carry out of the top bit is the carry flag.

One bit position: `sum = a XOR b XOR carry`, `new carry = (a AND b) OR (carry AND (a XOR b))`.

```mermaid
flowchart LR
    A0["bit 0"] -->|carry| A1["bit 1"] -->|carry| A2["bit 2"] -->|"…"| A7["bit 7"] -->|carry| CF["carry flag"]
```

| Adding eight-bit numbers | Result (8 bits) | Carry flag |
|---|---|---|
| 100 + 55 | 155 | 0 |
| 200 + 100 | 44 | 1 |

## Beginner mistakes

- ❌ Confusing XOR with OR → ✅ XOR is false when both inputs are true.
- ❌ Forgetting the carry input → ✅ without it only the lowest bit adds up.
- ❌ Assuming circuits act instantly → ✅ each gate has a delay.

## A scenario: an arithmetic-logic unit and a memory bit built from NAND gates

All operations are built from the single function `NAND`. A four-bit unit adds and subtracts (subtraction is adding the two's complement) and two cross-coupled gates form a latch that remembers a bit.

A four-bit ALU adds and subtracts with the same circuit: `x − y = x + NOT(y) + 1`. For subtraction the bits of `y` are inverted by an XOR gate and 1 is fed into the carry input of the lowest bit.

```mermaid
flowchart LR
    Y["y"] --> X["XOR with the subtract signal"]
    S["subtract signal"] --> X
    S -->|carry in| ADD["chain of full adders"]
    X --> ADD
    Xin["x"] --> ADD
    ADD --> R["result and carry flag"]
```

| Operation | Result (4 bits) | Carry | NAND gates |
|---|---|---|---|
| 5 + 3 | 8 (`1000`) | 0 | 100 |
| 5 − 3 | 2 (`0010`) | 1 | 100 |
| 3 − 5 | 14 (`1110`) | 0 | 100 |

Memory is made of the same gates: an **SR latch** is two NANDs, each taking the output of the other as input. The inputs are active at zero.

| Step | `set_n` | `reset_n` | (Q, not Q) |
|---|---|---|---|
| set | 0 | 1 | (1, 0) |
| hold | 1 | 1 | (1, 0): the bit is remembered |
| reset | 1 | 0 | (0, 1) |

### Walkthrough

- `5 + 3 = 8`, `5 − 3 = 2`: subtraction is done by the same adder, only the second operand is inverted and the carry in is 1: the rule “two's complement = inversion + 1” from [module 01](../01-data-representation/basics.en.md). A separate subtraction circuit is not needed.
- `3 − 5` gives `14` (`1110`) with a zero carry: in 4 bits this is −2 in two's complement. The carry out of the top bit in a subtraction is 1 if there was no borrow (`5 − 3`) and 0 if there was (`3 − 5`).
- Each operation used 100 `NAND` gates: 25 per bit (the operand inverter and a full adder). This gives an idea of the scale: adding four bits is a hundred elements.
- A latch of two gates remembers a bit: after set the output is `1`, with inputs released (`hold`) it stays and after reset it becomes `0`. This is how memory (flip-flops) is made from gates and registers from them.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| understanding how processor arithmetic works | an adder of gates | treating it as “magic” |
| storing a bit | a latch, a flip-flop | a combinational circuit |
| subtraction | addition with two's complement | a separate subtractor |
| fast addition | a carry-lookahead adder | a chain with a ripple carry |
| describing your own circuits | description languages (Verilog, VHDL) | drawing gates by hand for large circuits |

Comparison with analogues: A ripple carry in a chain of adders is simple but slow: each bit waits for the previous one and the delay grows with the word width; so processors use carry-lookahead adders. The same ideas (Boolean algebra, normal forms) appear in [theory of computation](../../../theory-of-computation/overview.en.md) and in SQL conditions of [databases](../../../postgresql/overview.en.md). The next level above gates is the [processor and instructions](../03-cpu-and-instructions/basics.en.md).

## Try it yourself

1. How many `NAND` gates do `NOT` and `AND` need?
2. How is subtraction done by the same adder?
3. How does a latch differ from a combinational circuit?

<details>
<summary>Answers</summary>

1. `NOT` is one gate `NAND(a, a)`, `AND` is two: a `NAND` and a `NOT` of it (section “Gates”).
2. The second operand is inverted and the carry in is 1: `x − y = x + NOT(y) + 1` (scenario).
3. The output of a latch depends not only on the inputs but on the previous state: it remembers a bit (scenario).

</details>

## Summary

- All logic operations are expressed through `NAND`.
- A full adder adds two bits and a carry; a chain adds numbers.
- Subtraction is addition with an inverted operand and carry 1.
- Feedback between gates creates memory: latches, flip-flops, registers.
- Every gate has a delay: the longer the chain, the slower the circuit.

**Next:** how a processor that runs instructions is assembled from an adder, registers and memory is in [module 03](../03-cpu-and-instructions/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- [CPU and instructions](../../overview.en.md)

## Sources

- [Nand2Tetris: Course](https://www.nand2tetris.org/course)
- [Python: Binary bitwise operations](https://docs.python.org/3/reference/expressions.html#binary-bitwise-operations)
