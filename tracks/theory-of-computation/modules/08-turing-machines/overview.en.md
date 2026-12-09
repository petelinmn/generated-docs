---
title: "Turing machines and computability"
lang: en
track: theory-of-computation
kind: module
doc: overview
slug: 08-turing-machines
part: 3
levels: [1, 2, 3, 4]
tags: [turing-machine, computability, halting-problem, decidability, church-turing-thesis, rice-theorem, busy-beaver, reduction]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Turing machines and computability

🌐 [Русский](overview.ru.md) · **English**

## In short

A Turing machine is a simple model of any algorithm: an infinite tape, a head and a finite set of states. Finite automata and pushdown automata are limited by memory; a Turing machine has no memory limits. The Church–Turing thesis says: everything that can be computed by an algorithm can be computed by such a machine. But some problems cannot be solved by **any** program: the main one is the halting problem.

## Key ideas

- A Turing machine (TM) has states, a tape, a head and a transition table: given the current state and the symbol under the head, it writes a symbol, moves left or right and changes state.
- A language is **decidable** if some TM always halts with the correct answer; **semi-decidable** (recognizable) if a TM accepts the strings of the language but may not halt on the others.
- Multi-tape and nondeterministic TMs and real computers compute the same things as an ordinary TM (only speed differs).
- A universal TM takes the description of another machine and its input and simulates it: this is the prototype of a programmable computer.
- The halting problem ("will program `P` halt on input `x`") is undecidable: the proof is a diagonal argument, as in Cantor's.
- A reduction carries undecidability over: if problem `A` reduces to `B` and `A` is undecidable, then `B` is too.
- Rice's theorem: any nontrivial property of **what a program does** is undecidable.

## Minimal example

```python
def run_tm(delta, tape, state="q0", halt=("halt",), blank="_", max_steps=10_000):
    cells = dict(enumerate(tape))
    head = 0
    steps = 0
    while state not in halt:
        if steps >= max_steps:
            return None
        sym = cells.get(head, blank)
        state, write, move = delta[(state, sym)]
        cells[head] = write
        head += {"L": -1, "R": 1, "S": 0}[move]
        steps += 1
    lo, hi = min(cells), max(cells)
    return "".join(cells.get(i, blank) for i in range(lo, hi + 1)).strip(blank), steps

# binary increment: run to the right end, then carry to the left
inc = {
    ("q0", "0"): ("q0", "0", "R"), ("q0", "1"): ("q0", "1", "R"), ("q0", "_"): ("q1", "_", "L"),
    ("q1", "1"): ("q1", "0", "L"), ("q1", "0"): ("halt", "1", "S"), ("q1", "_"): ("halt", "1", "S"),
}
print(run_tm(inc, "1011"))
```

```text
('1100', 8)
```

## When to use it and when not to

- ✅ To reason about the limits of computation: what an algorithm **fundamentally** cannot do.
- ✅ To reduce "hard" problems to each other and explain why a perfect static analyzer does not exist.
- ❌ For practical speed estimates: real algorithms are analyzed in the RAM model ([complexity analysis](../../../algorithms/modules/01-complexity-analysis/overview.en.md)).
- ❌ A Turing machine is not a way to write programs: it is a proof tool.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | the definition of a TM, a simulator, examples, decidability and semi-decidability |
| [2. Advanced](advanced.en.md) | the `aⁿbⁿ` recognizer, TM variants, the universal machine, the halting problem, reductions, Rice's theorem, the bounded busy beaver |
| [3. Expert](expert.en.md) | reference, the Church–Turing thesis, the recursion theorem, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | [quiz](quiz.en.md) and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn theory-of-computation 08 level 5` |
| 6. Tests | not created yet — `/learn theory-of-computation 08 level 6` |

## Related materials

- Prerequisites: [06 · Finite automata](../06-finite-automata/overview.en.md), [07 · Context-free languages](../07-context-free-languages/overview.en.md), [02 · Sets and functions](../02-sets-relations-functions/overview.en.md) (the diagonal argument). Next: [09 · Complexity classes](../09-complexity-classes/overview.en.md).
- Applications: [compilers](../../../compilers/overview.en.md), [computer architecture](../../../computer-architecture/overview.en.md) (the programmable computer).
