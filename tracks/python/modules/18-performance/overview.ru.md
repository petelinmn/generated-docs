---
title: "Производительность"
lang: ru
track: python
kind: module
doc: overview
slug: 18-performance
part: 3
levels: [1, 2, 3, 4, 5, 6]
tags: [performance,profiling,benchmarking,tracemalloc,numpy,jit]
versions: "Python 3.15 (sampling profiler, JIT); most of it 3.11+"
status: draft
updated: 2026-12-09
---

# Производительность

🌐 **Русский** · [English](overview.en.md)

> Как находить и устранять узкие места в коде на Python: замеры, профилировщики времени и памяти, структуры данных, векторизация и устройство ускорений CPython.

## Коротко

Оптимизация начинается с **измерения**: `timeit` для небольших фрагментов, `cProfile` и сэмплирующий профилировщик для программ, `tracemalloc` для памяти. Самые большие выигрыши дают алгоритм и подходящая структура данных, затем — встроенные функции, кэширование и перенос горячих циклов в NumPy или скомпилированный код. Сам CPython ускоряется от версии к версии: специализирующий интерпретатор, экспериментальный JIT.

## Ключевые идеи

- Сначала профиль, потом оптимизация.
- Алгоритм и структура данных важнее микрооптимизаций.
- Встроенные функции и стандартная библиотека написаны на C.
- `functools.cache` — для повторяющихся чистых вычислений.
- Числовые массивы — в NumPy.
- Память измеряют `tracemalloc`, а не `sys.getsizeof`.

## Минимальный пример

```python
import timeit

data = list(range(10_000))
as_set = set(data)
t_list = min(timeit.repeat("9_999 in data", globals=globals(), number=1_000, repeat=5))
t_set = min(timeit.repeat("9_999 in as_set", globals=globals(), number=1_000, repeat=5))
print("set lookup faster than list:", t_set * 50 < t_list)
```

```text
set lookup faster than list: True
```

## Когда применять и когда нет

| Ситуация | Что делать |
|---|---|
| «Медленно», но неясно где | профилировщик |
| Горячий цикл по числам | NumPy, затем Numba/Cython |
| Повторные дорогие вызовы с теми же аргументами | кэширование |
| Ожидание сети и диска | asyncio или потоки ([14](../14-asyncio/overview.ru.md), [15](../15-concurrency/overview.ru.md)), не оптимизация кода |
| Код достаточно быстр | ничего: читаемость важнее |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | сначала измерить: `timeit`, `perf_counter`, `cProfile`; структуры данных, встроенные функции, кэширование |
| [2. Продвинутая теория](advanced.ru.md) | память и `tracemalloc`, сэмплирующий профилировщик, время импорта, NumPy и векторизация, типичные ускорения |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/examples/) | примеры и [решения упражнений](code/solutions/) |
| [6. Тесты](code/tests/) | проверки `uv run pytest` |

## Связанные материалы

- Раньше: [15 · Потоки и процессы](../15-concurrency/overview.ru.md), [17 · Модель данных и внутренности](../17-data-model-internals/overview.ru.md)
- Дальше: [21 · Анализ данных](../21-data-analysis/overview.ru.md)
- Аналоги: [C#: производительность](../../../csharp/modules/19-performance/overview.ru.md)
- Аналог в JavaScript: [Производительность и память](../../../javascript/modules/19-performance-and-memory/overview.ru.md)
- [Производительность и профилирование Go](../../../golang/modules/17-performance-and-profiling/overview.ru.md)
- [Производительность и память в Rust](../../../rust/modules/19-performance-and-memory/overview.ru.md)
- Оценка до измерения: [анализ сложности](../../../algorithms/modules/01-complexity-analysis/overview.ru.md)
- аппаратные счётчики и методика измерений: [Измерение производительности и аппаратные уязвимости](../../../computer-architecture/modules/10-performance-and-security/overview.ru.md)
- Теория: [JIT-компиляция](../../../compilers/modules/10-jit/overview.ru.md) — специализирующий интерпретатор и JIT CPython
- [10 · Производительность и память (pandas)](../../../pandas/modules/10-performance-and-memory/overview.ru.md)
- [11 · Производительность (NumPy)](../../../numpy/modules/11-performance/overview.ru.md)
