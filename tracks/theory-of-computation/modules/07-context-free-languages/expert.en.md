---
title: "Context-free languages: expert"
lang: en
track: theory-of-computation
kind: module
doc: expert
slug: 07-context-free-languages
part: 2
tags: [chomsky-hierarchy, deterministic-cfl, ll-parser, lr-parser, left-recursion, earley-parser, closure-properties, interview]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Context-free languages: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [basic](basics.en.md) and [advanced](advanced.en.md) theory · **Time:** ~3 h

Examples were run on Python 3.15.

## Reference

### The Chomsky hierarchy

| Type | Grammars | Recognizer | Example language |
|---|---|---|---|
| 3 | regular | finite automaton | `(ab)*`, strings with an even number of `a` |
| 2 | context-free | pushdown automaton | `aⁿbⁿ`, parentheses, palindromes |
| 1 | context-sensitive | linear bounded automaton | `aⁿbⁿcⁿ` |
| 0 | unrestricted | Turing machine ([module 08](../08-turing-machines/overview.en.md)) | the halting problem (semi-decidable) |

Each class is strictly contained in the next.

### Closure properties of context-free languages

| Operation | Closed? |
|---|---|
| union | yes |
| concatenation | yes |
| Kleene star | yes |
| reversal | yes |
| intersection with a regular language | yes |
| intersection of two context-free languages | **no** |
| complement | **no** |

### Decidable and undecidable problems

| Problem | For context-free grammars |
|---|---|
| is a string in the language | decidable, CYK `O(n³)` |
| is the language empty | decidable, `O(|G|)` |
| is the language finite | decidable |
| are two grammars equivalent | **undecidable** |
| is a grammar ambiguous | **undecidable** |
| is the intersection of two context-free languages empty | **undecidable** |
| `L(G) = Σ*` | **undecidable** |

### Parser classes

| Class | Idea | Restrictions |
|---|---|---|
| recursive descent, LL(k) | top-down, prediction by `k` tokens | no left recursion, left factoring needed |
| LR(k), LALR, SLR | bottom-up, shift and reduce | less readable tables, conflicts |
| Earley | any context-free grammar | `O(n³)` worst case, `O(n)` for deterministic ones |
| PEG, packrat | ordered choice, memoization | a different semantic definition: first matching alternative |

## Internals

**Equivalence of context-free grammars and PDAs.** Grammar → automaton: the stack holds the not-yet-expanded symbols of the derivation; the automaton nondeterministically expands the top nonterminal or matches a terminal against the input. Automaton → grammar: the nonterminal `[p, A, q]` means "from state `p` with `A` on top of the stack, reach `q`, having popped `A`".

**Deterministic context-free languages.** Nondeterminism in a PDA is essential (unlike for finite automata): palindromes `{wwᴿ}` require "guessing the middle", and a deterministic PDA does not recognize them. Deterministic context-free languages (DCFL) are closed under complement but not under union. These are the languages parsed by LR(1) parsers.

**Why intersection is not closed.** `L₁ = {aⁱbⁱcᵏ}` and `L₂ = {aⁱbʲcʲ}` are context-free, while the intersection, `{aⁿbⁿcⁿ}`, is not. Let us check by enumerating strings up to length 9:

```python
import itertools, re

in_L1 = lambda s: re.fullmatch(r"(a*)(b*)(c*)", s) and s.count("a") == s.count("b")
in_L2 = lambda s: re.fullmatch(r"(a*)(b*)(c*)", s) and s.count("b") == s.count("c")
both = [s for n in range(0, 10) for s in map("".join, itertools.product("abc", repeat=n))
        if in_L1(s) and in_L2(s)]
print(both)
```

```text
['', 'abc', 'aabbcc', 'aaabbbccc']
```

Since `L₁ ∩ L₂` = `aⁿbⁿcⁿ`, and complement is expressible through intersection and union (De Morgan's laws), complement is not closed either.

## Gotchas

### 1. Left recursion hangs recursive descent

```python
def parse_E(tokens, i=0):
    # E -> E + n | n   (left recursive, naive)
    return parse_E(tokens, i)

try:
    parse_E(["n"])
except RecursionError:
    print("RecursionError")
```

```text
RecursionError
```

The function for `E` first calls itself without reading anything. Left recursion is removed by replacing it with a loop: `E → T (+ T)*`; this technique is the basis of parsers with precedence.

### 2. A regular expression will not match parentheses

```python
import re
print(bool(re.fullmatch(r"(\(\))*", "(())")), bool(re.fullmatch(r"(\(\))*", "()()")))
```

```text
False True
```

The pattern `(\(\))*` only knows repetition of the pair `()` and rejects the nested `(())`. Any fixed regular expression is limited in depth one way or another ([module 06](../06-finite-automata/overview.en.md)); nesting needs a stack.

### 3. Nesting is limited by the implementation

```python
import sys
print(sys.version.split()[0])
for depth in (200, 201):
    try:
        compile("(" * depth + "1" + ")" * depth, "<s>", "eval")
        print(depth, "ok")
    except SyntaxError as e:
        print(depth, "SyntaxError:", str(e).split(" (")[0])
```

```text
3.15.2
200 ok
201 SyntaxError: too many nested parentheses
```

Theory allows unbounded nesting, but real parsers set a limit (in CPython it is 200 levels of round parentheses in the tokenizer). For recursive parsers the depth is also bounded by the call stack.

### 4. Ambiguity cannot be checked by an algorithm

The problem "is a grammar ambiguous" is undecidable: there is no universal algorithm. That is why parser generators (yacc, bison) do not prove unambiguity, but only find conflicts and resolve them with explicit precedence rules.

### 5. "Context-free" does not mean "no context in a programming language"

The rules "a variable is declared before use" and "the types match" cannot be expressed by a context-free grammar (this resembles `{ww}`). Compilers separate syntax analysis (a context-free grammar) from semantic analysis (a symbol table).

## Trade-offs and alternatives

- LL parsers (recursive descent) are readable and easy to write by hand; LR parsers are more powerful but are generated by tools.
- Parser combinators and PEG are convenient in code, but the "first matching alternative" semantics differ from Chomsky grammars.
- For arbitrary grammars and natural languages people use CYK, Earley, GLR.

## Interview questions

<details><summary>1. How is a context-free grammar more powerful than a regular expression?</summary>

It allows nesting (recursion in rules): parentheses, `aⁿbⁿ`. Regular languages are a subclass of context-free languages.
</details>

<details><summary>2. What does a pushdown automaton recognize?</summary>

Exactly the context-free languages.
</details>

<details><summary>3. What is an ambiguous grammar and why is it harmful?</summary>

A grammar in which some string has several parse trees. For programs these are different meanings (precedence, the dangling `else`).
</details>

<details><summary>4. How do you remove ambiguity from expressions?</summary>

Encode precedence and associativity with levels of nonterminals: `E → E + T | T`, `T → T * F | F`, `F → n | (E)`.
</details>

<details><summary>5. Trick: are context-free languages closed under intersection?</summary>

No: `{aⁱbⁱcᵏ} ∩ {aⁱbʲcʲ} = {aⁿbⁿcⁿ}`. They are not closed under complement either; they are closed under intersection with a regular language.
</details>

<details><summary>6. What is the running time of CYK?</summary>

`O(n³·|G|)` for a grammar in Chomsky normal form.
</details>

<details><summary>7. Why is left recursion a problem for LL parsers?</summary>

The function calls itself without consuming input: infinite recursion. Replace it with iteration or rewrite the grammar.
</details>

<details><summary>8. Trick: is every context-free language recognized by a deterministic pushdown automaton?</summary>

No. Palindromes `{wwᴿ}` require nondeterminism.
</details>

<details><summary>9. Is the equivalence of two context-free grammars decidable?</summary>

No, it is undecidable.
</details>

<details><summary>10. How do you prove a language is not context-free?</summary>

With the pumping lemma for context-free languages (the split `uvxyz`) or closure (an intersection with a regular language giving a known non-context-free language).
</details>

<details><summary>11. How does LL differ from LR?</summary>

LL builds the tree top-down with prediction from the next tokens; LR builds it bottom-up through shift and reduce; LR recognizes a larger class of grammars.
</details>

<details><summary>12. Trick: can you parse HTML with a regular expression?</summary>

For arbitrary nested HTML — no: nesting requires at least context-free parsing (in practice, a real parser).
</details>

## Cheat sheet

- Regular ⊂ context-free ⊂ context-sensitive ⊂ unrestricted.
- Context-free = grammars = pushdown automata; `aⁿbⁿ` — yes, `aⁿbⁿcⁿ` — no.
- Intersection and complement of context-free languages are not closed; equivalence and ambiguity are undecidable.
- Operator precedence is encoded by levels of nonterminals; left recursion is replaced by a loop.

## Related materials

- Back: [advanced theory](advanced.en.md); self-check: [quiz](quiz.en.md), [exercises](exercises.en.md).
- Next: [08 · Turing machines](../08-turing-machines/overview.en.md); [compilers](../../../compilers/overview.en.md); [06 · Finite automata](../06-finite-automata/overview.en.md).

## Sources

- [Sipser, Introduction to the Theory of Computation](https://math.mit.edu/~sipser/book.html)
- [Wikipedia: Chomsky hierarchy](https://en.wikipedia.org/wiki/Chomsky_hierarchy), [Deterministic context-free language](https://en.wikipedia.org/wiki/Deterministic_context-free_language), [Left recursion](https://en.wikipedia.org/wiki/Left_recursion), [Earley parser](https://en.wikipedia.org/wiki/Earley_parser), [LR parser](https://en.wikipedia.org/wiki/LR_parser)
- [Python: the `re` module](https://docs.python.org/3/library/re.html), [`compile`](https://docs.python.org/3/library/functions.html#compile)
