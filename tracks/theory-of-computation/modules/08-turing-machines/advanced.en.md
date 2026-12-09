---
title: "Turing machines and computability: advanced"
lang: en
track: theory-of-computation
kind: module
doc: advanced
slug: 08-turing-machines
part: 3
tags: [turing-machine, universal-turing-machine, halting-problem, diagonalization, reduction, rice-theorem, busy-beaver]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Turing machines and computability: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basic theory](basics.en.md), [the diagonal argument](../02-sets-relations-functions/advanced.en.md) · **Time:** ~4 h

Examples were run on Python 3.15. The `run_tm` function comes from the [basic level](basics.en.md).

## The `aⁿbⁿ` recognizer

The idea: mark the first `a` as `X`, find the first unmarked `b` and mark it `Y`, return and repeat; at the end no unmarked symbols may remain.

```python
import itertools

acc = {
    ("q0", "a"): ("q1", "X", "R"), ("q0", "Y"): ("q3", "Y", "R"), ("q0", "_"): ("yes", "_", "S"),
    ("q1", "a"): ("q1", "a", "R"), ("q1", "Y"): ("q1", "Y", "R"), ("q1", "b"): ("q2", "Y", "L"),
    ("q2", "a"): ("q2", "a", "L"), ("q2", "Y"): ("q2", "Y", "L"), ("q2", "X"): ("q0", "X", "R"),
    ("q3", "Y"): ("q3", "Y", "R"), ("q3", "_"): ("yes", "_", "S"),
}

def accepts(w):
    try:
        r = run_tm(acc, w, halt=("yes",))
    except KeyError:      # no rule: the machine rejects
        return False
    return r is not None

words = lambda n: ("".join(t) for k in range(n + 1) for t in itertools.product("ab", repeat=k))
print(all(accepts(w) == (w == "a" * (len(w) // 2) + "b" * (len(w) // 2) and len(w) % 2 == 0) for w in words(10)))
print([run_tm(acc, w, halt=("yes",))[1] if accepts(w) else None for w in ("", "ab", "aabb", "aaabbb")])
```

```text
True
[1, 5, 13, 25]
```

A missing rule in the table means "reject" here. The number of steps grows quadratically (1, 5, 13, 25 for `n = 0…3`): for each pair the head must walk the tape there and back. This is how a TM goes beyond pushdown automata (`aⁿbⁿcⁿ` is recognized by a similar marking scheme).

## Variants of Turing machines

| Variant | Power | Cost |
|---|---|---|
| several tapes | same as an ordinary TM | simulated by one tape with a quadratic slowdown |
| a tape infinite in one direction | same as an ordinary TM | — |
| nondeterministic TM | same as an ordinary TM | simulated by enumerating configurations; time grows exponentially (P versus NP is in [module 09](../09-complexity-classes/overview.en.md)) |
| random-access machine (RAM) | same as an ordinary TM | polynomial slowdown |
| multi-head machines, a 2D tape | same as an ordinary TM | polynomial slowdown |

All these models **compute the same functions**, but spend time differently. So the question "what is computable" does not depend on the model, while "what is computable fast" does — but only polynomially.

## The universal machine

A **universal TM** takes the description of a machine `M` and an input `w` and simulates `M` on `w`. Our `run_tm` is exactly such a program: the table `delta` is data, not code, so the same `run_tm` executes both `inc` and `acc`. The idea of "a program as data" underlies the stored-program computer, interpreters and virtual machines.

## The halting problem

**The halting problem:** given a program `P` and an input `x`, will `P(x)` halt? Turing proved that no algorithm solves this problem for all pairs.

**Proof.** Suppose `halts(P, x)` exists and always answers "halts" or "loops". Build the program `paradox`:

```text
paradox(): if halts(paradox, ·) says "halts" — loop forever, otherwise — halt
```

If `halts` answers "halts", `paradox` loops; if "loops", it halts. Any answer is wrong, so `halts` does not exist. This is a diagonal argument: `paradox` differs from every program exactly where that program "looks" at itself.

Let us show this on two "solvers". An infinite loop is run with a step limit:

```python
def run_bounded(gen_fn, limit=1000):
    g = gen_fn()
    for i in range(limit):
        try:
            next(g)
        except StopIteration:
            return f"halts after {i} steps"
    return f"no halt within {limit} steps"

def make_paradox(h):
    def paradox():
        if h(paradox):
            while True:
                yield
        return
        yield
    return paradox

for name, h in (("always_yes", lambda f: True), ("always_no", lambda f: False)):
    p = make_paradox(h)
    print(name, "claims halts:", h(p), "|", run_bounded(p))
```

```text
always_yes claims halts: True | no halt within 1000 steps
always_no claims halts: False | halts after 0 steps
```

The first solver claims "halts" while the program loops (within our limit); the second claims "does not halt" while the program halts at once. For any other solver `h`, the same construction gives a program on which it errs.

An important clarification: **bounded** halting ("does `P` halt within `N` steps") is decidable — just run it. What cannot be decided is the problem without a bound.

## Reductions

A **reduction** `A ≤ B`: an algorithm that transforms an input of `A` into an input of `B` so that the answers agree. If `A` is undecidable, then `B` is too — otherwise a solver for `B` would solve `A`. Examples of undecidable problems (from the halting problem):

| Problem | Why it is undecidable |
|---|---|
| does `P` halt on the empty input | reduces from the general problem: the input `x` is "baked into" the program |
| does a TM accept at least one string (language non-emptiness) | a reduction from halting |
| are two programs equivalent | a consequence of Rice's theorem |
| is there unreachable code in a program / will a value be `null` | behavioral properties, Rice's theorem |
| the Post correspondence problem, Hilbert's tenth problem (Diophantine equations) | independent proofs |

## Rice's theorem

**Rice's theorem:** any nontrivial property of the computed function (that is, one that some programs have and others lack, and that depends only on behavior, not on the text) is undecidable. "Nontrivial" means that it holds neither for all programs nor for none. The practical consequence: a perfect static analyzer that would find exactly all errors of a given kind (division by zero, a leak, code reachability) does not exist — real tools either miss errors, or raise false alarms, or restrict the language.

## The bounded busy beaver

The number of steps and the number of ones that a halting TM with `n` states over two symbols can write grow faster than any computable function. For `n = 2` we can enumerate all 65,536 machines:

```python
def busy_beaver(n_states=2):
    states = list(range(n_states)) + ["H"]
    keys = [(s, b) for s in range(n_states) for b in (0, 1)]
    options = list(itertools.product((0, 1), ("L", "R"), states))
    best_steps = best_ones = 0
    for combo in itertools.product(options, repeat=len(keys)):
        d = dict(zip(keys, combo))
        tape, head, s, steps = {}, 0, 0, 0
        while s != "H" and steps <= 30:
            w, m, ns = d[(s, tape.get(head, 0))]
            tape[head] = w
            head += 1 if m == "R" else -1
            s = ns
            steps += 1
        if s == "H":
            best_steps = max(best_steps, steps)
            best_ones = max(best_ones, sum(tape.values()))
    return best_steps, best_ones

print(busy_beaver(2))
```

```text
(6, 4)
```

The limit of 30 steps is generous: a two-state machine that has not halted within 30 steps will not halt at all (the halting ones make at most 6 steps — which is what the result shows). For three states the maximum is 21 steps and 6 ones, for four — 107 steps and 13 ones; for five states the exact value was obtained only in 2024 (47,176,870 steps), and for six it is unknown. The busy beaver function is not computable: if it were, the halting problem could be solved.

## Common mistakes

- ❌ "The program has been running for a long time, so it will not halt" → ✅ that is not a criterion; in general you cannot tell long running from infinite.
- ❌ Thinking undecidability means "impossible in every particular case" → ✅ for concrete programs halting is often proved; what is impossible is a single algorithm for all of them.
- ❌ Confusing the halting problem with bounded halting → ✅ the second is decidable.
- ❌ Looking for a "clever" way to solve a problem that is reducible from halting → ✅ first check whether Rice's theorem applies.

## Related materials

- Back: [basic theory](basics.en.md). Next: [expert theory](expert.en.md).
- [Sets: the diagonal argument](../02-sets-relations-functions/advanced.en.md), [logic: proof by contradiction](../01-logic-and-proofs/basics.en.md), [compilers](../../../compilers/overview.en.md).

## Sources

- [Sipser, Introduction to the Theory of Computation, chapters 3–5](https://math.mit.edu/~sipser/book.html)
- [Wikipedia: Halting problem](https://en.wikipedia.org/wiki/Halting_problem), [Rice's theorem](https://en.wikipedia.org/wiki/Rice%27s_theorem), [Busy beaver](https://en.wikipedia.org/wiki/Busy_beaver), [Universal Turing machine](https://en.wikipedia.org/wiki/Universal_Turing_machine)
- [Busy Beaver Challenge: BB(5) proved](https://bbchallenge.org/)
