---
title: "Parsing: Advanced Theory"
lang: en
track: compilers
kind: module
doc: advanced
slug: 03-parsing
part: 2
tags: [parser, grammar, recursive-descent, pratt-parser, ast, ll1, error-recovery, ebnf, precedence]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# Parsing: Advanced Theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basic](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Pratt parser

With many operators, one function per precedence level grows unwieldy. A **Pratt parser** (precedence climbing) reduces them to one function and a table: every operator has a left and a right **binding power**. An operator takes the left operand when its left power is not lower than the current threshold. The asymmetry of the powers sets associativity: a right power smaller than the left one makes the operator right-associative.

A parser over a list of tokens (strings):

```python
INFIX = {"+": (1, 2), "-": (1, 2), "*": (3, 4), "/": (3, 4), "^": (6, 5)}   # (left, right) binding powers
PREFIX = {"-": 5}                                                            # prefix minus binds tighter than * but looser than ^


def parse_expr(tokens, min_bp=0):
    """Pratt parser: tokens is a list of strings consumed from the front."""
    token = tokens.pop(0)
    if token == "(":
        left = parse_expr(tokens, 0)
        tokens.pop(0)                                # the closing parenthesis
    elif token in PREFIX:
        left = (token, parse_expr(tokens, PREFIX[token]))
    else:
        left = token                                 # a number or a name
    while tokens and tokens[0] in INFIX:
        left_bp, right_bp = INFIX[tokens[0]]
        if left_bp < min_bp:
            break                                    # the operator belongs to an outer expression
        op = tokens.pop(0)
        left = (op, left, parse_expr(tokens, right_bp))
    return left


def show(tree):
    return tree if isinstance(tree, str) else f"({' '.join(show(part) for part in tree)})"
```

A run:

```python
for source in ["1 + 2 * 3", "1 - 2 - 3", "2 ^ 3 ^ 2", "- 2 ^ 2", "( 1 + 2 ) * 3"]:
    print(f"{source:16} {show(parse_expr(source.split()))}")
```

```text
1 + 2 * 3        (+ 1 (* 2 3))
1 - 2 - 3        (- (- 1 2) 3)
2 ^ 3 ^ 2        (^ 2 (^ 3 2))
- 2 ^ 2          (- (^ 2 2))
( 1 + 2 ) * 3    (* (+ 1 2) 3)
```

`2 ^ 3 ^ 2` is parsed as `2 ^ (3 ^ 2)`: `^` has powers `(6, 5)`, the right one is smaller, so the right operand takes `^` again. Subtraction, by contrast, is left-associative. Unary minus has power 5: it binds weaker than `^`, so `- 2 ^ 2` is `-(2 ^ 2)`, as in Python. A new operator is one more table row, not a new function.

## Left recursion

The rule `expr → expr + term | term` is a valid grammar, but written literally the function `expr` first calls itself without consuming a token, and the recursion never ends:

```python
def expr_naive(tokens, pos):
    """expr -> expr '+' term | term, written literally: the first thing it does is call itself."""
    left, pos = expr_naive(tokens, pos)
    return left, pos


try:
    expr_naive(["1", "+", "2"], 0)
except RecursionError:
    print("RecursionError: a left-recursive rule never consumes a token before it recurses")


def expr_loop(tokens):
    """The fix: expr -> term { '+' term }, the recursion becomes a loop (and the tree stays left-leaning)."""
    tree, pos = tokens[0], 1
    while pos < len(tokens) and tokens[pos] == "+":
        tree, pos = ("+", tree, tokens[pos + 1]), pos + 2
    return tree


print(expr_loop(["1", "+", "2", "+", "3"]))
```

```text
RecursionError: a left-recursive rule never consumes a token before it recurses
('+', ('+', '1', '2'), '3')
```

The standard fix is to replace recursion with a loop: `expr → term { + term }`. The tree is still left-associative. This is exactly how the loops in the [basics](basics.en.md) work.

## FIRST sets and LL(1)

Recursive descent must choose an alternative by the nearest token. For this we compute **FIRST** — the set of tokens a rule can start with — and the **nullable** flag (the rule can be empty). The computation is an iteration to a fixed point:

```python
def first_sets(grammar):
    """FIRST sets and nullable rules by fixed-point iteration. Terminals are names that are not rules."""
    first = {rule: set() for rule in grammar}
    nullable = set()
    changed = True
    while changed:
        changed = False
        for rule, alternatives in grammar.items():
            for alternative in alternatives:
                add, all_nullable = set(), True
                for symbol in alternative:
                    if symbol in grammar:
                        add |= first[symbol]
                        if symbol not in nullable:
                            all_nullable = False
                            break
                    else:
                        add.add(symbol)
                        all_nullable = False
                        break
                if all_nullable and rule not in nullable:
                    nullable.add(rule)
                    changed = True
                if not add <= first[rule]:
                    first[rule] |= add
                    changed = True
    return first, nullable
```

On the expression grammar:

```python
GRAMMAR = {
    "expr": [["term", "expr_tail"]],
    "expr_tail": [["+", "term", "expr_tail"], []],     # [] is the empty alternative
    "term": [["NUM"], ["(", "expr", ")"]],
}
first, nullable = first_sets(GRAMMAR)
for rule in GRAMMAR:
    print(rule, sorted(first[rule]), "nullable" if rule in nullable else "")
```

```text
expr ['(', 'NUM'] 
expr_tail ['+'] nullable
term ['(', 'NUM'] 
```

`expr` and `term` start with a number or a parenthesis, and `expr_tail` either starts with `+` or is empty. If the FIRST sets of the alternatives of a rule do not overlap, the choice by one token is unambiguous: the grammar is suitable for **LL(1)** (left-to-right scan, leftmost derivation, one token of lookahead). An overlap is a conflict:

```python
GRAMMAR = {
    "stmt": [["ID", "=", "expr"], ["ID", "(", "args", ")"]],     # both alternatives start with ID
    "expr": [["NUM"]],
    "args": [["NUM"]],
}
first, _ = first_sets(GRAMMAR)
firsts = [first[alt[0]] if alt[0] in GRAMMAR else {alt[0]} for alt in GRAMMAR["stmt"]]
print("alternatives of stmt start with:", firsts)
print("one-token lookahead can choose:", not (firsts[0] & firsts[1]))
```

```text
alternatives of stmt start with: [{'ID'}, {'ID'}]
one-token lookahead can choose: False
```

Both alternatives of `stmt` start with `ID`, so one token is not enough. The fix is **left factoring** (pull out the common prefix: `stmt → ID ( "=" expr | "(" args ")" )`) or looking two tokens ahead, as `statement` does in the [basics](basics.en.md) for assignment.

## Ambiguity

A grammar is **ambiguous** if one text has more than one tree. The classic is the "dangling else": in `if a if b x else y`, which `if` does the `else` belong to? The parser chooses by the "nearest" rule:

```python
def statement(tokens):
    """S -> 'if' COND S [ 'else' S ] | NAME. Without braces the grammar is ambiguous."""
    token = tokens.pop(0)
    if token != "if":
        return token
    condition, then = tokens.pop(0), statement(tokens)
    otherwise = None
    if tokens and tokens[0] == "else":               # greedy: the else goes to the nearest unmatched if
        tokens.pop(0)
        otherwise = statement(tokens)
    return ("if", condition, then, otherwise)


print(statement("if a if b x else y".split()))
```

```text
('if', 'a', ('if', 'b', 'x', 'y'), None)
```

Here `else` is attached to the inner `if b`. In languages with mandatory braces (like the mini-language) there is no problem at all. Operator precedence is also a way to remove ambiguity: `1 + 2 * 3` has two trees until precedence is defined.

## Parse tree and AST

A **parse tree** repeats the application of grammar rules with all parentheses and service tokens, while an **AST** keeps only the essence. Recursive descent usually builds the AST directly: parentheses are already accounted for by the call structure, and semicolons are consumed and dropped. Extra nodes in the tree complicate every later stage.

## Parser families

| Family | How it works | Notes |
|---|---|---|
| Recursive descent (LL) | top-down, a function per rule | simple, clear errors, no left recursion |
| Pratt parser | top-down, a table of binding powers | convenient for expressions |
| LR, LALR (yacc, bison) | bottom-up with tables | stronger than LL, left recursion allowed, errors are harder |
| PEG and packrat | ordered choice with memoization | no ambiguity, but the order of alternatives matters |

More in the [expert theory](expert.en.md).

## Best practices

- Write the grammar (EBNF) first, then the code: the functions mirror the rules.
- Parse expressions with a precedence table (Pratt), statements with recursive descent.
- Every branch must advance the position or end with an error.
- Error messages: position, expected, found; do not inflate one error into a cascade.
- Test a table "input text → expected S-expression" and the errors separately.

## Common mistakes

- ❌ Left recursion in recursive descent → ✅ a loop.
- ❌ Conflicting alternatives without a common prefix → ✅ left factoring or two tokens of lookahead.
- ❌ Precedence "baked into" evaluation → ✅ precedence in a table or in the grammar structure.
- ❌ A right-associative operator (`^`) parsed as left-associative → ✅ right power smaller than left.

## Comparison with other technologies

- **Parser generators** (ANTLR, yacc/bison, tree-sitter) build a parser from a grammar; hand-written parsing is easier to debug and gives better diagnostics.
- In [C#](../../../csharp/overview.en.md) the Roslyn parser is hand-written (recursive descent) for error quality and incremental parsing.

## Related materials

- [Basics](basics.en.md), [expert theory](expert.en.md)
- [Context-free languages](../../../theory-of-computation/modules/07-context-free-languages/overview.en.md), [lexing](../02-lexing/advanced.en.md)

## Sources

- [Crafting Interpreters: Parsing Expressions](https://craftinginterpreters.com/parsing-expressions.html)
- [Pratt, Top Down Operator Precedence (1973)](https://tdop.github.io/)
- [matklad: Simple but Powerful Pratt Parsing](https://matklad.github.io/2020/04/13/simple-but-powerful-pratt-parsing.html)
- [Python: Full Grammar specification](https://docs.python.org/3/reference/grammar.html)
