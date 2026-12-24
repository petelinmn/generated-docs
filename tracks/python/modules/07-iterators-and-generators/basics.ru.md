---
title: "Итераторы и генераторы: базовая теория"
lang: ru
track: python
kind: module
doc: basics
slug: 07-iterators-and-generators
part: 1
tags: [iterators,generators,yield,lazy-evaluation,itertools,generator-expressions]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-24
---

# Итераторы и генераторы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [03 · Управление потоком и функции](../03-control-flow-and-functions/overview.ru.md), [06 · Исключения и контекстные менеджеры](../06-exceptions-and-context-managers/basics.ru.md) · **Время:** ~2,5 ч

## О чём этот модуль

В [модуле 03](../03-control-flow-and-functions/basics.ru.md) цикл `for` перебирал списки и `range`. Откуда `for` знает, как перебирать файл, словарь или результат запроса? И что делать, если заказов в журнале миллион и список из них не поместится в память или будет создаваться слишком долго? Ответ — протокол итерации и генераторы: значения производятся по одному, по мере необходимости.

К концу модуля читатель умеет:

- объяснить, что делает `for` на самом деле (`iter`, `next`, `StopIteration`);
- отличать итерируемый объект от итератора;
- писать генераторные функции и выражения и объединять их в конвейеры;
- выбирать между списком и генератором и пользоваться `itertools` для типичных задач.

## Как устроена итерация

Аналогия: список — коробка с готовыми письмами, которую можно открыть и пересчитать. Итератор — почтальон: он выдаёт по одному письму, помнит, где остановился, и когда письма кончились, сообщает об этом. Генератор — почтальон, который не достаёт письма из коробки, а пишет каждое по запросу.

```mermaid
sequenceDiagram
    participant F as for-цикл
    participant I as итератор
    F->>I: iter(объект)
    loop пока есть значения
        F->>I: next()
        I-->>F: значение
    end
    F->>I: next()
    I-->>F: StopIteration
```

Определения:

- **Итерируемый объект (iterable)** — всё, по чему можно идти циклом: у него есть метод `__iter__`, возвращающий итератор.
- **Итератор (iterator)** — объект с методом `__next__`, который отдаёт следующее значение или выбрасывает `StopIteration`.
- **Генератор (generator)** — итератор, который пишется как функция с `yield`: функция приостанавливается на каждом `yield` и продолжает с того же места.
- **Ленивое вычисление** — значения создаются только когда запрошены.


## Как работает for

```python
nums = [10, 20, 30]
it = iter(nums)                 # what "for" does under the hood
print(next(it), next(it), next(it))
try:
    next(it)
except StopIteration:
    print("exhausted")

for ch in "hi":                 # strings, dicts, files, ranges are iterable too
    print(ch, end=" ")
print()
```

```text
10 20 30
exhausted
h i 
```

`for x in obj` — это `it = iter(obj)`, затем `next(it)` в цикле, пока не возникнет `StopIteration`. Поэтому `for` работает со списками, строками, словарями, файлами, `range` и любыми своими объектами, поддерживающими протокол.

## Итерируемый объект и итератор

```python
nums = [1, 2, 3]
it = iter(nums)
print(iter(nums) is iter(nums))   # a list makes a new iterator every time
print(iter(it) is it)             # an iterator returns itself
print(list(it), list(it))         # an iterator is used up once
print(list(nums), list(nums))     # a list can be iterated again
```

```text
False
True
[1, 2, 3] []
[1, 2, 3] [1, 2, 3]
```

| | Итерируемый объект (iterable) | Итератор (iterator) |
|---|---|---|
| Метод | `__iter__` | `__iter__` (возвращает себя) и `__next__` |
| Примеры | `list`, `str`, `dict`, `range`, файл* | результат `iter()`, генератор, `zip`, `map`, `enumerate` |
| Повторный обход | да | нет — исчерпывается |

\* Файл сам является итератором по строкам.

## Генераторные функции

Функция с `yield` — генераторная: вызов возвращает генератор, а тело выполняется по шагам.

```python
def countdown(n: int):
    print("  start")
    while n > 0:
        yield n                 # pause here and hand out a value
        n -= 1
    print("  end")


gen = countdown(3)
print(type(gen).__name__)       # nothing has run yet
print(next(gen))
print(list(gen))
```

```text
generator
  start
3
  end
[2, 1]
```

`start` напечатан только при первом `next()`, `end` — когда генератор исчерпан. Между `yield` функция «спит», сохраняя локальные переменные.

## Генераторные выражения

```python
import sys

squares_list = [x * x for x in range(1_000_000)]
squares_gen = (x * x for x in range(1_000_000))
print(sys.getsizeof(squares_list) > 1_000_000, sys.getsizeof(squares_gen) < 1_000)
print(sum(x * x for x in range(1_000_000)))   # parentheses of the call are enough
```

```text
True True
333332833333500000
```

Круглые скобки вместо квадратных дают ленивый генератор: он занимает мало памяти, сколько бы элементов ни выдал. Если генераторное выражение — единственный аргумент функции, вторые скобки не нужны.

## Ленивость

```python
def read_lines():
    for i in range(1, 1_000_000_000):          # "endless" source
        yield f"line {i}"


def first_matching(lines, word):
    for line in lines:
        if word in line:
            return line


print(first_matching(read_lines(), "7"))       # stops early: only 7 lines produced
```

```text
line 7
```

Генератор не вычисляет значения заранее: источник на миллиард строк выдал только семь — ровно столько, сколько понадобилось.

## Файлы построчно

```python
from pathlib import Path

Path("log.txt").write_text("INFO start\nERROR disk\nINFO ok\nERROR net\n", encoding="utf-8")

with open("log.txt", encoding="utf-8") as f:   # a file is an iterator over lines
    errors = [line.strip() for line in f if line.startswith("ERROR")]
print(errors)
```

```text
['ERROR disk', 'ERROR net']
```

Обход файла читает его по строкам, не загружая целиком — так обрабатывают логи любого размера.

## Встроенные функции для итерации

```python
names = ["ann", "bob", "eve"]
ages = [31, 25, 40]

for i, name in enumerate(names, start=1):
    print(i, name)
print(list(zip(names, ages)))
print(dict(zip(names, ages)))
print(list(reversed(names)), sorted(ages, reverse=True))
print(any(a > 35 for a in ages), all(a > 18 for a in ages))
print(min(zip(ages, names)), max(names, key=len))
```

```text
1 ann
2 bob
3 eve
[('ann', 31), ('bob', 25), ('eve', 40)]
{'ann': 31, 'bob': 25, 'eve': 40}
['eve', 'bob', 'ann'] [40, 31, 25]
True True
(25, 'bob') ann
```

| Функция | Что делает |
|---|---|
| `enumerate(it, start=0)` | пары (номер, элемент) |
| `zip(a, b, …)` | кортежи из соседних элементов |
| `reversed(seq)`, `sorted(it)` | обратный порядок, новый отсортированный список |
| `map(f, it)`, `filter(f, it)` | ленивое преобразование и фильтрация |
| `sum`, `min`, `max`, `any`, `all` | агрегаты; `any`/`all` останавливаются досрочно |
| `iter`, `next(it, default)` | получить итератор, следующий элемент со значением по умолчанию |

## Сценарий: обработать журнал в миллион заказов

Задача: из журнала заказов выбрать немецкие и посчитать сумму. Каждый шаг — отдельный генератор; вместе они образуют конвейер, где запись проходит все этапы по одной.

```python
import sys


def orders(n):
    for i in range(1, n + 1):
        yield {"id": i, "total": (i % 7) * 10.0, "country": "DE" if i % 3 == 0 else "FR"}


def only_country(rows, code):
    for r in rows:
        if r["country"] == code:
            yield r


def totals(rows):
    for r in rows:
        yield r["total"]


pipeline = totals(only_country(orders(1_000_000), "DE"))
print(type(pipeline).__name__)
print(sum(pipeline))

big_list = [i for i in range(1_000_000)]
big_gen = (i for i in range(1_000_000))
print(sys.getsizeof(big_list) > 1_000_000, sys.getsizeof(big_gen) < 300)

first = next(totals(only_country(orders(10**12), "DE")))
print(first)
```

```text
generator
9999990.0
True True
30.0
```

### Разбор

- `pipeline` — генератор: после его создания ни один заказ ещё не создан. Работа начинается, когда `sum` просит значения; каждая запись проходит `orders → only_country → totals` и сразу забывается. В памяти в любой момент одна запись, а не миллион.
- Размер списка из миллиона чисел — больше мегабайта, а объект-генератор занимает порядка сотен байт независимо от «длины».
- Последняя строка показывает силу лени: источник заявлен на `10**12` заказов, но `next` берёт только первое подходящее значение, поэтому программа не ждёт триллион шагов и возвращает `30.0` сразу. Со списком такой запрос зависнул бы.
- Фильтры можно менять местами и добавлять новые этапы, не трогая остальные: каждый генератор знает только вход и выход.

## Свой итерируемый объект и итератор

Класс можно сделать итерируемым двумя способами.

```python
class Countdown:
    def __init__(self, start):
        self.start = start

    def __iter__(self):
        n = self.start
        while n > 0:
            yield n
            n -= 1


class Cursor:
    def __init__(self, n):
        self.i, self.n = 0, n

    def __iter__(self):
        return self

    def __next__(self):
        if self.i >= self.n:
            raise StopIteration
        self.i += 1
        return self.i


c = Countdown(3)
print(list(c), list(c))
cur = Cursor(3)
print(list(cur), list(cur))
```

```text
[3, 2, 1] [3, 2, 1]
[1, 2, 3] []
```

### Разбор

- `Countdown` — итерируемый объект: `__iter__` — генератор, поэтому при каждом `for` создаётся новый итератор, и `c` можно перебирать повторно.
- `Cursor` — итератор: он хранит позицию в самом объекте и возвращает себя из `__iter__`. Он одноразовый: второй `list(cur)` пуст.
- Правило: коллекции делают итерируемыми (повторяемый перебор), одноразовые потоки — итераторами. Проще всего писать `__iter__` как генератор.

## Когда запускается код генератора

```python
def gen():
    print("start")
    yield 1
    print("middle")
    yield 2
    print("end")


g = gen()
print("created")
print(next(g))
print(next(g))
try:
    next(g)
except StopIteration:
    print("stop")
```

```text
created
start
1
middle
2
end
stop
```

Вызов `gen()` код не выполняет — только создаёт генератор (`created` напечатано до `start`). Каждый `next` выполняет тело до очередного `yield`; когда функция заканчивается, возникает `StopIteration`, который `for` обрабатывает сам.

## Делегирование: `yield from`

Когда один генератор должен отдать значения другого, вместо вложенного цикла пишут `yield from`:

```python
def flatten(groups):
    for g in groups:
        yield from g


print(list(flatten([[1, 2], (3,), range(4, 6)])))
```

```text
[1, 2, 3, 4, 5]
```

`yield from g` передаёт наружу все значения итерируемого `g`, по одному. Это короче цикла `for x in g: yield x` и корректно передаёт исключения и закрытие во вложенный генератор. Типичное применение — обход вложенных структур: каталогов, деревьев, групп заказов.

## Ловушки ленивости

Лень экономит память, но переносит выполнение кода на момент потребления. Из этого вытекают три неочевидных следствия.

**Ошибки возникают не там, где генератор создан.**

```python
def parse(lines):
    for line in lines:
        yield int(line)


nums = parse(["1", "x", "3"])
print("created, no error yet")
try:
    print(list(nums))
except ValueError as e:
    print("ValueError raised during iteration:", e)
```

```text
created, no error yet
ValueError raised during iteration: invalid literal for int() with base 10: 'x'
```

Создание `parse(...)` ничего не проверяет: некорректная строка обнаруживается, только когда до неё дошёл перебор. Обработку ошибок ставят вокруг места потребления, а не вокруг вызова функции-генератора.

**Ресурсы закрываются, когда генератор закончился или закрыт.**

```python
def read_numbers(path):
    with open(path) as f:
        for line in f:
            yield int(line)


it = read_numbers("n.txt")
print(next(it))
it.close()
print("closed early; file released")
```

```text
1
closed early; file released
```

Файл остаётся открытым, пока генератор приостановлен. Если перебор прерван досрочно, вызов `close()` (или выход из `for` и сборка мусора) запускает блок `finally`/выход из `with` внутри генератора. Для долгоживущих ресурсов этот момент лучше контролировать явно.

**Выражение в генераторе вычисляется поздно.**

```python
xs = [1, 2, 3]
gen = (x for x in xs)
xs.append(4)
print(list(gen))

limit = 2
gen2 = (x for x in range(5) if x < limit)
limit = 4
print(list(gen2))
```

```text
[1, 2, 3, 4]
[0, 1, 2, 3]
```

Перебираемая коллекция `xs` берётся в момент создания, но это тот же объект, поэтому добавленный позже элемент виден. Переменная `limit` читается при каждом шаге, поэтому генератор видит новое значение `4`. Правило: не менять данные, пока по ним идёт ленивый перебор, и не рассчитывать на «снимок» значений.

## Полезные инструменты `itertools`

```python
import itertools

print(list(itertools.islice(orders(10), 3, 5)))
print(list(itertools.batched(range(7), 3)))
```

```text
[{'id': 4, 'total': 40.0, 'country': 'FR'}, {'id': 5, 'total': 50.0, 'country': 'FR'}]
[(0, 1, 2), (3, 4, 5), (6,)]
```

`islice` вырезает срез из любого итератора (у генератора нет индексов), `batched` (Python 3.12+) разбивает поток на пачки — удобно, чтобы отправлять данные порциями.

## Когда что использовать

| Ситуация | Выбор | Почему |
|---|---|---|
| данные небольшие, нужен повторный доступ, `len`, индексы | список | простота |
| большой или бесконечный поток, один проход | генератор | экономия памяти, ленивость |
| цепочка преобразований данных | конвейер генераторов | каждый шаг прост, память постоянна |
| собственная коллекция | `__iter__` как генератор | повторный перебор бесплатно |
| нужно только первое подходящее значение | `next(генератор, значение_по_умолчанию)` | остановка сразу |
| результат нужен несколько раз | список или `itertools.tee` | генератор одноразовый |

Сравнение с другими языками: генераторы Python соответствуют `yield return` и `IEnumerable<T>` в C# и генераторам `function*` в JavaScript. LINQ в C# строит такие же ленивые конвейеры.

## Попробуйте сами

1. Что выведет `g = (x * 2 for x in range(3)); print(list(g), list(g))` и почему?
2. Как получить первые пять немецких заказов из `orders(10**12)`?
3. Замените в `Cursor.__iter__` возврат на `return Cursor(self.n)`. Что изменится при двух `list(cur)`?
4. Что произойдёт, если в `pipeline` перед `sum` вызвать `print(len(pipeline))`?

<details>
<summary>Ответы</summary>

1. `[0, 2, 4] []`: генератор одноразовый, второй `list` получает уже пустой итератор.
2. `list(itertools.islice(only_country(orders(10**12), "DE"), 5))`: `islice` остановит перебор после пятого элемента.
3. Каждый `list(cur)` получит свежий итератор, поэтому оба вернут `[1, 2, 3]`: `Cursor` станет повторно перебираемым.
4. `TypeError: object of type 'generator' has no len()`: у генератора нет длины, пока он не будет полностью пройден.

</details>

## Частые ошибки

- Обходить итератор или генератор второй раз и получать пусто.
- Ожидать, что генераторная функция выполнится при вызове.
- `list(...)` большого генератора «на всякий случай» — теряется вся экономия памяти.
- Использовать `len()` или индекс у генератора.

## Итоги

- `for` вызывает `iter()`, затем `next()` до `StopIteration`; поэтому он работает с любым итерируемым объектом.
- Итератор одноразовый; итерируемый объект порождает новые итераторы.
- Функция с `yield` — генератор: код выполняется по запросу, состояние сохраняется между значениями.
- Конвейер генераторов обрабатывает поток с постоянной памятью; `itertools` даёт готовые операции (`islice`, `batched`).
- Список подходит для повторного доступа, генератор — для больших и однопроходных данных.

**Дальше:** генераторные выражения — частный случай более общей записи, которая позволяет строить списки, словари и множества одной строкой. [Следующий модуль](../08-comprehensions-and-functional/basics.ru.md) разбирает comprehensions и функциональный стиль.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md): свои итераторы, конвейеры, `itertools`
- [C#: LINQ](../../../csharp/modules/07-linq/basics.ru.md)

## Источники

- [Python Tutorial: Iterators](https://docs.python.org/3/tutorial/classes.html#iterators)
- [Python Tutorial: Generators](https://docs.python.org/3/tutorial/classes.html#generators)
- [Glossary: iterable, iterator, generator](https://docs.python.org/3/glossary.html#term-iterator)
- [Built-in Functions](https://docs.python.org/3/library/functions.html)
