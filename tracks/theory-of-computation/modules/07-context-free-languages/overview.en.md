---
title: "Context-free languages"
lang: en
track: theory-of-computation
kind: module
doc: overview
slug: 07-context-free-languages
part: 2
levels: [1, 2, 3, 4]
tags: [context-free-grammar, pushdown-automaton, parse-tree, ambiguity, cyk-algorithm, chomsky-normal-form, chomsky-hierarchy, parsing]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Context-free languages

🌐 [Русский](overview.ru.md) · **English**

## In short

A finite automaton cannot count or match parentheses. Context-free grammars (CFG) remove this limitation: rules of the form "nonterminal → string of symbols" allow nesting. The same class of languages is recognized by automata with a stack. The syntax of programming languages, JSON, XML and compiler parsers stand on context-free grammars.

## Key ideas

- A grammar consists of nonterminals, terminals, rules and a start symbol; deriving a string is a sequence of substitutions.
- A parse tree shows the structure of a string; a grammar is ambiguous if some string has several trees.
- A pushdown automaton (PDA) is a finite automaton plus a stack; it recognizes exactly the context-free languages.
- Chomsky normal form turns any grammar into a binary one; the Cocke–Younger–Kasami (CYK) algorithm runs on it in `O(n³)`.
- Context-free languages are closed under union, concatenation and star, but **not** under intersection and complement.
- The pumping lemma for context-free languages shows that `aⁿbⁿcⁿ` is not context-free.
- Practical parsers (recursive descent, LL, LR) run in linear time on subclasses of context-free grammars.

## Minimal example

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

g1 = {"S": ["aSb", ""]}
print(sorted(generate(g1, "S", 6), key=lambda s: (len(s), s)))
```

```text
['', 'ab', 'aabb', 'aaabbb']
```

## When to use it and when not to

- ✅ Nested structures: expressions with parentheses, code blocks, markup, data formats.
- ✅ You need to prove that a string belongs to a language and get its structure (a tree).
- ❌ Flat formats are easier to describe with regular expressions ([module 06](../06-finite-automata/overview.en.md)).
- ❌ Dependencies that require comparing two distant pieces (`aⁿbⁿcⁿ`, declaring a variable before use) go beyond context-free languages; they are checked by a separate semantic analysis.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | grammars, derivation, the language of a grammar, parentheses, parse trees, the pushdown automaton |
| [2. Advanced](advanced.en.md) | ambiguity, counting trees, Chomsky normal form, the CYK algorithm, the pumping lemma for context-free languages |
| [3. Expert](expert.en.md) | the Chomsky hierarchy, closure, deterministic context-free languages, left recursion, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | [quiz](quiz.en.md) and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn theory-of-computation 07 level 5` |
| 6. Tests | not created yet — `/learn theory-of-computation 07 level 6` |

## Related materials

- Prerequisites: [06 · Finite automata and regular languages](../06-finite-automata/overview.en.md). Next: [08 · Turing machines](../08-turing-machines/overview.en.md).
- Applications: [compilers](../../../compilers/overview.en.md) (syntax analysis), [algorithms: stacks and queues](../../../algorithms/modules/03-stacks-queues-hash-tables/overview.en.md) (the stack), [algorithms: recursion](../../../algorithms/modules/04-recursion-and-binary-search/overview.en.md).
- Application: [the compiler pipeline and interpreters](../../../compilers/modules/01-pipeline-and-interpreters/overview.en.md) — grammars in parsing programs
- Application: [parsing in compilers](../../../compilers/modules/03-parsing/overview.en.md) — parsers driven by a grammar
