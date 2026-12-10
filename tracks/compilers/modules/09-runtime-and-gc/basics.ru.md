---
title: "Среда выполнения и сборка мусора: основы"
lang: ru
track: compilers
kind: module
doc: basics
slug: 09-runtime-and-gc
part: 3
tags: [runtime, garbage-collection, reference-counting, mark-and-sweep, copying-gc, generational-gc, write-barrier, tri-color-marking, weak-reference]
versions: "Python 3.12+ (examples run on CPython 3.14.11)"
status: draft
updated: 2026-12-10
---

# Среда выполнения и сборка мусора: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [генерация кода](../08-code-generation/basics.ru.md), [ОС: управление памятью](../../../operating-systems/modules/06-memory-management/overview.ru.md) · **Время:** ~1,5 ч

## Что делает среда выполнения

Компилятор выдаёт код, а работает он вместе со **средой выполнения** (runtime) — библиотекой, которую компилятор вызывает неявно:

| Задача | Пример |
|---|---|
| Выделение памяти под объекты | `new Foo()` в C# превращается в вызов распределителя |
| Освобождение памяти | сборщик мусора, подсчёт ссылок |
| Информация о типах | виртуальные вызовы, `isinstance`, рефлексия |
| Исключения | поиск обработчика и раскрутка стека |
| Потоки и синхронизация | планирование горутин в Go, мониторы в JVM |
| Компиляция во время выполнения | [JIT](../10-jit/overview.ru.md) в .NET, JVM, V8 |

У C среда выполнения крошечная (`crt`), а у Python, Java, C# и Go она большая: это и есть «виртуальная машина» вместе с [интерпретатором или JIT](../06-bytecode-and-vm/overview.ru.md).

## Стек и куча

- **Стек** (stack) хранит кадры вызовов: локальные переменные, аргументы, адрес возврата. Память кадра освобождается сама, когда функция возвращается, см. [кадр стека](../08-code-generation/advanced.ru.md#соглашения-о-вызовах-и-кадр-стека).
- **Куча** (heap) хранит объекты, которые переживают вызвавшую их функцию: их возвращают, сохраняют в поля и коллекции. Когда объект можно освободить, неизвестно заранее: это и решает сборщик мусора.

Компилятор иногда доказывает, что объект не «убегает» из функции, и размещает его на стеке. Это **анализ убегания** (escape analysis), он есть в Go, HotSpot и .NET.

## Как выглядит объект в памяти

Объект в куче — это **заголовок** (header) и поля. В заголовке среда выполнения хранит то, что нужно ей самой: указатель на тип (для виртуальных вызовов и GC), счётчик ссылок или биты для сборщика, иногда хеш и блокировку. В CPython заголовок любого объекта — счётчик ссылок и указатель на тип, по 8 байт на 64-битной платформе:

```python
import sys

print(sys.getsizeof(object()), sys.getsizeof(1), sys.getsizeof(2**100), sys.getsizeof([]), sys.getsizeof([1, 2, 3]))
```

```text
16 28 40 56 88
```

Пустой `object()` — это один заголовок, 16 байт. Число `1` занимает 28 байт: заголовок, поле с размером и знаком и одна 30-битная «цифра». Список хранит в себе только указатели, а сами элементы лежат отдельно. Поэтому в Python миллион чисел в списке занимает намного больше 8 МБ.

## Подсчёт ссылок

**Подсчёт ссылок** (reference counting, RC) хранит в каждом объекте число ссылок на него. Присваивание увеличивает счётчик, выход переменной из области видимости уменьшает его. Как только счётчик стал нулём, объект освобождается, а счётчики всего, на что он ссылался, уменьшаются. CPython использует именно этот механизм:

```python
import sys

data = [1, 2, 3]
print(sys.getrefcount(data))        # +1 for the function argument itself
alias = data
print(sys.getrefcount(data))
del alias
print(sys.getrefcount(data))
```

```text
2
3
2
```

`getrefcount` показывает на единицу больше: аргумент вызова — тоже ссылка. Освобождение при подсчёте ссылок **немедленное и детерминированное**:

```python
class Resource:
    def __init__(self, name):
        self.name = name

    def __del__(self):
        print(f"freed {self.name}")


r = Resource("a")
print("before del")
del r
print("after del")
```

```text
before del
freed a
after del
```

Финализатор `__del__` сработал ровно в момент `del`. Поэтому в CPython файл, открытый без `with`, обычно закрывается сразу. Полагаться на это не стоит: в PyPy, Jython и при наличии циклов так не будет.

Цена подсчёта ссылок — обновление счётчика при **каждом** присваивании. В многопоточной программе эти обновления должны быть атомарными, а это дорого. Это одна из причин, по которым в CPython долго был GIL.

## Циклы

Подсчёт ссылок не освобождает **циклы**: объекты в цикле держат счётчики друг друга выше нуля, даже когда из программы до них не добраться.

```python
import gc

gc.disable()                         # only reference counting from here on
a, b = Resource("left"), Resource("right")
a.other, b.other = b, a              # a cycle: each keeps the other's count above zero
del a, b
print("after del: nothing freed")
print("collected:", gc.collect())
gc.enable()
```

```text
after del: nothing freed
freed left
freed right
collected: 2
```

Поэтому у CPython есть второй механизм — **сборщик циклов** (модуль `gc`). Он периодически ищет группы объектов, на которые есть ссылки только изнутри группы. Swift и Objective-C (ARC) сборщика циклов не имеют: там циклы разрывают вручную слабыми ссылками (`weak`, `unowned`).

## Достижимость и mark-and-sweep

**Трассирующий** сборщик (tracing GC) отвечает на вопрос иначе: объект живой, если до него можно дойти по ссылкам от **корней** (roots). Корни — это локальные переменные во всех кадрах стека, глобальные переменные и регистры. Классический алгоритм **mark-and-sweep** (McCarthy, 1960, для Lisp) работает в две фазы:

1. **маркировка** (mark): обойти граф объектов от корней и пометить всё достижимое;
2. **выметание** (sweep): пройти по всей куче и освободить непомеченное.

Смоделируем кучу словарём «объект → список ссылок»:

```python
class Heap:
    """A toy heap: object id -> list of referenced ids; roots are ids held by the program."""
    def __init__(self):
        self.objects, self.roots, self.next_id = {}, set(), 0

    def new(self, *refs):
        self.next_id += 1
        self.objects[self.next_id] = list(refs)
        return self.next_id


def mark_sweep(heap):
    marked, stack = set(), list(heap.roots)
    while stack:                                   # mark: everything reachable from roots
        obj = stack.pop()
        if obj not in marked:
            marked.add(obj)
            stack.extend(heap.objects[obj])
    garbage = sorted(set(heap.objects) - marked)
    for obj in garbage:                            # sweep: the rest is unreachable
        del heap.objects[obj]
    return garbage


heap = Heap()
leaf = heap.new()
node = heap.new(leaf)
x = heap.new()
y = heap.new(x)
heap.objects[x].append(y)                          # x <-> y cycle
lonely = heap.new()
heap.roots = {node}
print("objects:", sorted(heap.objects))
print("garbage:", mark_sweep(heap))
print("left:", sorted(heap.objects))
```

```text
objects: [1, 2, 3, 4, 5]
garbage: [3, 4, 5]
left: [1, 2]
```

Цикл `3 ↔ 4` собран вместе с одиноким объектом `5`: трассировке циклы не мешают. Плата другая: на время маркировки программа в простейшем варианте **останавливается** (stop-the-world), а время сборки зависит от объёма живых данных. Как сокращают паузы, разобрано в [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) теории.

## Сравнение подходов

| | Подсчёт ссылок | Трассирующая сборка |
|---|---|---|
| Когда освобождается память | сразу, когда счётчик стал нулём | при следующей сборке |
| Циклы | не собирает | собирает |
| Накладные расходы | на каждое присваивание | на сборку, пропорционально живым данным |
| Паузы | короткие, но освобождение длинной цепочки может быть долгим | стоп-паузы, если сборщик не конкурентный |
| Где | CPython (вместе со сборщиком циклов), Swift, `shared_ptr` и `Rc`/`Arc` | .NET, JVM, Go, V8 |

## Типичные ошибки новичков

- ❌ Считать, что объект живёт, пока на него есть хоть одна ссылка → ✅ живёт то, что достижимо из корней. Ссылки из мусора не считаются.
- ❌ Думать, что GC избавляет от утечек → ✅ объект в глобальном словаре или кеше достижим и не будет собран никогда.
- ❌ Закрывать ресурсы в `__del__` или финализаторе → ✅ используйте `with`, `using`, `try/finally`: время финализации не гарантировано.
- ❌ Путать стек и кучу с одноимёнными структурами данных → ✅ это области памяти: стек кадров вызовов и область для объектов произвольного времени жизни.

## Связанные материалы

- [Обзор модуля](overview.ru.md), [продвинутая теория](advanced.ru.md)
- [Python: внутреннее устройство модели данных](../../../python/modules/17-data-model-internals/overview.ru.md) — подсчёт ссылок и `gc` с точки зрения Python
- [C#: память и GC](../../../csharp/modules/12-memory-and-gc/overview.ru.md)
- [ОС: управление памятью](../../../operating-systems/modules/06-memory-management/overview.ru.md) — откуда среда выполнения берёт память

## Источники

- [Python: gc — Garbage Collector interface](https://docs.python.org/3/library/gc.html)
- [Python: sys.getrefcount](https://docs.python.org/3/library/sys.html#sys.getrefcount)
- [CPython: Garbage collector design (InternalDocs)](https://github.com/python/cpython/blob/main/InternalDocs/garbage_collector.md)
- [Wikipedia: Tracing garbage collection](https://en.wikipedia.org/wiki/Tracing_garbage_collection)
