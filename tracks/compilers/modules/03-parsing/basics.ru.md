---
title: "Синтаксический анализ: основы"
lang: ru
track: compilers
kind: module
doc: basics
slug: 03-parsing
part: 1
tags: [parser, grammar, recursive-descent, pratt-parser, ast, ll1, error-recovery, ebnf, precedence]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# Синтаксический анализ: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [лексический анализ](../02-lexing/overview.ru.md), рекурсия · **Время:** ~2 ч

## Грамматика

**Грамматика** — набор правил, которые описывают, из каких частей состоит конструкция языка. Принято записывать в **EBNF**: `{ ... }` — повторение, `[ ... ]` — необязательная часть, `|` — альтернатива, в кавычках — токены. Грамматика мини-языка:

```text
program    = { statement } EOF
statement  = "let" IDENT "=" expr ";"
           | "print" expr ";"
           | IDENT "=" expr ";"
           | "if" expr block [ "else" block ]
           | "while" expr block
block      = "{" { statement } "}"
expr       = unary { BINOP unary }          (приоритеты — по таблице)
unary      = ( "-" | "!" ) unary | primary
primary    = NUMBER | STRING | IDENT [ "(" [ expr { "," expr } ] ")" ] | "(" expr ")"
```

Эта грамматика однозначна: по токену можно выбрать единственное правило. Парсер по ней строит **AST**.

## Рекурсивный спуск

В рекурсивном спуске каждому правилу соответствует метод: `statement`, `block`, `expr`, `unary`, `primary`. Метод смотрит на текущий токен, решает, какую альтернативу применить, «съедает» токены (`expect`/`match`) и вызывает методы для вложенных правил. Вложенность скобок и блоков получается сама, потому что вызовы функций вложены так же.

Узлы дерева — неизменяемые данные (`dataclass`). Лексер взят из [предыдущего модуля](../02-lexing/basics.ru.md) без изменений:

<details>
<summary>Код лексера из модуля 02</summary>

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

Парсер целиком:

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

Ключевые приёмы:

- `check`/`match`/`expect` — три операции над текущим токеном: проверить, взять, если подходит, потребовать (иначе ошибка с позицией).
- `expression(min_prec)` — разбор выражений с приоритетами в цикле (см. ниже).
- `statement` выбирает правило по первому токену (`let`, `print`, `if`, `while`) или по паре «имя и `=`» для присваивания.
- Метод `sexp` — просто удобный вывод дерева в виде S-выражения.

## Приоритет и ассоциативность

Выражения разбираются циклом: пока следующий оператор имеет приоритет не ниже текущего порога, он забирается, а правый операнд разбирается с порогом на единицу выше. Значение «на единицу выше» делает оператор **левоассоциативным** (`10 - 4 - 3` = `(10 - 4) - 3`):

```python
for source in ["1 + 2 * 3 - 4", "-(a + 1) * f(2, x)", "10 - 4 - 3", "a < b + 1 == c", "!ok"]:
    print(f"{source:22} {sexp(parse_expression(source))}")
```

```text
1 + 2 * 3 - 4          (- (+ 1 (* 2 3)) 4)
-(a + 1) * f(2, x)     (* (- (+ a 1)) (call f 2 x))
10 - 4 - 3             (- (- 10 4) 3)
a < b + 1 == c         (== (< a (+ b 1)) c)
!ok                    (! ok)
```

Умножение глубже сложения (`(+ 1 (* 2 3))`), вычитание левоассоциативно, унарный минус применяется к скобке целиком, вызов функции — отдельный узел `call`. Сравнения здесь имеют один уровень и тоже левоассоциативны.

## Инструкции и блоки

Инструкции разбираются по первому токену, а блок — это скобки с повторением инструкций:

```python
program = """
let total = 0;
let i = 1;
while i <= 3 {
    total = total + i * 2;
    i = i + 1;
}
if total > 10 { print "big"; } else { print total; }
"""
for statement in parse_program(program):
    print(sexp(statement))
```

```text
(let total 0)
(let i 1)
(while (<= i 3) (set total (+ total (* i 2))) (set i (+ i 1)))
(if (> total 10) (then (print 'big')) (else (print total)))
```

Цикл `while` содержит две присваивающие инструкции `set`; `if` имеет ветки `then` и `else`. Дерево осталось без точек с запятой, скобок и ключевых слов — в нём только суть программы.

## Синтаксические ошибки

Хороший парсер называет позицию, то, что он ожидал, и то, что нашёл:

```python
for source in ["let x = 1 + ;", "print (1 + 2;", "let = 5;", "print 1 2;", "if x { print 1;"]:
    try:
        parse_program(source)
    except ParseError as error:
        print(error)
```

```text
1:13: expected an expression but found ';'
1:13: expected ')' but found ';'
1:5: expected a name but found '='
1:9: expected ';' but found '2'
1:16: expected '}' but found end of input
```

Каждое сообщение содержит строку и столбец (из токена, который хранит позицию лексера). Последний случай показывает ошибку «неожиданный конец ввода»: блок не закрыт.

## Восстановление после ошибок

Остановиться на первой ошибке просто, но неудобно: программист видит одну ошибку за запуск. **Режим паники** (panic mode) после ошибки пропускает токены до **границы инструкции** (точка с запятой или ключевое слово начала новой инструкции) и продолжает разбор:

```python
source = """let a = ;
let b = 2;
print (b;
print b;
let = 7;
"""
statements, errors = parse_program(source, recover=True)
print("parsed:", sexp(statements))
for message in errors:
    print("error:", message)
```

```text
parsed: (let b 2) (print b)
error: 1:9: expected an expression but found ';'
error: 3:9: expected ')' but found ';'
error: 5:5: expected a name but found '='
```

Три ошибки в разных местах найдены за один проход, а корректные инструкции (`let b = 2`, `print b`) разобраны. Метод `synchronize` пропускает токены до `;`; проверка `self.pos > start` гарантирует, что парсер всегда продвигается и не зацикливается.

## Типичные ошибки новичков

- ❌ Забыть потребить токен в цикле → ✅ каждая ветка должна продвигать позицию (иначе зацикливание).
- ❌ Брать правый операнд с тем же порогом приоритета → ✅ `+1` для левой ассоциативности.
- ❌ Сообщения вида «синтаксическая ошибка» без позиции → ✅ строка, столбец, ожидаемое и найденное.
- ❌ Описывать грамматику с левой рекурсией для рекурсивного спуска → ✅ заменять циклом (см. [продвинутую теорию](advanced.ru.md)).
- ❌ Хранить скобки и точки с запятой в AST → ✅ только суть программы.

## Связанные материалы

- [Обзор модуля](overview.ru.md), [продвинутая теория](advanced.ru.md)
- [Лексический анализ](../02-lexing/basics.ru.md), [конвейер компилятора](../01-pipeline-and-interpreters/basics.ru.md)

## Источники

- [Crafting Interpreters: Parsing Expressions](https://craftinginterpreters.com/parsing-expressions.html)
- [Crafting Interpreters: Statements and State](https://craftinginterpreters.com/statements-and-state.html)
- [Python: dataclasses](https://docs.python.org/3/library/dataclasses.html)
