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
updated: 2026-12-24
---

# Синтаксический анализ: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [лексический анализ](../02-lexing/overview.ru.md), рекурсия · **Время:** ~2 ч

## О чём этот модуль

[Модуль 02](../02-lexing/basics.ru.md) превращал текст в токены; здесь из токенов строится дерево программы. Пререквизиты — токены и рекурсия. К концу модуля читатель умеет:

- записать грамматику в нотации EBNF;
- написать парсер рекурсивным спуском: один метод на правило;
- получить приоритет и ассоциативность операций из структуры грамматики;
- сообщать о синтаксических ошибках и восстанавливаться после них.

## Модель: правила как функции

**Парсер** (parser) проверяет, что токены складываются в допустимую программу по **грамматике** — набору правил вида «выражение — это слагаемое, за которым следуют `+` или `-` и слагаемое», и строит **дерево** (AST): внутренние узлы — операции и конструкции, листья — числа и имена. Аналогия — разбор предложения по членам: подлежащее, сказуемое, дополнение; структура фразы важнее порядка слов. В **рекурсивном спуске** каждому правилу грамматики соответствует функция, которая читает токены и вызывает функции вложенных правил: вложенность скобок получается сама, потому что вызовы функций вложены так же. Приоритет операций кодируется **уровнями правил**: правило сложения вызывает правило умножения, поэтому умножение оказывается ниже в дереве и вычисляется раньше. Ассоциативность задаётся циклом (влево) или рекурсией (вправо).

```mermaid
flowchart TD
  E["expr: 1 + 2 * 3"] --> A["Add"]
  A --> N1["1"]
  A --> M["Mult"]
  M --> N2["2"]
  M --> N3["3"]
```

## Подготовка

Нужен Python 3.12 или новее (формулировки сообщений об ошибках меняются между версиями); пример запускается командой `python app.py` и не требует библиотек.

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

## Сценарий: дерево разбора как основа инструментов

Настоящий парсер Python (`ast`) показывает, как грамматика закрепляет приоритет и ассоциативность: функция `shape` печатает дерево скобками. Затем дерево используется как основа инструмента: обход `NodeVisitor` находит все вызовы `eval` с позицией, а текстовый поиск на том же файле даёт лишние строки. В конце три синтаксические ошибки показывают сообщения парсера.

`app.py`:

```python
import ast

def shape(node):
    """A compact bracketed form of an expression tree."""
    if isinstance(node, ast.BinOp):
        return f"({shape(node.left)} {type(node.op).__name__} {shape(node.right)})"
    if isinstance(node, ast.UnaryOp):
        return f"({type(node.op).__name__} {shape(node.operand)})"
    if isinstance(node, ast.Compare):
        parts = [shape(node.left)]
        for op, right in zip(node.ops, node.comparators):
            parts += [type(op).__name__, shape(right)]
        return "(" + " ".join(parts) + ")"
    if isinstance(node, ast.IfExp):
        return f"(if {shape(node.test)} then {shape(node.body)} else {shape(node.orelse)})"
    if isinstance(node, ast.Constant):
        return repr(node.value)
    if isinstance(node, ast.Name):
        return node.id
    return type(node).__name__

# 1. The grammar fixes precedence and associativity
for text in ("1 + 2 * 3", "8 - 3 - 2", "2 ** 3 ** 2", "-2 ** 2", "1 < 2 < 3", "a if b else c if d else e"):
    print(f"{text:28} {shape(ast.parse(text, mode='eval').body)}")

# 2. The tree makes tools simple: a linter that finds dangerous calls
SOURCE = '''\
def handler(request):
    # never use eval on user input
    value = eval(request.body)
    total = evaluate_total(value)
    return [eval(x) for x in request.items]
'''

class Finder(ast.NodeVisitor):
    def __init__(self):
        self.found = []

    def visit_Call(self, node):
        if isinstance(node.func, ast.Name) and node.func.id == "eval":
            self.found.append((node.lineno, node.col_offset))
        self.generic_visit(node)       # keep descending: calls can be nested anywhere

finder = Finder()
finder.visit(ast.parse(SOURCE))
print("eval calls at (line, col):", finder.found)
print("text search finds:", [i for i, l in enumerate(SOURCE.splitlines(), 1) if "eval" in l])

# 3. Errors in the grammar are reported with a position
for bad in ("if x:\nprint(1)", "f(1, 2", "x = = 3"):
    try:
        ast.parse(bad)
    except SyntaxError as error:
        print(f"{error.msg} (line {error.lineno})")
```

```text
1 + 2 * 3                    (1 Add (2 Mult 3))
8 - 3 - 2                    ((8 Sub 3) Sub 2)
2 ** 3 ** 2                  (2 Pow (3 Pow 2))
-2 ** 2                      (USub (2 Pow 2))
1 < 2 < 3                    (1 Lt 2 Lt 3)
a if b else c if d else e    (if b then a else (if d then c else e))
eval calls at (line, col): [(3, 12), (5, 12)]
text search finds: [2, 3, 4, 5]
expected an indented block after 'if' statement on line 1 (line 2)
'(' was never closed (line 1)
invalid syntax (line 1)
```

### Разбор

- `1 + 2 * 3` → `(1 Add (2 Mult 3))`: умножение в глубине дерева, потому что в грамматике оно разобрано раньше сложения. `8 - 3 - 2` → `((8 Sub 3) Sub 2)`: вычитание левоассоциативно. `2 ** 3 ** 2` → `(2 Pow (3 Pow 2))`: возведение в степень правоассоциативно, поэтому результат 512, а не 64. Разные правила записаны разной формой грамматики, а не особым кодом проверки.
- `-2 ** 2` → `(USub (2 Pow 2))`: минус применяется после степени, поэтому значение −4. Если бы унарный минус стоял глубже, получилось бы 4. Такое поведение — следствие места правила для унарных операций в грамматике.
- `1 < 2 < 3` разобрано одним узлом сравнения с двумя операторами `(1 Lt 2 Lt 3)`, а не как `(1 < 2) < 3`: в Python цепочка означает `1 < 2 and 2 < 3`. Грамматика языка содержит конструкции, которых нет в «обычной» арифметике.
- Тернарный оператор `a if b else c if d else e` ветвится вправо: `(if b then a else (if d then c else e))`.
- Обход дерева нашёл ровно два вызова `eval` в позициях (3, 12) и (5, 12), включая вызов внутри генератора списка; текстовый поиск вернул 4 строки, потому что слово есть в комментарии и в имени `evaluate_total`. Инструменты на основе дерева различают вызов, комментарий и часть имени.
- Сообщения об ошибках содержат позицию и причину: `'(' was never closed`, `expected an indented block after 'if' statement on line 1`. Современные парсеры стремятся к понятным сообщениям, а не к «invalid syntax» везде.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| небольшой язык, конфигурация, DSL | рекурсивный спуск вручную | генератор парсеров: избыточно |
| сложный язык с левой рекурсией | LR-парсер, генератор (yacc, ANTLR) | рекурсивный спуск без доработки |
| выражения с множеством приоритетов | парсинг по приоритетам (Pratt) | десяток вложенных правил |
| инструмент над кодом (линтер, рефакторинг) | готовый AST (`ast`, Roslyn, Tree-sitter) | регулярные выражения по тексту |
| формат с глубокой вложенностью (JSON, XML) | готовая библиотека | свой парсер |
| понятные сообщения об ошибках | ручной парсер, восстановление после ошибок | «invalid syntax» везде |

Сравнение с аналогами: Грамматики из [теории вычислений](../../../theory-of-computation/modules/07-context-free-languages/overview.ru.md) — то же, что EBNF здесь: контекстно-свободные правила и дерево разбора. Рекурсивный спуск сопоставим с рекурсивными функциями из [алгоритмов](../../../algorithms/modules/04-recursion-and-binary-search/overview.ru.md). Готовые деревья используют линтеры и форматировщики [Python](../../../python/overview.ru.md), а в [TypeScript](../../../typescript/overview.ru.md) компилятор отдаёт AST через API. Альтернативы ручному парсеру: генераторы (ANTLR, yacc), комбинаторы парсеров и PEG; они короче в описании, но дают менее точные сообщения об ошибках.

## Попробуйте сами

1. Добавьте в `shape`-тест выражение `not a == b`. Какое дерево получится?
2. Проверьте `ast.parse('a = 1 if x else 2 if y else 3')`. К какой стороне ветвится условное выражение?
3. Уберите `self.generic_visit(node)` из `visit_Call` и добавьте в `SOURCE` строку `x = log(eval(y))`. Что найдёт `Finder`?

<details>
<summary>Ответы</summary>

1. Получится `(Not (a Eq b))`: оператор `not` слабее сравнения, поэтому `a == b` собирается первым. Это следствие уровней правил: сравнение лежит глубже логического отрицания. Для вывода понадобится ветка `ast.UnaryOp` в `shape`, которая у `not` печатает `Not`.
2. Вправо: `2 if y else 3` целиком становится веткой `else` внешнего выражения, как в примере `a if b else c if d else e` из сценария. Правая ассоциативность тернарного оператора выражена структурой грамматики.
3. Вызов `log(...)` не `eval`, поэтому `visit_Call` на нём не продолжает обход, и вложенный `eval(y)` остаётся ненайденным; прежние два вызова находятся, так как до них дошёл обход через другие узлы. `NodeVisitor` спускается к потомкам только через `generic_visit`, его нужно вызывать явно.

</details>

## Итоги

- Парсер превращает токены в дерево по грамматике; запись грамматики в EBNF переводится в код почти один к одному.
- В рекурсивном спуске каждое правило — функция; вложенность выражений даёт сама рекурсия.
- Приоритет задают уровнями правил, ассоциативность — циклом (влево) или рекурсией (вправо).
- Дерево — основа инструментов: линтеры, форматировщики и рефакторинг работают по AST, а не по тексту.
- Хороший парсер сообщает позицию и причину ошибки и умеет продолжить разбор после неё.

**Дальше:** как выполнить построенное дерево напрямую — в [модуле 04](../04-tree-walking-interpreter/basics.ru.md).

## Связанные материалы

- [Обзор модуля](overview.ru.md), [продвинутая теория](advanced.ru.md)
- [Лексический анализ](../02-lexing/basics.ru.md), [конвейер компилятора](../01-pipeline-and-interpreters/basics.ru.md)

## Источники

- [Crafting Interpreters: Parsing Expressions](https://craftinginterpreters.com/parsing-expressions.html)
- [Crafting Interpreters: Statements and State](https://craftinginterpreters.com/statements-and-state.html)
- [Python: dataclasses](https://docs.python.org/3/library/dataclasses.html)
