---
title: "Конвейер компилятора и интерпретаторы: основы"
lang: ru
track: compilers
kind: module
doc: basics
slug: 01-pipeline-and-interpreters
part: 1
tags: [compiler, interpreter, pipeline, ast, bytecode, jit, aot, transpiler, lexer, parser]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# Конвейер компилятора и интерпретаторы: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** уверенное программирование, рекурсия · **Время:** ~1,5 ч

## Что такое компилятор и интерпретатор

- **Компилятор** читает программу целиком и производит другую программу: машинный код, байт-код или текст на другом языке. Результат запускают отдельно.
- **Интерпретатор** читает программу и сразу выполняет её, не создавая отдельного результата.

Разница в том, *когда* происходит работа. На практике многие системы объединяют оба подхода: CPython компилирует исходный текст в байт-код и интерпретирует его в виртуальной машине; Java компилирует в байт-код, а JVM интерпретирует и компилирует горячие участки в машинный код «на лету» (JIT).

## Этапы конвейера

| Этап | Вход → выход | Что делает |
|---|---|---|
| Лексический анализ (lexing) | текст → токены | делит текст на слова языка: числа, имена, операторы |
| Синтаксический анализ (parsing) | токены → AST | строит дерево по грамматике языка |
| Семантический анализ | AST → AST с типами и именами | проверяет смысл: объявлены ли имена, совпадают ли типы |
| Промежуточное представление и оптимизации | AST → IR | упрощает и ускоряет программу независимо от целевой машины |
| Генерация кода | IR → машинный код или байт-код | выбирает инструкции целевой машины |
| Выполнение | код → результат | процессор или виртуальная машина |

**Токен** — наименьший значащий кусок текста (число `42`, оператор `+`, имя `x`). **AST** (abstract syntax tree, абстрактное синтаксическое дерево) — дерево, в котором узлы — операции, а листья — значения, а скобки и пробелы уже отброшены.

## Мини-язык: полный конвейер за 70 строк

Дальше используется маленький язык арифметики: целые числа, `+ - * /`, скобки и унарный минус. Код ниже — весь конвейер: лексер, парсер, интерпретатор по дереву, компилятор в байт-код стековой машины и сама машина. Его части подробно разбираются в следующих модулях трека.

```python
import re


def lex(text):
    """Source text -> list of tokens (numbers and one-character operators)."""
    tokens = []
    for number, op in re.findall(r"\s*(?:(\d+)|(.))", text):
        if number:
            tokens.append(("NUM", int(number)))
        elif op:
            tokens.append(("OP", op))
    return tokens


def parse(tokens):
    """Tokens -> AST. Precedence comes from the grammar levels: expr -> term -> factor."""
    pos = 0

    def peek():
        return tokens[pos] if pos < len(tokens) else (None, None)

    def take():
        nonlocal pos
        pos += 1
        return tokens[pos - 1]

    def expr():
        node = term()
        while peek() in (("OP", "+"), ("OP", "-")):
            node = ("bin", take()[1], node, term())
        return node

    def term():
        node = factor()
        while peek() in (("OP", "*"), ("OP", "/")):
            node = ("bin", take()[1], node, factor())
        return node

    def factor():
        kind, value = take()
        if kind == "NUM":
            return ("num", value)
        if (kind, value) == ("OP", "("):
            node = expr()
            take()                                   # the closing parenthesis
            return node
        if (kind, value) == ("OP", "-"):
            return ("neg", factor())
        raise SyntaxError(f"unexpected token {value!r}")

    return expr()


OPS = {"+": lambda a, b: a + b, "-": lambda a, b: a - b, "*": lambda a, b: a * b, "/": lambda a, b: a // b}


def evaluate(node):
    """Tree-walking interpreter: walks the AST every time it runs."""
    if node[0] == "num":
        return node[1]
    if node[0] == "neg":
        return -evaluate(node[1])
    return OPS[node[1]](evaluate(node[2]), evaluate(node[3]))


def compile_stack(node, code=None):
    """AST -> flat list of stack-machine instructions (post-order traversal)."""
    code = [] if code is None else code
    if node[0] == "num":
        code.append(("PUSH", node[1]))
    elif node[0] == "neg":
        compile_stack(node[1], code)
        code.append(("NEG", None))
    else:
        compile_stack(node[2], code)
        compile_stack(node[3], code)
        code.append(("BIN", node[1]))
    return code


def run_vm(code):
    """A stack virtual machine: one loop over the instructions."""
    stack = []
    for op, arg in code:
        if op == "PUSH":
            stack.append(arg)
        elif op == "NEG":
            stack.append(-stack.pop())
        else:
            b, a = stack.pop(), stack.pop()
            stack.append(OPS[arg](a, b))
    return stack[0]
```

Прогон полного конвейера на выражении `2 + 3 * (4 - 1)`:

```python
source = "2 + 3 * (4 - 1)"
tokens = lex(source)
tree = parse(tokens)
code = compile_stack(tree)
print(tokens)
print(tree)
print(code)
print("interpreted:", evaluate(tree), "| on the VM:", run_vm(code))
```

```text
[('NUM', 2), ('OP', '+'), ('NUM', 3), ('OP', '*'), ('OP', '('), ('NUM', 4), ('OP', '-'), ('NUM', 1), ('OP', ')')]
('bin', '+', ('num', 2), ('bin', '*', ('num', 3), ('bin', '-', ('num', 4), ('num', 1))))
[('PUSH', 2), ('PUSH', 3), ('PUSH', 4), ('PUSH', 1), ('BIN', '-'), ('BIN', '*'), ('BIN', '+')]
interpreted: 11 | on the VM: 11
```

Токены — плоский список; дерево показывает, что умножение вложено глубже и выполняется раньше сложения; байт-код — это обход дерева «сначала операнды, потом операция» (постфиксный порядок), а стековая машина кладёт значения в стек и применяет операции к верхним двум. Интерпретатор и виртуальная машина дают одно значение 11.

## Приоритет операций приходит из грамматики

Парсер в `mini_lib` устроен по уровням: `expr` (сложение и вычитание) вызывает `term` (умножение и деление), который вызывает `factor` (числа, скобки, минус). Чем глубже уровень, тем плотнее он «связывает» операнды. Наивное вычисление слева направо ошибается:

```python
def left_to_right(tokens):
    """A naive evaluator that ignores precedence."""
    result = tokens[0][1]
    for i in range(1, len(tokens), 2):
        result = OPS[tokens[i][1]](result, tokens[i + 1][1])
    return result


tokens = lex("2 + 3 * 4")
print("naive:", left_to_right(tokens), "| grammar-based:", evaluate(parse(tokens)))
```

```text
naive: 20 | grammar-based: 14
```

Ответ 14 правильный: умножение вычисляется внутри `term`, раньше сложения.

## Компилировать один раз, выполнять много раз

Интерпретатор, который разбирает текст при каждом запуске, повторяет одну и ту же работу. Если программу выполняют много раз, анализ выгодно сделать однократно:

```python
parses = 0


def parse_counted(tokens):
    global parses
    parses += 1
    return parse(tokens)


source, runs = "2 + 3 * (4 - 1)", 1000

for _ in range(runs):                              # naive: analyse the source again on every run
    evaluate(parse_counted(lex(source)))
print("re-analysing every run:", parses, "parses")

parses = 0
code = compile_stack(parse_counted(lex(source)))   # compile once...
for _ in range(runs):
    run_vm(code)                                   # ...run many times
print("compile once:", parses, "parse")
```

```text
re-analysing every run: 1000 parses
compile once: 1 parse
```

На этой идее строятся байт-код и компиляция: дорогая подготовка выносится из горячего пути.

## Конвейер реального языка

Python содержит те же этапы и даёт к ним доступ из стандартной библиотеки: `tokenize` (токены), `ast` (дерево), `compile` (код) и `exec` (выполнение):

```python
import ast
import io
import tokenize

source = "x = 1 + 2"
print([tokenize.tok_name[t.type] for t in tokenize.generate_tokens(io.StringIO(source).readline)])
print(ast.dump(ast.parse(source)))
code = compile(source, "<demo>", "exec")        # AST -> bytecode in a code object
namespace = {}
exec(code, namespace)                           # the bytecode runs on CPython's virtual machine
print(namespace["x"], code.co_consts)
```

```text
['NAME', 'OP', 'NUMBER', 'OP', 'NUMBER', 'NEWLINE', 'ENDMARKER']
Module(body=[Assign(targets=[Name(id='x', ctx=Store())], value=BinOp(left=Constant(value=1), op=Add(), right=Constant(value=2)))], type_ignores=[])
3 (3, None)
```

Строка `x = 1 + 2` разбита на имя, оператор, числа и конец строки. Дерево показывает присваивание, в правой части которого сложение двух констант. Результат компиляции `co_consts` содержит уже `3`: компилятор заранее вычислил `1 + 2` (свёртка констант, см. [оптимизации](../07-intermediate-representation/overview.ru.md)). Вывод проверен на Python 3.10; содержимое байт-кода и некоторые подробности от версии к версии меняются.

## Типичные ошибки новичков

- ❌ Считать, что «интерпретируемый язык» не имеет компиляции → ✅ почти все интерпретаторы сначала строят дерево или байт-код.
- ❌ Вычислять выражение слева направо без грамматики → ✅ приоритет задаёт структура парсера.
- ❌ Писать разбор регулярными выражениями для вложенных конструкций → ✅ скобки требуют рекурсии (см. [контекстно-свободные языки](../../../theory-of-computation/modules/07-context-free-languages/overview.ru.md)).
- ❌ Смешивать «быстро компилируется» и «быстро выполняется» → ✅ это независимые свойства.

## Связанные материалы

- [Обзор модуля](overview.ru.md), [продвинутая теория](advanced.ru.md)
- [Рекурсия](../../../algorithms/modules/04-recursion-and-binary-search/overview.ru.md), [платформа .NET](../../../csharp/modules/01-dotnet-platform/overview.ru.md)

## Источники

- [Crafting Interpreters](https://craftinginterpreters.com/contents.html)
- [Python: модуль ast](https://docs.python.org/3/library/ast.html)
- [Python: модуль tokenize](https://docs.python.org/3/library/tokenize.html)
- [Python: встроенная функция compile](https://docs.python.org/3/library/functions.html#compile)
