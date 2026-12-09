---
title: "Parsing: Quiz"
lang: en
track: compilers
kind: module
doc: quiz
slug: 03-parsing
part: 4
tags: [parser, grammar, recursive-descent, pratt-parser, ast, ll1, error-recovery, ebnf, precedence]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# Parsing: Quiz

🌐 [Русский](quiz.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basic](basics.en.md) · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · **4. Quiz** · [exercises](exercises.en.md)

The code questions need the Pratt parser from the [advanced theory](advanced.en.md):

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

## Questions

### 1. 🟢 What does a parser do?

- A. Turns characters into tokens
- B. Turns tokens into a tree according to a grammar
- C. Executes the program
- D. Generates machine code

<details>
<summary>Answer</summary>

**B.** A lexer turns characters into tokens (A), an interpreter executes (C), a code generator produces code (D). See the [basics](basics.en.md).

</details>

### 2. 🟢 How does recursive descent connect a grammar to code?

- A. One rule, one function
- B. One source line, one function
- C. One token, one class
- D. All rules in a single loop

<details>
<summary>Answer</summary>

**A.** Each nonterminal has a function, and nesting of constructs gives nesting of calls. The other options do not reflect the grammar structure.

</details>

### 3. 🟢 What does `10 - 4 - 3` give with left associativity?

- A. `(10 - 4) - 3 = 3`
- B. `10 - (4 - 3) = 9`
- C. A parse error
- D. `10`

<details>
<summary>Answer</summary>

**A.** Left associativity groups from the left. Option B is right associativity, like `^`.

</details>

### 4. 🟢 What will the expression parser show? Think, then check

```python
for source in ["2 * 3 + 4 * 5", "2 * ( 3 + 4 ) * 5", "2 ^ 2 ^ 3", "- 3 ^ 2"]:
    print(f"{source:18} {show(parse_expr(source.split()))}")
```

<details>
<summary>Answer</summary>

```text
2 * 3 + 4 * 5      (+ (* 2 3) (* 4 5))
2 * ( 3 + 4 ) * 5  (* (* 2 (+ 3 4)) 5)
2 ^ 2 ^ 3          (^ 2 (^ 2 3))
- 3 ^ 2            (- (^ 3 2))
```

Multiplication binds tighter than addition; parentheses change the grouping; `^` is right-associative; unary minus is weaker than `^`, so `- 3 ^ 2` is `-(3 ^ 2)`. See the [advanced theory](advanced.en.md).

</details>

### 5. 🟡 Why can `expr → expr + term` not be written literally in recursive descent?

- A. Because of the precedence of `+`
- B. The function calls itself before consuming a token — infinite recursion
- C. Because of ambiguity
- D. Python forbids recursion

<details>
<summary>Answer</summary>

**B.** This is left recursion; it is replaced by the loop `expr → term { + term }`. Precedence (A) and ambiguity (C) are irrelevant here.

</details>

### 6. 🟡 Which asymmetry of binding powers gives right associativity?

- A. Left power greater than right
- B. Left power smaller than right
- C. Right power smaller than left
- D. Equal powers

<details>
<summary>Answer</summary>

**C.** `^` has powers `(6, 5)`: the right operand takes `^` again. Option B gives left associativity (like `+` with `(1, 2)`).

</details>

### 7. 🟡 What is FIRST?

- A. The first token of a file
- B. The set of tokens a rule can start with
- C. The tokens after a rule
- D. The first rule of the grammar

<details>
<summary>Answer</summary>

**B.** The tokens after a rule are FOLLOW (C). If the FIRST sets of alternatives do not overlap, the choice by one token is unambiguous (LL(1)).

</details>

### 8. 🟡 Two alternatives start with `IDENT`. What to do?

- A. Pick the first one
- B. Left factoring, or look two tokens ahead
- C. Give up identifiers
- D. Switch to another language

<details>
<summary>Answer</summary>

**B.** Pull out the common prefix or use two tokens of lookahead, like assignment in the [basics](basics.en.md). The rest either breaks the grammar or does not solve the problem.

</details>

### 9. 🔴 How does Python represent `a < b < c`? What does the code print?

```python
import ast

print(ast.dump(ast.parse("a < b < c", mode="eval").body))
```

- A. Nested `BinOp` nodes
- B. One `Compare` node with two operators and two comparators
- C. Three `Name` nodes in a row
- D. A parse error

<details>
<summary>Answer</summary>

**B.**

```text
Compare(left=Name(id='a', ctx=Load()), ops=[Lt(), Lt()], comparators=[Name(id='b', ctx=Load()), Name(id='c', ctx=Load())])
```

The value is `a < b and b < c`, with `b` evaluated once. Nested binary nodes would give C semantics. See the [expert theory](expert.en.md).

</details>

### 10. 🔴 What protects panic-mode recovery from looping?

- A. A limit on the number of errors
- B. A check that the position advanced after trying to parse a statement
- C. Recursion
- D. A separate thread

<details>
<summary>Answer</summary>

**B.** Without progress the parser meets the same token again and reports the same error again. An error limit (A) only interrupts the loop without removing its cause.

</details>

### 11. 🔴 How do most languages resolve the "dangling else"?

- A. `else` belongs to the nearest `if`
- B. `else` belongs to the outermost `if`
- C. It is a syntax error
- D. The parser chooses randomly

<details>
<summary>Answer</summary>

**A.** It is a convention that is natural in recursive descent: the inner `if` takes the `else` first. Languages with mandatory braces have no problem.

</details>

## Related materials

- [Basics](basics.en.md), [advanced theory](advanced.en.md), [expert theory](expert.en.md), [exercises](exercises.en.md)
