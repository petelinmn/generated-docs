---
title: "Turing machines and computability: basics"
lang: en
track: theory-of-computation
kind: module
doc: basics
slug: 08-turing-machines
part: 3
tags: [turing-machine, tape, transition-table, decidable-language, recognizable-language, computability]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Turing machines and computability: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [06 · Finite automata](../06-finite-automata/overview.en.md), [07 · Context-free languages](../07-context-free-languages/overview.en.md) · **Time:** ~3 h

All examples were run on Python 3.15 (3.12+ works).

## Why this matters

Finite automata and pushdown automata cannot even check `aⁿbⁿcⁿ`. We need a model without artificial memory limits, so that "computable" gets a precise definition. Alan Turing proposed it in 1936.

## The machine

A Turing machine (TM) consists of:

- a **tape**, infinite in both directions, divided into cells with symbols;
- a **head** that at any moment looks at one cell;
- a finite set of **states** with a start state and halting states (accepting and rejecting, or just `halt`);
- a **transition table** `δ(state, symbol) → (new state, symbol to write, move L/R)`.

A step: read the symbol under the head, find the rule, write the symbol, move the head, change the state. The input is written on the tape, the rest is blank symbols `_`. The machine **halts** when it reaches a halting state; it may also **never halt**.

A simulator in Python — the table in a dictionary, the tape in a "position → symbol" dictionary:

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
```

The `max_steps` parameter is a safeguard: the simulator cannot decide by itself whether the machine will halt (see [the halting problem](advanced.en.md#the-halting-problem)), so it limits the number of steps.

## Example: incrementing a binary number

The idea: go to the right end of the number, then go left, turning ones into zeros until a zero (or a blank cell) is met, and write a one there.

```python
inc = {
    ("q0", "0"): ("q0", "0", "R"), ("q0", "1"): ("q0", "1", "R"), ("q0", "_"): ("q1", "_", "L"),
    ("q1", "1"): ("q1", "0", "L"), ("q1", "0"): ("halt", "1", "S"), ("q1", "_"): ("halt", "1", "S"),
}
for s in ("0", "1011", "111", "1"):
    print(s, run_tm(inc, s))
```

```text
0 ('1', 3)
1011 ('1100', 8)
111 ('1000', 8)
1 ('10', 4)
```

The result and the number of steps: `1011` (eleven) becomes `1100` (twelve) in 8 steps. Note that three states and six rules performed a genuine computation.

## Decidability and semi-decidability

A TM can be used as a language recognizer: an input is accepted if the machine halts in an accepting state.

| Class | Definition |
|---|---|
| **decidable** (recursive) | there is a TM that **always halts** and answers "yes" or "no" correctly |
| **semi-decidable** (recognizable, recursively enumerable) | there is a TM that halts and accepts exactly the strings of the language; on the others it may run forever |

Every decidable language is semi-decidable. The converse is false: such languages exist, and the [next level](advanced.en.md) is about that. All regular and context-free languages are decidable: an automaton or CYK recognizes them. The language `aⁿbⁿcⁿ` is decidable too, although neither an automaton nor a stack recognizes it.

## The Church–Turing thesis

**The Church–Turing thesis:** any function computable in the intuitive sense (by an algorithm) is computable by a Turing machine. This is a **thesis**, not a theorem: an "intuitive algorithm" cannot be defined mathematically, so it cannot be proved. The evidence: all proposed models (lambda calculus, recursive functions, register machines, real computers, programming languages) turned out to be equivalent to the TM.

## Common beginner mistakes

- ❌ Thinking a TM is faster or "more powerful" than a computer → ✅ it computes the same things, usually more slowly; it is a model for proofs.
- ❌ Assuming every TM halts → ✅ looping forever is exactly the main difficulty.
- ❌ Confusing decidability and semi-decidability → ✅ the first requires halting on all inputs.
- ❌ Considering the Church–Turing thesis a proved theorem → ✅ it is a statement about the match between a formal model and intuition.

## Related materials

- Next: [advanced theory](advanced.en.md). Back: [07 · Context-free languages](../07-context-free-languages/overview.en.md).
- [Algorithms: complexity analysis](../../../algorithms/modules/01-complexity-analysis/overview.en.md).

## Sources

- [Sipser, Introduction to the Theory of Computation, chapter 3](https://math.mit.edu/~sipser/book.html)
- [Turing, On Computable Numbers (1936)](https://www.cs.virginia.edu/~robins/Turing_Paper_1936.pdf)
- [Wikipedia: Turing machine](https://en.wikipedia.org/wiki/Turing_machine), [Church–Turing thesis](https://en.wikipedia.org/wiki/Church%E2%80%93Turing_thesis)
