---
title: "Управление памятью: экспертная теория"
lang: ru
track: operating-systems
kind: module
doc: expert
slug: 06-memory-management
part: 2
tags: [computer-science, operating-systems, memory-allocator, fragmentation, segmentation, memory-leak]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Управление памятью: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

**Два уровня.** Ядро выдаёт страницы (в Linux — система близнецов, поверх неё слэб-аллокаторы для объектов ядра). Библиотечный `malloc` берёт память через `brk`/`mmap` и делит её сам.

**CPython** обслуживает мелкие объекты (до 512 байт) собственным аллокатором pymalloc с аренами и пулами; в free-threaded сборке используется mimalloc.

```python
import sys

items, sizes = [], set()
for i in range(100):
    items.append(i)
    sizes.add(sys.getsizeof(items))
print(len(sizes) < 20)               # capacity grows in steps, not on every append
```

```text
True
```

## Справочник

| Аллокатор | Выделение | Освобождение | Фрагментация | Применение |
|---|---|---|---|---|
| арена | сдвиг | всё разом | нет внутри | запросы, компиляторы |
| слэб / пул | `O(1)` | `O(1)` | внутренняя | одинаковые объекты |
| близнецы | `O(log n)` | склейка | внутренняя до ~50% | страницы ядра |
| список свободных блоков | поиск | склейка | внешняя | общий случай |

| Ошибка памяти | Что это | Чем искать |
|---|---|---|
| утечка | не освободили | профилировщик кучи |
| use-after-free | обращение после освобождения | AddressSanitizer |
| double free | двойное освобождение | AddressSanitizer |
| переполнение | выход за границы | ASan, проверки границ |

## Подвохи

### Цикл ссылок

```python
import gc, weakref

class Node:
    pass

a, b = Node(), Node()
a.other, b.other = b, a              # a reference cycle
probe = weakref.ref(a)
gc.disable()
del a, b
print(probe() is not None)           # reference counting alone cannot free it
gc.collect()
print(probe() is None)
gc.enable()
```

```text
True
True
```

### Логическая утечка

```python
registry = []

def handle(request):
    registry.append(request * 1000)      # still reachable: no collector will free it
    return len(registry)

for _ in range(100):
    handle("x")
print(len(registry))
```

```text
100
```

### Двойное освобождение

```python
free_list = [1, 2, 3]

def release(block):
    free_list.append(block)

release(9)
release(9)                                      # double free
print(free_list.pop(), free_list.pop())         # two owners get the same block
```

```text
9 9
```

### Объекты крупнее данных

```python
import sys

print(sys.getsizeof(0) > 8, sys.getsizeof([]) >= 40, sys.getsizeof((1, 2)) < sys.getsizeof([1, 2]))
```

```text
True True True
```

## Компромиссы и альтернативы

- **Скорость или память:** пулы и арены тратят запас ради быстроты.
- **GC или ручное управление:** удобство и безопасность против пауз и расхода памяти.
- **Свой аллокатор:** выигрыш в узком месте ценой сложности и риска.

## Вопросы с собеседований

**1. Внешняя и внутренняя фрагментация?**

<details><summary>Ответ</summary>

Внешняя — между блоками, внутренняя — внутри выданного блока.

</details>

**2. First fit или best fit?**

<details><summary>Ответ</summary>

First быстрее; best оставляет мелкие бесполезные остатки.

</details>

**3. Зачем система близнецов?**

<details><summary>Ответ</summary>

Быстрое разделение и склейка блоков.

</details>

**4. Что такое slab?**

<details><summary>Ответ</summary>

Кеш объектов одного размера.

</details>

**5. Почему память процесса не уменьшается после удаления объектов?**

<details><summary>Ответ</summary>

Аллокатор держит арены, а занятые объекты мешают вернуть страницы.

</details>

**6. Как CPython освобождает память?**

<details><summary>Ответ</summary>

Счётчиками ссылок плюс сборщик циклов.

</details>

**7. Что такое слабая ссылка?**

<details><summary>Ответ</summary>

Ссылка, не продлевающая жизнь объекта.

</details>

**8. Что такое стек и куча?**

<details><summary>Ответ</summary>

Стек — кадры вызовов с автоматическим освобождением, куча — объекты произвольного срока жизни.

</details>

**9. Что такое сегментация?**

<details><summary>Ответ</summary>

Деление памяти на области переменной длины с базой и пределом.

</details>

**10. Что такое OOM killer?**

<details><summary>Ответ</summary>

Механизм Linux, завершающий процесс при исчерпании памяти.

</details>

## Шпаргалка

| Симптом | Инструмент |
|---|---|
| рост памяти в Python | `tracemalloc`, `gc` |
| падения в C/C++ | ASan |
| неясно, кто ест память | `ps`, `smem` |

## Связанные материалы

- [Структуры Python](../../../python/modules/02-types-and-data-structures/overview.ru.md)
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [Python: Memory Management](https://docs.python.org/3/c-api/memory.html)
- [Python: gc](https://docs.python.org/3/library/gc.html)
- [Clang: AddressSanitizer](https://clang.llvm.org/docs/AddressSanitizer.html)
