---
title: "Digital logic"
lang: en
track: computer-architecture
kind: module
doc: overview
slug: 02-digital-logic
part: 1
levels: [1, 2, 3, 4]
tags: [computer-science, computer-architecture, logic-gates, adder, flip-flop, finite-state-machine]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Digital logic

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A processor is built from simple elements — gates implementing logic functions. They are assembled into circuits that compute a result (adder, multiplexer, ALU) and circuits that remember state (flip-flop, register). A clock signal makes it all step together.

## Key ideas

- Any logic function can be built from NAND alone.
- A combinational circuit: output depends on inputs only.
- A sequential circuit remembers state.
- An adder sums bits with a carry.
- A register captures a value on the clock edge.
- The longest path limits the clock frequency.

## Minimal example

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

## When to use and when not

- ✅ To understand where carry and overflow flags come from.
- ✅ The basis for CPU architecture and FPGAs.
- ❌ For application code a general picture is enough.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | gates, truth tables, the adder |
| [2. Advanced](advanced.en.md) | multiplexer, ALU, flip-flops, registers |
| [3. Expert](expert.en.md) | delays, carry, state machines, gotchas |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn computer-architecture 02-digital-logic level 5` |
| 6. Tests | not generated yet — `/learn computer-architecture 02-digital-logic level 6` |

## Related materials

- Prerequisites: [01 · Data representation](../01-data-representation/overview.en.md)
- Next: [03 · CPU and instruction sets](../03-cpu-and-instructions/overview.en.md)
- Automata in theory: [theory of computation](../../../theory-of-computation/overview.en.md)
