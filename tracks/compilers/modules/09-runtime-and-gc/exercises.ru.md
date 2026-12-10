---
title: "Среда выполнения и сборка мусора: упражнения"
lang: ru
track: compilers
kind: module
doc: exercises
slug: 09-runtime-and-gc
part: 3
tags: [runtime, garbage-collection, reference-counting, mark-and-sweep, copying-gc, generational-gc, write-barrier, tri-color-marking, weak-reference]
versions: "Python 3.12+ (examples run on CPython 3.14.11)"
status: draft
updated: 2026-12-10
---

# Среда выполнения и сборка мусора: упражнения

🌐 **Русский** · [English](exercises.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [квиз](quiz.ru.md) · **4. Упражнения**

Упражнения 3 и 5 используют `copying_collect` из [продвинутой теории](advanced.ru.md#копирующий-сборщик) и `IncrementalMarker` из [экспертной](expert.ru.md#трёхцветная-маркировка).

## Упражнение 1 🟢. Каскадное освобождение

Напишите кучу с подсчётом ссылок: `new(name, *children)`, `incref`, `decref`. Когда счётчик падает до нуля, объект освобождается, и счётчики его детей уменьшаются. Постройте цепочку `a → b → c`, удержите `a` локальной переменной и отпустите её. В каком порядке освободятся объекты?

<details>
<summary>Подсказка</summary>

`decref` рекурсивно вызывает `decref` для детей освобождённого объекта.

</details>

<details>
<summary>Решение</summary>

```python
class RcHeap:
    """Reference counting with cascading frees."""
    def __init__(self):
        self.refs, self.count, self.freed = {}, {}, []

    def new(self, name, *children):
        self.refs[name], self.count[name] = list(children), 0
        for child in children:
            self.count[child] += 1
        return name

    def incref(self, name):
        self.count[name] += 1

    def decref(self, name):
        self.count[name] -= 1
        if self.count[name] == 0:
            self.freed.append(name)
            for child in self.refs.pop(name):         # freeing an object releases what it held
                self.decref(child)


h = RcHeap()
h.new("c")
h.new("b", "c")
h.new("a", "b")
h.incref("a")                                         # a local variable holds a
h.decref("a")                                         # the variable goes out of scope
print(h.freed)
```

```text
['a', 'b', 'c']
```

Освобождение одного объекта освободило всю цепочку. На длинном связном списке рекурсия переполнит стек, а пауза станет долгой. Поэтому реализации подсчёта ссылок откладывают освобождение (CPython использует «мусорный бак» trashcan для глубоких структур).

</details>

## Упражнение 2 🟢. Удерживаемая память

Напишите `retained(objects, roots, removed)`: какие объекты станут мусором, если корень `removed` перестанет быть корнем. Проверьте на графе, где `session` и `config` ссылаются на общий `user`.

<details>
<summary>Подсказка</summary>

Разница двух множеств достижимости: от всех корней и от корней без `removed`.

</details>

<details>
<summary>Решение</summary>

```python
def retained(objects, roots, removed):
    """Names that become garbage if `removed` is dropped from the roots."""
    def reachable(start):
        seen, stack = set(), list(start)
        while stack:
            obj = stack.pop()
            if obj not in seen:
                seen.add(obj)
                stack.extend(objects[obj])
        return seen
    return sorted(reachable(roots) - reachable(set(roots) - {removed}))


objects = {"session": ["user", "cart"], "user": ["avatar"], "cart": ["item1", "item2"],
           "config": ["user"], "avatar": [], "item1": [], "item2": []}
print(retained(objects, {"session", "config"}, "session"))
print(retained(objects, {"session", "config"}, "config"))
```

```text
['cart', 'item1', 'item2', 'session']
['config']
```

`user` и `avatar` не освободятся ни в одном случае: их держит второй корень. Профилировщики памяти называют это **удерживаемым размером** (retained size): сколько памяти вернётся, если убрать объект. Он часто намного меньше, чем всё, до чего объект достаёт.

</details>

## Упражнение 3 🟡. Порядок копирования и локальность

Напишите `copying_collect_dfs`: копирующий сборщик, который кладёт детей сразу после родителя (обход в глубину). Сравните раскладку дерева с BFS-версией Cheney.

<details>
<summary>Подсказка</summary>

Сначала зарезервируйте место под объект в новой области, потом рекурсивно копируйте поля.

</details>

<details>
<summary>Решение</summary>

```python
def copying_collect_dfs(from_space, roots):
    to_space, forward = [], {}

    def copy(addr):
        if addr in forward:
            return forward[addr]
        forward[addr] = len(to_space)
        to_space.append(None)
        name, fields = from_space[addr]
        new_fields = []
        to_space[forward[addr]] = (name, new_fields)
        for field in fields:                          # children right after the parent: depth-first
            new_fields.append(copy(field))
        return forward[addr]

    return to_space, [copy(r) for r in roots]


tree = [("root", [1, 2]), ("left", [3]), ("right", [4]), ("left.child", []), ("right.child", [])]
print([name for name, _ in copying_collect(tree, [0])[0]])
print([name for name, _ in copying_collect_dfs(tree, [0])[0]])
```

```text
['root', 'left', 'right', 'left.child', 'right.child']
['root', 'left', 'left.child', 'right', 'right.child']
```

При обходе в глубину `left.child` лежит рядом с `left`: программа, которая спускается по дереву, чаще попадает в ту же строку кеша. Цена — рекурсия или явный стек, а Cheney обходится без дополнительной памяти. Реальные сборщики используют гибриды, например иерархический порядок копирования.

</details>

## Упражнение 4 🟡. Кеш, который не держит объекты

Сравните обычный словарь и `weakref.WeakValueDictionary` как кеш объектов, которыми больше никто не владеет. Сколько записей останется в каждом?

<details>
<summary>Решение</summary>

```python
import weakref


class Report:
    def __init__(self, name):
        self.name = name


strong_cache, weak_cache = {}, weakref.WeakValueDictionary()
for i in range(3):
    strong_cache[f"s{i}"] = Report(f"s{i}")          # the dict is the only owner
    weak_cache[f"w{i}"] = Report(f"w{i}")            # nobody owns these
print(len(strong_cache), len(weak_cache))
```

```text
3 0
```

Обычный словарь сам удерживает объекты: без ограничения размера это утечка. Слабый кеш не удерживает ничего: запись живёт, пока объектом пользуется кто-то ещё. Значит, слабый кеш подходит для «канонических» объектов, которые и так где-то используются, но не для кеша результатов вычислений: там нужен LRU с ограничением (`functools.lru_cache(maxsize=...)`).

</details>

## Упражнение 5 🔴. Барьер удаления

Добавьте к `IncrementalMarker` барьер Yuasa: при удалении ссылки `obj → target` старая цель красится в серый. Повторите сценарий из [экспертной теории](expert.ru.md#трёхцветная-маркировка), где запись `A.f = C` идёт **без** барьера вставки. Выживет ли `C`?

<details>
<summary>Решение</summary>

```python
class SnapshotMarker(IncrementalMarker):
    """Yuasa deletion barrier: shade the old target when a pointer is overwritten."""
    def delete(self, obj, target):
        self.objects[obj].remove(target)
        self.shade(target)


objects = {"A": ["B"], "B": ["C"], "C": []}
gc_run = SnapshotMarker(objects, roots=["A"], barrier=False)
gc_run.step()
gc_run.objects["A"].append("C")                       # the store itself has no barrier
gc_run.delete("B", "C")                               # the deletion barrier keeps C alive
print(gc_run.finish(), gc_run.color)
```

```text
[] {'A': 'black', 'B': 'black', 'C': 'black'}
```

`C` выжил: барьер удаления сохраняет всё, что было достижимо в начале маркировки (snapshot-at-the-beginning). Обратная сторона — объект, который стал мусором во время маркировки, доживёт до следующего цикла («плавающий мусор», floating garbage).

</details>
