---
title: "Конвейер компилятора и интерпретаторы: квиз"
lang: ru
track: compilers
kind: module
doc: quiz
slug: 01-pipeline-and-interpreters
part: 4
tags: [compiler, interpreter, pipeline, ast, bytecode, jit, aot, transpiler, lexer, parser]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# Конвейер компилятора и интерпретаторы: квиз

🌐 **Русский** · [English](quiz.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · **4. Квиз**

## Подготовка

Для вопросов с кодом нужен мини-язык из [основ](basics.ru.md):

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

## 🟢 Базовые

**1.** Что делает лексер?

- A. Строит дерево по грамматике
- B. Делит текст на токены
- C. Проверяет типы
- D. Генерирует машинный код

<details>
<summary>Ответ</summary>

**B.** Дерево строит парсер (A), типы проверяет семантический анализ (C), код генерирует back end (D). См. [основы](basics.ru.md).
</details>

**2.** Что выведет код?

```python
print(lex("12+ 3*(4)"))
```

```text
[('NUM', 12), ('OP', '+'), ('NUM', 3), ('OP', '*'), ('OP', '('), ('NUM', 4), ('OP', ')')]
```

<details>
<summary>Ответ</summary>

Пробелы пропускаются, числа и операторы становятся токенами: `12`, `+`, `3`, `*`, `(`, `4`, `)`. См. [основы](basics.ru.md).
</details>

**3.** Какое утверждение о CPython верно?

- A. Он не компилирует код
- B. Он компилирует исходный текст в байт-код и выполняет его в виртуальной машине
- C. Он выдаёт машинный код до запуска
- D. Он только транспилирует в C

<details>
<summary>Ответ</summary>

**B.** См. [основы](basics.ru.md).
</details>

**4.** Что выведет код и что показывает результат?

```python
print(compile_stack(parse(lex("1 + 2 * 3"))))
```

```text
[('PUSH', 1), ('PUSH', 2), ('PUSH', 3), ('BIN', '*'), ('BIN', '+')]
```

<details>
<summary>Ответ</summary>

Операнды кладутся в стек раньше операции: сначала `1`, затем `2` и `3`, потом `*` применяется к двум верхним, затем `+`. Умножение выполняется раньше сложения благодаря структуре дерева. См. [основы](basics.ru.md).
</details>

**5.** Чем AST отличается от дерева разбора?

<details>
<summary>Ответ</summary>

AST хранит только суть программы без скобок и служебных символов; дерево разбора отражает все применённые правила грамматики. См. [основы](basics.ru.md).
</details>

## 🟡 Продвинутые

**6.** Что показывает результат?

```python
print(parse(lex("-(1 + 2) * 3")))
```

```text
('bin', '*', ('neg', ('bin', '+', ('num', 1), ('num', 2))), ('num', 3))
```

<details>
<summary>Ответ</summary>

Унарный минус применяется ко всей сумме в скобках (`neg` над `bin +`), а затем результат умножается на 3: унарный минус связывает сильнее умножения. См. [основы](basics.ru.md).
</details>

**7.** Какое преимущество даёт байт-код перед интерпретатором по дереву?

- A. Не требует компиляции
- B. Разбор и анализ делаются один раз, выполнение идёт по плоскому списку инструкций
- C. Устраняет синтаксические ошибки
- D. Делает язык статически типизированным

<details>
<summary>Ответ</summary>

**B.** Пример `reuse` показал 1000 разборов против одного. См. [основы](basics.ru.md).
</details>

**8.** Какие из примеров — транспиляция? (несколько верных)

- A. TypeScript → JavaScript
- B. Java → байт-код JVM
- C. Мини-язык → выражение Python
- D. C → машинный код

<details>
<summary>Ответ</summary>

**A и C.** Результат — исходный код на другом высокоуровневом языке. B и D — компиляция в низкоуровневое представление. См. [продвинутую теорию](advanced.ru.md).
</details>

**9.** Почему front end и back end разделяют общим промежуточным представлением?

<details>
<summary>Ответ</summary>

`N` языков и `M` архитектур дают `N + M` компонентов вместо `N × M`. См. [продвинутую теорию](advanced.ru.md).
</details>

**10.** `x = undefined_name + 1` — какая это ошибка в Python и когда она обнаруживается?

<details>
<summary>Ответ</summary>

`NameError` во время выполнения: синтаксис верен, поэтому разбор проходит. См. [продвинутую теорию](advanced.ru.md).
</details>

## 🔴 Экспертные

**11.** Как получить левую ассоциативность в рекурсивном спуске и что будет при рекурсии вправо?

<details>
<summary>Ответ</summary>

Цикл на уровне: накопленное левое дерево становится левым операндом нового узла (`(10 - 4) - 3 = 3`). Рекурсия вправо даст `10 - (4 - 3) = 9`, что неверно для вычитания. См. [экспертную теорию](expert.ru.md).
</details>

**12.** Чем отличаются результаты `(0 - 7) / 2` в Python-стиле и в C-стиле?

<details>
<summary>Ответ</summary>

Python округляет вниз (`-4`), C усекает к нулю (`-3`). Это нужно фиксировать в спецификации языка. См. [экспертную теорию](expert.ru.md).
</details>

**13.** В чём компромисс между AOT и JIT?

<details>
<summary>Ответ</summary>

AOT: быстрый старт и предсказуемость, но нет оптимизаций по реальному профилю. JIT: оптимизации по фактическому поведению, но прогрев, память и сложность. См. [экспертную теорию](expert.ru.md).
</details>

## Связанные материалы

- [Основы](basics.ru.md), [продвинутая теория](advanced.ru.md), [экспертная теория](expert.ru.md), [упражнения](exercises.ru.md)

## Источники

- [Crafting Interpreters](https://craftinginterpreters.com/contents.html)
- [Python: модуль ast](https://docs.python.org/3/library/ast.html)
