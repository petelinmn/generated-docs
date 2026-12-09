---
title: "Конвейер компилятора и интерпретаторы: продвинутая теория"
lang: ru
track: compilers
kind: module
doc: advanced
slug: 01-pipeline-and-interpreters
part: 2
tags: [compiler, interpreter, pipeline, ast, bytecode, jit, aot, transpiler, lexer, parser]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# Конвейер компилятора и интерпретаторы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Подготовка

Примеры используют код мини-языка из [основ](basics.ru.md):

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

## Модели выполнения

| Модель | Идея | Примеры |
|---|---|---|
| Интерпретатор по дереву | обходит AST на каждом запуске | учебные языки, ранние версии Ruby |
| Байт-код + виртуальная машина | компилирует в компактный набор инструкций и выполняет в цикле | CPython, Lua |
| AOT-компиляция | переводит в машинный код до запуска | C, C++, Rust, Go |
| JIT-компиляция | компилирует горячие участки в машинный код во время работы | JVM, .NET, JavaScript-движки |
| Транспиляция | переводит в другой язык высокого уровня | TypeScript → JavaScript |

Реальные системы комбинируют их: JVM и .NET компилируют исходный текст в промежуточный байт-код (IL), а затем исполняющая среда интерпретирует его и/или компилирует JIT-ом; .NET также умеет AOT ([платформа .NET](../../../csharp/modules/01-dotnet-platform/overview.ru.md)). Подробнее про байт-код — в модуле `06-bytecode-and-vm`, про JIT — в `10-jit`.

## Транспиляция

Транспилятор — компилятор, который выдаёт исходный код на другом языке. Тот же AST из `mini_lib`, но вывод — выражение Python:

```python
def to_python(node):
    """A transpiler: the same AST, but the output is source code of another language."""
    if node[0] == "num":
        return str(node[1])
    if node[0] == "neg":
        return f"(-{to_python(node[1])})"
    op = "//" if node[1] == "/" else node[1]       # the toy language divides integers
    return f"({to_python(node[2])} {op} {to_python(node[3])})"


tree = parse(lex("2 + 3 * (4 - 1)"))
source = to_python(tree)
print(source)
print(eval(source))
```

```text
(2 + (3 * (4 - 1)))
11
```

Результат `11` получен уже средствами Python. Все скобки поставлены явно, чтобы сохранить структуру дерева независимо от приоритетов целевого языка. Проблемы транспиляции: различия семантики (в примере деление целое, и в Python для него нужен `//`), сопоставление ошибок с исходным текстом (нужны карты исходного кода) и читаемость вывода.

## Front end и back end

Конвейер делят на две части с общим промежуточным представлением (IR) между ними. Передняя часть зависит от языка (лексер, парсер, типы), задняя — от целевой машины (выбор инструкций, регистры). Это позволяет строить `N` языков × `M` архитектур не `N×M`, а `N+M` компонентов: так устроен LLVM (модуль `08-code-generation`).

## Ошибки: где и как их находят

Три разные фазы дают три вида ошибок:

```python
import ast

for source in ["x = ", "x = undefined_name + 1", "x = 1 / 0"]:
    try:
        tree = ast.parse(source)                    # phase 1: syntax
    except SyntaxError:
        print(f"{source!r:28} -> SyntaxError, found before running anything")
        continue
    try:
        exec(compile(tree, "<demo>", "exec"), {})   # phase 2: execution
    except Exception as error:
        print(f"{source!r:28} -> {type(error).__name__} at run time")
```

```text
'x = '                       -> SyntaxError, found before running anything
'x = undefined_name + 1'     -> NameError at run time
'x = 1 / 0'                  -> ZeroDivisionError at run time
```

Синтаксическая ошибка находится при разборе, до запуска любого кода. Ошибки имён и деления на ноль в Python проявляются только при выполнении. В языках со статической типизацией многие из них переносятся в семантический анализ ([типы](../05-semantic-analysis-and-types/overview.ru.md)).

Хороший компилятор сообщает позицию (строка и столбец), показывает фрагмент кода и не останавливается на первой ошибке, а восстанавливается и продолжает разбор, чтобы показать несколько ошибок сразу.

## Лучшие практики

- Делайте этапы чистыми функциями «вход → выход»: так их проще тестировать по отдельности.
- Храните позиции в токенах и узлах AST, чтобы сообщения об ошибках были точными.
- Отделяйте дерево разбора от AST: разбор нужен грамматике, а последующим этапам нужна только суть программы.
- Начинайте с интерпретатора по дереву: он покажет семантику языка; байт-код и JIT добавляйте, когда понятна задача производительности.
- Тестируйте конвейер на таблице «исходный текст → ожидаемый результат или ошибка».

## Частые ошибки

- ❌ Один «большой» проход, где лексер, парсер и выполнение перемешаны → ✅ разделяйте этапы.
- ❌ Выбрасывать позиции токенов → ✅ храните строку и столбец.
- ❌ Оптимизировать раньше, чем язык работает → ✅ сначала корректность.
- ❌ Выводить код транспилятором без скобок и полагаться на приоритеты целевого языка → ✅ расставлять скобки явно.

## Сравнение с другими технологиями

- Генераторы парсеров (ANTLR, yacc/bison, PEG-библиотеки) строят парсер по описанию грамматики; ручной рекурсивный спуск (модуль `03-parsing`) проще отлаживать и даёт лучшие сообщения об ошибках.
- Готовые языковые инфраструктуры (Roslyn для C#, LLVM, модули `ast` и `dis` в Python) дают готовые этапы, которые можно использовать для анализа и преобразования кода.

## Связанные материалы

- [Основы](basics.ru.md), [экспертная теория](expert.ru.md)
- [Платформа .NET](../../../csharp/modules/01-dotnet-platform/overview.ru.md), [ассемблер и вызовы](../../../computer-architecture/modules/04-assembly-and-calls/overview.ru.md)

## Источники

- [Crafting Interpreters: A Map of the Territory](https://craftinginterpreters.com/a-map-of-the-territory.html)
- [LLVM: The Architecture of Open Source Applications](https://aosabook.org/en/v1/llvm.html)
- [Python: dis](https://docs.python.org/3/library/dis.html)
