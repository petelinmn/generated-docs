---
title: "Семантический анализ и типы"
lang: ru
track: compilers
kind: module
doc: overview
slug: 05-semantic-analysis-and-types
part: 2
levels: [1, 2, 3, 4]
tags: [semantic-analysis, symbol-table, type-checking, type-inference, unification, constant-folding, scope, static-typing]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# Семантический анализ и типы

🌐 **Русский** · [English](overview.en.md)

## Коротко

**Семантический анализ** проверяет то, что нельзя выразить грамматикой: объявлена ли переменная, подходят ли типы операндов, верно ли число аргументов у функции. Парсер принимает `x + "a"` как корректное выражение, а семантический анализатор отвергает его, потому что число и строка не складываются. Главные инструменты: **таблица символов** (symbol table: имя → сведения о нём, с областями видимости) и **система типов** (какие значения бывают и какие операции допустимы). Статическая проверка находит ошибки до запуска. **Вывод типов** (type inference) избавляет от ручных аннотаций, а оптимизации вроде **свёртки констант** опираются на ту же информацию о программе.

## Ключевые идеи

- Семантика — это «смысл» программы: имена, типы, области видимости; грамматика его не проверяет.
- Таблица символов — цепочка областей видимости: при выходе из блока имена блока исчезают.
- Статическая типизация проверяет типы до выполнения, динамическая — во время выполнения.
- Для каждого выражения вычисляется тип; операция допустима, если типы операндов ей подходят.
- Одна ошибка не должна порождать лавину: «ядовитый» тип `error` подавляет повторные сообщения.
- Вывод типов находит типы по использованию через **унификацию** (unification).
- Знание типов позволяет оптимизировать: свёртка констант, удаление мёртвого кода.

## Минимальный пример

Проверка имён и типов одним проходом: таблица символов хранит тип каждой переменной, а ошибки собираются в список.

```python
def check(program):
    """Names and types in one pass. Statements: ("let", name, expr), ("print", expr).
    Expressions: an int, ("str", text), a variable name, or ("+", left, right)."""
    symbols, errors = {}, []

    def type_of(expr):
        if isinstance(expr, int):
            return "int"
        if isinstance(expr, str):                            # a variable reference
            if expr not in symbols:
                errors.append(f"undeclared variable '{expr}'")
                return "error"
            return symbols[expr]
        if expr[0] == "str":
            return "str"
        left, right = type_of(expr[1]), type_of(expr[2])
        if "error" in (left, right):
            return "error"
        if left != right:
            errors.append(f"cannot add {left} and {right}")
            return "error"
        return left

    for statement in program:
        if statement[0] == "let":
            symbols[statement[1]] = type_of(statement[2])
        else:
            type_of(statement[1])
    return symbols, errors


program = [("let", "a", 1), ("let", "b", ("str", "x")), ("print", ("+", "a", "b")), ("print", "c"), ("print", ("+", "a", 2))]
print(check(program))
```

```text
({'a': 'int', 'b': 'str'}, ['cannot add int and str', "undeclared variable 'c'"])
```

Сложение `int` и `str` и обращение к необъявленной `c` найдены без выполнения программы, а последняя инструкция корректна. Полноценный проверщик типов для мини-языка с блоками и условиями разобран в [основах](basics.ru.md).

## Когда использовать и когда нет

- ✅ Языки с проверкой на этапе компиляции, линтеры, IDE с подсветкой ошибок.
- ✅ DSL, где ошибки в конфигурации дороже ошибок на этапе сборки.
- ❌ Для небольших скриптов проверка типов во время выполнения проще и достаточна.
- ❌ Полный вывод типов (Хиндли–Милнера) избыточен, если хватит локального вывода (как `var` в C#).

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | таблица символов, области видимости, проверка типов выражений и инструкций |
| [2. Продвинутая теория](advanced.ru.md) | вывод типов и унификация, свёртка констант |
| [3. Экспертная теория](expert.ru.md) | справочник систем типов, подвохи, вопросы с собеседований |
| 4. Самопроверка | [квиз](quiz.ru.md), [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не сгенерированы — `/learn compilers 05-semantic-analysis-and-types level 5` |
| 6. Тесты | пока не сгенерированы — `/learn compilers 05-semantic-analysis-and-types level 6` |

## Связанные материалы

- Пререквизиты: [синтаксический анализ](../03-parsing/overview.ru.md), [интерпретатор по дереву](../04-tree-walking-interpreter/overview.ru.md)
- Дальше: [байт-код и виртуальная машина](../06-bytecode-and-vm/overview.ru.md), [промежуточное представление](../07-intermediate-representation/overview.ru.md)
- В других треках: [система типов C#](../../../csharp/overview.ru.md)
