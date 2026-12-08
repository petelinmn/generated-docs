---
title: "Стеки, очереди и хеш-таблицы: экспертная теория"
lang: ru
track: algorithms
kind: module
doc: expert
slug: 03-stacks-queues-hash-tables
part: 1
tags: [computer-science, data-structures, stack, queue, hash-table]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Стеки, очереди и хеш-таблицы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

`dict` в CPython — таблица с **открытой адресацией**: отдельный разреженный массив индексов и плотный массив записей в порядке вставки (отсюда сохранение порядка). Таблица расширяется, когда заполняется примерно на две трети. Это детали реализации; гарантией языка является только порядок вставки.

Хеши строк и байтов рандомизируются при каждом запуске (защита от атак на коллизии; управляется `PYTHONHASHSEED`). Хеш небольших целых равен самому числу:

```python
print(hash(1), hash(12345), hash(-1), hash(1.0) == hash(1))
```

```text
1 12345 -2 True
```

`-1` в CPython зарезервирован как признак ошибки на уровне C, поэтому `hash(-1)` равен `-2`.

## Справочник

### Структуры стандартной библиотеки

| Задача | Тип | Основные операции |
|---|---|---|
| стек | `list` | `append`, `pop`, `[-1]` |
| очередь, дек | `collections.deque` | `append`, `popleft`, `appendleft`, `pop` |
| потокобезопасная очередь | `queue.Queue`, `LifoQueue` | `put`, `get`, блокировка |
| очередь для asyncio | `asyncio.Queue` | `await put`, `await get` |
| очередь с приоритетом | `heapq`, `queue.PriorityQueue` | `heappush`, `heappop` |
| словарь | `dict` | `get`, `setdefault`, `pop`, `\|` |
| множество | `set`, `frozenset` | `\|`, `&`, `-`, `^` |
| со значением по умолчанию | `defaultdict` | фабрика вызывается при `d[key]` |
| подсчёт | `Counter` | `most_common`, `+`, `-` |
| порядок с перестановкой | `OrderedDict` | `move_to_end`, `popitem(last=False)` |
| объединение словарей без копии | `ChainMap` | поиск по цепочке |

### Сложность `dict` и `set`

| Операция | В среднем | В худшем |
|---|---|---|
| поиск, вставка, удаление | `O(1)` | `O(n)` |
| обход | `O(n)` | `O(n)` |
| `a & b` для множеств | `O(min(len(a), len(b)))` | `O(len(a)·len(b))` |

## Подвохи

### `1`, `1.0` и `True` — один ключ

```python
d = {1: "int"}
d[1.0] = "float"
d[True] = "bool"
print(d)
```

```text
{1: 'bool'}
```

Они равны и имеют равные хеши. Ключ остаётся первым вставленным, значение — последним.

### Изменяемый ключ теряется

```python
class Box:
    def __init__(self, value):
        self.value = value
    def __eq__(self, other):
        return self.value == other.value
    def __hash__(self):
        return hash(self.value)

box = Box(1)
table = {box: "here"}
box.value = 2
print(box in table, Box(1) in table, len(table))
```

```text
False False 1
```

Запись лежит по старому хешу, а равенство уже новое.

### `defaultdict` создаёт ключ при чтении

```python
from collections import defaultdict

d = defaultdict(list)
if d["missing"]:
    pass
print(dict(d), "other" in d, d.get("other"))
```

```text
{'missing': []} False None
```

`in` и `get` ключ не создают.

### Изменение размера во время обхода

```python
d = {"a": 1, "b": 2}
try:
    for key in d:
        d[key + "x"] = 0
except RuntimeError as error:
    print(error)
```

```text
dictionary changed size during iteration
```

## Компромиссы и альтернативы

| Нужно | Взять |
|---|---|
| поиск по ключу | хеш-таблица |
| порядок ключей и диапазоны | сортированный массив с `bisect`, дерево поиска |
| префиксы строк | trie |
| «возможно, есть» при малой памяти | фильтр Блума |
| очередь между сервисами | [брокер сообщений](../../../rabbitmq/overview.ru.md) |

## Вопросы с собеседований

**1. Как сделать очередь из двух стеков?**

<details><summary>Ответ</summary>

Класть во входной, брать из выходного; когда выходной пуст — переложить всё. Амортизированно `O(1)`.

</details>

**2. Как получить минимум стека за `O(1)`?**

<details><summary>Ответ</summary>

Хранить рядом с каждым элементом минимум на этот момент.

</details>

**3. Что такое коллизия и как её разрешают?**

<details><summary>Ответ</summary>

Разные ключи попали в одну ячейку. Цепочки или открытая адресация.

</details>

**4. Что использует `dict` в CPython?**

<details><summary>Ответ</summary>

Открытую адресацию.

</details>

**5. Почему список нельзя сделать ключом?**

<details><summary>Ответ</summary>

Он изменяем: хеш по содержимому менялся бы, и запись терялась бы. Поэтому `__hash__` у него нет.

</details>

**6. Почему `hash("a")` разный в разных запусках?**

<details><summary>Ответ</summary>

Рандомизация хешей строк против атак на коллизии. Не сохраняйте такие хеши на диск.

</details>

**7. Обязаны ли равные хеши означать равные объекты?**

<details><summary>Ответ</summary>

Нет. Обязательно обратное: равные объекты имеют равные хеши.

</details>

**8. Почему кольцевой буфер удобен для очереди фиксированного размера?**

<details><summary>Ответ</summary>

Индексы начала и конца ходят по кругу: нет сдвигов и выделений памяти.

</details>

**9. Как найти первый неповторяющийся символ?**

<details><summary>Ответ</summary>

Посчитать частоты, затем пройти строку второй раз: `O(n)`.

</details>

**10. Что будет, если у всех ключей одинаковый хеш?**

<details><summary>Ответ</summary>

Таблица продолжит работать правильно, но операции станут `O(n)`, а построение — `O(n²)`.

</details>

## Шпаргалка

| Признак задачи | Структура |
|---|---|
| вложенность, отмена | стек |
| по порядку прихода | очередь |
| следующий больший | монотонный стек |
| «видели ли раньше» | `set` |
| частоты | `Counter` |

## Связанные материалы

- [Согласованное хеширование](../../../system-design/modules/02-scalability-and-load-balancing/overview.ru.md)
- [Модель данных Python](../../../python/modules/17-data-model-internals/overview.ru.md)
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [Python: `object.__hash__`](https://docs.python.org/3/reference/datamodel.html#object.__hash__)
- [Python: PYTHONHASHSEED](https://docs.python.org/3/using/cmdline.html#envvar-PYTHONHASHSEED)
- [CPython: dictobject.c](https://github.com/python/cpython/blob/main/Objects/dictobject.c)
- [Python: queue](https://docs.python.org/3/library/queue.html)
