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
updated: 2026-12-24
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

## Preparation

Ordinary Python 3.12 or newer is needed; the example runs with `python app.py`.

## Why it matters

This is the lowest abstraction level a programmer can still comfortably follow: transistors form gates, gates form everything else.

## Gates

All basic operations can be expressed through NAND (not-AND).

```python
def NAND(a, b): return 1 - (a & b)
def NOT(a):     return NAND(a, a)
def AND(a, b):  return NOT(NAND(a, b))
def OR(a, b):   return NAND(NOT(a), NOT(b))
def XOR(a, b):  return AND(OR(a, b), NAND(a, b))

print("a b AND OR XOR")
for a in (0, 1):
    for b in (0, 1):
        print(a, b, AND(a, b), " ", OR(a, b), "", XOR(a, b))
```

```text
a b AND OR XOR
0 0 0   0  0
0 1 0   1  1
1 0 0   1  1
1 1 1   1  0
```

## The adder

A full adder sums two bits and a carry. A chain of eight adds bytes; the carry out of the top bit is the carry flag.

```python
def full_adder(a, b, carry):
    s = a ^ b ^ carry
    carry_out = (a & b) | (carry & (a ^ b))
    return s, carry_out

def ripple_add(x, y, width=8):
    carry, result = 0, 0
    for i in range(width):                     # carry ripples from bit to bit
        s, carry = full_adder(x >> i & 1, y >> i & 1, carry)
        result |= s << i
    return result, carry

print(ripple_add(100, 55))
print(ripple_add(200, 100))
```

```text
(155, 0)
(44, 1)
```

## Beginner mistakes

- ❌ Confusing XOR with OR → ✅ XOR is false when both inputs are true.
- ❌ Forgetting the carry input → ✅ without it only the lowest bit adds up.
- ❌ Assuming circuits act instantly → ✅ each gate has a delay.

## A scenario: an arithmetic-logic unit and a memory bit built from NAND gates

All operations are built from the single function `NAND` and a counter shows how many gates were needed. A four-bit unit adds and subtracts (subtraction is adding the two's complement) and two cross-coupled gates form a latch that remembers a bit.

`app.py`:

```python
nand_calls = 0

def NAND(a, b):
    global nand_calls
    nand_calls += 1
    return 1 - (a & b)

def NOT(a): return NAND(a, a)
def AND(a, b): return NOT(NAND(a, b))
def OR(a, b): return NAND(NOT(a), NOT(b))
def XOR(a, b): return AND(OR(a, b), NAND(a, b))

def full_adder(a, b, carry):
    partial = XOR(a, b)
    return XOR(partial, carry), OR(AND(a, b), AND(carry, partial))

def alu(x, y, subtract, width=4):
    """Adds, or subtracts through two's complement: x - y = x + NOT(y) + 1."""
    carry, result = subtract, 0
    for i in range(width):
        y_bit = XOR(y >> i & 1, subtract)            # invert y when subtracting
        s, carry = full_adder(x >> i & 1, y_bit, carry)
        result |= s << i
    return result, carry

for x, y, sub in ((5, 3, 0), (5, 3, 1), (3, 5, 1)):
    nand_calls = 0
    result, carry = alu(x, y, sub)
    print(f"{x} {'-' if sub else '+'} {y} = {result:2} (binary {result:04b}), carry out {carry}, NAND gates used: {nand_calls}")

# memory from gates: an SR latch built of two cross-coupled NAND gates holds one bit
def latch(set_n, reset_n, q=0, q_n=1):
    for _ in range(4):                               # let the feedback settle
        q, q_n = NAND(set_n, q_n), NAND(reset_n, q)
    return q, q_n

state = latch(0, 1)                                  # set (active low)
print("after set:", state)
state = latch(1, 1, *state)                          # both inactive: the bit is remembered
print("hold:     ", state)
state = latch(1, 0, *state)                          # reset
print("after reset:", state)
```

```text
5 + 3 =  8 (binary 1000), carry out 0, NAND gates used: 100
5 - 3 =  2 (binary 0010), carry out 1, NAND gates used: 100
3 - 5 = 14 (binary 1110), carry out 0, NAND gates used: 100
after set: (1, 0)
hold:      (1, 0)
after reset: (0, 1)
```

### Walkthrough

- `5 + 3 = 8`, `5 − 3 = 2`: subtraction is done by the same adder, only the second operand is inverted and the carry in is 1: the rule “two's complement = inversion + 1” from [module 01](../01-data-representation/basics.en.md). A separate subtraction circuit is not needed.
- `3 − 5` gives `14` (`1110`) with a zero carry: in 4 bits this is −2 in two's complement. The carry out of the top bit in a subtraction is 1 if there was no borrow (`5 − 3`) and 0 if there was (`3 − 5`).
- Each operation used 100 `NAND` gates: 25 per bit (the operand inverter and a full adder). The counter shows the scale: adding four bits is a hundred elements.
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

1. How many `NAND` gates do `NOT` and `AND` need in the scenario model?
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
