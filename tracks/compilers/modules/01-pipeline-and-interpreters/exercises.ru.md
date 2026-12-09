---
title: "Конвейер компилятора и интерпретаторы: упражнения"
lang: ru
track: compilers
kind: module
doc: exercises
slug: 01-pipeline-and-interpreters
part: 4
tags: [compiler, interpreter, pipeline, ast, bytecode, jit, aot, transpiler, lexer, parser]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# Конвейер компилятора и интерпретаторы: упражнения

🌐 **Русский** · [English](exercises.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Подготовка

Решения 1 и 3 используют мини-язык из [основ](basics.ru.md):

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

## Упражнение 1 (🟢). Высота дерева

Напишите функцию `depth(node)`, возвращающую высоту AST: число узлов в самой длинной цепочке вложенных операций. Сравните `1 + 2 + 3 + 4` и `(1 + 2) + (3 + 4)`.

<details>
<summary>Подсказка</summary>

Число — высота 1. Для операции возьмите `1 +` максимум из высот операндов; для унарного минуса — `1 +` высота операнда.
</details>

<details>
<summary>Решение</summary>

```python
def depth(node):
    """The height of the AST: the longest chain of nested operations."""
    if node[0] == "num":
        return 1
    if node[0] == "neg":
        return 1 + depth(node[1])
    return 1 + max(depth(node[2]), depth(node[3]))


print(depth(parse(lex("1 + 2 + 3 + 4"))), depth(parse(lex("(1 + 2) + (3 + 4)"))))
```

```text
4 3
```

Левая ассоциативность превращает сумму четырёх слагаемых в «лесенку» высотой 4, а скобки делают дерево сбалансированным (высота 3).
</details>

## Упражнение 2 (🟡). Алгоритм сортировочной станции

Реализуйте `to_rpn(tokens)`: преобразование инфиксной записи (токены — строки) в обратную польскую запись. Результат для `2 + 3 * ( 4 - 1 )` должен совпасть с порядком инструкций байт-кода из [основ](basics.ru.md).

<details>
<summary>Подсказка</summary>

Числа сразу идут в выход. Оператор вытесняет из стека операторы с большим или равным приоритетом, затем сам кладётся в стек. Скобка `(` кладётся в стек, а `)` выталкивает всё до `(`.
</details>

<details>
<summary>Решение</summary>

```python
def to_rpn(tokens):
    """Shunting-yard: infix tokens (as strings) -> reverse Polish notation."""
    prec = {"+": 1, "-": 1, "*": 2, "/": 2}
    output, stack = [], []
    for token in tokens:
        if token.isdigit():
            output.append(token)
        elif token == "(":
            stack.append(token)
        elif token == ")":
            while stack[-1] != "(":
                output.append(stack.pop())
            stack.pop()                                   # discard the "("
        else:
            while stack and stack[-1] != "(" and prec[stack[-1]] >= prec[token]:
                output.append(stack.pop())                # operators of equal or higher precedence go first
            stack.append(token)
    return output + stack[::-1]


print(" ".join(to_rpn("2 + 3 * ( 4 - 1 )".split())))
```

```text
2 3 4 1 - * +
```

Порядок `2 3 4 1 - * +` совпадает с последовательностью `PUSH`/`BIN` из байт-кода: постфиксная запись — это и есть линеаризованное дерево.
</details>

## Упражнение 3 (🔴). Обратное преобразование: из AST в текст

Напишите `unparse(node)`, которая возвращает исходный текст по AST и ставит только необходимые скобки. `10 - (4 - 3)` скобки сохранить обязана, а `((7))` должно превратиться в `7`.

<details>
<summary>Подсказка</summary>

Передавайте вниз приоритет родителя. Скобки нужны, если приоритет узла ниже. Для правого операнда используйте приоритет на единицу выше (из-за левой ассоциативности).
</details>

<details>
<summary>Решение</summary>

```python
def unparse(node, parent_prec=0):
    """AST -> source text with only the parentheses that are really needed."""
    prec = {"+": 1, "-": 1, "*": 2, "/": 2}
    if node[0] == "num":
        return str(node[1])
    if node[0] == "neg":
        return "-" + unparse(node[1], 3)
    op = node[1]
    left = unparse(node[2], prec[op])
    right = unparse(node[3], prec[op] + 1)         # the right operand binds tighter: a - (b - c) needs parentheses
    text = f"{left} {op} {right}"
    return f"({text})" if prec[op] < parent_prec else text


for source in ["2 + 3 * (4 - 1)", "(1 + 2) * 3", "10 - (4 - 3)", "((7))"]:
    print(unparse(parse(lex(source))))
```

```text
2 + 3 * (4 - 1)
(1 + 2) * 3
10 - (4 - 3)
7
```

Скобки в `(1 + 2) * 3` и `10 - (4 - 3)` меняют структуру дерева, поэтому сохраняются; остальные избыточны и пропадают.
</details>

## Связанные материалы

- [Основы](basics.ru.md), [продвинутая теория](advanced.ru.md), [экспертная теория](expert.ru.md), [квиз](quiz.ru.md)
