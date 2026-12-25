---
title: "Интерпретатор по дереву: основы"
lang: ru
track: compilers
kind: module
doc: basics
slug: 04-tree-walking-interpreter
part: 1
tags: [interpreter, tree-walking, environment, scope, closure, visitor, evaluation, runtime-error]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-24
---

# Интерпретатор по дереву: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [парсинг](../03-parsing/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

[Модуль 03](../03-parsing/basics.ru.md) строил дерево программы. Здесь это дерево выполняется напрямую: интерпретатор обходит узлы и вычисляет значения. Пререквизит — разбор дерева и рекурсия. К концу модуля читатель умеет:

- написать интерпретатор по дереву: выражения, переменные, ветвления и циклы;
- устроить окружения (области видимости) и объяснить замыкания;
- сообщать об ошибках времени выполнения в терминах языка;
- защитить интерпретатор от бесконечного цикла и объяснить, чем обход дерева уступает компиляции.

## Модель: чтение рецепта по шагам

**Интерпретатор обхода дерева** (tree-walking interpreter) выполняет программу, рекурсивно вычисляя узлы AST: число даёт значение, сложение вычисляет обе ветви и складывает результаты, `if` вычисляет условие и выбирает ветвь. Аналогия — повар, который читает рецепт строка за строкой и сразу готовит, ничего не заучивая заранее. Значения переменных хранятся в **окружении** (environment) — таблице «имя → значение»; для вложенных областей видимости окружения образуют цепочку, где поиск имени идёт от внутреннего окружения к внешнему. **Замыкание** (closure) — функция вместе с окружением, в котором она создана. Такой интерпретатор — самый простой способ дать языку жизнь, но каждый узел заново разбирается при каждом выполнении, поэтому он медленнее байт-кода.

```mermaid
flowchart TD
  P["программа (AST)"] --> E["evaluate(node, env)"]
  E -->|число| V["значение"]
  E -->|имя| L["поиск в цепочке окружений"]
  E -->|операция| R["вычислить обе ветви<br/>и применить"]
```

## Подготовка

Интерпретатор работает с деревом из [предыдущего модуля](../03-parsing/basics.ru.md). Лексер и парсер взяты оттуда без изменений:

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

## Идея

Интерпретатор — это пара функций: `execute(инструкция, окружение)` и `evaluate(выражение, окружение)`. Первая выполняет эффект, вторая возвращает значение. Каждая обращается к обработчику, который выбирается по типу узла: для `Binary` вызывается `eval_Binary`, для `While` — `exec_While`. Такой приём называют **посетителем** (visitor) с диспетчеризацией по имени класса.

## Окружения и области видимости

Переменные живут в **окружении** — словаре со ссылкой на внешнее окружение. Поиск идёт изнутри наружу; присваивание обновляет ближайшее определение; `let` создаёт новую переменную в текущем окружении, а блок `{ ... }` открывает новое. Так получаются области видимости: внутренняя переменная может **затенять** внешнюю.

## Интерпретатор целиком

```python
class RuntimeErr(Exception):
    pass

class Env:
    """One scope: a dict of variables plus a link to the enclosing scope."""

    def __init__(self, parent=None):
        self.vars = {}
        self.parent = parent

    def define(self, name, value):
        if name in self.vars:
            raise RuntimeErr(f"'{name}' is already declared in this scope")
        self.vars[name] = value

    def lookup(self, name):
        env = self
        while env is not None:
            if name in env.vars:
                return env
            env = env.parent
        raise RuntimeErr(f"undefined variable '{name}'")

    def get(self, name):
        return self.lookup(name).vars[name]

    def assign(self, name, value):
        self.lookup(name).vars[name] = value

BUILTINS = {"abs": (1, abs), "max": (2, max), "min": (2, min), "len": (1, len)}

def show(value):
    return {True: "true", False: "false"}.get(value, str(value)) if isinstance(value, bool) else str(value)

class Interpreter:
    def __init__(self, max_steps=100_000):
        self.globals = Env()
        self.output = []
        self.steps_left = max_steps

    def run(self, source):
        for statement in parse_program(source):
            self.execute(statement, self.globals)
        return self.output

    # ----- statements: dispatch on the node class name (visitor style) -----
    def execute(self, node, env):
        return getattr(self, "exec_" + type(node).__name__)(node, env)

    def exec_Let(self, node, env):
        env.define(node.name, self.evaluate(node.value, env))

    def exec_Assign(self, node, env):
        env.assign(node.name, self.evaluate(node.value, env))

    def exec_Print(self, node, env):
        self.output.append(show(self.evaluate(node.value, env)))

    def exec_If(self, node, env):
        branch = node.then if self.evaluate(node.cond, env) else node.otherwise
        self.block(branch, env)

    def exec_While(self, node, env):
        while self.evaluate(node.cond, env):
            self.steps_left -= 1
            if self.steps_left < 0:
                raise RuntimeErr("step limit exceeded (infinite loop?)")
            self.block(node.body, env)

    def block(self, statements, env):
        inner = Env(env)                                   # a block opens a new scope
        for statement in statements:
            self.execute(statement, inner)

    # ----- expressions -----
    def evaluate(self, node, env):
        return getattr(self, "eval_" + type(node).__name__)(node, env)

    def eval_Num(self, node, env):
        return node.value

    def eval_Str(self, node, env):
        return node.value

    def eval_Var(self, node, env):
        return env.get(node.name)

    def eval_Unary(self, node, env):
        value = self.evaluate(node.operand, env)
        if node.op == "!":
            return not value
        if isinstance(value, bool) or not isinstance(value, (int, float)):
            raise RuntimeErr("unary '-' needs a number")
        return -value

    def eval_Binary(self, node, env):
        left = self.evaluate(node.left, env)               # operands are evaluated left to right
        right = self.evaluate(node.right, env)
        return self.apply(node.op, left, right)

    def apply(self, op, left, right):
        if op in ("==", "!="):
            return (left == right) == (op == "==")
        both_numbers = all(isinstance(v, (int, float)) and not isinstance(v, bool) for v in (left, right))
        if op == "+" and isinstance(left, str) and isinstance(right, str):
            return left + right
        if not both_numbers:
            raise RuntimeErr(f"operator '{op}' needs two numbers (or two strings for '+')")
        if op == "/":
            if right == 0:
                raise RuntimeErr("division by zero")
            result = left / right
            return int(result) if isinstance(left, int) and isinstance(right, int) and result.is_integer() else result
        if op == "%" and right == 0:
            raise RuntimeErr("division by zero")
        return {"+": left + right, "-": left - right, "*": left * right,
                "<": left < right, ">": left > right, "<=": left <= right, ">=": left >= right,
                "%": left % right if right else None}[op]

    def eval_Call(self, node, env):
        if node.func not in BUILTINS:
            raise RuntimeErr(f"unknown function '{node.func}'")
        arity, function = BUILTINS[node.func]
        if len(node.args) != arity:
            raise RuntimeErr(f"{node.func}() takes {arity} argument(s), got {len(node.args)}")
        return function(*[self.evaluate(arg, env) for arg in node.args])

def run(source, **options):
    return Interpreter(**options).run(source)
```

Что здесь важно:

- `Env` хранит словарь и родителя; `lookup` ищет окружение, где объявлено имя, поэтому `assign` меняет именно ближайшее определение.
- `execute` и `evaluate` выбирают обработчик через `getattr(self, "exec_" + имя_класса)`. Добавить узел — значит добавить метод.
- `block` создаёт `Env(env)` — новую область видимости для тела `if` и `while`.
- Ошибки времени выполнения — это `RuntimeErr` с понятным сообщением, а не исключения хост-языка (`KeyError`, `ZeroDivisionError`).
- В `eval_Binary` операнды вычисляются слева направо; `apply` проверяет типы и делит с контролем нуля.
- Деление целых чисел возвращает целое, если делится нацело (`6 / 2` — это `3`, а не `3.0`): это решение языка, не Python.

## Выполнение программы

```python
program = """
let total = 0;
let i = 1;
while i <= 4 {
    total = total + i * 2;
    i = i + 1;
}
print total;
print 6 / 2;
print 7 / 2;
print "total: " + "ok";
if total > 10 { print "big"; } else { print "small"; }
print abs(0 - 5) + max(2, 7);
print 3 < 4;
"""
print(run(program))
```

```text
['20', '3', '3.5', 'total: ok', 'big', '12', 'true']
```

Цикл накопил сумму, `if` выбрал ветку, встроенные функции `abs` и `max` вернули значения, сравнение напечаталось как `true`. Результат `run` — список выведенных строк, поэтому интерпретатор легко тестировать: вывод не уходит в консоль.

## Области видимости в действии

```python
program = """
let x = 1;
if 1 {
    let x = 2;          # a new variable in the inner scope
    print x;
    x = 3;              # assigns the inner one
    print x;
}
print x;
let n = 0;
while n < 2 {
    n = n + 1;          # assigns the outer variable
    let doubled = n * 2;
    print doubled;
}
"""
print(run(program))
```

```text
['2', '3', '1', '2', '4']
```

В блоке `if` объявлен новый `x`, и присваивание изменило его, а внешний `x` остался равным 1. В цикле `n = n + 1` изменяет внешнюю переменную, потому что внутри нет собственного `n`; `doubled` создаётся заново на каждой итерации, потому что тело цикла — новая область на каждый проход.

## Ошибки времени выполнения

```python
programs = [
    "print y;",
    "let a = 1; let a = 2;",
    "z = 1;",
    "print 1 / 0;",
    'print "a" - 1;',
    "print foo(1);",
    "print abs(1, 2);",
    "print -\"x\";",
]
for source in programs:
    try:
        run(source)
    except RuntimeErr as error:
        print(f"{source:26} -> {error}")
```

```text
print y;                   -> undefined variable 'y'
let a = 1; let a = 2;      -> 'a' is already declared in this scope
z = 1;                     -> undefined variable 'z'
print 1 / 0;               -> division by zero
print "a" - 1;             -> operator '-' needs two numbers (or two strings for '+')
print foo(1);              -> unknown function 'foo'
print abs(1, 2);           -> abs() takes 1 argument(s), got 2
print -"x";                -> unary '-' needs a number
```

Интерпретатор отличает ошибки программы пользователя от своих собственных: первые — `RuntimeErr` с сообщением, вторые — настоящие баги. Позиций в сообщениях пока нет, потому что узлы дерева не хранят их (как это исправить — в [экспертной теории](expert.ru.md)).

## Защита от бесконечного цикла

Программа `while 1 { }` никогда не завершится. Счётчик шагов превращает зависание в ошибку:

```python
try:
    run("while 1 { }", max_steps=1000)
except RuntimeErr as error:
    print(error)
print(run("let i = 0; while i < 1000 { i = i + 1; } print i;", max_steps=1000))
```

```text
step limit exceeded (infinite loop?)
['1000']
```

Лимит считается по итерациям циклов; программа с 1000 итераций укладывается в предел 1000, а бесконечный цикл прерывается.

## Типичные ошибки новичков

- ❌ Одно общее окружение на всю программу → ✅ новое окружение для каждого блока.
- ❌ `assign` создаёт переменную, если её нет → ✅ ошибка «undefined variable».
- ❌ Исключения хост-языка видны пользователю → ✅ перехватывайте и превращайте в ошибки языка.
- ❌ Выполнять программу, не проверив типы операндов → ✅ проверять в `apply`.
- ❌ Печатать прямо в `print` → ✅ накапливать вывод, чтобы можно было тестировать.

## Сценарий: обход дерева и компиляция в замыкания

Тот же интерпретатор выражений в двух вариантах. Обход дерева (`evaluate`) при каждом вычислении снова смотрит на вид узла. Компиляция в замыкания (`compile_tree`) один раз превращает дерево в вложенные функции, и вычисление сводится к их вызову. Результаты сравниваются, измеряется выигрыш, показывается ошибка неопределённой переменной и предел рекурсии для очень глубокого дерева. Скрипт самодостаточен и не использует интерпретатор мини-языка из этого модуля.

`app.py`:

```python
import time

# An expression tree as nested tuples: ("num", 3), ("var", "x"), ("+", left, right), ("*", left, right)
tree = ("+", ("*", ("var", "x"), ("num", 3)), ("+", ("var", "y"), ("num", 1)))

# 1. Tree walking: every evaluation re-reads the tree and dispatches on the node kind
def evaluate(node, env):
    kind = node[0]
    if kind == "num":
        return node[1]
    if kind == "var":
        return env[node[1]]
    left, right = evaluate(node[1], env), evaluate(node[2], env)
    return left + right if kind == "+" else left * right

# 2. Closure compilation: dispatch happens once, evaluation only calls prepared functions
def compile_tree(node):
    kind = node[0]
    if kind == "num":
        value = node[1]
        return lambda env: value
    if kind == "var":
        name = node[1]
        return lambda env: env[name]
    left, right = compile_tree(node[1]), compile_tree(node[2])
    if kind == "+":
        return lambda env: left(env) + right(env)
    return lambda env: left(env) * right(env)

run = compile_tree(tree)
env = {"x": 4, "y": 10}
print("tree walk:", evaluate(tree, env), "| closures:", run(env))

# 3. A runtime error carries the failing node, not a Python traceback of the host
def safe_evaluate(node, env):
    try:
        return evaluate(node, env)
    except KeyError as error:
        return f"undefined variable {error.args[0]!r}"

print(safe_evaluate(tree, {"x": 1}))

# 4. The same program run many times: compare the two strategies
def best_time(fn, repeats=5, loops=20000):
    times = []
    for _ in range(repeats):
        start = time.perf_counter()
        for i in range(loops):
            fn(i)
        times.append(time.perf_counter() - start)
    return min(times)

walk = best_time(lambda i: evaluate(tree, {"x": i, "y": 2}))
closure = best_time(lambda i: run({"x": i, "y": 2}))
print("results agree for 1000 inputs:", all(evaluate(tree, {"x": i, "y": 2}) == run({"x": i, "y": 2}) for i in range(1000)))
print("closures at least 1.2x faster than tree walking:", walk > 1.2 * closure)

# 5. Recursion depth is the limit of a tree walker: a very deep tree fails in the host
deep = ("num", 1)
for _ in range(5000):
    deep = ("+", deep, ("num", 1))
try:
    evaluate(deep, {})
except RecursionError:
    print("depth 5000: RecursionError in the host interpreter")
```

```text
tree walk: 23 | closures: 23
undefined variable 'y'
results agree for 1000 inputs: True
closures at least 1.2x faster than tree walking: True
depth 5000: RecursionError in the host interpreter
```

### Разбор

- Оба способа вычисляют `x * 3 + (y + 1)` при `x = 4`, `y = 10` одинаково: 23. Вся разница — когда выполняется «разбор вида узла»: при каждом вычислении (обход дерева) или один раз при подготовке (замыкания).
- Результаты совпали на 1000 входах, а замыкания оказались минимум в 1,2 раза быстрее: цепочка `if kind == ...` выполняется один раз, при построении, а при вычислении остаются лишь вызовы подготовленных функций. На практике выигрыш бывает больше, и по этой идее устроены компиляторы выражений в байт-код и JIT: работа, зависящая только от программы, делается заранее.
- Неопределённая переменная превращается в понятное сообщение `undefined variable 'y'`: интерпретатор перехватывает ошибку хоста и сообщает о ней в терминах языка. Без этого пользователь увидел бы `KeyError` и стек вызовов самого интерпретатора.
- Для дерева глубиной 5000 `evaluate` падает с `RecursionError`: обход использует стек вызовов хоста, и глубина программы ограничена глубиной стека хоста. Это базовое ограничение рекурсивного интерпретатора; обход с явным стеком или байт-код ([модуль 06](../06-bytecode-and-vm/basics.ru.md)) его снимают.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| язык правил, конфигурация с выражениями | интерпретатор обхода дерева | компилятор в машинный код |
| прототип нового языка | обход дерева: самое короткое решение | сразу виртуальная машина |
| скорость выполнения важна | байт-код ([модуль 06](../06-bytecode-and-vm/overview.ru.md)), JIT | обход дерева |
| очень глубокая рекурсия в программе | явный стек вызовов | рекурсия хоста: упрётся в предел |
| выражения, выполняемые многократно | компиляция в замыкания | повторный разбор дерева |
| пользовательский код с недоверием | интерпретатор с лимитом шагов | `eval` хоста |

Сравнение с аналогами: Обход дерева — основа первых версий многих языков (Ruby до 1.9, ранний JavaScript); потом их заменили [виртуальные машины с байт-кодом](../06-bytecode-and-vm/overview.ru.md) и JIT ради скорости. Компиляция в замыкания — промежуточный вариант: сохраняет простоту, но убирает повторный разбор узлов. В [Python](../../../python/overview.ru.md) встроенные `eval` и `exec` компилируют в байт-код, а не обходят дерево. Окружения и замыкания знакомы по [JavaScript](../../../javascript/overview.ru.md), где область видимости — цепочка окружений. Безопасность интерпретатора пользовательского кода (лимиты шагов и памяти) рассматривается в [безопасности приложений](../../../application-security/overview.ru.md).

## Попробуйте сами

1. Замените дерево на `("+", ("num", 2), ("num", 3))`. Какие значения вернут оба способа?
2. Измените `loops` в `best_time` с 20000 на 200000. Изменится ли отношение времён?
3. Уменьшите глубину `deep` до 500. Что произойдёт?

<details>
<summary>Ответы</summary>

1. Оба вернут 5: константное выражение вычисляется одинаково. Разница между способами проявляется только на повторных вычислениях и зависит от размера дерева.
2. Абсолютное время вырастет примерно в 10 раз, а отношение останется практически тем же: обе стратегии масштабируются линейно по числу запусков. Измерение стоит повторять и брать минимум, чтобы шум не искажал сравнение.
3. `RecursionError` не возникнет: глубина 500 укладывается в лимит стека Python (по умолчанию 1000 кадров), и `evaluate` вернёт 501. Предел зависит от хоста и настроек, поэтому в промышленных интерпретаторах стек вызовов программы хранится отдельно от стека хоста.

</details>

## Итоги

- Интерпретатор обхода дерева вычисляет узлы AST рекурсивно: число даёт значение, операция вычисляет операнды и применяет себя.
- Переменные живут в окружениях; вложенные области видимости образуют цепочку, замыкание хранит окружение создания функции.
- Ошибки времени выполнения нужно перехватывать и сообщать в терминах языка, а не стека хоста.
- Цикл в программе требует лимита шагов, иначе интерпретатор можно зациклить.
- Обход дерева прост, но повторно разбирает узлы и ограничен стеком хоста; замыкания и байт-код убирают эти издержки.

**Дальше:** как отловить ошибки ещё до выполнения, проверив имена и типы, — в [модуле 05](../05-semantic-analysis-and-types/basics.ru.md).

## Связанные материалы

- [Обзор модуля](overview.ru.md), [продвинутая теория](advanced.ru.md)
- [Парсинг](../03-parsing/basics.ru.md), [конвейер компилятора](../01-pipeline-and-interpreters/basics.ru.md)

## Источники

- [Crafting Interpreters: Evaluating Expressions](https://craftinginterpreters.com/evaluating-expressions.html)
- [Crafting Interpreters: Statements and State](https://craftinginterpreters.com/statements-and-state.html)
- [Python: functools.singledispatch](https://docs.python.org/3/library/functools.html#functools.singledispatch)
