---
title: "Exercises: Turing machines and computability"
lang: en
track: theory-of-computation
kind: module
doc: exercises
slug: 08-turing-machines
part: 3
tags: [turing-machine, halting-problem, bounded-halting, self-application, rice-theorem]
status: draft
updated: 2026-12-09
---

# Exercises: Turing machines and computability

🌐 [Русский](exercises.ru.md) · **English**

> Try on your own first; hints and solutions are under spoilers. Setup:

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

## 1. Flip the bits

Build a TM that replaces every `0` with `1` and every `1` with `0`, and run it on `10110`.

<details><summary>Hint</summary>

One working state: move right, replacing symbols; halt on a blank cell. See [the machine](basics.en.md#the-machine).
</details>

<details><summary>Solution</summary>

```python
flip = {("q0", "0"): ("q0", "1", "R"), ("q0", "1"): ("q0", "0", "R"), ("q0", "_"): ("halt", "_", "S")}
print(run_tm(flip, "10110"))
```

```text
('01001', 6)
```
</details>

## 2. Increment by 1

Use the table for incrementing a binary number (from the [basic level](basics.en.md#example-incrementing-a-binary-number)) and find the result for `1111`. Explain why the result is longer.

<details><summary>Hint</summary>

All ones turn into zeros, and the carry is written into the blank cell on the left.
</details>

<details><summary>Solution</summary>

```python
inc = {
    ("q0", "0"): ("q0", "0", "R"), ("q0", "1"): ("q0", "1", "R"), ("q0", "_"): ("q1", "_", "L"),
    ("q1", "1"): ("q1", "0", "L"), ("q1", "0"): ("halt", "1", "S"), ("q1", "_"): ("halt", "1", "S"),
}
print(run_tm(inc, "1111"))
```

```text
('10000', 10)
```

15 + 1 = 16: the carry goes beyond the left boundary of the number, and a one is written into a previously blank cell.
</details>

## 3. Quadratic growth

For the `aⁿbⁿ` recognizer from the [advanced level](advanced.en.md#the-aⁿbⁿ-recognizer) find the number of steps for `n = 1…5` and fit a formula.

<details><summary>Hint</summary>

Write out 5, 13, 25 and look at the differences: 8, 12, … The differences grow linearly, so the formula is quadratic.
</details>

<details><summary>Solution</summary>

```python
acc = {
    ("q0", "a"): ("q1", "X", "R"), ("q0", "Y"): ("q3", "Y", "R"), ("q0", "_"): ("yes", "_", "S"),
    ("q1", "a"): ("q1", "a", "R"), ("q1", "Y"): ("q1", "Y", "R"), ("q1", "b"): ("q2", "Y", "L"),
    ("q2", "a"): ("q2", "a", "L"), ("q2", "Y"): ("q2", "Y", "L"), ("q2", "X"): ("q0", "X", "R"),
    ("q3", "Y"): ("q3", "Y", "R"), ("q3", "_"): ("yes", "_", "S"),
}
steps = [run_tm(acc, "a" * n + "b" * n, halt=("yes",))[1] for n in range(1, 6)]
print(steps, [2 * n * n + 2 * n + 1 for n in range(1, 6)])
```

```text
[5, 13, 25, 41, 61] [5, 13, 25, 41, 61]
```

The formula `2n² + 2n + 1` matches on the checked values `n = 1…5`.
</details>

## 4. Bounded halting

Write `halts_within(delta, tape, n)`: will the machine halt in at most `n` steps. Test it on `inc` and on a machine that keeps moving right forever. Why does a "no" at a limit of `10⁵` not prove an infinite loop?

<details><summary>Hint</summary>

Use `max_steps`. The answer "no" means "did not manage to halt"; it is consistent with halting on the next step. See [the halting problem](advanced.en.md#the-halting-problem).
</details>

<details><summary>Solution</summary>

```python
loop = {("q0", "_"): ("q0", "_", "R"), ("q0", "0"): ("q0", "0", "R"), ("q0", "1"): ("q0", "1", "R")}

def halts_within(delta, tape, n):
    return run_tm(delta, tape, max_steps=n) is not None

print(halts_within(inc, "1011", 100), halts_within(loop, "1011", 100), halts_within(loop, "1011", 10**5))
```

```text
True False False
```

The answer `False` for `loop` is correct, but from a test with a limit we could not tell this machine from one that halts at step `10⁵ + 1`. This very indistinguishability is what makes the general problem undecidable.
</details>

## 5. A solver against itself

Build a "solver" `h(f)` as running `f` for 100 steps, and the program `paradox` built from it. What happens when you call `h(paradox)`?

<details><summary>Hint</summary>

To compute `h(paradox)` you have to run `paradox`, and it itself calls `h(paradox)`. See [the halting problem](advanced.en.md#the-halting-problem).
</details>

<details><summary>Solution</summary>

```python
def run_bounded(gen_fn, limit=100):
    g = gen_fn()
    for i in range(limit):
        try:
            next(g)
        except StopIteration:
            return True
    return False

def make_paradox(h):
    def paradox():
        if h(paradox):
            while True:
                yield
        return
        yield
    return paradox

h = lambda f: run_bounded(f, 100)
p = make_paradox(h)
try:
    h(p)
except RecursionError:
    print("RecursionError")
```

```text
RecursionError
```

The "solver" cannot even answer the question about this program: running it recurses into itself infinitely. This is a constructive illustration of the diagonal argument.
</details>
