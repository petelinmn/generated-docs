---
title: "Среда выполнения и сборка мусора: продвинутая теория"
lang: ru
track: compilers
kind: module
doc: advanced
slug: 09-runtime-and-gc
part: 3
tags: [runtime, garbage-collection, reference-counting, mark-and-sweep, copying-gc, generational-gc, write-barrier, tri-color-marking, weak-reference]
versions: "Python 3.12+ (examples run on CPython 3.14.11)"
status: draft
updated: 2026-12-10
---

# Среда выполнения и сборка мусора: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Фрагментация и уплотнение

Mark-and-sweep из [основ](basics.ru.md#достижимость-и-mark-and-sweep) оставляет живые объекты на месте, и между ними появляются дыры. Через какое-то время свободной памяти много, но она разбита на куски, и большой объект не помещается — это **фрагментация** (fragmentation). Распределителю приходится искать подходящий кусок по спискам свободных блоков, а это медленнее, чем выделять подряд.

Есть два способа уплотнить память:

- **mark-compact**: после маркировки сдвинуть живые объекты к началу кучи и исправить все указатели на них;
- **копирующая сборка**: перенести живые объекты в другую область целиком.

После уплотнения свободная память — один сплошной участок, и выделение сводится к сдвигу указателя (**bump allocation**): быстрее, чем `malloc`.

## Копирующий сборщик

Куча делится на две половины (semispaces). Программа выделяет память в одной из них. При сборке живые объекты копируются во вторую, и половины меняются ролями. Алгоритм Cheney (1970) копирует объекты в порядке обхода в ширину, а очередью служит сама новая область:

```python
def copying_collect(from_space, roots):
    """Cheney's algorithm. Objects are (name, [field addresses]); addresses are list indices."""
    to_space, forward = [], {}

    def copy(addr):
        if addr not in forward:                       # first visit: move it, leave a forwarding address
            forward[addr] = len(to_space)
            to_space.append(from_space[addr])
        return forward[addr]

    new_roots = [copy(r) for r in roots]
    scan = 0
    while scan < len(to_space):                       # to-space doubles as the BFS queue
        name, fields = to_space[scan]
        to_space[scan] = (name, [copy(f) for f in fields])
        scan += 1
    return to_space, new_roots


heap = [("A", [3]), ("dead1", []), ("B", []), ("C", [2, 0]), ("dead2", [1])]
to_space, roots = copying_collect(heap, roots=[0])
print("roots:", roots)
for addr, obj in enumerate(to_space):
    print(addr, obj)
```

```text
roots: [0]
0 ('A', [1])
1 ('C', [2, 0])
2 ('B', [])
```

- Мёртвые объекты `dead1` и `dead2` даже не просмотрены: стоимость копирующей сборки пропорциональна **живым** данным, а не всей куче.
- Живые объекты легли подряд: `A`, `C`, `B`. Ссылки переписаны на новые адреса: `C` ссылается на `2` (`B`) и `0` (`A`).
- **Адрес пересылки** (forwarding address, словарь `forward`) не даёт скопировать объект дважды и сохраняет общие ссылки и циклы: `C → A` указывает на ту же копию `A`.
- Цена — половина памяти простаивает, а долгоживущие большие объекты копируются снова и снова.

Перемещение объектов имеет последствие: адрес объекта меняется. Поэтому в .NET объект нужно **закрепить** (pinning), прежде чем отдавать его адрес в неуправляемый код. В Go сборщик не перемещающий, и указатели остаются стабильными.

## Поколения

**Гипотеза поколений** (generational hypothesis): большинство объектов умирает молодыми. Временные строки, итераторы, объекты запроса живут миллисекунды, а кеши и конфигурация — всю жизнь процесса. Отсюда **поколенческий** сборщик (generational GC):

- новые объекты попадают в **молодое поколение** (young generation, nursery), маленькое и часто собираемое;
- **малая сборка** (minor GC) просматривает только молодое поколение. Выжившие объекты **продвигаются** (promotion) в старое поколение;
- **полная сборка** (major или full GC) просматривает всё, но редко.

Есть проблема: малая сборка не просматривает старое поколение, а старый объект может ссылаться на молодой. Если такую ссылку не учесть, живой молодой объект будет собран. Решение — **барьер записи** (write barrier). Это небольшой код, который компилятор вставляет в каждую запись указателя в поле. Если старый объект начинает указывать на молодой, барьер запоминает его в **запомненном множестве** (remembered set) или **таблице карт** (card table). Малая сборка добавляет эти ссылки к корням.

```python
class GenHeap:
    """Two generations; a minor GC scans only the young one, starting from roots + remembered set."""
    def __init__(self, barrier=True):
        self.young, self.old = {}, {}
        self.remembered = set()                       # old objects that point into the young generation
        self.roots, self.barrier, self.next_id = set(), barrier, 0

    def new(self, *refs):
        self.next_id += 1
        self.young[self.next_id] = list(refs)
        return self.next_id

    def write(self, obj, target):
        """obj.field = target"""
        (self.young.get(obj) if obj in self.young else self.old[obj]).append(target)
        if self.barrier and obj in self.old and target in self.young:
            self.remembered.add(obj)                  # the write barrier

    def minor_gc(self):
        start = set(self.roots)
        for old_obj in self.remembered:
            start |= set(self.old[old_obj])
        live, stack = set(), [o for o in start if o in self.young]
        while stack:
            obj = stack.pop()
            if obj not in live:
                live.add(obj)
                stack.extend(r for r in self.young[obj] if r in self.young)
        freed = sorted(set(self.young) - live)
        for obj in live:                              # survivors are promoted
            self.old[obj] = self.young[obj]
        self.young, self.remembered = {}, set()
        return freed


for barrier in (True, False):
    h = GenHeap(barrier)
    cache = h.new()
    h.roots = {cache}
    h.minor_gc()                                      # cache survives and becomes old
    item = h.new()
    h.write(cache, item)                              # old -> young pointer
    print(f"barrier={barrier}: freed {h.minor_gc()}, cache still points to {h.old[cache]}")
```

```text
barrier=True: freed [], cache still points to [2]
barrier=False: freed [2], cache still points to [2]
```

Без барьера объект `2` собран, хотя старый `cache` всё ещё на него ссылается: в настоящей среде выполнения это висячий указатель и повреждение памяти. Барьер стоит несколько команд на каждую запись указателя. Это налог, который программа платит за короткие малые сборки.

## Сборщик циклов CPython

CPython сочетает подсчёт ссылок со сборщиком циклов. Сборщик просматривает только **контейнеры** (списки, словари, экземпляры классов): числа и строки не могут образовать цикл. Объекты делятся на три поколения:

```python
import gc

print(gc.get_threshold())
print(gc.isenabled(), len(gc.get_stats()))
```

```text
(2000, 10, 10)
True 3
```

- Сборка поколения 0 запускается, когда число выделенных контейнеров минус освобождённые превысит первый порог (2000 в CPython 3.14). Поколение 1 собирается после 10 сборок поколения 0, и так далее. Текущие счётчики показывает `gc.get_count()`.
- Чтобы найти цикл, сборщик для каждого контейнера вычитает из его счётчика ссылки изнутри просматриваемого множества. Если остаток ноль, внешних ссылок нет, и объект недостижим, если до него не доберутся объекты с внешними ссылками.
- CPython 3.14 вышел с **инкрементальным** сборщиком, но из-за роста потребления памяти в продакшене в исправительных выпусках 3.14 его заменили обратно на поколенческий из 3.13. В 3.14.11, на котором выполнены примеры, поколений снова три.

`gc.freeze()` переносит все текущие объекты в «постоянное» поколение, которое сборщик не просматривает:

```python
import gc

gc.collect()
gc.freeze()                                           # move everything into a permanent generation
print("frozen:", gc.get_freeze_count() > 0)
gc.unfreeze()
```

```text
frozen: True
```

Зачем это нужно: после `fork()` дочерний процесс делит страницы памяти с родителем, пока их не изменит (copy-on-write). Сборщик циклов пишет в заголовки объектов, и страницы копируются, даже если программа их не трогала. `gc.freeze()` перед `fork()` в серверах с пулом процессов предотвращает это.

## Слабые ссылки

**Слабая ссылка** (weak reference) указывает на объект, но не удерживает его: она не увеличивает счётчик и не считается при трассировке. Когда объект собран, слабая ссылка возвращает `None`. Это естественный инструмент для кешей и обратных ссылок «ребёнок → родитель»:

```python
import weakref


class Image:
    def __init__(self, name):
        self.name = name


cache = weakref.WeakValueDictionary()
img = Image("logo.png")
cache["logo"] = img
print("logo" in cache)
del img                                               # the only strong reference
print("logo" in cache)

r = weakref.ref(Image("tmp"), lambda ref: print("callback: referent is gone"))
print(r())
```

```text
True
False
callback: referent is gone
None
```

`WeakValueDictionary` сама удаляет записи, чьи объекты собраны. Временный `Image("tmp")` умер сразу после создания слабой ссылки, поэтому обратный вызов сработал до `print(r())`. Аналоги: `WeakReference<T>` и `ConditionalWeakTable` в .NET, `WeakRef` и `FinalizationRegistry` в JavaScript, `weak` в Swift, `Weak` в Rust.

## Паузы, пропускная способность и память

| Цель | Что это | Чем достигается |
|---|---|---|
| Короткие паузы (latency) | программа не останавливается надолго | инкрементальная и конкурентная сборка, барьеры |
| Пропускная способность (throughput) | доля времени на полезную работу | stop-the-world параллельная сборка без барьеров на чтение |
| Экономия памяти (footprint) | куча ненамного больше живых данных | частые сборки, уплотнение |

Улучшить одно можно только за счёт другого. Поэтому у JVM несколько сборщиков (Parallel, G1, ZGC), а у .NET и Go есть настройки: режимы сервера и рабочей станции, `GOGC`, `GOMEMLIMIT`. Конкретика — в [экспертной теории](expert.ru.md#справочник-сборщики-в-средах-выполнения).

## Лучшие практики

- Меньше выделений — меньше сборок: переиспользуйте буферы, избегайте лишних временных объектов в горячих циклах.
- Долгоживущие кеши ограничивайте по размеру или стройте на слабых ссылках.
- Освобождайте внешние ресурсы явно (`with`, `using`), а не через финализаторы.
- Измеряйте: `gc.get_stats()` и `gc.callbacks` в Python, `dotnet-counters` в .NET, `GODEBUG=gctrace=1` в Go, журнал GC в JVM.
- Не отключайте сборщик «для скорости», не понимая, откуда берутся циклы: память будет расти.

## Частые ошибки

- ❌ Писать свой барьер «по необходимости» → ✅ барьер нужен на **каждой** записи указателя, пропуск одного места ломает сборку.
- ❌ Считать, что поколенческий сборщик быстрее всегда → ✅ если объекты живут долго (большие кеши), малые сборки впустую копируют и продвигают их.
- ❌ Хранить адрес перемещаемого объекта в неуправляемом коде → ✅ закрепляйте объект (`fixed`, `GCHandle`) или копируйте данные.
- ❌ Ожидать, что слабая ссылка продержит объект до конца функции → ✅ без сильной ссылки объект может быть собран сразу.

## Связанные материалы

- [Обзор модуля](overview.ru.md), [основы](basics.ru.md), [экспертная теория](expert.ru.md)
- [C#: память и GC](../../../csharp/modules/12-memory-and-gc/overview.ru.md) — поколения, LOH, закрепление в .NET
- [Go: память и GC](../../../golang/modules/15-memory-and-gc/overview.ru.md) — `GOGC` и анализ убегания
- [JavaScript: производительность и память](../../../javascript/modules/19-performance-and-memory/overview.ru.md) — `WeakRef` и утечки в V8
- [ОС: процессы и потоки](../../../operating-systems/modules/02-processes-and-threads/overview.ru.md) — `fork` и copy-on-write

## Источники

- [Python: gc — Garbage Collector interface](https://docs.python.org/3/library/gc.html)
- [Python: weakref — Weak references](https://docs.python.org/3/library/weakref.html)
- [CPython: Garbage collector design (InternalDocs)](https://github.com/python/cpython/blob/main/InternalDocs/garbage_collector.md)
- [Python discussion: Reverting the incremental GC in Python 3.14 and 3.15](https://discuss.python.org/t/reverting-the-incremental-gc-in-python-3-14-and-3-15/107014)
- [Cheney. A nonrecursive list compacting algorithm (CACM, 1970)](https://dl.acm.org/doi/10.1145/362790.362798)
- [Jones, Hosking, Moss. The Garbage Collection Handbook](https://gchandbook.org/)
