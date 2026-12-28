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
updated: 2026-12-28
---

# Digital logic: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Multiplexer and decoder

A multiplexer picks one input according to a control signal; a decoder activates exactly one output by number.

| Multiplexer: control, inputs a, b | Output |
|---|---|
| 0; a = 1, b = 0 | 1 (input `a`) |
| 1; a = 1, b = 0 | 0 (input `b`) |

A 2-bit decoder with input `10` turns on exactly the third of four outputs: `0 0 1 0`.

## Arithmetic logic unit

The ALU performs the selected operation and sets flags. Subtraction is addition of the inverse plus one.

| Operation (8 bits) | Result | zero | carry | negative |
|---|---|---|---|---|
| `add` 200, 100 | 44 | no | yes | no |
| `sub` 5, 5 | 0 | yes | yes | no |

## Latch

Two NOR gates fed back into each other store a bit: that is memory.

| Step | S | R | Q |
|---|---|---|---|
| set | 1 | 0 | 1 |
| hold | 0 | 0 | 1 |
| reset | 0 | 1 | 0 |
| hold after reset | 0 | 0 | 0 |

## Flip-flop and register

A flip-flop changes only on a clock edge, so all state updates at the same moment.

| Moment | Clock | Data on the input | Register value |
|---|---|---|---|
| 1 | 0 | 5 | 0 |
| 2 | 1 (edge) | 5 | 5 |
| 3 | 1 | 9 | 5: a level, not an edge |
| 4 | 0 | 9 | 5 |
| 5 | 1 (edge) | 9 | 9 |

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
