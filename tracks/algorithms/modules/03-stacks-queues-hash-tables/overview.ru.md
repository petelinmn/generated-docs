---
title: "Стеки, очереди и хеш-таблицы"
lang: ru
track: algorithms
kind: module
doc: overview
slug: 03-stacks-queues-hash-tables
part: 1
levels: [1, 2, 3, 4]
tags: [computer-science, data-structures, stack, queue, hash-table]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Стеки, очереди и хеш-таблицы

🌐 **Русский** · [English](overview.en.md)

## Коротко

Стек отдаёт последний добавленный элемент, очередь — первый, а хеш-таблица находит значение по ключу в среднем за `O(1)`. Это три самые частые структуры в прикладном коде: отмена действий, обработка задач по порядку, индексы и кеши.

## Ключевые идеи

- Стек работает по правилу LIFO: в Python это `list` с `append` и `pop`.
- Очередь работает по правилу FIFO: берите `collections.deque`, а не `list.pop(0)`.
- Хеш-таблица превращает ключ в номер ячейки с помощью хеш-функции.
- Разные ключи могут попасть в одну ячейку: коллизии решают цепочками или открытой адресацией.
- Таблица расширяется при заполнении, поэтому вставка амортизированно `O(1)` в среднем.
- Ключ должен быть хешируемым, а равные ключи — давать равные хеши.

## Минимальный пример

```python
from collections import deque

stack = [1, 2, 3]
queue = deque([1, 2, 3])
ages = {"ann": 31}

print(stack.pop(), queue.popleft(), ages.get("bob", "unknown"))
```

```text
3 1 unknown
```

## Когда применять, а когда нет

- ✅ Стек — вложенность: скобки, обход в глубину, отмена.
- ✅ Очередь — обработка по порядку, обход в ширину.
- ✅ Хеш-таблица — поиск по ключу, подсчёт, удаление дубликатов.
- ❌ Хеш-таблица, когда нужны диапазоны или обход по возрастанию ключей: нужна сортированная структура.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | стек, очередь, хеш-таблица и их типы в Python |
| [2. Продвинутая теория](advanced.ru.md) | монотонный стек, скользящее окно, коллизии, расширение, свои ключи |
| [3. Экспертная теория](expert.ru.md) | устройство `dict`, справочник, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn algorithms 03-stacks-queues-hash-tables level 5` |
| 6. Тесты | ещё не создан — `/learn algorithms 03-stacks-queues-hash-tables level 6` |

## Связанные материалы

- Пререквизиты: [02 · Массивы и связные списки](../02-arrays-and-linked-lists/overview.ru.md)
- Дальше: [04 · Рекурсия и бинарный поиск](../04-recursion-and-binary-search/overview.ru.md)
- То же в других треках: [коллекции C#](../../../csharp/modules/06-collections-and-generics/overview.ru.md), [структуры данных Python](../../../python/modules/02-types-and-data-structures/overview.ru.md)
- Как устроены `Dictionary`, `HashSet`, `Queue` и `Stack` в .NET: [справочник коллекций .NET](../../../csharp/modules/06a-collections-catalog/expert.ru.md)
- Применение: [кеширование в system design](../../../system-design/modules/03-caching/overview.ru.md)
- Криптографические хеши — другая задача: [хеш-функции и MAC](../../../cryptography/modules/02-hashes-and-mac/overview.ru.md)
- Очередь и стек в обходах: [Графы и обходы](../08-graphs/overview.ru.md)
- Хеш-соединение в ClickHouse: [Соединения и словари](../../../clickhouse/modules/07-joins-and-dictionaries/overview.ru.md)
