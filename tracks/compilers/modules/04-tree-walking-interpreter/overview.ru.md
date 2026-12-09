---
title: "Интерпретатор по дереву"
lang: ru
track: compilers
kind: module
doc: overview
slug: 04-tree-walking-interpreter
part: 1
levels: [1, 2, 3, 4]
tags: [interpreter, tree-walking, environment, scope, closure, visitor, evaluation, runtime-error]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# Интерпретатор по дереву

🌐 **Русский** · [English](overview.en.md)

## Коротко

**Интерпретатор по дереву** (tree-walking interpreter) выполняет программу, обходя её [AST](../03-parsing/overview.ru.md): для каждого узла — выражения или инструкции — есть кусок кода, который его вычисляет. Это самый простой способ получить работающий язык: нет ни байт-кода, ни машинного кода, а дерево от парсера используется как есть. Платой за простоту служит скорость: на каждый узел приходится вызов функции и динамический выбор нужного обработчика. Главные понятия реализации — **окружение** (environment, таблица переменных), **область видимости** (scope) и **замыкание** (closure).

## Ключевые идеи

- Значение выражения вычисляется рекурсивно: сначала операнды, потом операция.
- Инструкции выполняются ради эффекта: вывод, изменение переменных, переходы по условию и циклы.
- Переменные хранятся в **окружении** — цепочке словарей: блок открывает новое окружение со ссылкой на внешнее.
- Обработчик узла выбирается по его типу: цепочкой `if`, словарём или паттерном «посетитель» (visitor).
- Ошибки времени выполнения (деление на ноль, неизвестная переменная) — исключения интерпретатора, а не падение хост-языка.
- Замыкание — функция вместе с окружением, в котором она создана; без него нет лексической области видимости.
- Глубокая вложенность упирается в стек вызовов хост-языка; от бесконечных циклов защищает счётчик шагов.

## Минимальный пример

Обход дерева с `functools.singledispatch`: одна функция вычисляет значение, другая считает глубину, а классы узлов остались нетронутыми.

```python
from dataclasses import dataclass
from functools import singledispatch


@dataclass(frozen=True)
class Num:
    value: int


@dataclass(frozen=True)
class Add:
    left: object
    right: object


@dataclass(frozen=True)
class Mul:
    left: object
    right: object


@singledispatch
def evaluate(node):
    raise TypeError(f"unknown node {type(node).__name__}")


@evaluate.register
def _(node: Num):
    return node.value


@evaluate.register
def _(node: Add):
    return evaluate(node.left) + evaluate(node.right)


@evaluate.register
def _(node: Mul):
    return evaluate(node.left) * evaluate(node.right)


@singledispatch
def depth(node):                                   # a new operation: no node class was touched
    raise TypeError(f"unknown node {type(node).__name__}")


@depth.register
def _(node: Num):
    return 1


@depth.register(Add)
@depth.register(Mul)
def _(node):
    return 1 + max(depth(node.left), depth(node.right))


tree = Add(Num(1), Mul(Num(2), Add(Num(3), Num(4))))
print(evaluate(tree), depth(tree))
try:
    evaluate("oops")
except TypeError as error:
    print(error)
```

```text
15 4
unknown node str
```

Каждый обработчик отвечает за один тип узла и сам рекурсивно вызывает диспетчер для потомков. Полный интерпретатор мини-языка из [парсера](../03-parsing/overview.ru.md) с переменными, блоками и ошибками разобран в [основах](basics.ru.md).

## Когда использовать и когда нет

- ✅ Скриптовые языки, DSL, конфигурации с выражениями, прототип нового языка.
- ✅ Когда важны простота, отладка и быстрая разработка, а не скорость.
- ❌ Когда нужна высокая скорость: используют [байт-код и виртуальную машину](../06-bytecode-and-vm/overview.ru.md) или JIT.
- ❌ Для длинных вычислительных циклов дерево обходится заметно медленнее компиляции.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | вычисление выражений и инструкций, окружения и блоки, встроенные функции, ошибки |
| [2. Продвинутая теория](advanced.ru.md) | замыкания и лексическая область видимости, глубокая рекурсия, защита от зависаний |
| [3. Экспертная теория](expert.ru.md) | справочник, порядок вычисления, подвохи, вопросы с собеседований |
| 4. Самопроверка | [квиз](quiz.ru.md), [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не сгенерированы — `/learn compilers 04-tree-walking-interpreter level 5` |
| 6. Тесты | пока не сгенерированы — `/learn compilers 04-tree-walking-interpreter level 6` |

## Связанные материалы

- Пререквизиты: [синтаксический анализ](../03-parsing/overview.ru.md), [конвейер компилятора](../01-pipeline-and-interpreters/overview.ru.md)
- Дальше: [семантический анализ и типы](../05-semantic-analysis-and-types/overview.ru.md), [байт-код и виртуальная машина](../06-bytecode-and-vm/overview.ru.md)
- В других треках: [рекурсия](../../../algorithms/modules/04-recursion-and-binary-search/overview.ru.md)
