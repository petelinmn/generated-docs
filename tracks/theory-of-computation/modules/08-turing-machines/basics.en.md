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
updated: 2026-12-24
---

# Turing machines and computability: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [06 · Finite automata](../06-finite-automata/overview.en.md), [07 · Context-free languages](../07-context-free-languages/overview.en.md) · **Time:** ~3 h

## What this module is about

[Module 06](../06-finite-automata/basics.en.md) and [module 07](../07-context-free-languages/basics.en.md) showed two limits: an automaton without memory cannot count, a pushdown automaton cannot compare three counters. Here the Turing machine is introduced — a model of computation without artificial memory limits. By the end of the module the reader can:

- describe the structure of a Turing machine and write its transition table;
- run a machine in a simulator and count steps;
- distinguish decidable and semi-decidable languages;
- explain the Church–Turing thesis and why “will a program halt” cannot be learned in general.

## The model: an infinite tape and a head

A **Turing machine** (TM) is the simplest model of any computation: a **tape** of infinite length made of cells with symbols, a **head** that at any moment looks at one cell, and a finite **transition table**: “in state `q`, seeing symbol `s`, write `w`, move left or right and go to state `q'`”. The analogy is a person with a pencil, an eraser and an infinite notebook following an instruction of a few steps: they remember nothing but the step number, and the notebook serves as memory. A machine **halts** when it reaches the accepting state and may never halt. A language is **decidable** if there is a machine that always halts with the correct answer; it is **semi-decidable** if a machine is guaranteed to halt only on strings of the language. The Church–Turing thesis states that any computation that can be carried out by an algorithm can be carried out by such a machine.

```mermaid
flowchart LR
  T["tape: ... _ a a b b c c _ ..."] --- H["head<br/>state q"]
  H --> R["transition table<br/>(q, symbol) → (q', write, L/R)"]
```

## Preparation

Python 3.12 or newer is needed; the example runs with `python app.py` and needs no libraries.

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

## A scenario: a Turing machine for aⁿbⁿcⁿ and an endless run

The simulator `run_tm` takes a transition table and a tape and returns `accept`, `reject` or `unknown` with the number of steps; a missing rule means rejection. The machine for the language `aⁿbⁿcⁿ` (n ≥ 1) works in rounds: it marks one `a` with `X`, one `b` with `Y`, one `c` with `Z` and returns to the start; when the `a`s are used up it checks that only `Y` and `Z` remain. Then the growth of the number of steps is measured, a machine that never halts is run, and the same simulator executes another table — incrementing a binary number.

`app.py`:

```python
def run_tm(delta, tape, start="q0", accept="accept", blank="_", max_steps=100_000):
    """Return ('accept' | 'reject' | 'unknown', steps). A missing rule means reject."""
    cells, head, state, steps = dict(enumerate(tape)), 0, start, 0
    while state != accept:
        if steps >= max_steps:
            return "unknown", steps            # the simulator cannot decide halting
        rule = delta.get((state, cells.get(head, blank)))
        if rule is None:
            return "reject", steps
        state, write, move = rule
        cells[head] = write
        head += 1 if move == "R" else -1
        steps += 1
    return "accept", steps

# a^n b^n c^n: mark one a (X), one b (Y), one c (Z) per round, then check that nothing is left
anbncn = {
    ("q0", "a"): ("q1", "X", "R"), ("q0", "Y"): ("q4", "Y", "R"),
    ("q1", "a"): ("q1", "a", "R"), ("q1", "Y"): ("q1", "Y", "R"), ("q1", "b"): ("q2", "Y", "R"),
    ("q2", "b"): ("q2", "b", "R"), ("q2", "Z"): ("q2", "Z", "R"), ("q2", "c"): ("q3", "Z", "L"),
    ("q3", "a"): ("q3", "a", "L"), ("q3", "b"): ("q3", "b", "L"), ("q3", "Y"): ("q3", "Y", "L"),
    ("q3", "Z"): ("q3", "Z", "L"), ("q3", "X"): ("q0", "X", "R"),
    ("q4", "Y"): ("q4", "Y", "R"), ("q4", "Z"): ("q4", "Z", "R"), ("q4", "_"): ("accept", "_", "R"),
}
for word in ("", "abc", "aabbcc", "aabbc", "abcabc", "acb"):
    print(f"{word!r:10}", run_tm(anbncn, word))

# The steps grow roughly with n squared: every round walks across the whole tape
for n in (5, 10, 20, 40):
    print(n, run_tm(anbncn, "a" * n + "b" * n + "c" * n)[1])

# A machine that moves right forever: only the step limit stops the simulator
runaway = {("q0", "_"): ("q0", "_", "R")}
print("runaway:", run_tm(runaway, "", max_steps=1000))

# A machine is just a table: the same simulator runs any table, which is what a universal machine does
increment = {
    ("q0", "0"): ("q0", "0", "R"), ("q0", "1"): ("q0", "1", "R"), ("q0", "_"): ("q1", "_", "L"),
    ("q1", "1"): ("q1", "0", "L"), ("q1", "0"): ("accept", "1", "R"), ("q1", "_"): ("accept", "1", "R"),
}
print("increment 1011:", run_tm(increment, "1011"))
```

```text
''         ('reject', 0)
'abc'      ('accept', 8)
'aabbcc'   ('accept', 23)
'aabbc'    ('reject', 13)
'abcabc'   ('reject', 7)
'acb'      ('reject', 1)
5 116
10 431
20 1661
40 6521
runaway: ('unknown', 1000)
increment 1011: ('accept', 8)
```

### Walkthrough

- `aabbcc` is accepted in 23 steps, `abc` in 8; `aabbc` (the last `c` is missing), `abcabc` (the order of letters is broken) and `acb` are rejected. The empty string is rejected: state `q0` has no rule for a blank cell, so the language is `aⁿbⁿcⁿ` with `n ≥ 1`. A language recognised by neither a finite automaton nor a pushdown automaton is recognised by a simple table of 16 rules: the tape serves as unbounded memory and the marks `X`, `Y`, `Z` replace counters.
- The number of steps for `n = 5, 10, 20, 40` is 116, 431, 1661, 6521: when `n` doubles it grows about fourfold. Each round walks across the tape and back, there are `n` rounds, so the steps are of order `n²` (about `4n²`; for `n = 80` it is 25841). Running time depends on the input length: the [complexity theory](../09-complexity-classes/overview.en.md) is built on this.
- The machine `runaway` moves right on any cell and never halts; the simulator returns `unknown` after 1000 steps. It cannot answer “will loop” — only “did not make it”: there is no general way to learn from the table whether a machine halts (the halting problem).
- The same `run_tm` executes another table and gives `increment 1011: ('accept', 8)`, that is 1100: the simulator is a program that takes a “program” as data. This is the idea of the universal Turing machine, the prototype of a stored-program computer.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| determine what is computable at all | the TM model, the Church–Turing thesis | primitive models with limited memory |
| prove that a task is undecidable | a reduction to the halting problem | trying tests |
| estimate computation time in general | the number of TM steps → complexity classes | measuring on a specific machine |
| actually running programs | an ordinary computer and a programming language | writing transition tables by hand |
| format or lexeme validation | a finite automaton | a TM: excessive |

Comparison with analogues: The Turing machine is a model for proofs, not for practice: it computes the same as any programming language ([Python](../../../python/overview.en.md), [Rust](../../../rust/overview.en.md)) but is deliberately slower. Equivalent models are the lambda calculus, recursive functions and the register machine; all of them compute one and the same class of functions. Compared with a [finite automaton](../06-finite-automata/overview.en.md) and a [pushdown one](../07-context-free-languages/overview.en.md): the TM adds unbounded memory with arbitrary access along the tape and the possibility of never halting. A stored-program computer ([architecture](../../../computer-architecture/modules/03-cpu-and-instructions/overview.en.md)) is an implementation of the idea of the universal machine; the only difference is the limited memory. The consequences of undecidability for practice are in the [advanced level](advanced.en.md) and [module 09](../09-complexity-classes/overview.en.md).

## Try it yourself

1. Add the rule `("q0", "_"): ("accept", "_", "R")` to `anbncn`. What language does the machine recognise now and how many steps on the empty string?
2. Run the machine on `n = 80` and compare with `4n²`. What does the ratio show?
3. Set `max_steps=10` for `runaway`. What does the simulator return?

<details>
<summary>Answers</summary>

1. The machine accepts `aⁿbⁿcⁿ` for `n ≥ 0`, including the empty string; on it the machine makes 1 step and accepts. One rule is enough: the language changed while the structure of the machine stayed.
2. The result is 25841 steps against `4n² = 25600`: the number of steps is close to `4n²`, that is it grows quadratically. Quadratic growth is a property of this machine and this algorithm of “one mark per round”.
3. The simulator returns `('unknown', 10)`: the step limit is exhausted. The simulator cannot answer “will not halt”; it only knows that in 10 steps the machine did not finish.

</details>

## Summary

- A Turing machine consists of an infinite tape, a head, a finite set of states and a transition table.
- The tape serves as unbounded memory: a TM recognises `aⁿbⁿcⁿ`, out of reach for a finite and a pushdown automaton.
- The number of steps depends on the input length; the complexity theory is built on this.
- A language is decidable if a machine always halts with the correct answer and semi-decidable if it halts only on accepted strings.
- The Church–Turing thesis links “algorithm” with the TM; in general it cannot be learned whether a machine halts.

**Next:** how to measure the cost of computation and which tasks count as “easy” and “hard” is in [module 09](../09-complexity-classes/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md). Back: [07 · Context-free languages](../07-context-free-languages/overview.en.md).
- [Algorithms: complexity analysis](../../../algorithms/modules/01-complexity-analysis/overview.en.md).

## Sources

- [Sipser, Introduction to the Theory of Computation, chapter 3](https://math.mit.edu/~sipser/book.html)
- [Turing, On Computable Numbers (1936)](https://www.cs.virginia.edu/~robins/Turing_Paper_1936.pdf)
- [Wikipedia: Turing machine](https://en.wikipedia.org/wiki/Turing_machine), [Church–Turing thesis](https://en.wikipedia.org/wiki/Church%E2%80%93Turing_thesis)
