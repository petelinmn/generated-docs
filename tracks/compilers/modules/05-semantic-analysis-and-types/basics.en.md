---
title: "Semantic Analysis and Types: Basics"
lang: en
track: compilers
kind: module
doc: basics
slug: 05-semantic-analysis-and-types
part: 2
tags: [semantic-analysis, symbol-table, type-checking, type-inference, unification, constant-folding, scope, static-typing]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-24
---

# Semantic Analysis and Types: Basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basic** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [parsing](../03-parsing/basics.en.md), [interpreter](../04-tree-walking-interpreter/basics.en.md) · **Time:** ~2 h

## What this module is about

[Module 04](../04-tree-walking-interpreter/basics.en.md) executed the tree and noticed errors only during execution. Here a pass between parsing and execution is added that finds errors in advance. The prerequisites are the program tree and the interpreter. By the end of the module the reader can:

- explain what semantic analysis checks and how it differs from parsing;
- build a symbol table with scopes;
- write a type check of expressions over the tree;
- report several errors at once with a position.

## The model: checking the blueprint before construction

**Semantic analysis** checks what a grammar cannot express: whether a name is declared, whether operand types fit, whether a function has the right number of arguments. The analogy is checking a blueprint before construction: spelling and structure (the parser) are fine, but meaning (a wall does not stand on air) needs a separate check. The main structure is the **symbol table**: for each **scope** it stores the declared names and their properties (type, whether it is a parameter). **Types** are classes of values (“integer”, “string”), and **type checking** computes the type of each expression bottom up over the tree: the type of an operation is obtained from the types of its operands. An error found here never reaches execution. **Static** checking is done before running, **dynamic** during it; languages combine both.

```mermaid
flowchart LR
  T["AST"] --> S["symbol table<br/>scopes"]
  S --> C["type check<br/>bottom up"]
  C -->|errors| E["messages with a position"]
  C -->|correct| G["next: code generation"]
```

## Setup

The checker works on the tree from the [parser](../03-parsing/basics.en.md). The lexer and the parser are taken from there unchanged:

<details>
<summary>Lexer (module 02)</summary>

```python
import re
from typing import NamedTuple

class Token(NamedTuple):
    kind: str
    text: str
    line: int
    col: int

class LexError(Exception):
    pass

KEYWORDS = {"let", "if", "else", "while", "print"}
TOKEN_SPEC = [                                   # the ORDER matters: the first alternative that matches wins
    ("NUMBER", r"\d+(?:\.\d+)?"),
    ("STRING", r'"(?:[^"\\\n]|\\.)*"'),
    ("BADSTRING", r'"[^"\n]*'),                  # an opening quote without a closing one
    ("IDENT", r"[A-Za-z_]\w*"),
    ("OP", r"==|!=|<=|>=|[-+*/%<>=!(){},;]"),    # two-character operators before one-character ones
    ("COMMENT", r"#[^\n]*"),
    ("NEWLINE", r"\n"),
    ("SKIP", r"[ \t\r]+"),
    ("MISMATCH", r"."),
]
MASTER = re.compile("|".join(f"(?P<{name}>{pattern})" for name, pattern in TOKEN_SPEC))

def tokenize(source):
    """Generate tokens lazily, tracking line and column (both start at 1)."""
    line, line_start = 1, 0
    for match in MASTER.finditer(source):
        kind, text = match.lastgroup, match.group()
        col = match.start() - line_start + 1
        if kind == "NEWLINE":
            line, line_start = line + 1, match.end()
            continue
        if kind in ("SKIP", "COMMENT"):
            continue                              # whitespace and comments never reach the parser
        if kind == "BADSTRING":
            raise LexError(f"{line}:{col}: unterminated string")
        if kind == "MISMATCH":
            raise LexError(f"{line}:{col}: unexpected character {text!r}")
        if kind == "IDENT" and text in KEYWORDS:
            kind = "KEYWORD"
        yield Token(kind, text, line, col)
    yield Token("EOF", "", line, len(source) - line_start + 1)
```

</details>

<details>
<summary>Parser (module 03)</summary>

```python
from dataclasses import dataclass

@dataclass(frozen=True)
class Num:
    value: object

@dataclass(frozen=True)
class Str:
    value: str

@dataclass(frozen=True)
class Var:
    name: str

@dataclass(frozen=True)
class Unary:
    op: str
    operand: object

@dataclass(frozen=True)
class Binary:
    op: str
    left: object
    right: object

@dataclass(frozen=True)
class Call:
    func: str
    args: tuple

@dataclass(frozen=True)
class Let:
    name: str
    value: object

@dataclass(frozen=True)
class Assign:
    name: str
    value: object

@dataclass(frozen=True)
class Print:
    value: object

@dataclass(frozen=True)
class If:
    cond: object
    then: tuple
    otherwise: tuple

@dataclass(frozen=True)
class While:
    cond: object
    body: tuple

class ParseError(Exception):
    pass

PRECEDENCE = {"==": 1, "!=": 1, "<": 1, ">": 1, "<=": 1, ">=": 1, "+": 2, "-": 2, "*": 3, "/": 3, "%": 3}
STATEMENT_START = {"let", "print", "if", "while"}

class Parser:
    """Recursive descent for statements, precedence climbing for expressions."""

    def __init__(self, source):
        self.tokens = list(tokenize(source))
        self.pos = 0

    @property
    def tok(self):
        return self.tokens[self.pos]

    def advance(self):
        token = self.tok
        if token.kind != "EOF":
            self.pos += 1
        return token

    def check(self, text):
        return self.tok.kind in ("OP", "KEYWORD") and self.tok.text == text

    def match(self, text):
        if self.check(text):
            return self.advance()
        return None

    def error(self, message):
        token = self.tok
        found = "end of input" if token.kind == "EOF" else repr(token.text)
        raise ParseError(f"{token.line}:{token.col}: {message} but found {found}")

    def expect(self, text):
        if not self.check(text):
            self.error(f"expected {text!r}")
        return self.advance()

    # ----- expressions -----
    def expression(self, min_prec=1):
        left = self.unary()
        while self.tok.kind == "OP" and PRECEDENCE.get(self.tok.text, 0) >= min_prec:
            op = self.advance().text
            right = self.expression(PRECEDENCE[op] + 1)      # +1 makes the operator left-associative
            left = Binary(op, left, right)
        return left

    def unary(self):
        if self.check("-") or self.check("!"):
            op = self.advance().text
            return Unary(op, self.unary())
        return self.primary()

    def primary(self):
        token = self.tok
        if token.kind == "NUMBER":
            self.advance()
            return Num(float(token.text) if "." in token.text else int(token.text))
        if token.kind == "STRING":
            self.advance()
            return Str(token.text[1:-1])
        if token.kind == "IDENT":
            self.advance()
            if self.match("("):
                args = []
                if not self.check(")"):
                    args.append(self.expression())
                    while self.match(","):
                        args.append(self.expression())
                self.expect(")")
                return Call(token.text, tuple(args))
            return Var(token.text)
        if self.match("("):
            inner = self.expression()
            self.expect(")")
            return inner
        self.error("expected an expression")

    # ----- statements -----
    def statement(self):
        if self.match("let"):
            name = self.name()
            self.expect("=")
            value = self.expression()
            self.expect(";")
            return Let(name, value)
        if self.match("print"):
            value = self.expression()
            self.expect(";")
            return Print(value)
        if self.match("if"):
            cond, then = self.expression(), self.block()
            return If(cond, then, self.block() if self.match("else") else ())
        if self.match("while"):
            cond = self.expression()
            return While(cond, self.block())
        if self.tok.kind == "IDENT" and self.tokens[self.pos + 1].text == "=":
            name = self.advance().text
            self.advance()
            value = self.expression()
            self.expect(";")
            return Assign(name, value)
        self.error("expected a statement")

    def name(self):
        if self.tok.kind != "IDENT":
            self.error("expected a name")
        return self.advance().text

    def block(self):
        self.expect("{")
        statements = []
        while not self.check("}") and self.tok.kind != "EOF":
            statements.append(self.statement())
        self.expect("}")
        return tuple(statements)

    def program(self, recover=False):
        statements, errors = [], []
        while self.tok.kind != "EOF":
            start = self.pos
            try:
                statements.append(self.statement())
            except ParseError as error:
                if not recover:
                    raise
                errors.append(str(error))
                self.synchronize(start)
        return (tuple(statements), errors) if recover else tuple(statements)

    def synchronize(self, start):
        """Panic mode: skip tokens until a statement boundary so that parsing can go on."""
        while self.tok.kind != "EOF":
            if self.check(";"):
                self.advance()
                return
            if self.tok.text in STATEMENT_START and self.pos > start:
                return
            self.advance()

def parse_expression(source):
    parser = Parser(source)
    expression = parser.expression()
    if parser.tok.kind != "EOF":
        parser.error("expected the end of the expression")
    return expression

def parse_program(source, recover=False):
    return Parser(source).program(recover)

def sexp(node):
    """A compact S-expression view of an AST, for printing."""
    if isinstance(node, tuple):
        return " ".join(sexp(n) for n in node)
    if isinstance(node, (Num, Str)):
        return repr(node.value)
    if isinstance(node, Var):
        return node.name
    if isinstance(node, Unary):
        return f"({node.op} {sexp(node.operand)})"
    if isinstance(node, Binary):
        return f"({node.op} {sexp(node.left)} {sexp(node.right)})"
    if isinstance(node, Call):
        return "(" + " ".join(["call", node.func] + [sexp(a) for a in node.args]) + ")"
    if isinstance(node, Let):
        return f"(let {node.name} {sexp(node.value)})"
    if isinstance(node, Assign):
        return f"(set {node.name} {sexp(node.value)})"
    if isinstance(node, Print):
        return f"(print {sexp(node.value)})"
    if isinstance(node, If):
        def group(tag, statements):
            return f"({tag} {sexp(statements)})" if statements else f"({tag})"
        return f"(if {sexp(node.cond)} {group('then', node.then)} {group('else', node.otherwise)})"
    if isinstance(node, While):
        return f"(while {sexp(node.cond)} {sexp(node.body)})"
    raise TypeError(node)
```

</details>

## What semantic analysis checks

The parser guarantees the shape of a program but not its meaning. After parsing, semantic analysis answers the remaining questions:

- is a name declared before use, and in which scope;
- is a name declared twice in one scope;
- do operand types fit the operator and argument types fit the function;
- are an assignment and a condition correct.

The result is a program known to be free of errors of this kind, plus annotations: the type of every expression, a link from a name to its declaration.

## The symbol table

A **symbol table** stores what is known about names. For nested scopes it is a stack of dictionaries: entering a block pushes a dictionary, leaving it pops it; lookup goes from the innermost scope outwards. This is the same idea as the environments in the [interpreter](../04-tree-walking-interpreter/basics.en.md), but during analysis the table stores **types**, not values.

## Type checking

The mini-language types are `int`, `float`, `str`, `bool`. For every expression the checker computes a type by the rules:

| Construct | Rule |
|---|---|
| literal | `int`, `float` or `str` by its form |
| `a + b` | both `int` → `int`; any `float` → `float`; both `str` → `str` |
| `a / b` | numbers → always `float` |
| `<`, `>`, `<=`, `>=` | numbers → `bool` |
| `==`, `!=` | operands of the same type (numbers are comparable with each other) → `bool` |
| `!x` | `x` is `bool` → `bool` |
| `let x = e` | the type of `x` is the type of `e` |
| `x = e` | the type of `e` equals the type of `x` (`int` → `float` is allowed) |
| `if`, `while` | the condition is `bool` |

## The whole checker

```python
NUMERIC = ("int", "float")

class Checker:
    """Semantic pass: resolves names through scopes and infers a static type for every expression."""

    def __init__(self):
        self.errors = []
        self.scopes = [{}]                                  # innermost scope last

    def error(self, message):
        self.errors.append(message)
        return "error"                                      # a poison type: stops cascades of follow-up errors

    def lookup(self, name):
        for scope in reversed(self.scopes):
            if name in scope:
                return scope[name]
        return None

    # ----- statements -----
    def statement(self, node):
        kind = type(node).__name__
        if kind == "Let":
            value_type = self.expression(node.value)
            if node.name in self.scopes[-1]:
                self.error(f"'{node.name}' is already declared in this scope")
            self.scopes[-1][node.name] = value_type
        elif kind == "Assign":
            declared = self.lookup(node.name)
            value_type = self.expression(node.value)
            if declared is None:
                self.error(f"assignment to undeclared variable '{node.name}'")
            elif "error" not in (declared, value_type) and not self.assignable(declared, value_type):
                self.error(f"cannot assign {value_type} to '{node.name}' of type {declared}")
        elif kind == "Print":
            self.expression(node.value)
        elif kind == "If":
            self.condition(node.cond)
            self.block(node.then)
            self.block(node.otherwise)
        elif kind == "While":
            self.condition(node.cond)
            self.block(node.body)

    def assignable(self, declared, actual):
        return declared == actual or (declared, actual) == ("float", "int")      # int widens to float

    def condition(self, node):
        found = self.expression(node)
        if found not in ("bool", "error"):
            self.error(f"condition must be bool, got {found}")

    def block(self, statements):
        self.scopes.append({})
        for statement in statements:
            self.statement(statement)
        self.scopes.pop()

    # ----- expressions -----
    def expression(self, node):
        kind = type(node).__name__
        if kind == "Num":
            return "int" if isinstance(node.value, int) else "float"
        if kind == "Str":
            return "str"
        if kind == "Var":
            found = self.lookup(node.name)
            return found if found is not None else self.error(f"undeclared variable '{node.name}'")
        if kind == "Unary":
            operand = self.expression(node.operand)
            if operand == "error":
                return "error"
            if node.op == "!":
                return "bool" if operand == "bool" else self.error(f"'!' needs bool, got {operand}")
            return operand if operand in NUMERIC else self.error(f"unary '-' needs a number, got {operand}")
        if kind == "Binary":
            return self.binary(node.op, self.expression(node.left), self.expression(node.right))
        if kind == "Call":
            return self.call(node)

    def binary(self, op, left, right):
        if "error" in (left, right):
            return "error"
        if op in ("==", "!="):
            same = left == right or (left in NUMERIC and right in NUMERIC)
            return "bool" if same else self.error(f"cannot compare {left} with {right}")
        if op == "+" and left == right == "str":
            return "str"
        if left in NUMERIC and right in NUMERIC:
            if op in ("<", ">", "<=", ">="):
                return "bool"
            if op == "/":
                return "float"                              # division always yields float in this static language
            return "float" if "float" in (left, right) else "int"
        return self.error(f"operator '{op}' cannot be applied to {left} and {right}")

    def call(self, node):
        types = [self.expression(arg) for arg in node.args]
        signatures = {"abs": 1, "max": 2, "min": 2, "len": 1}
        if node.func not in signatures:
            return self.error(f"unknown function '{node.func}'")
        if len(types) != signatures[node.func]:
            return self.error(f"{node.func}() takes {signatures[node.func]} argument(s), got {len(types)}")
        if "error" in types:
            return "error"
        if node.func == "len":
            return "int" if types[0] == "str" else self.error(f"len() needs str, got {types[0]}")
        if not all(t in NUMERIC for t in types):
            return self.error(f"{node.func}() needs numbers, got {', '.join(types)}")
        return "float" if "float" in types else "int"

def check(source):
    checker = Checker()
    for statement in parse_program(source):
        checker.statement(statement)
    return checker.errors, checker.scopes[0]
```

What matters here:

- `scopes` is a stack of dictionaries; `block` pushes and pops a scope, `lookup` searches from the inside out.
- Errors are collected into the list `errors` instead of aborting the analysis: the user sees all problems at once.
- The poison type `"error"` suppresses the avalanche: if an operand is already erroneous, no new message is produced.
- `assignable` allows widening `int` → `float` and forbids the reverse.
- Unlike the [interpreter](../04-tree-walking-interpreter/basics.en.md), `if 1 { }` is an error here: a condition must be `bool`.

## A correct program

```python
program = """
let count = 3;
let ratio = count / 2;
let name = "id-" + "7";
let big = max(count, 10) > 5;
let size = len(name);
let total = 1.5;
total = total + count;
"""
errors, symbols = check(program)
print(errors)
print(symbols)
```

```text
[]
{'count': 'int', 'ratio': 'float', 'name': 'str', 'big': 'bool', 'size': 'int', 'total': 'float'}
```

The type of `ratio` is `float` although both operands are `int`: division in this language always yields `float`. The top-level symbol table contains all declared variables.

## Errors

```python
programs = [
    "print y;",
    "let a = 1; let a = 2;",
    'let s = "x"; s = 5;',
    'print 1 + "x";',
    "if 1 { print 2; }",
    "let n = 1; n = 2.5;",
    "print len(5);",
    'let bad = 1 + "x"; print bad * 2;',
]
for source in programs:
    errors, _ = check(source)
    print(f"{source:38} -> {errors}")
```

```text
print y;                               -> ["undeclared variable 'y'"]
let a = 1; let a = 2;                  -> ["'a' is already declared in this scope"]
let s = "x"; s = 5;                    -> ["cannot assign int to 's' of type str"]
print 1 + "x";                         -> ["operator '+' cannot be applied to int and str"]
if 1 { print 2; }                      -> ['condition must be bool, got int']
let n = 1; n = 2.5;                    -> ["cannot assign float to 'n' of type int"]
print len(5);                          -> ['len() needs str, got int']
let bad = 1 + "x"; print bad * 2;      -> ["operator '+' cannot be applied to int and str"]
```

Every error was found without running the code. The last example shows the poison type at work: the erroneous `bad` did not cause a second complaint about `bad * 2`. The messages have no positions because the nodes of the [parser](../03-parsing/basics.en.md) do not store them (more in the [expert theory](expert.en.md)).

## Scopes during analysis

```python
program = """
let x = 1;
if x == 1 {
    let x = "inner";
    print len(x);
}
print x + 1;
while x < 3 { let y = x; x = x + y; }
print y;
"""
errors, symbols = check(program)
print(errors)
print(symbols)
```

```text
["undeclared variable 'y'"]
{'x': 'int'}
```

Inside the `if` block a second `x` of type `str` is declared; it shadows the outer `int` only in that block, and after the block `x + 1` is valid again. The variable `y` is created inside the loop body and is not available after it, so `print y` is an error.

## Common beginner mistakes

- ❌ Stopping at the first error → ✅ collect them all and continue.
- ❌ One error causing a dozen dependent ones → ✅ a poison type.
- ❌ One table for the whole program → ✅ a stack of scopes.
- ❌ Silently converting types → ✅ explicit rules of allowed conversions.
- ❌ Mixing checking and execution → ✅ a separate pass before running.

## A scenario: the symbol table and type checking before running

Two experiments. The `symtable` module shows the symbol table that CPython builds before code generation: for each scope it shows which names are local, parameters, global and free (captured from an outer function). Then a small type checker computes the type of an expression from the tree and finds errors without running the program: an unknown name and adding a string to a number. The script is self-contained.

`app.py`:

```python
import ast
import symtable

# 1. The compiler's symbol table: which names are local, global, free (captured)
SOURCE = '''\
rate = 0.2

def make_price(base):
    discount = 10
    def final(qty):
        return (base - discount) * qty * (1 + rate)
    return final
'''
table = symtable.symtable(SOURCE, "<demo>", "exec")

def show(scope, indent=0):
    pad = " " * indent
    kinds = {
        "local": [s.get_name() for s in scope.get_symbols() if s.is_local() and not s.is_parameter()],
        "param": [s.get_name() for s in scope.get_symbols() if s.is_parameter()],
        "global": [s.get_name() for s in scope.get_symbols() if s.is_global()],
        "free": [s.get_name() for s in scope.get_symbols() if s.is_free()],
    }
    print(f"{pad}{scope.get_name()}:", {k: v for k, v in kinds.items() if v})
    for child in scope.get_children():
        show(child, indent + 2)

show(table)

# 2. A tiny type checker: types of expressions are computed from the tree before running
def type_of(node, env):
    if isinstance(node, ast.Constant):
        return type(node.value).__name__
    if isinstance(node, ast.Name):
        if node.id not in env:
            raise NameError(f"line {node.lineno}: unknown name {node.id!r}")
        return env[node.id]
    if isinstance(node, ast.BinOp):
        left, right = type_of(node.left, env), type_of(node.right, env)
        numeric = {"int", "float"}
        if left in numeric and right in numeric:
            return "float" if "float" in (left, right) else "int"
        if left == right == "str" and isinstance(node.op, ast.Add):
            return "str"
        raise TypeError(f"line {node.lineno}: cannot apply {type(node.op).__name__} to {left} and {right}")
    raise NotImplementedError(type(node).__name__)

env = {"price": "float", "qty": "int", "label": "str"}
for text in ("price * qty + 1", "label + label", "label + qty", "price * discount"):
    try:
        print(f"{text:18} -> {type_of(ast.parse(text, mode='eval').body, env)}")
    except (TypeError, NameError) as error:
        print(f"{text:18} -> {type(error).__name__}: {error}")
```

```text
top: {'local': ['rate', 'make_price'], 'global': ['rate', 'make_price']}
  make_price: {'local': ['discount', 'final'], 'param': ['base']}
    final: {'param': ['qty'], 'global': ['rate'], 'free': ['base', 'discount']}
price * qty + 1    -> float
label + label      -> str
label + qty        -> TypeError: line 1: cannot apply Add to str and int
price * discount   -> NameError: line 1: unknown name 'discount'
```

### Walkthrough

- For the module (`top`) the names `rate` and `make_price` are marked as both local and global: at module level it is the same namespace. In `make_price` `discount` and `final` are local and `base` is a parameter.
- In the function `final` the parameter `qty` is local, `rate` is a global name (found in the module), and `base` and `discount` are **free** variables: they are not defined in `final` but captured from `make_price`. Scope analysis decides in advance where each name lives, so the code of `final` knows that `base` lies in a “cell” of the outer function. This is how closures come about.
- `price * qty + 1` gets the type `float`: `float * int` gives `float`, and adding an `int` does not change it. `label + label` is `str`. The expression `label + qty` is rejected with `TypeError: cannot apply Add to str and int` and a line number, and `price * discount` with `NameError: unknown name 'discount'`; neither was executed.
- The conclusions are checked against the type table of the environment `env`: the checker knows the types of names in advance, so the task comes down to computing types from the tree structure bottom up.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| catching a typo in a name before running | static name analysis | learning about the error in production |
| protection from incompatible types | static type checking (Rust, C#, TypeScript) | only unit tests |
| flexibility and a quick prototype | dynamic types with checks at run time | strict typing |
| gradually introducing types into a big project | type hints and an analyser (mypy, pyright) | rewriting everything in a static language |
| editor hints, refactoring | symbol table analysis | text search |
| validating user input | run-time checks | static types: they do not see data |

Comparison with analogues: [Rust](../../../rust/overview.en.md), [Go](../../../golang/overview.en.md) and [C#](../../../csharp/overview.en.md) check types at compile time, while [Python](../../../python/overview.en.md) and JavaScript do so at run time; [TypeScript](../../../typescript/overview.en.md) adds static types to a dynamic language and erases them on translation. Compared by criteria: errors are found earlier (static), flexibility and brevity are higher (dynamic), compiler optimisations are richer when types are known (static). Type inference combines both approaches: annotations are not needed, the check remains. The theoretical basis is [logic and proofs](../../../theory-of-computation/modules/01-logic-and-proofs/overview.en.md): a type is a statement about a value, a check is a proof.

## Try it yourself

1. Remove `discount` from `final`: replace `(base - discount)` with `base`. Which variables become free?
2. Check `qty / qty` in `type_of`. What type does the checker return and is it correct?
3. Check `label * qty`. What does the checker return and what does Python do?

<details>
<summary>Answers</summary>

1. Only `base` stays free: `discount` stops being used in `final` and in `make_price` becomes an ordinary local variable not captured by the nested function. Scope analysis finds captures automatically.
2. The checker returns `int` but the real result is `float`: `4 / 2` gives `2.0`. The rule is wrong: it does not distinguish operators. The fix is to return `float` for `ast.Div`. An error in type rules does not find a problem, it hides it.
3. The checker raises `TypeError` because the rules allow `str + str` but not `str * int`; Python meanwhile executes `label * qty` and repeats the string. The checker is stricter than the language: it rejects a correct program. Such “false alarms” are the price of simplified rules.

</details>

## Summary

- Semantic analysis checks meaning: declaredness of names, compatibility of types, the number of arguments.
- The symbol table stores declared names by scope; free variables are the basis of closures.
- Types of expressions are computed over the tree bottom up; an error is found before execution.
- Type rules can be wrong both ways: letting a bad program through or rejecting a good one.
- Static checking finds errors earlier, dynamic is more flexible; languages combine both.

**Next:** how to execute a program faster by translating the tree into flat bytecode is in [module 06](../06-bytecode-and-vm/basics.en.md).

## Related materials

- [Module overview](overview.en.md), [advanced theory](advanced.en.md)
- [Tree-walking interpreter](../04-tree-walking-interpreter/basics.en.md), [parsing](../03-parsing/basics.en.md)

## Sources

- [Crafting Interpreters: Resolving and Binding](https://craftinginterpreters.com/resolving-and-binding.html)
- [Crafting Interpreters: Local Variables](https://craftinginterpreters.com/local-variables.html)
- [Python: the symtable module](https://docs.python.org/3/library/symtable.html)
