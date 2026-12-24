---
title: "Производительность: базовая теория"
lang: ru
track: python
kind: module
doc: basics
slug: 18-performance
part: 3
tags: [performance,profiling,benchmarking,tracemalloc,numpy,jit]
versions: "Python 3.15 (sampling profiler, JIT); most of it 3.11+"
status: draft
updated: 2026-12-24
---

# Производительность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [02 · Типы и структуры данных](../02-types-and-data-structures/basics.ru.md), [08 · Comprehensions и функциональный стиль](../08-comprehensions-and-functional/basics.ru.md) · **Время:** ~2,5 ч

## О чём этот модуль

Отчёт по выручке магазина считался мгновенно на тестовых данных, а на реальных занимает минуты. Первое желание — переписать «медленные места» на глаз, но интуиция о производительности часто обманывает: быстро исправляется не то, что выглядит плохо, а то, на что уходит время. Модуль учит двум вещам: измерять (где именно тратится время и память) и выбирать структуры данных и приёмы, которые дают многократный выигрыш при малых усилиях.

К концу модуля читатель умеет:

- замерять время кода через `time.perf_counter` и `timeit`;
- находить узкое место профилировщиком `cProfile`;
- выбирать структуру данных по сложности операций (список, множество, словарь);
- применять кэширование и встроенные функции, не жертвуя читаемостью.

## Как подходить к оптимизации

Аналогия: врач. Он не лечит «на глаз», а сначала ставит диагноз — анализы, снимки. Программа медленна не «везде», а в конкретных местах; чаще всего 90 % времени уходит на 10 % кода. Ускорение остальных 90 % кода на результат не повлияет.

```mermaid
flowchart LR
    A["Измерить: сколько занимает сейчас"] --> B["Профилировать: где уходит время"]
    B --> C["Исправить самое дорогое место"]
    C --> D["Измерить снова: стало ли лучше"]
    D -->|не хватает| B
    D -->|достаточно| E["Остановиться"]
```

Определения:

- **Профилирование** — измерение времени (и вызовов) по функциям программы.
- **Узкое место (bottleneck)** — участок, на который уходит основная доля времени.
- **Сложность операции** — как растёт время при росте данных: `O(1)` — не зависит от размера, `O(n)` — пропорционально, `O(n²)` — квадратично.


## Сначала измерить

```python
import time

start = time.perf_counter()                  # monotonic, high resolution
total = sum(i * i for i in range(1_000_000))
elapsed = time.perf_counter() - start
print(total, "took under a second:", elapsed < 1)
```

```text
333332833333500000 took under a second: True
```

`time.perf_counter()` — монотонные часы высокого разрешения для замеров. `time.time()` для этого не подходит: системные часы могут сдвигаться.

## timeit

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

`timeit` выполняет код много раз, на время замера отключает сборщик мусора, а `repeat` повторяет серию; берут **минимум** — он меньше всего искажён шумом. Из командной строки:

```console
$ python -m timeit "sum(range(1000))"
100000 loops, best of 5: 3.36 usec per loop
```

## cProfile

Профилировщик показывает, какие функции сколько раз вызывались и сколько заняли.

`report.py`:

```python
def parse(line: str) -> list[int]:
    return [int(x) for x in line.split(",")]


def is_valid(row: list[int], seen: list[tuple]) -> bool:
    return tuple(row) not in seen              # O(n) on a list


def build(lines: list[str]) -> int:
    seen: list[tuple] = []
    for line in lines:
        row = parse(line)
        if is_valid(row, seen):
            seen.append(tuple(row))
    return len(seen)


LINES = [f"{i % 700},{i % 3},{i % 5}" for i in range(4_000)]
```

```python
import cProfile
import pstats

from report import LINES, build

with cProfile.Profile() as pr:
    build(LINES)
stats = pstats.Stats(pr).sort_stats("cumulative")
stats.print_stats(5)
```

```text
         14104 function calls in 0.046 seconds
…
   ncalls  tottime  percall  cumtime  percall filename:lineno(function)
        1    0.002    0.002    0.046    0.046 report.py:9(build)
     4000    0.042    0.000    0.042    0.000 report.py:5(is_valid)
     4000    0.002    0.000    0.003    0.000 report.py:1(parse)
     4000    0.001    0.000    0.001    0.000 {method 'split' of 'str' objects}
     2100    0.000    0.000    0.000    0.000 {method 'append' of 'list' objects}
```

| Столбец | Значение |
|---|---|
| `ncalls` | число вызовов |
| `tottime` | время в самой функции без вложенных вызовов |
| `cumtime` | время вместе с вложенными вызовами |
| `percall` | среднее на вызов |

Почти всё время уходит на `is_valid` — проверку `in` по списку. Исправление — другая структура данных:

```python
import timeit

from report import LINES, parse


def build_fast(lines: list[str]) -> int:
    seen: set[tuple] = set()                    # O(1) membership
    for line in lines:
        seen.add(tuple(parse(line)))
    return len(seen)


from report import build

assert build(LINES) == build_fast(LINES)
slow = min(timeit.repeat(lambda: build(LINES), number=3, repeat=3))
fast = min(timeit.repeat(lambda: build_fast(LINES), number=3, repeat=3))
print("same result:", build(LINES), "| at least 5x faster:", fast * 5 < slow)
```

```text
same result: 2100 | at least 5x faster: True
```

```console
$ python -m cProfile -s cumulative report_main.py   # the whole script
$ python -m cProfile -o out.prof report_main.py     # save for pstats / snakeviz
```

## Структуры данных

```python
import timeit
from collections import deque

items = list(range(50_000))
dq = deque(items)
t_list = timeit.timeit("items.insert(0, 1); items.pop(0)", globals=globals(), number=2_000)
t_deque = timeit.timeit("dq.appendleft(1); dq.popleft()", globals=globals(), number=2_000)
print("deque faster at the left end:", t_deque * 10 < t_list)
```

```text
deque faster at the left end: True
```

| Операция | `list` | `deque` | `set`/`dict` |
|---|---|---|---|
| `x in c` | O(n) | O(n) | O(1) |
| добавить в конец | O(1) | O(1) | O(1) |
| добавить/убрать в начале | O(n) | O(1) | — |
| доступ по индексу | O(1) | O(n) | — |
| сортировка | O(n log n) | — | — |

Выбор структуры данных — обычно главный рычаг производительности.

## Встроенные функции

```python
import timeit

words = [f"w{i}" for i in range(10_000)]


def concat() -> str:
    s = ""
    for w in words:
        s += w + ","
    return s


def loop_sum() -> int:
    total = 0
    for i in range(10_000):
        total += i
    return total


join = min(timeit.repeat(lambda: ",".join(words) + ",", number=200, repeat=5))
plus = min(timeit.repeat(concat, number=200, repeat=5))
builtin = min(timeit.repeat(lambda: sum(range(10_000)), number=200, repeat=5))
manual = min(timeit.repeat(loop_sum, number=200, repeat=5))
print("join faster than +=:", join < plus)
print("sum() faster than a loop:", builtin < manual)
```

```text
join faster than +=: True
sum() faster than a loop: True
```

`sum`, `min`, `max`, `sorted`, `any`, `map`, `str.join` и методы встроенных типов выполняются в C. Цикл на Python делает то же, но с интерпретатором на каждом шаге.

## Кэширование

```python
from functools import cache


calls = 0


@cache
def fib(n: int) -> int:
    global calls
    calls += 1
    return n if n < 2 else fib(n - 1) + fib(n - 2)


print(fib(90), "calls:", calls, fib.cache_info())
```

```text
2880067194370816120 calls: 91 CacheInfo(hits=88, misses=91, maxsize=None, currsize=91)
```

`functools.cache` (без ограничения размера) и `lru_cache(maxsize=…)` запоминают результаты чистых функций. Аргументы должны быть хешируемыми.

## Сценарий: отчёт по выручке на 20 000 заказов

Для каждого заказа нужно найти цену товара в каталоге и посчитать сумму. Первый вариант ищет цену обходом каталога из 500 позиций:

```python
import cProfile
import io
import pstats
import timeit

orders = [{"id": i, "sku": f"sku-{i % 500}", "qty": i % 7 + 1} for i in range(20_000)]
catalog = [{"sku": f"sku-{i}", "price": float(i % 50 + 1)} for i in range(500)]


def price_of(sku):
    for item in catalog:
        if item["sku"] == sku:
            return item["price"]
    raise KeyError(sku)


def revenue_slow(orders):
    total = 0.0
    for o in orders:
        total += price_of(o["sku"]) * o["qty"]
    return total


def revenue_fast(orders):
    price = {item["sku"]: item["price"] for item in catalog}
    return sum(price[o["sku"]] * o["qty"] for o in orders)


assert revenue_slow(orders) == revenue_fast(orders)
t_slow = min(timeit.repeat(lambda: revenue_slow(orders), number=1, repeat=3))
t_fast = min(timeit.repeat(lambda: revenue_fast(orders), number=1, repeat=3))
print("fast is at least 20x faster:", t_fast * 20 < t_slow)

pr = cProfile.Profile()
pr.enable()
revenue_slow(orders)
pr.disable()
s = io.StringIO()
pstats.Stats(pr, stream=s).sort_stats("cumulative").print_stats(3)
print(s.getvalue())
```

```text
fast is at least 20x faster: True
         20002 function calls in 0.267 seconds

   Ordered by: cumulative time

   ncalls  tottime  percall  cumtime  percall filename:lineno(function)
        1    0.007    0.007    0.267    0.267 a.py:17(revenue_slow)
    20000    0.260    0.000    0.260    0.000 a.py:10(price_of)
```

(Числа в профиле зависят от машины; пути сокращены.)

### Разбор

- `assert` проверяет, что оптимизация **не изменила результат**: сначала корректность, потом скорость.
- Профиль указывает на `price_of`: из 0.267 с на неё уходит 0.260 с (около 97 %), хотя вызывающая функция выглядит невинно. Именно поэтому профилируют, а не угадывают: `revenue_slow` исправлять бесполезно.
- Причина — поиск по списку: на каждый из 20 000 заказов в среднем просматривается четверть каталога, то есть порядка `20 000 × 250` сравнений. Сложность `O(n × m)`.
- Словарь `price` строится один раз за `O(m)`, а поиск по ключу занимает `O(1)`: общая сложность `O(n + m)`. Выигрыш на этих данных — многократный (на машине автора почти в сто раз; тест выше проверяет «не менее чем в 20»).
- Читаемость не пострадала: версия со словарём короче и понятнее.

## Строки: `+=` и `join`

Другой классический случай — сборка большой строки в цикле:

```python
def concat(n):
    s = ""
    for i in range(n):
        s += str(i)
    return s


def joined(n):
    return "".join(str(i) for i in range(n))


assert concat(1000) == joined(1000)
print(timeit.timeit(lambda: joined(20000), number=20) < timeit.timeit(lambda: concat(20000), number=20) * 3)
```

```text
True
```

Строки неизменяемы: `s += ...` в общем случае создаёт новую строку и копирует старую, поэтому время растёт быстрее длины. `"".join(части)` собирает результат за один проход. CPython иногда оптимизирует `+=` для одной ссылки, но полагаться на это нельзя — правило «собирай части в список и вызывай `join`» работает везде. (В тесте мы лишь убеждаемся, что `join` не медленнее `+=` более чем в три раза — на конкретной сборке разница может быть небольшой.)

## Как выбирать структуру данных по операциям

Выбор структуры данных — самая дешёвая и самая действенная оптимизация. Достаточно спросить себя, какая операция в программе выполняется чаще всего, и подобрать структуру, где эта операция дешёвая.

Список (`list`) хранит элементы по порядку в непрерывном блоке памяти. Доступ по индексу и добавление в конец занимают `O(1)`, но проверка `x in lst` и удаление из начала требуют просмотра или сдвига всех элементов, то есть `O(n)`. Множество (`set`) и словарь (`dict`) устроены на хеш-таблице: вычисляется хеш ключа, и по нему сразу находится нужная ячейка, поэтому проверка наличия и доступ по ключу занимают в среднем `O(1)`. Цена за это — отсутствие позиционного доступа у множества и дополнительная память.

Отсюда практические правила. Если в цикле многократно проверяется принадлежность («входит ли артикул в список разрешённых»), список разрешённых значений превращают в множество один раз перед циклом. Если по одному ключу нужно часто получать связанные данные (цена по артикулу), строят словарь. Если нужна очередь с удалением из начала, берут `collections.deque`, где обе операции на концах — `O(1)`. Если элементы нужно постоянно держать отсортированными, используют модуль `bisect` или сортируют один раз.

Второе правило — не делать лишнюю работу внутри цикла. Всё, что не зависит от переменной цикла (построение словаря, компиляция регулярного выражения, чтение конфигурации), выносится наружу. Именно это изменение сделано в сценарии выше: словарь цен строится один раз, а не пересчитывается для каждого заказа.

Третье правило — предпочитать встроенные средства. Функции `sum`, `min`, `max`, `sorted`, `any`, `all` и методы строк написаны на C и работают быстрее эквивалентного цикла на Python, а заодно короче и понятнее. Генераторные выражения не создают промежуточный список, поэтому экономят память там, где результат потребляется один раз, как в `sum(... for ...)`.

Наконец, оптимизация имеет границы. Если узкое место — ожидание сети или диска, ускорение вычислений ничего не даст: здесь помогают асинхронность и потоки ([модуль 14](../14-asyncio/basics.ru.md), [модуль 15](../15-concurrency/basics.ru.md)). Если нагрузка — вычисления над большими числовыми массивами, выигрыш даёт библиотека NumPy, которая выполняет циклы в скомпилированном коде. Профилировщик подсказывает, к какому из этих случаев относится программа.

## Когда что использовать

| Ситуация | Решение | Почему |
|---|---|---|
| частая проверка «есть ли элемент» | `set` или ключи `dict` | `O(1)` вместо `O(n)` |
| поиск по ключу | `dict` | прямой доступ |
| сборка строки в цикле | `"".join` | один проход |
| повторные вычисления с теми же аргументами | `functools.lru_cache` | результат запоминается |
| суммирование, минимум, максимум | `sum`, `min`, `max` | реализованы на C |
| вычисления на числах и массивах | NumPy | векторизация на C |
| код тормозит, причина неизвестна | `cProfile` | находит узкое место |
| ускорение не более 10 % за счёт усложнения | не оптимизировать | читаемость дороже |

Сравнение с другими языками: интерпретируемый Python в сотни раз медленнее C на «горячих» циклах, но в типичных программах узкое место — алгоритм и структура данных, а не язык; профиль в C# ([C#: производительность](../../../csharp/modules/19-performance/overview.ru.md)) решает ту же задачу тем же методом: измерить, найти, исправить.

## Попробуйте сами

1. Замените `price_of` на поиск через `next((i["price"] for i in catalog if i["sku"] == sku), None)` и сравните время со словарём. Что изменится?
2. Что покажет профиль для `revenue_fast`?
3. Как ускорить `revenue_slow`, не меняя `price_of`, но применив `functools.lru_cache`?
4. Почему для замеров берут минимум из нескольких запусков, а не среднее?

<details>
<summary>Ответы</summary>

1. Время почти не изменится: генераторное выражение тоже перебирает каталог линейно. Выигрыш даёт только смена структуры данных, а не синтаксис.
2. Время будет распределено по другим местам — построению словаря и генераторному выражению; доля функции поиска исчезнет. Узкое место сместилось: проверка «стало ли достаточно быстро» решает, нужно ли идти дальше.
3. Обернуть `price_of` в `@functools.lru_cache(maxsize=None)`: для каждого из 500 артикулов поиск будет выполнен один раз, остальные 19 500 вызовов вернутся из кэша.
4. Помехи (другие процессы, сборка мусора) только увеличивают время; минимум ближе всего к истинной стоимости кода.

</details>

## Частые ошибки

- Оптимизировать без профиля.
- Мерить один запуск через `time.time()`.
- `x in list` в цикле — квадратичная сложность.
- Строки через `+=` в цикле вместо `join`.
- Кэшировать функцию с побочными эффектами или изменяемыми аргументами.

## Итоги

- Оптимизация начинается с измерения: `time.perf_counter`, `timeit` (минимум из серий) и `cProfile`.
- Узкое место обычно в алгоритме и структуре данных: поиск по списку заменяют словарём или множеством.
- Строку собирают через `"".join`, повторяющиеся вычисления — `lru_cache`, суммы и экстремумы — встроенными функциями.
- После правки нужно проверить, что результат прежний, и замерить снова.
- Оптимизировать стоит, пока выигрыш заметен; читаемость дороже мелкого ускорения.

**Дальше:** до сих пор программы были скриптами и библиотеками. [Следующий модуль](../19-web-fastapi/basics.ru.md) показывает, как оформить их в веб-сервис на FastAPI, который принимает запросы по сети.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md): память, сэмплирование, NumPy
- [12 · Тестирование с pytest](../12-testing-pytest/overview.ru.md) — сначала тесты, потом оптимизация

## Источники

- [timeit](https://docs.python.org/3/library/timeit.html)
- [The Python Profilers (cProfile, pstats)](https://docs.python.org/3/library/profile.html)
- [time.perf_counter](https://docs.python.org/3/library/time.html#time.perf_counter)
- [functools.cache](https://docs.python.org/3/library/functools.html#functools.cache)
- [Python Wiki: TimeComplexity](https://wiki.python.org/moin/TimeComplexity)
