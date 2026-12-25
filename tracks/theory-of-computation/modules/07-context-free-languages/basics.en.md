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
updated: 2026-12-24
---

# Context-free languages: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [06 · Finite automata and regular languages](../06-finite-automata/overview.en.md) · **Time:** ~3 h

## What this module is about

In [module 06](../06-finite-automata/basics.en.md) an automaton read a string remembering only a finite number of states; it cannot check that brackets are balanced. Here a more powerful model with stack memory is introduced: it describes the nested constructs of programming languages. By the end of the module the reader can:

- write a language as a context-free grammar and derive a string in it;
- build a parse tree and explain the ambiguity of a grammar;
- write a recursive parser for expressions with precedence;
- explain why a pushdown automaton is more powerful than a finite one.

## The model: substitution rules and a stack

A **context-free grammar** (CFG) is a set of substitution rules of the form `A → string`: a **nonterminal** `A` (the name of a part of the language, for example “expression”) is replaced by a string of terminals (real symbols) and other nonterminals. “Context-free” means the replacement does not depend on the surroundings. The analogy is a document template with sections: “letter → greeting, body, signature”, and each section is expanded by its own rules. The strings obtainable from the **start symbol** by a chain of substitutions (a **derivation**) make up the **language of the grammar**; a derivation written as a tree is a **parse tree**. Such languages are recognised by a **pushdown automaton**: a finite automaton plus a stack of unbounded depth. The stack provides memory for nesting: an opening bracket is pushed, a closing one popped.

```mermaid
flowchart TB
  E["expr"] --> T1["term"]
  E --> P["+"]
  E --> T2["term"]
  T1 --> F1["factor: 1"]
  T2 --> F2["factor: 2"]
```

## Preparation

Python 3.12 or newer is needed; the example runs with `python app.py` and needs no libraries.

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

## A scenario: parsing arithmetic expressions by a grammar

A grammar of expressions with precedence is written with three nonterminals: `expr → term (+|- term)*`, `term → factor (*|/ factor)*`, `factor → number | ( expr )`. Each nonterminal corresponds to a recursive parsing method, and nested brackets are handled by recursion: the call stack plays the role of the automaton's stack. The parser builds a parse tree as nested tuples, which is then evaluated. An ambiguous grammar `E → E + E | E * E | n` with two trees for one string is shown separately.

`app.py`:

```python
import re

# Grammar with precedence (each level is a nonterminal):
#   expr   -> term   (("+" | "-") term)*
#   term   -> factor (("*" | "/") factor)*
#   factor -> NUMBER | "(" expr ")"
def tokenize(text):
    return re.findall(r"\d+|[-+*/()]", text)

class Parser:
    def __init__(self, tokens):
        self.tokens, self.pos = tokens, 0

    def peek(self):
        return self.tokens[self.pos] if self.pos < len(self.tokens) else None

    def take(self, expected=None):
        token = self.peek()
        if token is None or (expected and token != expected):
            raise SyntaxError(f"expected {expected or 'a token'} at position {self.pos}, got {token}")
        self.pos += 1
        return token

    def expr(self):
        node = self.term()
        while self.peek() in ("+", "-"):
            node = (self.take(), node, self.term())
        return node

    def term(self):
        node = self.factor()
        while self.peek() in ("*", "/"):
            node = (self.take(), node, self.factor())
        return node

    def factor(self):
        if self.peek() == "(":
            self.take("(")
            node = self.expr()
            self.take(")")
            return node
        return int(self.take())

def parse(text):
    parser = Parser(tokenize(text))
    tree = parser.expr()
    if parser.peek() is not None:
        raise SyntaxError(f"unexpected {parser.peek()}")
    return tree

def evaluate(tree):
    if isinstance(tree, int):
        return tree
    op, left, right = tree
    a, b = evaluate(left), evaluate(right)
    return {"+": a + b, "-": a - b, "*": a * b, "/": a / b}[op]

tree = parse("1 + 2 * (3 + 4)")
print(tree, "=", evaluate(tree))
print(parse("8 - 3 - 2"), "=", evaluate(parse("8 - 3 - 2")))     # left associative
for bad in ("1 + ", "(1 + 2", "1 2"):
    try:
        parse(bad)
    except SyntaxError as error:
        print(repr(bad), "->", error)

# An ambiguous grammar E -> E + E | E * E | n gives two trees for 1 + 2 * 3
def trees(tokens):
    if len(tokens) == 1:
        return [int(tokens[0])]
    result = []
    for i in range(1, len(tokens), 2):
        for left in trees(tokens[:i]):
            for right in trees(tokens[i + 1:]):
                result.append((tokens[i], left, right))
    return result

for t in trees(["1", "+", "2", "*", "3"]):
    print("ambiguous:", t, "=", evaluate(t))

# Nesting depth: a stack counts what a finite automaton cannot
def max_depth(text):
    depth = best = 0
    for ch in text:
        depth += (ch == "(") - (ch == ")")
        best = max(best, depth)
    return best

print("depth:", max_depth("((()))"), max_depth("()()()"))
```

```text
('+', 1, ('*', 2, ('+', 3, 4))) = 15
('-', ('-', 8, 3), 2) = 3
'1 + ' -> expected a token at position 2, got None
'(1 + 2' -> expected ) at position 4, got None
'1 2' -> unexpected 2
ambiguous: ('+', 1, ('*', 2, 3)) = 7
ambiguous: ('*', ('+', 1, 2), 3) = 9
depth: 3 1
```

### Walkthrough

- `1 + 2 * (3 + 4)` is parsed into the tree `('+', 1, ('*', 2, ('+', 3, 4)))` with the value 15. Multiplication ended up deeper than addition: precedence is encoded by the grammar itself — `term` is nested in `expr` and `factor` in `term`, so `*` binds tighter than `+`. Brackets return the parse to `expr`.
- `8 - 3 - 2` gives `('-', ('-', 8, 3), 2) = 3`: the `while` loop in `expr` builds the tree to the left, which expresses left associativity. The right branch would give `8 - (3 - 2) = 7`.
- Errors are reported with a position: `1 + ` stops where an operand is needed, `(1 + 2` where `)` was expected, and in `1 2` an extra token is left after the expression. The parser rejects strings outside the language and shows what exactly is violated.
- The grammar `E → E + E | E * E | n` is ambiguous: `1 + 2 * 3` has two trees with values 7 and 9. Ambiguity is dangerous for a programming language because the same expression gets different meanings; the fix is layers of nonterminals, as in the main grammar.
- `max_depth` counts bracket nesting with one number that can grow without bound (3 for `((()))`, 1 for `()()()`): such behaviour needs a stack or a counter, which a finite automaton does not have.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| nested structures (brackets, JSON, XML, HTML tags) | a CFG, recursive parsing | a regular expression |
| a programming language, configuration | a grammar and a parser | extracting parts with string operations |
| a calculator, queries with precedence | recursive descent by precedence levels | scanning for operators in a string |
| a flat format (a CSV line, an identifier) | a regular expression or an automaton | a full grammar: excessive |
| context dependence (types, declarations before use) | CFG parsing plus semantic analysis ([compilers](../../../compilers/modules/05-semantic-analysis-and-types/overview.en.md)) | trying to express everything in the grammar |

Comparison with analogues: Regular expressions from [module 06](../06-finite-automata/basics.en.md) suit lexemes (numbers, identifiers) and a grammar suits the structure of lexemes: in [compilers](../../../compilers/modules/03-parsing/overview.en.md) the lexer and the parser are split exactly this way. Recursive descent is written by hand; for complex languages parser generators (LR, ANTLR) or parser combinators are used. Parsing of JSON, YAML and queries in [SQL](../../../sql/overview.en.md) engines is also done by CFG parsing. Languages that need to compare two counters independently (for example `aⁿbⁿcⁿ`) are not context-free: they need a more powerful model — the [Turing machine](../08-turing-machines/overview.en.md).

## Try it yourself

1. Replace the `while` loop in `expr` with `if` and parse `1 + 2 + 3`. What happens?
2. Parse `2 * 3 + 4`. What tree results and what is the value?
3. Call `trees(["1", "-", "2", "-", "3"])` and evaluate both trees. Why is the ambiguity dangerous here?

<details>
<summary>Answers</summary>

1. A `SyntaxError: unexpected +` is raised: after the first `+` parsing stops and the second operation is left unprocessed. The loop is needed so that an expression can contain any number of operations of one level.
2. The result is `('+', ('*', 2, 3), 4)` with the value 10: `term` parses `2 * 3` entirely before `expr` sees the `+`. Precedence follows from the structure of the grammar.
3. The trees `('-', ('-', 1, 2), 3)` and `('-', 1, ('-', 2, 3))` give −4 and 2. For subtraction the order matters, so an ambiguous grammar does not define the meaning of the expression; for addition both trees would give the same result.

</details>

## Summary

- A CFG is defined by substitution rules: nonterminals are expanded into strings until only terminals remain.
- A parse tree shows the structure of a string; if a string has several trees, the grammar is ambiguous.
- Operator precedence and associativity are encoded by layers of nonterminals and a loop in the parser.
- A pushdown automaton is a finite automaton with a stack: it recognises exactly the CFLs, for example `aⁿbⁿ` and balanced brackets.
- Regular expressions suit lexemes, grammars suit nested structure.

**Next:** what remains beyond the stack and which model describes any computation is in [module 08](../08-turing-machines/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md). Back: [06 · Finite automata](../06-finite-automata/overview.en.md).
- [Algorithms: stacks and queues](../../../algorithms/modules/03-stacks-queues-hash-tables/overview.en.md); [compilers](../../../compilers/overview.en.md).

## Sources

- [Sipser, Introduction to the Theory of Computation, chapter 2](https://math.mit.edu/~sipser/book.html)
- [Wikipedia: Context-free grammar](https://en.wikipedia.org/wiki/Context-free_grammar), [Pushdown automaton](https://en.wikipedia.org/wiki/Pushdown_automaton), [Parse tree](https://en.wikipedia.org/wiki/Parse_tree)
