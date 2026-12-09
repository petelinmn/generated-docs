---
title: "Parsing: Expert Theory"
lang: en
track: compilers
kind: module
doc: expert
slug: 03-parsing
part: 3
tags: [parser, grammar, recursive-descent, pratt-parser, ast, ll1, error-recovery, ebnf, precedence]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# Parsing: Expert Theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basic](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Reference: families and properties

| Approach | Direction | What it needs from the grammar | Left recursion | Errors |
|---|---|---|---|---|
| Recursive descent | top-down | LL(1), or k tokens of lookahead, or backtracking | forbidden | precise, easy to tune |
| Pratt parser | top-down | expressions with a binding-power table | not needed (a loop) | good |
| LL(k), ANTLR (ALL(\*)) | top-down | any grammar except left recursion (ANTLR 4 removes the direct kind itself) | direct is allowed in ANTLR 4 | medium |
| LR(1), LALR(1), SLR | bottom-up | a deterministic context-free language | allowed and preferred | harder, generic messages without extra work |
| GLR, Earley | bottom-up / chart | any context-free grammar, including ambiguous ones | allowed | implementation-dependent |
| PEG, packrat | top-down with backtracking | ordered choice `/`, no ambiguity | forbidden (in basic PEG) | "furthest" failure |
| Parser combinators | top-down | functions composed from functions | forbidden | library-dependent |

## Reference: terminology

| Term | Meaning |
|---|---|
| Terminal / nonterminal | a token / a rule name |
| Derivation | a sequence of rule applications from the start symbol to a string of tokens |
| FIRST(A) | tokens A can start with |
| FOLLOW(A) | tokens that can come right after A |
| nullable | the rule can be empty |
| LL(k) | left-to-right scan, leftmost derivation, k tokens of lookahead |
| LR(k) | left-to-right scan, rightmost derivation in reverse, k tokens of lookahead |
| Shift–reduce | LR parser operations: take a token / replace the right side of a rule with a nonterminal |
| Conflict | two valid actions in a table cell (shift/reduce or reduce/reduce) |

## Internals

- **Recursive descent** uses the call stack as the parse stack. Deeply nested expressions overflow it; in Python this is a `RecursionError` at about 1000 frames, and production compilers limit the depth explicitly.
- **A Pratt parser** is recursive descent with the precedence levels folded into a table: while the next operator is "stronger" than the current threshold, it takes the left operand.
- **An LR parser** keeps a stack of automaton states and chooses shift or reduce from action tables; a generator (yacc, bison) builds the tables. The shift/reduce conflict in the "dangling else" is resolved by shifting by default, so `else` attaches to the nearest `if`.
- **Packrat** memoizes the result of "rule at position" and parses a PEG in linear time at the cost of memory.
- **Error recovery**: panic mode (skip to a synchronizing token), inserting or deleting a token, "error" rules (`error` in yacc), a partial tree with placeholder nodes. Editors need a tree even for invalid text.
- **Positions** are stored in tokens and copied into AST nodes; without them later stages cannot report errors.

## Gotchas

### Comparison chains: Python does not build a left tree

In C, `3 > 2 > 1` is `(3 > 2) > 1`, that is `true > 1`. In Python, comparisons form a chain:

```python
print("3 > 2 > 1 in Python:", 3 > 2 > 1)               # chained: (3 > 2) and (2 > 1)
print("(3 > 2) > 1, as in C:", (3 > 2) > 1)            # a left-associative binary tree: True > 1
```

```text
3 > 2 > 1 in Python: True
(3 > 2) > 1, as in C: False
```

So Python's AST for `a < b < c` is a single `Compare` node with lists of operators and operands, not nested binary nodes (see the [quiz](quiz.en.md)). A grammar with a single level `{ BINOP unary }`, as in the [basics](basics.en.md), gives C semantics, not Python's.

### Unary minus and exponentiation

In Python `-2 ** 2` is `-4`: exponentiation binds tighter than unary minus, and unary minus is allowed to the right of `**` (`2 ** -1`). The binding power of a prefix operator is set separately from infix operators (the `- 2 ^ 2` example in the [advanced theory](advanced.en.md)).

### Left recursion hidden behind nullable

A rule `A → B A x` where `B` can be empty is also left-recursive, although this is not visible directly. Computing nullable and FIRST reveals such cases.

### Backtracking and exponential time

Recursive descent with backtracking and no memoization can take exponential time on nested alternatives. Remedies: left factoring, lookahead, or packrat.

### Error position

An error is detected at the token the parser could not accept, not where the programmer made the mistake (for example, a missing `}` is detected at the end of the file). Build the message from the token position and what was expected, and show the opening bracket too.

> ⚠️ Check: the statements about ANTLR 4 (direct left recursion, the ALL(\*) algorithm), the default bison behavior on shift/reduce conflicts and packrat as a linear-time algorithm were checked against documentation and literature from memory, not by running: these tools are not available in the sandbox. The status stays `draft`.

## Trade-offs and alternatives

| Criterion | Hand-written recursive descent | Generator (ANTLR, bison) | PEG / combinators |
|---|---|---|---|
| Control over errors | maximal | limited | medium |
| Development speed | lower on big grammars | higher | high |
| Grammar as documentation | no | yes | yes |
| Incremental parsing for IDEs | implemented by hand | tool-dependent | depends |
| Examples | Roslyn, V8, Go | Hive, Cassandra (CQL), Java tooling | Python 3.9+ (PEG parser), pest |

## Interview questions

1. **How does a parser differ from a lexer?** <details><summary>Answer</summary>A lexer turns characters into tokens (a regular level), a parser turns tokens into a tree by a context-free grammar. A lexer cannot handle nesting, a parser can.</details>
2. **What is recursive descent?** <details><summary>Answer</summary>Each nonterminal has a function; an alternative is chosen by the nearest tokens; nesting comes from the calls.</details>
3. **Why is left recursion a problem?** <details><summary>Answer</summary>The function calls itself before consuming a token and recurses forever. Replace it with a loop: `expr → term { + term }`.</details>
4. **How do you get left and right associativity in Pratt?** <details><summary>Answer</summary>By the asymmetry of binding powers: right power greater than left gives left associativity, smaller gives right associativity (like `^`).</details>
5. **What are FIRST and FOLLOW?** <details><summary>Answer</summary>FIRST is what a rule can start with; FOLLOW is what can come after it. They are used to build LL(1) tables and detect conflicts.</details>
6. **What does LL(1) mean?** <details><summary>Answer</summary>Left-to-right scan, leftmost derivation, one token of lookahead: it unambiguously selects the alternative.</details>
7. **What is left factoring?** <details><summary>Answer</summary>Moving the common prefix of alternatives into a separate rule so that the choice is made after it.</details>
8. **What is the "dangling else" and how is it solved?** <details><summary>Answer</summary>An ambiguity: which `if` does the `else` belong to. Solved by the "nearest" convention or by mandatory braces.</details>
9. **How does a parse tree differ from an AST?** <details><summary>Answer</summary>A parse tree contains all tokens and intermediate rules, an AST only the essence of the program.</details>
10. **How does error recovery work?** <details><summary>Answer</summary>Panic mode: skip tokens to a synchronizing one (`;`, `}`, the start of a statement) and continue; progress must be guaranteed so the parser never loops.</details>
11. **When is LR better than LL?** <details><summary>Answer</summary>LR covers more grammars and allows left recursion; LL is easier to write by hand and gives readable errors.</details>
12. **How does Python parse `a < b < c`?** <details><summary>Answer</summary>As one `Compare` node with several operators; the value is `a < b and b < c`, with `b` evaluated once.</details>
13. **What is packrat?** <details><summary>Answer</summary>Parsing a PEG with memoization of "rule–position" results: linear time, more memory.</details>
14. **Why do many production compilers hand-write the parser?** <details><summary>Answer</summary>For error message quality, recovery, speed and incremental parsing in IDEs.</details>

## Cheat sheet

- Grammar → EBNF → one function per rule; repetitions are loops.
- Expressions: a binding-power table (Pratt); `^` has right power smaller than left.
- Left recursion: a loop; common prefix: factoring.
- Error = line, column, expected, found; recovery up to `;`, with guaranteed progress.
- The AST has no parentheses or separators; positions are kept.

## Related materials

- [Basics](basics.en.md), [advanced theory](advanced.en.md), [quiz](quiz.en.md)
- [Context-free languages](../../../theory-of-computation/modules/07-context-free-languages/expert.en.md)

## Sources

- [Python: Expressions — Comparisons](https://docs.python.org/3/reference/expressions.html#comparisons)
- [Python: the ast module](https://docs.python.org/3/library/ast.html)
- [PEP 617: New PEG parser for CPython](https://peps.python.org/pep-0617/)
- [ANTLR 4 documentation](https://github.com/antlr/antlr4/blob/master/doc/index.md)
- [Bison manual: Shift/Reduce Conflicts](https://www.gnu.org/software/bison/manual/html_node/Shift_002fReduce.html)
