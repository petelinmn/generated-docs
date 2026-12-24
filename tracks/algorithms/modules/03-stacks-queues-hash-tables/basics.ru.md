---
title: "Стеки, очереди и хеш-таблицы: базовая теория"
lang: ru
track: algorithms
kind: module
doc: basics
slug: 03-stacks-queues-hash-tables
part: 1
tags: [computer-science, data-structures, stack, queue, hash-table]
versions: "Python 3.15"
status: draft
updated: 2026-12-24
---

# Стеки, очереди и хеш-таблицы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [массивы и связные списки](../02-arrays-and-linked-lists/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Массив и связный список из [модуля 02](../02-arrays-and-linked-lists/basics.ru.md) хранят последовательность. Чаще важно другое: в каком порядке обрабатывать элементы или как быстро найти значение по ключу. Для этого есть стек, очередь и хеш-таблица. К концу модуля читатель умеет:

- применять стек (LIFO) и очередь (FIFO) и выбирать правильную реализацию в Python;
- объяснить, как хеш-таблица ищет по ключу за `O(1)` в среднем;
- описать коллизии, цепочки и коэффициент загрузки;
- использовать `dict`, `set` и `Counter` вместо перебора.

## Модель: стопка тарелок, очередь в кассу и картотека

**Стек (stack)** — стопка тарелок: берёшь последнюю положенную (LIFO — last in, first out). Так работают отмена действий и проверка скобок. **Очередь (queue)** — очередь в кассу: обслуживают в порядке прихода (FIFO). **Хеш-таблица** — картотека со шкафом ящиков: **хеш-функция** превращает ключ в число, число — в номер ящика, поэтому нужную карточку находят сразу, а не листают все. Если двум ключам достаётся один ящик, это **коллизия**; их хранят цепочкой внутри ящика. Когда ящики переполняются, шкаф увеличивают и карточки раскладывают заново.

```mermaid
flowchart LR
  K["key"] --> H["hash(key)"] --> I["index = hash mod size"] --> S["slot: chain of pairs"]
  S --> V["value"]
```

## Зачем это нужно

Часто важен не произвольный доступ, а порядок: что обработать следующим — или быстрый поиск: что связано с этим ключом.

## Стек

LIFO (last in, first out): последним пришёл — первым ушёл. Классическая задача — проверка скобок:

```python
def balanced(text):
    pairs = {")": "(", "]": "[", "}": "{"}
    stack = []
    for ch in text:
        if ch in pairs.values():
            stack.append(ch)
        elif ch in pairs:
            if not stack or stack.pop() != pairs[ch]:
                return False
    return not stack

print(balanced("a[(b)]{}"), balanced("([)]"), balanced("(("))
```

```text
True False False
```

## Очередь

FIFO (first in, first out): обслуживаем в порядке прихода.

```python
from collections import deque

jobs = deque(["build", "test"])
jobs.append("deploy")
while jobs:
    print(jobs.popleft(), end=" ")
```

```text
build test deploy
```

`list.pop(0)` сдвигает все элементы и стоит `O(n)`; `deque.popleft` стоит `O(1)`.

## Хеш-таблица

Хеш-функция превращает ключ в число, число — в номер ячейки. Поэтому поиск не зависит от количества элементов (в среднем).

```mermaid
flowchart LR
    K["key"] --> H["hash(key)"] --> I["index = hash mod size"] --> S["slot"]
```

В Python это `dict` (ключ → значение) и `set` (только ключи).

```python
from collections import Counter

counts = {}
for word in "to be or not to be".split():
    counts[word] = counts.get(word, 0) + 1
print(counts)
print(Counter("to be or not to be".split()).most_common(2))
```

```text
{'to': 2, 'be': 2, 'or': 1, 'not': 1}
[('to', 2), ('be', 2)]
```

`dict` сохраняет порядок вставки ключей.

## Сценарий: своя хеш-таблица с цепочками

Таблица из десяти слов показывает три идеи сразу: коллизии (разные ключи в одном слоте), цепочки внутри слота и перестроение при росте. Хеш здесь простой, сумма кодов символов: слова `tea`, `eat`, `ate` — анаграммы и всегда сталкиваются. Встроенный `hash()` для строк в Python случаен между запусками, поэтому для воспроизводимого вывода он не годится.

```python
class HashTable:
    """A hash table with chaining: every slot holds a list of (key, value) pairs."""

    def __init__(self, size=4):
        self.slots = [[] for _ in range(size)]
        self.count = 0

    def _slot(self, key):
        # A fixed hash instead of hash(): str hashes change between Python runs.
        return sum(map(ord, key)) % len(self.slots)

    def put(self, key, value):
        slot = self.slots[self._slot(key)]
        for i, (k, _) in enumerate(slot):
            if k == key:
                slot[i] = (key, value)
                return
        slot.append((key, value))
        self.count += 1
        if self.count > 2 * len(self.slots):      # load factor too high: grow and rehash
            self._grow()

    def get(self, key):
        for k, v in self.slots[self._slot(key)]:
            if k == key:
                return v
        raise KeyError(key)

    def _grow(self):
        old = [pair for slot in self.slots for pair in slot]
        self.slots = [[] for _ in range(len(self.slots) * 2)]
        self.count = 0
        for k, v in old:
            self.put(k, v)

    def longest_chain(self):
        return max(len(slot) for slot in self.slots)

table = HashTable()
for name in ["tea", "eat", "ate", "milk", "bread", "apple", "pear", "plum", "fig", "kiwi"]:
    table.put(name, len(name))
    print(f"{name:>6}: slots={len(table.slots):>2}, longest chain={table.longest_chain()}")
print(table.get("kiwi"), table.get("tea"))

# Why dict keys must be immutable:
try:
    {["a", "list"]: 1}
except TypeError as error:
    print("TypeError:", error)
```

```text
   tea: slots= 4, longest chain=1
   eat: slots= 4, longest chain=2
   ate: slots= 4, longest chain=3
  milk: slots= 4, longest chain=3
 bread: slots= 4, longest chain=4
 apple: slots= 4, longest chain=5
  pear: slots= 4, longest chain=5
  plum: slots= 4, longest chain=6
   fig: slots= 8, longest chain=4
  kiwi: slots= 8, longest chain=4
4 3
TypeError: unhashable type: 'list'
```

### Разбор

- Три анаграммы попадают в один слот: цепочка длиной 3 сразу после `ate`. Поиск в такой цепочке идёт перебором, поэтому длинные цепочки превращают `O(1)` в `O(n)`.
- Когда число пар превышает удвоенное число слотов (коэффициент загрузки больше 2), таблица удваивается и все пары перераспределяются (`_grow`). Это дорогая, но редкая операция; поэтому вставка остаётся `O(1)` **амортизированно** (как рост списка в [модуле 02](../02-arrays-and-linked-lists/basics.ru.md)).
- Качество хеш-функции решает всё: хорошая размазывает ключи равномерно, плохая (как сумма кодов) создаёт скопления.
- Ключи словаря должны быть неизменяемыми: список как ключ даёт `TypeError: unhashable type: 'list'`, потому что изменение ключа на месте поменяло бы его хеш и «потеряло» значение.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| проверка вложенности (скобки, теги), отмена действий | стек (`list.append`/`pop`) | очередь |
| обработка по порядку прихода (задания, обход в ширину) | очередь (`deque`) | `list.pop(0)` |
| быстрый поиск по ключу, подсчёт, уникальность | `dict`, `set`, `Counter` | перебор списка (`O(n)`) |
| данные нужны упорядоченными по ключу | отсортированный список или дерево ([модуль 06](../06-trees/basics.ru.md)) | хеш-таблица (порядок не по ключу) |
| ключи изменяемые (списки) | превратить в `tuple` или строку | список как ключ (`TypeError`) |

Сравнение с аналогами: Хеш-таблица даёт поиск за `O(1)` в среднем, но не упорядочена по ключу и в худшем случае (много коллизий) падает до `O(n)`; сбалансированное дерево даёт `O(log n)` и порядок. В Python `dict` с 3.7 сохраняет порядок вставки, но это не порядок по ключу. Для стека и очереди в других языках есть те же структуры (`Stack<T>`, `Queue<T>` в C#, каналы и срезы в Go). Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Что вернёт `balanced("([)]")` и почему?
2. Почему в примере `put` перестраивает таблицу при большом числе пар?
3. Что произойдёт, если использовать список как ключ словаря?

<details>
<summary>Ответы</summary>

1. `False`: после `(` и `[` скобка `)` не совпадает с вершиной стека `[`; стек проверяет вложенность, а не только количество.
2. Длинные цепочки замедляют поиск; при росте таблицы цепочки укорачиваются. Редкая дорогая перестройка даёт `O(1)` амортизированно.
3. `TypeError: unhashable type: 'list'`: изменяемый объект нельзя хешировать, иначе изменение ключа сломало бы поиск.

</details>

## Ошибки новичка

- ❌ `stack.pop()` без проверки пустоты → ✅ `if stack:`.
- ❌ `d[key]` для возможно отсутствующего ключа → ✅ `d.get(key, default)` или `defaultdict`.
- ❌ Список в качестве ключа → ✅ кортеж: список изменяем и не хешируется.

## Итоги

- Стек (LIFO) и очередь (FIFO) определяют порядок обработки; очередь строят на `deque`.
- Хеш-таблица превращает ключ в номер слота хеш-функцией: поиск, вставка и удаление `O(1)` в среднем.
- Коллизии разрешаются цепочками; при высокой загрузке таблица растёт и перераспределяет ключи.
- Ключи должны быть хешируемыми (неизменяемыми); порядок по ключу хеш-таблица не даёт.
- `dict`, `set` и `Counter` вместо перебора списка превращают `O(n)` в `O(1)`.

**Дальше:** как разбивать задачу на более мелкие такого же вида — рекурсия и бинарный поиск — в [модуле 04](../04-recursion-and-binary-search/basics.ru.md).

## Связанные материалы

- [Типы и структуры данных Python](../../../python/modules/02-types-and-data-structures/overview.ru.md)
- Дальше: [продвинутая теория](advanced.ru.md)

## Источники

- [Python: Using Lists as Stacks and Queues](https://docs.python.org/3/tutorial/datastructures.html#using-lists-as-stacks)
- [Python: Mapping Types — dict](https://docs.python.org/3/library/stdtypes.html#mapping-types-dict)
