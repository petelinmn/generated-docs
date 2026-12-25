---
title: "Байт-код и виртуальная машина: основы"
lang: ru
track: compilers
kind: module
doc: basics
slug: 06-bytecode-and-vm
part: 2
tags: [bytecode, virtual-machine, stack-machine, register-machine, disassembler, jump, opcode, compiler]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-24
---

# Байт-код и виртуальная машина: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [парсинг](../03-parsing/basics.ru.md), [интерпретатор по дереву](../04-tree-walking-interpreter/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

[Модуль 04](../04-tree-walking-interpreter/basics.ru.md) выполнял дерево рекурсивно, и каждый узел разбирался заново. Здесь дерево переводится в плоский список команд для виртуальной машины. Пререквизиты — разбор и интерпретатор по дереву. К концу модуля читатель умеет:

- объяснить, что такое байт-код и стековая машина;
- перевести выражения, условия и циклы в команды с переходами;
- написать цикл выполнения виртуальной машины;
- сравнить виртуальную машину с обходом дерева по скорости и по устройству.

## Модель: калькулятор с лентой команд

**Байт-код** (bytecode) — компактный набор простых команд для воображаемого процессора, **виртуальной машины** (VM). **Стековая машина** держит значения на стеке: `PUSH 3` кладёт число, `ADD` снимает два верхних значения и кладёт сумму. Аналогия — калькулятор с обратной польской записью: чтобы посчитать `2 + 3 * 4`, вводят `2 3 4 * +`; порядок команд сам определяет порядок вычисления, а скобки не нужны. Команда перехода `JUMP` меняет **счётчик команд** (program counter): так получаются условия и циклы без вложенной структуры. **Компилятор** обходит дерево один раз и порождает список команд; **виртуальная машина** читает его в цикле «взять команду, выполнить, сдвинуть счётчик» и не разбирает узлы дерева. Поэтому такая схема быстрее обхода дерева и не упирается в стек хоста.

```mermaid
flowchart LR
  T["AST"] --> C["компилятор<br/>(один обход)"] --> B["байт-код<br/>PUSH, ADD, JUMP..."] --> V["виртуальная машина<br/>цикл: fetch, execute"]
```

## Подготовка

Компилятор работает с деревом из [парсера](../03-parsing/basics.ru.md). Лексер и парсер взяты оттуда без изменений:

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

## От дерева к плоскому коду

Интерпретатор по дереву на каждый узел вызывает функцию. Компилятор в байт-код делает работу один раз: обходит дерево и записывает **инструкции** в список. Затем VM выполняет их по порядку, без рекурсии. Каждая инструкция — пара `(код операции, аргумент)`.

## Стековая машина

В стековой машине у инструкций нет явных операндов: они берутся со **стека**.

| Инструкция | Действие |
|---|---|
| `PUSH c` | положить константу `c` |
| `LOAD n` | положить значение переменной из слота `n` |
| `STORE n` | снять значение со стека и записать в слот `n` |
| `ADD`, `SUB`, `MUL`, `DIV`, `MOD` | снять два числа, положить результат |
| `LT`, `GT`, `LE`, `GE`, `EQ`, `NE` | снять два значения, положить `true` или `false` |
| `NEG`, `NOT` | заменить вершину стека |
| `PRINT` | снять значение и добавить в вывод |
| `JUMP a` | перейти к инструкции `a` |
| `JUMP_IF_FALSE a` | снять значение; если оно ложно, перейти к `a` |
| `CALL (имя, n)` | вызвать встроенную функцию с `n` аргументами |
| `HALT` | остановиться |

Выражение компилируется обходом «левый операнд, правый операнд, операция» — получается постфиксный порядок. Переменные получают **номера слотов** на этапе компиляции, поэтому во время выполнения имена не нужны.

## Компилятор и виртуальная машина

```python
class CompileError(Exception):
    pass

class VMError(Exception):
    pass

BINARY = {"+": "ADD", "-": "SUB", "*": "MUL", "/": "DIV", "%": "MOD",
          "<": "LT", ">": "GT", "<=": "LE", ">=": "GE", "==": "EQ", "!=": "NE"}
BUILTINS = {"abs": (1, abs), "max": (2, max), "min": (2, min), "len": (1, len)}

class Compiler:
    """AST -> flat list of (opcode, argument) for a stack machine. Variables become numbered slots."""

    def __init__(self):
        self.code = []
        self.scopes = [{}]
        self.slot_count = 0

    def emit(self, op, arg=None):
        self.code.append((op, arg))
        return len(self.code) - 1

    def patch(self, index, target):                          # back-patch a jump whose target was unknown
        self.code[index] = (self.code[index][0], target)

    def declare(self, name):
        if name in self.scopes[-1]:
            raise CompileError(f"'{name}' is already declared in this scope")
        self.scopes[-1][name] = self.slot_count
        self.slot_count += 1
        return self.scopes[-1][name]

    def resolve(self, name):
        for scope in reversed(self.scopes):
            if name in scope:
                return scope[name]
        raise CompileError(f"undefined variable '{name}'")

    def compile_program(self, statements):
        for statement in statements:
            self.statement(statement)
        self.emit("HALT")
        return self.code

    def block(self, statements):
        self.scopes.append({})
        for statement in statements:
            self.statement(statement)
        self.scopes.pop()

    def statement(self, node):
        kind = type(node).__name__
        if kind == "Let":
            self.expression(node.value)                      # compile the value before declaring the name
            self.emit("STORE", self.declare(node.name))
        elif kind == "Assign":
            self.expression(node.value)
            self.emit("STORE", self.resolve(node.name))
        elif kind == "Print":
            self.expression(node.value)
            self.emit("PRINT")
        elif kind == "If":
            self.expression(node.cond)
            skip_then = self.emit("JUMP_IF_FALSE", None)
            self.block(node.then)
            if node.otherwise:
                skip_else = self.emit("JUMP", None)
                self.patch(skip_then, len(self.code))
                self.block(node.otherwise)
                self.patch(skip_else, len(self.code))
            else:
                self.patch(skip_then, len(self.code))
        elif kind == "While":
            start = len(self.code)
            self.expression(node.cond)
            leave = self.emit("JUMP_IF_FALSE", None)
            self.block(node.body)
            self.emit("JUMP", start)
            self.patch(leave, len(self.code))

    def expression(self, node):
        kind = type(node).__name__
        if kind in ("Num", "Str"):
            self.emit("PUSH", node.value)
        elif kind == "Var":
            self.emit("LOAD", self.resolve(node.name))
        elif kind == "Unary":
            self.expression(node.operand)
            self.emit("NEG" if node.op == "-" else "NOT")
        elif kind == "Binary":
            self.expression(node.left)
            self.expression(node.right)
            self.emit(BINARY[node.op])
        elif kind == "Call":
            if node.func not in BUILTINS or len(node.args) != BUILTINS[node.func][0]:
                raise CompileError(f"bad call to '{node.func}'")
            for arg in node.args:
                self.expression(arg)
            self.emit("CALL", (node.func, len(node.args)))

def compile_source(source):
    return Compiler().compile_program(parse_program(source))

def disassemble(code):
    return "\n".join(f"{i:04d} {op:<14}{'' if arg is None else repr(arg)}".rstrip() for i, (op, arg) in enumerate(code))

def show(value):
    return {True: "true", False: "false"}.get(value, str(value)) if isinstance(value, bool) else str(value)

ARITHMETIC = {"ADD": lambda a, b: a + b, "SUB": lambda a, b: a - b, "MUL": lambda a, b: a * b,
              "LT": lambda a, b: a < b, "GT": lambda a, b: a > b, "LE": lambda a, b: a <= b,
              "GE": lambda a, b: a >= b, "EQ": lambda a, b: a == b, "NE": lambda a, b: a != b}

def run(code, max_steps=100_000):
    stack, slots, output, ip, steps = [], {}, [], 0, 0
    while True:
        op, arg = code[ip]
        ip += 1
        steps += 1
        if steps > max_steps:
            raise VMError("step limit exceeded")
        if op == "PUSH":
            stack.append(arg)
        elif op == "LOAD":
            stack.append(slots[arg])
        elif op == "STORE":
            slots[arg] = stack.pop()
        elif op == "PRINT":
            output.append(show(stack.pop()))
        elif op in ARITHMETIC:
            right, left = stack.pop(), stack.pop()
            try:
                stack.append(ARITHMETIC[op](left, right))
            except TypeError:
                raise VMError(f"bad operands for {op}") from None
        elif op in ("DIV", "MOD"):
            right, left = stack.pop(), stack.pop()
            if right == 0:
                raise VMError("division by zero")
            stack.append(left % right if op == "MOD" else left // right if left % right == 0 else left / right)
        elif op == "NEG":
            stack.append(-stack.pop())
        elif op == "NOT":
            stack.append(not stack.pop())
        elif op == "JUMP":
            ip = arg
        elif op == "JUMP_IF_FALSE":
            if not stack.pop():
                ip = arg
        elif op == "CALL":
            name, count = arg
            arguments = stack[len(stack) - count:]
            del stack[len(stack) - count:]
            stack.append(BUILTINS[name][1](*arguments))
        elif op == "HALT":
            return output
        else:
            raise VMError(f"unknown opcode {op}")
```

Что здесь важно:

- `emit` добавляет инструкцию и возвращает её индекс; `patch` позже подставляет адрес перехода (**back-patching**).
- `declare` и `resolve` — таблица символов с областями видимости (как в [семантическом анализе](../05-semantic-analysis-and-types/basics.ru.md)): имя заменяется номером слота.
- В `Let` значение компилируется **до** объявления имени: так `let x = x + 1` в блоке ссылается на внешний `x`.
- `If` и `While` используют `JUMP_IF_FALSE` с неизвестным адресом, который заполняется после компиляции тела.
- `run` — цикл «выбрать, выполнить»: `ip` указывает на следующую инструкцию, переходы просто меняют `ip`.
- Ошибки времени выполнения (`VMError`) и ошибки компиляции (`CompileError`) разделены: неизвестные имена находятся до запуска.

## Выражения и переменные

```python
code = compile_source("let x = 2; let y = x * 3 + 1; print y; print x < y;")
print(disassemble(code))
print(run(code))
```

```text
0000 PUSH          2
0001 STORE         0
0002 LOAD          0
0003 PUSH          3
0004 MUL
0005 PUSH          1
0006 ADD
0007 STORE         1
0008 LOAD          1
0009 PRINT
0010 LOAD          0
0011 LOAD          1
0012 LT
0013 PRINT
0014 HALT
['7', 'true']
```

Слева — адрес инструкции. `x * 3 + 1` превратилось в `LOAD 0`, `PUSH 3`, `MUL`, `PUSH 1`, `ADD`: постфиксный порядок. Слоты 0 и 1 — это `x` и `y`; имён в коде нет.

## Условия

```python
code = compile_source('let n = 7; if n % 2 == 0 { print "even"; } else { print "odd"; }')
print(disassemble(code))
print(run(code))
```

```text
0000 PUSH          7
0001 STORE         0
0002 LOAD          0
0003 PUSH          2
0004 MOD
0005 PUSH          0
0006 EQ
0007 JUMP_IF_FALSE 11
0008 PUSH          'even'
0009 PRINT
0010 JUMP          13
0011 PUSH          'odd'
0012 PRINT
0013 HALT
['odd']
```

`JUMP_IF_FALSE 11` при ложном условии перепрыгивает ветку `then` на ветку `else`; в конце `then` стоит безусловный `JUMP 13`, который обходит `else`. Эти адреса неизвестны в момент генерации инструкции, поэтому их подставляет `patch`.

## Циклы

```python
code = compile_source("let i = 1; let total = 0; while i <= 4 { total = total + i * 2; i = i + 1; } print total;")
print(disassemble(code))
print(run(code))
```

```text
0000 PUSH          1
0001 STORE         0
0002 PUSH          0
0003 STORE         1
0004 LOAD          0
0005 PUSH          4
0006 LE
0007 JUMP_IF_FALSE 19
0008 LOAD          1
0009 LOAD          0
0010 PUSH          2
0011 MUL
0012 ADD
0013 STORE         1
0014 LOAD          0
0015 PUSH          1
0016 ADD
0017 STORE         0
0018 JUMP          4
0019 LOAD          1
0020 PRINT
0021 HALT
['20']
```

Цикл — это `JUMP` назад к началу проверки условия (`JUMP 4`) и `JUMP_IF_FALSE 19` для выхода. Структура `while` в дереве исчезла: остались только переходы.

## Ошибки

```python
for source in ["print y;", "let a = 1; let a = 2;", "print foo(1);"]:
    try:
        compile_source(source)
    except CompileError as error:
        print("compile:", error)
for source in ["print 1 / 0;", 'print "a" - 1;', "while 1 { }"]:
    try:
        run(compile_source(source), max_steps=1000)
    except VMError as error:
        print("run:", error)
```

```text
compile: undefined variable 'y'
compile: 'a' is already declared in this scope
compile: bad call to 'foo'
run: division by zero
run: bad operands for SUB
run: step limit exceeded
```

Неизвестное имя, повторное объявление и неверный вызов найдены при компиляции, деление на ноль и неверные типы — при выполнении, а бесконечный цикл остановлен счётчиком шагов.

## Типичные ошибки новичков

- ❌ Перепутать порядок операндов у `SUB` и `DIV` → ✅ правый операнд снимается первым.
- ❌ Забыть адрес перехода вперёд → ✅ `patch` после компиляции тела.
- ❌ Выражение-инструкция оставляет значение на стеке → ✅ сбрасывать неиспользуемое значение (см. [экспертную теорию](expert.ru.md)).
- ❌ Хранить имена переменных в байт-коде → ✅ слоты, посчитанные на этапе компиляции.
- ❌ Не ограничивать число шагов → ✅ счётчик для защиты от зависаний.

## Подготовка к сценарию

Нужен CPython 3.12 или новее; пример запускается командой `python app.py` и не требует библиотек. Названия команд CPython в последней части меняются между версиями.

## Сценарий: виртуальная машина с переходами и цикл в CPython

Стековая виртуальная машина на 8 команд: `PUSH`, `LOAD`, `STORE`, `ADD`, `LT`, `JUMP_IF_FALSE`, `JUMP`, `HALT`. Программа `total = 0; i = 1; while i < 5: total += i; i += 1` записана в байт-код вручную: условие цикла в позициях 4–7, тело в 8–15, возврат к условию — `JUMP 4`. Машина считает выполненные команды и ограничена лимитом шагов. В конце показаны команды, в которые CPython компилирует такой же цикл.

`app.py`:

```python
import dis

# A stack machine: instructions are (opcode, argument) pairs, the stack holds values
def run(code, variables=None, limit=10_000):
    stack, pc, steps = [], 0, 0
    variables = dict(variables or {})
    while True:
        op, arg = code[pc]
        pc += 1
        steps += 1
        if steps > limit:
            raise RuntimeError("step limit exceeded")
        if op == "PUSH":
            stack.append(arg)
        elif op == "LOAD":
            stack.append(variables[arg])
        elif op == "STORE":
            variables[arg] = stack.pop()
        elif op == "ADD":
            b, a = stack.pop(), stack.pop(); stack.append(a + b)
        elif op == "LT":
            b, a = stack.pop(), stack.pop(); stack.append(a < b)
        elif op == "JUMP_IF_FALSE":
            if not stack.pop():
                pc = arg
        elif op == "JUMP":
            pc = arg
        elif op == "HALT":
            return variables, steps

# total = 0; i = 1; while i < 5: total = total + i; i = i + 1
program = [
    ("PUSH", 0), ("STORE", "total"),          # 0, 1
    ("PUSH", 1), ("STORE", "i"),              # 2, 3
    ("LOAD", "i"), ("PUSH", 5), ("LT", None),  # 4, 5, 6   loop condition
    ("JUMP_IF_FALSE", 17),                    # 7         leave the loop
    ("LOAD", "total"), ("LOAD", "i"), ("ADD", None), ("STORE", "total"),   # 8-11
    ("LOAD", "i"), ("PUSH", 1), ("ADD", None), ("STORE", "i"),             # 12-15
    ("JUMP", 4),                              # 16        back to the condition
    ("HALT", None),                           # 17
]
variables, steps = run(program)
print("variables:", variables, "| instructions executed:", steps)

# Jumps make loops; without a limit a wrong jump target never ends
broken = list(program)
broken[16] = ("JUMP", 2)             # jumps back past the initialisation: i is reset every time
try:
    run(broken)
except RuntimeError as error:
    print("broken program:", error)

# CPython does the same with its own opcodes (names differ between versions)
def loop(n):
    total = 0
    i = 1
    while i < n:
        total += i
        i += 1
    return total

names = [ins.opname for ins in dis.get_instructions(loop)]
print("CPython opcodes of the loop:", sorted(set(names)))
print("backward jump present:", any(ins.opname.startswith("JUMP_BACKWARD") for ins in dis.get_instructions(loop)))
```

```text
variables: {'total': 10, 'i': 5} | instructions executed: 61
broken program: step limit exceeded
CPython opcodes of the loop: ['BINARY_OP', 'COMPARE_OP', 'JUMP_BACKWARD', 'LOAD_CONST', 'LOAD_FAST', 'LOAD_FAST_LOAD_FAST', 'POP_JUMP_IF_FALSE', 'RESUME', 'RETURN_VALUE', 'STORE_FAST']
backward jump present: True
```

### Разбор

- Результат `total = 10, i = 5`: сумма `1 + 2 + 3 + 4`. Выполнено 61 команда: 4 на инициализацию, по 13 на каждую из четырёх итераций (позиции 4–16), 4 на последнюю проверку условия и `HALT`. Число команд — мера работы машины, не зависящая от скорости компьютера.
- Цикл получается из двух переходов: `JUMP_IF_FALSE 17` выходит из цикла, когда условие ложно, а `JUMP 4` возвращает к проверке условия. Дерево с вложенными узлами превратилось в плоский список, где «структуру» задают адреса переходов.
- Если заменить цель возврата на `JUMP 2` (перед инициализацией `i`), переменная `i` сбрасывается на каждой итерации, цикл не завершается, и сработал лимит шагов: `step limit exceeded`. Лимит нужен любой виртуальной машине, выполняющей чужой код.
- CPython компилирует цикл в набор из `LOAD_FAST`, `STORE_FAST`, `COMPARE_OP`, `BINARY_OP`, `POP_JUMP_IF_FALSE` и `JUMP_BACKWARD`: та же схема с условным выходом и обратным переходом, но со специальными командами для локальных переменных (индекс в массиве вместо поиска по имени). Названия зависят от версии.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| язык, который выполняют многократно | байт-код и VM | обход дерева на каждом запуске |
| переносимость между платформами | байт-код: один формат на всех | машинный код под каждую |
| быстрый старт, сжатое хранение программы | байт-код (файл `.pyc`, `.class`) | исходный текст с разбором при запуске |
| максимальная скорость | JIT поверх байт-кода или AOT в машинный код | интерпретация байт-кода |
| выполнение чужого кода | VM с лимитами шагов и памяти | выполнение в основном процессе |
| простой язык правил | обход дерева | отдельная VM: избыточно |

Сравнение с аналогами: Байт-код — выбор [Python](../../../python/overview.ru.md) (CPython), Java, [C#](../../../csharp/overview.ru.md) (IL), [Go](../../../golang/overview.ru.md) компилирует сразу в машинный код. Сравнение виртуальных машин: стековые (JVM, CPython) проще в компиляторе, регистровые (Lua, Dalvik) выполняют меньше команд, но каждая длиннее. Устройство процессора в [архитектуре компьютера](../../../computer-architecture/modules/03-cpu-and-instructions/overview.ru.md) повторяется здесь: счётчик команд, выбор-выполнение, переходы. Дальше байт-код улучшают [промежуточное представление](../07-intermediate-representation/overview.ru.md) и [JIT](../10-jit/overview.ru.md).

## Попробуйте сами

1. Замените `PUSH 5` на `PUSH 11` в условии. Чему равны `total` и число выполненных команд?
2. Замените `JUMP_IF_FALSE 17` на `JUMP_IF_FALSE 16`. Что произойдёт?
3. Добавьте в `run` команду `SUB` (вычитание). Какой порядок снятия значений нужен и почему?

<details>
<summary>Ответы</summary>

1. `total = 55` (сумма 1…10), выполнено 139 команд: 4 инициализация, 10 итераций по 13, 4 последняя проверка, 1 `HALT`. Число команд растёт линейно с числом итераций.
2. Выход из цикла попадёт на `JUMP 4`, и машина вернётся к проверке условия: цикл не закончится, пока не сработает лимит шагов. Неверная цель перехода — типичная ошибка компилятора; ей и нужны проверки правильности байт-кода.
3. Сначала снимается правый операнд, потом левый (`b, a = pop(), pop()`; результат `a - b`), как у `ADD` и `LT` в примере: правый операнд лежит выше на стеке. Если порядок перепутан, вычитание даёт противоположный знак, а сложение этого не заметит.

</details>

## Итоги

- Байт-код — плоский список простых команд для виртуальной машины; стековая машина держит значения на стеке.
- Компилятор обходит дерево один раз и порождает команды; виртуальная машина работает в цикле «взять, выполнить, сдвинуть счётчик».
- Условия и циклы выражаются командами перехода по адресу, а не вложенностью.
- Лимит шагов защищает машину от бесконечных циклов и неверных переходов.
- Байт-код быстрее обхода дерева, компактен и переносим.

**Дальше:** как улучшать код между деревом и машиной — в [модуле 07](../07-intermediate-representation/basics.ru.md).

## Связанные материалы

- [Обзор модуля](overview.ru.md), [продвинутая теория](advanced.ru.md)
- [Интерпретатор по дереву](../04-tree-walking-interpreter/basics.ru.md), [семантический анализ](../05-semantic-analysis-and-types/basics.ru.md)

## Источники

- [Crafting Interpreters: A Virtual Machine](https://craftinginterpreters.com/a-virtual-machine.html)
- [Crafting Interpreters: Compiling Expressions](https://craftinginterpreters.com/compiling-expressions.html)
- [Crafting Interpreters: Jumping Back and Forth](https://craftinginterpreters.com/jumping-back-and-forth.html)
- [Python: модуль dis](https://docs.python.org/3/library/dis.html)
