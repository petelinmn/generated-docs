---
title: "Упражнения: стеки, очереди и хеш-таблицы"
lang: ru
track: algorithms
kind: module
doc: exercises
slug: 03-stacks-queues-hash-tables
part: 1
tags: [computer-science, data-structures, stack, queue, hash-table]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Упражнения: стеки, очереди и хеш-таблицы

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Группы анаграмм

**Задача:** сгруппируй слова, состоящие из одних и тех же букв.

**Ожидаемый результат:**

```text
["eat", "tea", "tan", "ate", "nat"] -> [["eat", "tea", "ate"], ["tan", "nat"]]
```

<details><summary>Подсказка</summary>

Что одинаково у всех анаграмм?

</details>

<details><summary>Решение</summary>

```python
from collections import defaultdict

def group_anagrams(words):
    groups = defaultdict(list)
    for word in words:
        groups["".join(sorted(word))].append(word)
    return list(groups.values())

print(group_anagrams(["eat", "tea", "tan", "ate", "nat"]))
```

```text
[['eat', 'tea', 'ate'], ['tan', 'nat']]
```

Отсортированные буквы — общий ключ. Время `O(n·L log L)` для слов длины `L`.

</details>

## 2. 🟡 Очередь из двух стеков

**Задача:** реализуй `push` и `pop` очереди, используя только два списка как стеки.

**Ожидаемый результат:**

```text
push 1, push 2, pop -> 1, push 3, pop -> 2, pop -> 3
```

<details><summary>Подсказка</summary>

Перекладывание из одного стека в другой меняет порядок на обратный.

</details>

<details><summary>Решение</summary>

```python
class Queue:
    def __init__(self):
        self.inbox, self.outbox = [], []

    def push(self, x):
        self.inbox.append(x)

    def pop(self):
        if not self.outbox:
            while self.inbox:
                self.outbox.append(self.inbox.pop())
        return self.outbox.pop()

q = Queue()
q.push(1)
q.push(2)
first = q.pop()
q.push(3)
print(first, q.pop(), q.pop())
```

```text
1 2 3
```

Каждый элемент перекладывается один раз, поэтому `pop` амортизированно `O(1)`.

</details>

## 3. 🔴 Кеш LRU

**Задача:** кеш на `capacity` записей с `get` и `put` за `O(1)`; при переполнении вытесняется давно не использованная.

**Ожидаемый результат:**

```text
capacity 2: put a, put b, get a, put c -> keys a, c
```

<details><summary>Подсказка</summary>

`OrderedDict.move_to_end` и `popitem(last=False)`.

</details>

<details><summary>Решение</summary>

```python
from collections import OrderedDict

class LRUCache:
    def __init__(self, capacity):
        self.capacity, self.data = capacity, OrderedDict()

    def get(self, key):
        if key not in self.data:
            return None
        self.data.move_to_end(key)
        return self.data[key]

    def put(self, key, value):
        self.data[key] = value
        self.data.move_to_end(key)
        if len(self.data) > self.capacity:
            self.data.popitem(last=False)

cache = LRUCache(2)
cache.put("a", 1)
cache.put("b", 2)
cache.get("a")
cache.put("c", 3)
print(list(cache.data))
```

```text
['a', 'c']
```

Порядок в словаре отражает давность использования: начало — кандидат на вытеснение.

</details>
