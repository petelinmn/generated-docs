---
title: "Turing machines and computability: expert"
lang: en
track: theory-of-computation
kind: module
doc: expert
slug: 08-turing-machines
part: 3
tags: [church-turing-thesis, recursion-theorem, quine, lambda-calculus, post-correspondence, undecidability, interview]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Turing machines and computability: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [basic](basics.en.md) and [advanced](advanced.en.md) theory · **Time:** ~3 h

Examples were run on Python 3.15.

## Reference

### Classes of languages and problems

| Class | Definition | Examples |
|---|---|---|
| decidable (R) | a TM always halts | membership in a regular or context-free language, `aⁿbⁿcⁿ`, emptiness of a context-free language |
| semi-decidable (RE) | a TM accepts exactly the strings of the language | the halting problem `HALT`, acceptance `A_TM` |
| not semi-decidable (not RE) | no TM recognizer | the complement of `A_TM`, equivalence of two TMs |
| co-RE | the complement lies in RE | the complement of the halting problem |

A language is decidable ⇔ both it and its complement are semi-decidable. Therefore the complement of the halting problem is not semi-decidable.

### Known undecidable problems

| Problem | Essence |
|---|---|
| the halting problem (`HALT`, `A_TM`) | will a TM `M` halt on `w` / does it accept |
| `E_TM` | is the language of a TM empty |
| `EQ_TM` | are the languages of two TMs equal |
| the Post correspondence problem | can pairs of words be arranged so that the top and bottom strings are equal |
| Hilbert's tenth problem | does a Diophantine equation have integer roots (Matiyasevich, 1970) |
| the word problem for groups | are two words equal in a finitely presented group |
| equivalence of context-free grammars, ambiguity of a grammar | undecidable ([module 07](../07-context-free-languages/overview.en.md)) |
| the Entscheidungsproblem | is a first-order logic formula valid (Church, Turing) |

### Equivalent models of computation

| Model | Author / year |
|---|---|
| Turing machine | Turing, 1936 |
| λ-calculus | Church, 1936 |
| partial recursive functions | Gödel, Kleene |
| register machines (RAM, counter machines) | Minsky, Shepherdson–Sturgis |
| rewriting systems, cellular automata (Rule 110) | Post; Cook |

## Internals

**Encoding machines.** Any TM is written as a finite string — the list of its rules. So TMs are **enumerable**: each corresponds to a number (a Gödel number). This gives the universal machine and the diagonal argument: the matrix "machine `i` on input `j`" is enumerable, and the diagonal can be "flipped".

**The recursion theorem.** A program can access its own text. The classic example is a *quine* (a program that prints itself):

```python
s = 's = %r\nprint(s %% s)'
print(s % s)
```

Let us check that the output equals the text of the program:

```python
import contextlib, io
src = 's = %r\nprint(s %% s)'
code = src % src
buf = io.StringIO()
with contextlib.redirect_stdout(buf):
    exec(code)
print(buf.getvalue().rstrip("\n") == code)
```

```text
True
```

The recursion theorem lets us prove, for example, that `A_TM` is undecidable "from the inside": a machine can build its own description and act contrary to the prediction of a solver.

**Incompleteness.** Gödel's incompleteness theorem is close to the halting problem: in any sufficiently strong consistent formal system there are true but unprovable statements. The proof is similar: the statement "I am unprovable" is built diagonally.

**Oracles and degrees.** A TM with an oracle for `HALT` solves more problems, but it acquires its own halting problem (undecidable for it). This yields an infinite hierarchy of **degrees of unsolvability** (the arithmetical hierarchy).

## Gotchas

### 1. A simple program with an unknown answer

```python
def collatz_steps(n):
    c = 0
    while n != 1:
        n = n // 2 if n % 2 == 0 else 3 * n + 1
        c += 1
    return c

print(max(range(1, 10001), key=collatz_steps), collatz_steps(6171))
```

```text
6171 261
```

For all `n ≤ 10000` the loop terminates (the largest number of steps is 261 at `n = 6171`), but **whether it halts for every `n`** is an open problem (the Collatz conjecture). The halting problem is undecidable in general, but even for very simple concrete programs the question can remain open.

### 2. Having a loop is not the same as looping forever

```python
import ast
tree = ast.parse("while x:\n    pass\nfor i in y:\n    pass\n")
print(sum(isinstance(n, (ast.While, ast.For)) for n in ast.walk(tree)))
```

```text
2
```

"Is there a loop in the program text" is a **syntactic** property, decidable by an ordinary tree walk. "Will the program loop forever" is a behavioral property, to which Rice's theorem applies. Distinguish properties of the text from properties of the computed function.

### 3. Undecidability is not about concrete programs

For a concrete program, halting is often proved (for example, a loop over a finite range). Undecidability means there is no **single** algorithm correct for **all** pairs `(P, x)`. Real analyzers stay useful: they are decidable on subclasses (restricted languages, finite models) or allow "don't know".

### 4. A real computer is a finite automaton

Any physical computer has finite memory, so formally it is a very large finite automaton, and the "halting problem" for it is decidable (by a repeated state). But the number of states is astronomical, so the model with an infinite tape describes practice better.

### 5. The Church–Turing thesis is not a theorem

It cannot be proved, because "intuitively computable" is not formalized. It can be refuted: it is enough to present a realizable way to compute what a TM cannot. So far there is none (hypercomputation remains theoretical).

## Trade-offs and alternatives

- A TM is convenient for proofs but inconvenient for programming; lambda calculus and recursive functions are more convenient for functional languages.
- The RAM model is closer to real computers and better suited to algorithm analysis.
- Real code verifiers get around Rice's theorem: they restrict the language, work with finite-state models, and allow false alarms.

## Interview questions

<details><summary>1. What is a Turing machine?</summary>

An infinite tape, a head, a finite set of states and a transition table. A model of any algorithm by the Church–Turing thesis.
</details>

<details><summary>2. What is the difference between a decidable and a semi-decidable language?</summary>

For a decidable one there is a TM that always halts. For a semi-decidable one a TM halts and accepts the strings of the language, but on the others it may not halt.
</details>

<details><summary>3. State the halting problem and say why it is undecidable.</summary>

Given `P` and `x`: will `P(x)` halt. If a solver `halts` existed, the program "if `halts(paradox)` — loop, else halt" contradicts it.
</details>

<details><summary>4. Trick: can halting "within at most N steps" be decided?</summary>

Yes: run it for `N` steps and look. Halting without a bound is undecidable.
</details>

<details><summary>5. What does Rice's theorem state?</summary>

Any nontrivial property of the function computed by a program is undecidable. Consequence: there is no perfect static analyzer.
</details>

<details><summary>6. Trick: is "does the program have a `while` loop" decidable?</summary>

Yes: it is a syntactic property, checked by a tree walk. Rice's theorem concerns behavioral properties.
</details>

<details><summary>7. What is the Church–Turing thesis and can it be proved?</summary>

The claim that the intuitively computable coincides with the computable by a TM. It is not a theorem: the "intuitive" cannot be formalized, so there is no proof.
</details>

<details><summary>8. What is a universal Turing machine?</summary>

A TM that takes the description of another TM and an input and simulates it. The prototype of a stored-program computer and an interpreter.
</details>

<details><summary>9. Do tapes, nondeterminism and RAM affect what is computable?</summary>

No: all these models compute the same functions. Only speed differs (polynomially for tapes and RAM, presumably exponentially for nondeterminism).
</details>

<details><summary>10. What is a reduction and how does it prove undecidability?</summary>

An algorithmic transformation of inputs of one problem into inputs of another that preserves the answer. If `A` is undecidable and `A` reduces to `B`, then `B` is undecidable.
</details>

<details><summary>11. Why is the complement of the halting problem not semi-decidable?</summary>

If both a language and its complement were semi-decidable, the language would be decidable (run both recognizers in parallel). But `HALT` is undecidable.
</details>

<details><summary>12. Trick: is the Collatz conjecture an undecidable problem?</summary>

Unknown. For a concrete program halting may be provable or open; undecidability says there is no single algorithm for all programs, not anything about a particular case.
</details>

## Cheat sheet

- TM = tape + head + finite states; a model of any algorithm.
- Decidable ⊂ semi-decidable; `HALT` is semi-decidable but not decidable.
- Reductions carry undecidability over; Rice: any nontrivial **behavioral** property is undecidable.
- Bounded halting and syntactic properties are decidable.

## Related materials

- Back: [advanced theory](advanced.en.md); self-check: [quiz](quiz.en.md), [exercises](exercises.en.md).
- Next: [09 · Complexity classes](../09-complexity-classes/overview.en.md); [07 · Context-free languages](../07-context-free-languages/overview.en.md); [02 · Sets and functions](../02-sets-relations-functions/overview.en.md); [compilers](../../../compilers/overview.en.md).

## Sources

- [Sipser, Introduction to the Theory of Computation](https://math.mit.edu/~sipser/book.html)
- [Wikipedia: Church–Turing thesis](https://en.wikipedia.org/wiki/Church%E2%80%93Turing_thesis), [Kleene's recursion theorem](https://en.wikipedia.org/wiki/Kleene%27s_recursion_theorem), [Post correspondence problem](https://en.wikipedia.org/wiki/Post_correspondence_problem), [Hilbert's tenth problem](https://en.wikipedia.org/wiki/Hilbert%27s_tenth_problem), [Collatz conjecture](https://en.wikipedia.org/wiki/Collatz_conjecture), [Rule 110](https://en.wikipedia.org/wiki/Rule_110)
- [Python: the `ast` module](https://docs.python.org/3/library/ast.html)
