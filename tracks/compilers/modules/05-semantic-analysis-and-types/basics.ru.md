---
title: "Семантический анализ и типы: основы"
lang: ru
track: compilers
kind: module
doc: basics
slug: 05-semantic-analysis-and-types
part: 2
tags: [semantic-analysis, symbol-table, type-checking, type-inference, unification, constant-folding, scope, static-typing]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# Семантический анализ и типы: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [парсинг](../03-parsing/basics.ru.md), [интерпретатор](../04-tree-walking-interpreter/basics.ru.md) · **Время:** ~2 ч

## Подготовка

Проверщик работает с деревом из [парсера](../03-parsing/basics.ru.md). Лексер и парсер берутся оттуда без изменений:

<details>
<summary>Лексер (модуль 02)</summary>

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
<summary>Парсер (модуль 03)</summary>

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

## Что проверяет семантический анализ

Парсер гарантирует форму программы, но не смысл. После разбора остаются вопросы, на которые отвечает семантический анализ:

- объявлено ли имя до использования и в какой области видимости;
- не объявлено ли имя дважды в одной области;
- подходят ли типы операндов оператору и аргументов функции;
- корректно ли присваивание и условие.

Результат — программа, про которую известно, что ошибок такого рода в ней нет, и аннотации: тип каждого выражения, ссылка от имени к объявлению.

## Таблица символов

**Таблица символов** хранит, что известно об именах. Для вложенных областей видимости это стек словарей: вход в блок добавляет словарь, выход его убирает; поиск идёт от внутренней области к внешней. Это та же идея, что окружения в [интерпретаторе](../04-tree-walking-interpreter/basics.ru.md), но во время анализа в таблице хранятся **типы**, а не значения.

## Проверка типов

Типы мини-языка: `int`, `float`, `str`, `bool`. Для каждого выражения проверщик вычисляет тип по правилам:

| Конструкция | Правило |
|---|---|
| литерал | `int`, `float` или `str` по форме |
| `a + b` | оба `int` → `int`; есть `float` → `float`; оба `str` → `str` |
| `a / b` | числа → всегда `float` |
| `<`, `>`, `<=`, `>=` | числа → `bool` |
| `==`, `!=` | операнды одного типа (числа сравнимы между собой) → `bool` |
| `!x` | `x` — `bool` → `bool` |
| `let x = e` | тип `x` — тип `e` |
| `x = e` | тип `e` равен типу `x` (допускается `int` → `float`) |
| `if`, `while` | условие — `bool` |

## Проверщик целиком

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

Что здесь важно:

- `scopes` — стек словарей; `block` добавляет и убирает область, `lookup` ищет изнутри наружу.
- Ошибки собираются в список `errors`, а не прерывают анализ: пользователь видит все проблемы сразу.
- Ядовитый тип `"error"` подавляет лавину: если операнд уже ошибочен, новое сообщение не создаётся.
- `assignable` допускает расширение `int` → `float` и запрещает обратное.
- В отличие от [интерпретатора](../04-tree-walking-interpreter/basics.ru.md), здесь `if 1 { }` — ошибка: условие обязано быть `bool`.

## Корректная программа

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

Тип `ratio` — `float`, хотя оба операнда `int`: деление в этом языке всегда даёт `float`. Таблица символов верхней области содержит все объявленные переменные.

## Ошибки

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

Каждая ошибка найдена без выполнения кода. Последний пример показывает работу ядовитого типа: ошибочное `bad` не породило вторую жалобу на `bad * 2`. Позиций в сообщениях нет, потому что узлы [парсера](../03-parsing/basics.ru.md) их не хранят (подробнее — в [экспертной теории](expert.ru.md)).

## Области видимости при анализе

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

Внутри блока `if` объявлен второй `x` типа `str`, он затеняет внешний `int` только в этом блоке; после блока `x + 1` снова допустимо. Переменная `y` создана внутри тела цикла и после него недоступна, поэтому `print y` — ошибка.

## Типичные ошибки новичков

- ❌ Останавливаться на первой ошибке → ✅ собирать все и продолжать.
- ❌ Одна ошибка порождает десяток зависимых → ✅ ядовитый тип.
- ❌ Одна таблица на всю программу → ✅ стек областей.
- ❌ Молча приводить типы → ✅ явные правила допустимых преобразований.
- ❌ Смешивать проверку и выполнение → ✅ отдельный проход до запуска.

## Связанные материалы

- [Обзор модуля](overview.ru.md), [продвинутая теория](advanced.ru.md)
- [Интерпретатор по дереву](../04-tree-walking-interpreter/basics.ru.md), [парсинг](../03-parsing/basics.ru.md)

## Источники

- [Crafting Interpreters: Resolving and Binding](https://craftinginterpreters.com/resolving-and-binding.html)
- [Crafting Interpreters: Local Variables](https://craftinginterpreters.com/local-variables.html)
- [Python: модуль symtable](https://docs.python.org/3/library/symtable.html)
