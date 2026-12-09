---
title: "Интерпретатор по дереву: продвинутая теория"
lang: ru
track: compilers
kind: module
doc: advanced
slug: 04-tree-walking-interpreter
part: 2
tags: [interpreter, tree-walking, environment, scope, closure, visitor, evaluation, runtime-error]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# Интерпретатор по дереву: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Замыкания и лексическая область видимости

Если в язык добавить функции как значения, возникает вопрос: в каком окружении выполнять тело функции? **Лексическая** (статическая) область видимости отвечает: в том, где функция **определена**. Для этого при создании функции запоминают окружение — получается **замыкание** (closure): код плюс ссылка на окружение. **Динамическая** область видимости использует окружение в месте **вызова**.

Мини-интерпретатор на кортежах с переключателем между двумя режимами:

```python
# Tuple AST: ("num", n) ("var", name) ("add", a, b) ("fn", param, body)
#            ("call", f, arg) ("let", name, value, body)
def evaluate(node, env, lexical=True):
    kind = node[0]
    if kind == "num":
        return node[1]
    if kind == "var":
        return env[node[1]]
    if kind == "add":
        return evaluate(node[1], env, lexical) + evaluate(node[2], env, lexical)
    if kind == "let":
        value = evaluate(node[2], env, lexical)
        return evaluate(node[3], {**env, node[1]: value}, lexical)
    if kind == "fn":
        return ("closure", node[1], node[2], env)            # capture the defining environment
    if kind == "call":
        _, param, body, captured = evaluate(node[1], env, lexical)
        argument = evaluate(node[2], env, lexical)
        base = captured if lexical else env                   # lexical: where defined; dynamic: where called
        return evaluate(body, {**base, param: argument}, lexical)
    raise ValueError(kind)


# let x = 1 in let f = fn y -> x + y in let x = 10 in f(2)
program = ("let", "x", ("num", 1),
           ("let", "f", ("fn", "y", ("add", ("var", "x"), ("var", "y"))),
            ("let", "x", ("num", 10),
             ("call", ("var", "f"), ("num", 2)))))
```

Программа `let x = 1 in let f = fn y -> x + y in let x = 10 in f(2)`:

```python
print("lexical scope:", evaluate(program, {}, lexical=True))
print("dynamic scope:", evaluate(program, {}, lexical=False))
```

```text
lexical scope: 3
dynamic scope: 12
```

При лексической области видимости `f` видит `x = 1`, потому что именно такой `x` был на момент определения, поэтому результат 3. При динамической функция берёт `x` из места вызова и получает 12. Почти все современные языки лексические: код можно понять, не зная, откуда его вызовут.

## Визитор и диспетчеризация

Способов выбрать обработчик узла несколько:

| Способ | Плюсы | Минусы |
|---|---|---|
| цепочка `if isinstance` | просто, видно всё | растёт, медленно на длинных цепочках |
| словарь «тип → функция» | быстро, расширяемо | нужно регистрировать вручную |
| `getattr` по имени класса (как в [основах](basics.ru.md)) | один метод на узел | опечатка в имени видна только при выполнении |
| `functools.singledispatch` ([обзор](overview.ru.md)) | операции добавляются снаружи узлов | диспетчеризация по первому аргументу |
| метод `accept` в самом узле (классический visitor) | типобезопасно в статических языках | узлы знают обо всех операциях |

Это проявление «проблемы выражений» (expression problem): легко добавить либо новую операцию над узлами, либо новый тип узла, но не оба сразу без дополнительных приёмов.

## Глубокая рекурсия

Интерпретатор вычисляет вложенное выражение рекурсивно, а значит использует стек вызовов хост-языка. Выражение, вложенное на тысячи уровней, переполняет его:

```python
def nested(depth):
    tree = ("num", 1)
    for _ in range(depth):
        tree = ("add", tree, ("num", 1))                # left-nested: ((1 + 1) + 1) + ...
    return tree


def evaluate_recursive(node):
    if node[0] == "num":
        return node[1]
    return evaluate_recursive(node[1]) + evaluate_recursive(node[2])


def evaluate_iterative(root):
    """The same evaluation with an explicit stack instead of the Python call stack."""
    values, work = [], [(root, False)]
    while work:
        node, ready = work.pop()
        if node[0] == "num":
            values.append(node[1])
        elif ready:
            right, left = values.pop(), values.pop()
            values.append(left + right)
        else:
            work += [(node, True), (node[2], False), (node[1], False)]
    return values[0]


tree = nested(5000)
try:
    evaluate_recursive(tree)
except RecursionError:
    print("recursive: RecursionError")
print("iterative:", evaluate_iterative(tree))
```

```text
recursive: RecursionError
iterative: 5001
```

Рекурсивный вариант падает с `RecursionError`, а итеративный с явным стеком справляется с 5000 уровней. На практике глубину ограничивают явно и сообщают об ошибке («слишком глубоко вложено») или переписывают обход с явным стеком (см. [упражнения](exercises.ru.md)).

## Производительность

Интерпретатор по дереву платит за каждый узел: вызов функции, динамический выбор обработчика, обращение к словарям окружений. Типичные улучшения, от простого к сложному:

- заменить поиск по именам индексами слотов, посчитанными заранее (разрешение переменных);
- «компилировать» дерево в замыкания хост-языка: каждый узел превращается в готовую функцию;
- перейти к [байт-коду и виртуальной машине](../06-bytecode-and-vm/overview.ru.md).

> ⚠️ Проверить: относительная скорость этих подходов зависит от языка и реализации; чисел в материале нет намеренно.

## Лучшие практики

- Копите вывод в списке и возвращайте его: интерпретатор становится тестируемым.
- Ошибки языка и баги интерпретатора — разные исключения.
- Ставьте предел шагов и глубины рекурсии для кода, которому нельзя доверять.
- Разрешайте имена один раз до выполнения (см. [семантический анализ](../05-semantic-analysis-and-types/overview.ru.md)), а не при каждом обращении.

## Частые ошибки

- ❌ Функция вычисляется в окружении вызова → ✅ запоминать окружение определения.
- ❌ Копировать окружение при создании замыкания, и изменения не видны → ✅ хранить ссылку на окружение.
- ❌ Рекурсивный обход без предела глубины → ✅ счётчик глубины или явный стек.

## Связанные материалы

- [Основы](basics.ru.md), [экспертная теория](expert.ru.md)
- [Конвейер компилятора](../01-pipeline-and-interpreters/advanced.ru.md), [рекурсия](../../../algorithms/modules/04-recursion-and-binary-search/overview.ru.md)

## Источники

- [Crafting Interpreters: Closures](https://craftinginterpreters.com/closures.html)
- [Crafting Interpreters: Resolving and Binding](https://craftinginterpreters.com/resolving-and-binding.html)
- [Python: Execution model — naming and binding](https://docs.python.org/3/reference/executionmodel.html#naming-and-binding)
