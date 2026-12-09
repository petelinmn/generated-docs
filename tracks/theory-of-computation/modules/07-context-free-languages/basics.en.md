---
title: "Context-free languages: basics"
lang: en
track: theory-of-computation
kind: module
doc: basics
slug: 07-context-free-languages
part: 2
tags: [context-free-grammar, derivation, parse-tree, pushdown-automaton, balanced-parentheses]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Context-free languages: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [06 · Finite automata and regular languages](../06-finite-automata/overview.en.md) · **Time:** ~3 h

All examples were run on Python 3.15 (3.12+ works).

## Why this matters

Regular languages cannot check that parentheses are balanced: you must remember how many are open, and an automaton has a finite number of states. Every programming language, JSON and XML contain nesting, so a more powerful model is needed.

## Grammars

A **context-free grammar** is a four-tuple `(V, Σ, R, S)`: finite sets of **nonterminals** `V` and **terminals** `Σ`, rules `R` of the form `A → w` (one nonterminal on the left, any string of terminals and nonterminals on the right) and a start symbol `S`. "Context-free" means: a nonterminal is replaced independently of its surroundings.

Example: `S → aSb | ε` generates `aⁿbⁿ`. A derivation is a sequence of substitutions: `S ⇒ aSb ⇒ aaSbb ⇒ aabb`. The **language of a grammar** is the set of all terminal strings derivable from `S`. The function `generate` enumerates such derivations, expanding the leftmost nonterminal, and finds all strings up to a given length:

```python
def generate(grammar, start, max_len):
    out, seen, todo = set(), {start}, [start]
    while todo:
        form = todo.pop()
        nts = [i for i, ch in enumerate(form) if ch in grammar]
        if not nts:
            out.add(form)
            continue
        i = nts[0]
        for rhs in grammar[form[i]]:
            new = form[:i] + rhs + form[i + 1:]
            terminals = sum(1 for ch in new if ch not in grammar)
            if terminals <= max_len and new not in seen and len(new) <= max_len + 4:
                seen.add(new)
                todo.append(new)
    return out

print(sorted(generate({"S": ["aSb", ""]}, "S", 6), key=lambda s: (len(s), s)))
```

```text
['', 'ab', 'aabb', 'aaabbb']
```

## Balanced parentheses

The grammar `S → SS | (S) | ε` generates all balanced parenthesis sequences. Let us compare it with a stack-based check:

```python
import itertools

g2 = {"S": ["SS", "(S)", ""]}

def balanced(w):
    d = 0
    for ch in w:
        d += 1 if ch == "(" else -1
        if d < 0:
            return False
    return d == 0

L = generate(g2, "S", 6)
truth = {w for n in range(7) for w in map("".join, itertools.product("()", repeat=n)) if balanced(w)}
print(L == truth, len(L))
```

```text
True 9
```

The grammar generates exactly the balanced sequences of length up to 6: there are nine (by lengths 0, 2, 4, 6: 1 + 1 + 2 + 5).

## The parse tree

A **parse tree** shows how a string was derived: the root is `S`, internal nodes are nonterminals, leaves are terminals. For `aabb` the root `S` has children `a`, `S`, `b`; the middle `S` again `a`, `S`, `b`; the lowest `S` gives `ε`. The tree reflects the structure, while the order of substitutions (which nonterminal to expand first) does not matter: the leftmost and the rightmost derivation give the same tree.

Compilers build such a tree for a program: the nesting in it corresponds to the nesting of constructs.

## The pushdown automaton

A **pushdown automaton** (PDA) is a finite automaton plus a **stack** of unbounded depth. At each step it reads a symbol, looks at the top of the stack, and may push or pop a symbol. It recognizes exactly the context-free languages. For `aⁿbⁿ`: for each `a` push a mark, for each `b` pop one; at the end the stack must be empty.

```python
def pda_anbn(w):
    stack = []
    i = 0
    while i < len(w) and w[i] == "a":
        stack.append("A")
        i += 1
    while i < len(w) and w[i] == "b":
        if not stack:
            return False
        stack.pop()
        i += 1
    return i == len(w) and not stack

print([w for w in ("", "ab", "aabb", "aab", "abb", "ba") if pda_anbn(w)])
```

```text
['', 'ab', 'aabb']
```

The stack is the "counter" that a finite automaton lacked.

## Common beginner mistakes

- ❌ Treating a grammar as "a regular expression with recursion", with no distinction → ✅ grammars are strictly more powerful: `aⁿbⁿ` and parentheses cannot be expressed by regular expressions.
- ❌ Confusing nonterminals and terminals → ✅ capital letters on the left of rules are nonterminals; terminals appear in the strings of the language.
- ❌ Forgetting the rule for the empty string in `S → aSb` → ✅ without `ε` the language does not contain `ε`.
- ❌ Thinking the parse tree is the order of derivation → ✅ there are fewer trees than derivations.

## Related materials

- Next: [advanced theory](advanced.en.md). Back: [06 · Finite automata](../06-finite-automata/overview.en.md).
- [Algorithms: stacks and queues](../../../algorithms/modules/03-stacks-queues-hash-tables/overview.en.md); [compilers](../../../compilers/overview.en.md).

## Sources

- [Sipser, Introduction to the Theory of Computation, chapter 2](https://math.mit.edu/~sipser/book.html)
- [Wikipedia: Context-free grammar](https://en.wikipedia.org/wiki/Context-free_grammar), [Pushdown automaton](https://en.wikipedia.org/wiki/Pushdown_automaton), [Parse tree](https://en.wikipedia.org/wiki/Parse_tree)
