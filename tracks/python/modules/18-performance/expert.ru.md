---
title: "Производительность: экспертная теория"
lang: ru
track: python
kind: module
doc: expert
slug: 18-performance
part: 3
tags: [performance,profiling,benchmarking,tracemalloc,numpy,jit]
versions: "Python 3.15 (sampling profiler, JIT); most of it 3.11+"
status: draft
updated: 2026-12-04
---

# Производительность: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Примеры запускались на Python 3.15.2 (официальная сборка для Windows).

## Справочник

| Инструмент | Что измеряет | Накладные расходы |
|---|---|---|
| `time.perf_counter` | интервал | нет |
| `timeit` | фрагмент кода | нет |
| `cProfile` / `profiling.tracing` | вызовы функций, точные счётчики | высокие |
| `profiling.sampling` (3.15), py-spy | стеки по выборке, подключение к процессу | низкие |
| `tracemalloc` | выделения памяти по строкам | средние |
| `-X importtime` | время импорта | нет |
| `pyperf`, `pytest-benchmark` | статистически корректные бенчмарки | — |

| Ускорение | Когда | Цена |
|---|---|---|
| Алгоритм, структура данных | всегда первым делом | — |
| Встроенные функции, `itertools`, `collections` | циклы на Python | почти нет |
| Кэширование | повторные вызовы | память, инвалидация |
| NumPy / pandas / Polars | массивы чисел, таблицы | зависимость |
| Numba | числовые циклы | JIT-компиляция, подмножество Python |
| Cython, mypyc | горячие модули | шаг сборки |
| Rust (PyO3, maturin), C | максимальная скорость | другой язык |
| Процессы, free-threading | CPU-задачи на всех ядрах | см. [15](../15-concurrency/overview.ru.md) |

## Внутреннее устройство

### Специализирующий интерпретатор

```python
import dis


def add_all(xs: list[int]) -> int:
    total = 0
    for x in xs:
        total = total + x
    return total


for _ in range(100):
    add_all(list(range(100)))          # warm up: the interpreter specializes instructions
ops = {i.opname for i in dis.get_instructions(add_all, adaptive=True)}
print(sorted(op for op in ops if "INT" in op or "LIST" in op or "RANGE" in op))
```

```text
['BINARY_OP_ADD_INT', 'FOR_ITER_LIST', 'LOAD_SMALL_INT']
```

С Python 3.11 (PEP 659) интерпретатор наблюдает за типами и заменяет «прогретые» инструкции специализированными: сложение двух `int`, цикл по `list`, загрузка атрибута из слота. Если тип меняется, инструкция возвращается к общей версии. Поэтому однотипные данные в горячем коде быстрее смешанных.

### JIT

```python
import sys

print("JIT available:", sys._jit.is_available(), "| enabled:", sys._jit.is_enabled())
```

```text
JIT available: True | enabled: False
```

```console
$ PYTHON_JIT=1 python -c "import sys; print(sys._jit.is_enabled())"
True
```

Экспериментальный JIT (PEP 744, с 3.13) компилирует горячие цепочки специализированных инструкций в машинный код. В официальной сборке 3.15 для Windows он собран, но выключен; включается переменной `PYTHON_JIT=1`. Выигрыш пока невелик и зависит от нагрузки — измеряйте.

### Почему Python медленный и что с этим делать

- Каждое значение — объект в куче, каждая операция — диспетчеризация по типу.
- Динамический поиск атрибутов и имён.
- GIL ограничивает параллелизм потоков ([15](../15-concurrency/expert.ru.md#gil-и-free-threaded-сборка)).

Решения переносят работу туда, где этих накладных расходов нет: в C-код встроенных функций и библиотек, в скомпилированные расширения, в векторные операции.

## Подвохи

### Свёртка констант

```python
import dis
import timeit

dis.dis(compile("x = 60 * 60 * 24", "<demo>", "exec"))
print(timeit.timeit("60 * 60 * 24", number=1_000_000) < 0.1)    # measures a constant load
```

```text
  0           RESUME                   0

  1           LOAD_CONST               1 (86400)
              STORE_NAME               0 (x)
              LOAD_COMMON_CONSTANT     7 (None)
              RETURN_VALUE
True
```

Компилятор вычисляет константные выражения заранее: `timeit("60 * 60 * 24")` меряет загрузку константы. Вводите переменные через `setup` или `globals`.

### Ещё

- **Прогрев**: первый вызов медленнее (импорты, специализация, кэши) — `timeit` и `pyperf` делают прогон заранее.
- **Шум**: другие процессы, частота CPU, термальный троттлинг. Используйте минимум или медиану многих запусков, `pyperf system tune` для серьёзных замеров.
- **Профилировщик искажает картину**: у `cProfile` мелкие частые функции выглядят дороже, чем есть.
- **Микробенчмарк ≠ программа**: ускорение фрагмента на 30% может дать 0,1% в целом (закон Амдала).
- **Кэш без ограничения** (`@cache` на методе) держит ссылки на `self` и растёт бесконечно.

## Компромиссы и альтернативы

- **Читаемость или скорость**: оптимизируйте только доказанно горячие места и оставляйте комментарий с замером.
- **Свой C/Rust-код или библиотека**: почти всегда есть готовая (NumPy, orjson, polars, regex).
- **PyPy**: трассирующий JIT, часто в разы быстрее на чистом Python, но отстаёт по версиям и совместимости C-расширений.
- **Горизонтальное масштабирование**: иногда дешевле добавить процессов или машин, чем переписывать код.

## Вопросы с собеседований

<details><summary>1. С чего начинать оптимизацию?</summary>

С измерения: профилировщик показывает, где реально тратится время. Оптимизировать без профиля — гадание; обычно узкое место — алгоритм или ввод-вывод, а не синтаксис.

→ [basics](basics.ru.md#сначала-измерить)

</details>

<details><summary>2. Чем `timeit` лучше `time.time()` вокруг кода?</summary>

Многократный запуск, `perf_counter`, отключённый на время замера `gc`, `repeat` и минимум снижают шум. `time.time()` — неточные системные часы.

→ [basics](basics.ru.md#timeit)

</details>

<details><summary>3. Чем детерминированный профилировщик отличается от сэмплирующего?</summary>

`cProfile` перехватывает каждый вызов функции — точные счётчики, но заметные накладные расходы. Сэмплирующий (`profiling.sampling` в 3.15, py-spy) периодически снимает стеки — почти без замедления, можно подключиться к работающему процессу.

→ [advanced](advanced.ru.md#сэмплирующий-профилировщик)

</details>

<details><summary>4. Как найти, что занимает память?</summary>

`tracemalloc`: снимки с группировкой по строкам кода, сравнение снимков для поиска утечек.

→ [advanced](advanced.ru.md#память-и-tracemalloc)

</details>

<details><summary>5. Почему `x in list` медленнее `x in set`?</summary>

Список проверяется перебором O(n), множество — хеш-таблица O(1) в среднем.

→ [basics](basics.ru.md#структуры-данных)

</details>

<details><summary>6. Почему `"".join(parts)` лучше `+=` в цикле?</summary>

Строки неизменяемы: `+=` может копировать строку на каждом шаге (O(n²) в худшем случае); `join` вычисляет размер и копирует один раз.

→ [basics](basics.ru.md#встроенные-функции)

</details>

<details><summary>7. Почему NumPy быстрее циклов Python?</summary>

Данные лежат в непрерывном типизированном массиве, а цикл выполняется в скомпилированном C без создания объектов Python на каждый элемент и без интерпретатора.

→ [advanced](advanced.ru.md#numpy-и-векторизация)

</details>

<details><summary>8. Что такое специализирующий адаптивный интерпретатор?</summary>

С Python 3.11 (PEP 659) часто выполняемые инструкции заменяются специализированными версиями под встреченные типы (`BINARY_OP_ADD_INT`, `LOAD_ATTR_SLOT`) — быстрее без изменений кода.

→ [expert](expert.ru.md#специализирующий-интерпретатор)

</details>

<details><summary>9. Есть ли в CPython JIT?</summary>

Экспериментальный JIT (PEP 744) есть с 3.13; в официальной сборке 3.15 для Windows он доступен, но выключен по умолчанию и включается `PYTHON_JIT=1`.

→ [expert](expert.ru.md#jit)

</details>

<details><summary>10. Какие способы ускорить горячий код на Python?</summary>

Алгоритм и структуры данных; встроенные функции и стандартная библиотека; кэширование; векторизация NumPy; компиляция (Cython, mypyc, Numba); расширения на Rust (PyO3) или C; параллелизм процессами.

→ [expert](expert.ru.md#компромиссы-и-альтернативы)

</details>

<details><summary>11. Что не так с замером `timeit("60 * 60 * 24")`?</summary>

Компилятор свернул выражение в константу: замеряется загрузка константы, а не умножение.

→ [expert](expert.ru.md#подвохи)

</details>

<details><summary>12. Как найти медленный импорт?</summary>

`python -X importtime` печатает время импорта каждого модуля.

→ [advanced](advanced.ru.md#время-импорта)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [15 · Потоки и процессы](../15-concurrency/expert.ru.md)
- [C#: производительность](../../../csharp/modules/19-performance/overview.ru.md)

## Источники

- [PEP 659: Specializing Adaptive Interpreter](https://peps.python.org/pep-0659/)
- [PEP 744: JIT Compilation](https://peps.python.org/pep-0744/)
- [Environment variables: PYTHON_JIT](https://docs.python.org/3/using/cmdline.html#envvar-PYTHON_JIT)
- [dis: adaptive](https://docs.python.org/3/library/dis.html#dis.get_instructions)
- [pyperf](https://pyperf.readthedocs.io/en/latest/)
- [Numba](https://numba.readthedocs.io/en/stable/user/5minguide.html)
- [mypyc](https://mypyc.readthedocs.io/en/latest/introduction.html)
- [PyO3](https://pyo3.rs/)
