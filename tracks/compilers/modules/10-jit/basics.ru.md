---
title: "JIT-компиляция: основы"
lang: ru
track: compilers
kind: module
doc: basics
slug: 10-jit
part: 3
tags: [jit, tiered-compilation, speculative-optimization, deoptimization, inline-cache, on-stack-replacement, profile-guided-optimization, llvm]
versions: "Python 3.12+ (examples run on CPython 3.14.11); llvmlite 0.50 (LLVM 22.1)"
status: draft
updated: 2026-12-10
---

# JIT-компиляция: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [интерпретатор по дереву](../04-tree-walking-interpreter/basics.ru.md), [байт-код и VM](../06-bytecode-and-vm/basics.ru.md) · **Время:** ~1,5 ч

## Зачем компилировать во время выполнения

У [интерпретатора](../04-tree-walking-interpreter/basics.ru.md) есть постоянные накладные расходы: на каждом шаге он выясняет, что делать, — какой узел дерева или какая команда байт-кода перед ним. AOT-компилятор (ahead-of-time) убирает эти расходы, но компилирует всё заранее и ничего не знает о том, как программа будет работать. JIT-компилятор совмещает подходы:

| | Интерпретатор | AOT | JIT |
|---|---|---|---|
| Старт | мгновенный | мгновенный (код готов) | быстрый, но код медленный до прогрева |
| Пиковая скорость | низкая | высокая | высокая, иногда выше AOT |
| Знает типы и частоты во время выполнения | да, но не использует | нет | да, и использует |
| Цена | медленно всегда | долгая сборка, большой бинарник | время компиляции и память во время работы |

Главная мысль JIT — **платить за компиляцию только там, где она окупится**. Большая часть кода программы выполняется редко, и её дешевле интерпретировать. Малая часть, горячие циклы и функции, выполняется почти всё время, и её стоит компилировать как следует.

## Интерпретатор

Возьмём выражения из [модуля про промежуточное представление](../07-intermediate-representation/basics.ru.md) и интерпретатор по дереву:

```python
import operator

OPS = {"+": operator.add, "-": operator.sub, "*": operator.mul, "<": operator.lt}


def evaluate(node, env):
    """Tree-walking interpreter for expressions: ("num", n) ("var", name) (op, left, right)."""
    kind = node[0]
    if kind == "num":
        return node[1]
    if kind == "var":
        return env[node[1]]
    return OPS[kind](evaluate(node[1], env), evaluate(node[2], env))


poly = ("+", ("*", ("var", "x"), ("var", "x")), ("+", ("*", ("num", 3), ("var", "x")), ("num", 1)))
print(evaluate(poly, {"x": 4}))
```

```text
29
```

При каждом вызове интерпретатор сравнивает `kind` со строками, ищет операцию в словаре, рекурсивно спускается и создаёт словарь `env`. Сама арифметика — малая доля этой работы.

## Компиляция во время выполнения

Наш «JIT» генерирует исходный код Python для выражения и компилирует его встроенным `compile` в байт-код CPython. Целевой язык здесь — байт-код, а не машинный код, но принцип тот же: перевести один раз, выполнять много раз без разбора дерева.

```python
def to_source(node):
    kind = node[0]
    if kind == "num":
        return repr(node[1])
    if kind == "var":
        return node[1]
    return f"({to_source(node[1])} {kind} {to_source(node[2])})"


def compile_expr(node, params):
    """JIT step: generate Python source, compile it to bytecode once, return a function."""
    source = f"def jitted({', '.join(params)}):\n    return {to_source(node)}\n"
    namespace = {}
    exec(compile(source, "<jit>", "exec"), namespace)
    return namespace["jitted"], source


fn, source = compile_expr(poly, ["x"])
print(source, end="")
print(fn(4))
```

```text
def jitted(x):
    return ((x * x) + ((3 * x) + 1))
29
```

Генерация исходного текста и `exec` — приём, которым пользуются настоящие библиотеки: `dataclasses` и `namedtuple` так создают методы. Шаблонизаторы вроде Jinja2 так же компилируют шаблоны в код Python.

## Счётчики и порог

JIT не компилирует сразу: большинство функций вызывается раз-другой, и компиляция их не окупит. Среда выполнения **считает вызовы** и компилирует функцию, когда счётчик доходит до **порога** (threshold). Этот механизм — основа многоуровневой компиляции:

```python
class TieredFunction:
    """Interpret until the call count reaches the threshold, then compile and switch."""
    def __init__(self, node, params, threshold=3):
        self.node, self.params, self.threshold = node, params, threshold
        self.calls, self.compiled = 0, None

    def __call__(self, *args):
        self.calls += 1
        if self.compiled:
            return "compiled", self.compiled(*args)
        if self.calls >= self.threshold:              # hot: pay the compilation cost once
            self.compiled, _ = compile_expr(self.node, self.params)
        return "interpreted", evaluate(self.node, dict(zip(self.params, args)))


f = TieredFunction(poly, ["x"])
for x in range(5):
    print(x, f(x))
```

```text
0 ('interpreted', 1)
1 ('interpreted', 5)
2 ('interpreted', 11)
3 ('compiled', 19)
4 ('compiled', 29)
```

На третьем вызове функция стала горячей: она ещё раз выполнилась интерпретатором, а со следующего вызова работает скомпилированная версия. В настоящих средах так же: .NET сначала выдаёт быстрый неоптимизированный код (Tier 0), V8 — интерпретирует байт-код Ignition, HotSpot — интерпретирует байт-код JVM. Конкретные уровни и пороги — в [экспертной теории](expert.ru.md).

## Прогрев

Сравним скорость:

```python
import timeit

interpreted = timeit.timeit(lambda: evaluate(poly, {"x": 4}), number=200_000)
compiled = timeit.timeit(lambda: fn(4), number=200_000)
print("compiled is more than 5x faster:", interpreted / compiled > 5)
```

```text
compiled is more than 5x faster: True
```

На машине, где запускались примеры, разница была около 13 раз, у вас число будет другим. Это и есть **прогрев** (warm-up): первые вызовы медленные, потом программа ускоряется. Отсюда два практических следствия:

- **бенчмарк** должен сначала прогреть код, иначе он измерит интерпретатор и саму компиляцию. BenchmarkDotNet, JMH и `pyperf` делают это сами;
- **время старта** у JIT-языков хуже, чем у AOT: первые запросы к только что запущенному серверу обрабатываются медленнее.

## Типичные ошибки новичков

- ❌ Считать, что JIT компилирует всю программу при запуске → ✅ он компилирует по требованию и обычно только горячие функции.
- ❌ Измерять производительность по первому вызову → ✅ сначала прогрев, потом замер.
- ❌ Думать, что JIT всегда медленнее AOT → ✅ он видит реальные типы и частоты и может оптимизировать смелее.
- ❌ Путать JIT с интерпретатором байт-кода → ✅ интерпретатор выполняет байт-код, JIT переводит его в машинный код.

## Связанные материалы

- [Обзор модуля](overview.ru.md), [продвинутая теория](advanced.ru.md)
- [Конвейер компилятора: AOT и JIT](../01-pipeline-and-interpreters/advanced.ru.md)
- [C#: платформа .NET](../../../csharp/modules/01-dotnet-platform/overview.ru.md) — JIT и Native AOT в .NET
- [C#: BenchmarkDotNet](../../../csharp/libraries/benchmarkdotnet/overview.ru.md) — прогрев в бенчмарках

## Источники

- [Wikipedia: Just-in-time compilation](https://en.wikipedia.org/wiki/Just-in-time_compilation)
- [Python: Built-in functions — compile](https://docs.python.org/3/library/functions.html#compile)
- [Microsoft: Tiered compilation (runtime configuration)](https://learn.microsoft.com/en-us/dotnet/core/runtime-config/compilation)
- [V8: Launching Ignition and TurboFan](https://v8.dev/blog/launching-ignition-and-turbofan)
