---
title: "Иерархия памяти и кеши: экспертная теория"
lang: ru
track: computer-architecture
kind: module
doc: expert
slug: 05-memory-hierarchy
part: 2
tags: [computer-science, computer-architecture, cache, memory-hierarchy, locality, false-sharing]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Иерархия памяти и кеши: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

**Предвыборка.** Процессор распознаёт регулярные шаблоны обращений и загружает линии заранее; случайный доступ этого лишён.

**Ложное разделение.** Когерентность работает на уровне линий: если два ядра пишут разные переменные в одной линии, она постоянно переходит между кешами.

```python
def invalidations(offset_a, offset_b, writes=1000, line=64):
    same_line = offset_a // line == offset_b // line
    owner, count = None, 0
    for i in range(writes):
        core = i % 2                                   # two cores write in turn
        if same_line and owner not in (None, core):
            count += 1                                 # the line bounces between caches
        owner = core
    return count

print(invalidations(0, 8), invalidations(0, 64))
```

```text
999 0
```

**LRU не всегда хорош:** цикл чуть длиннее ёмкости даёт промах на каждом обращении.

```python
from collections import OrderedDict

def lru_misses(sequence, capacity):
    cache, misses = OrderedDict(), 0
    for x in sequence:
        if x in cache:
            cache.move_to_end(x)
        else:
            misses += 1
            cache[x] = True
            if len(cache) > capacity:
                cache.popitem(last=False)
    return misses

loop4 = list(range(4)) * 10
loop5 = list(range(5)) * 10
print(lru_misses(loop4, 4), lru_misses(loop5, 4))
```

```text
4 50
```

## Справочник

| Организация | Где может лежать линия | Плюсы | Минусы |
|---|---|---|---|
| прямое отображение | в одном месте | быстро и дёшево | конфликты |
| N-канальная ассоциативная | в одном из N мест набора | компромисс | сравнение N тегов |
| полностью ассоциативная | где угодно | нет конфликтов | дорого, мала |

| Промах | Причина | Средство |
|---|---|---|
| первичный | первое обращение | предвыборка, крупные последовательные чтения |
| по ёмкости | рабочий набор больше кеша | блоки, сжатие данных |
| конфликтный | много линий в одном наборе | изменить шаг и выравнивание |
| когерентности | линию изменило другое ядро | разнести данные по линиям |

## Подвохи

### Список объектов — это не массив значений

```python
import sys
from array import array

n = 100_000
as_list = list(range(n))
as_array = array("q", range(n))
list_bytes = sys.getsizeof(as_list) + sum(map(sys.getsizeof, as_list))
array_bytes = sys.getsizeof(as_array)
print(array_bytes < list_bytes / 3)
```

```text
True
```

### Размер линии не везде 64 байта

Например, у процессоров Apple Silicon линии 128 байт. Код, полагающийся на 64, может не устранить ложное разделение.

### Микробенчмарк измеряет кеш

Повторный прогон по тем же малым данным показывает скорость L1, а не реальной нагрузки.

### Меньше операций — не всегда быстрее

Двоичный поиск по огромному массиву прыгает по памяти; на малых размерах линейный проход может быть быстрее.

## Компромиссы и альтернативы

- **Массив структур или структура массивов:** первое удобно для работы с объектом целиком, второе — для прохода по одному полю.
- **Выравнивание по линии:** убирает ложное разделение, но тратит память.
- **Кеш в приложении:** тот же принцип на уровне системы, с проблемой инвалидации.

## Вопросы с собеседований

**1. Что такое локальность?**

<details><summary>Ответ</summary>

Склонность обращаться к тем же или соседним данным.

</details>

**2. Почему кеш работает линиями?**

<details><summary>Ответ</summary>

Соседи вероятно понадобятся, а накладные расходы на тег меньше.

</details>

**3. Что такое 4-канальный кеш?**

<details><summary>Ответ</summary>

У каждой линии четыре возможных места в своём наборе.

</details>

**4. Как посчитать число наборов?**

<details><summary>Ответ</summary>

Размер / (каналы × размер линии).

</details>

**5. Что такое ложное разделение?**

<details><summary>Ответ</summary>

Независимые переменные в одной линии вызывают лишнюю когерентность.

</details>

**6. Почему связный список медленный?**

<details><summary>Ответ</summary>

Узлы разбросаны, предвыборка не помогает.

</details>

**7. Что такое рабочий набор?**

<details><summary>Ответ</summary>

Объём данных, активно используемых в период времени.

</details>

**8. Write-back или write-through?**

<details><summary>Ответ</summary>

Первый откладывает запись в память, второй пишет сразу.

</details>

**9. Как измерить промахи?**

<details><summary>Ответ</summary>

Аппаратными счётчиками, например `perf stat`.

</details>

**10. Что даёт AMAT?**

<details><summary>Ответ</summary>

Среднее время доступа с учётом промахов.

</details>

## Шпаргалка

| Приём | Эффект |
|---|---|
| последовательный доступ | предвыборка |
| блоки | меньше промахов по ёмкости |
| компактные типы | больше в линии |
| разнести счётчики потоков | нет ложного разделения |

## Связанные материалы

- [Фильтр Блума и дисковые обращения](../../../algorithms/modules/15-probabilistic-structures/overview.ru.md)
- [Виртуальная память в ОС](../../../operating-systems/overview.ru.md)
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [Linux kernel: CPU cache and TLB flushing](https://docs.kernel.org/core-api/cachetlb.html)
- [Python: sys.getsizeof](https://docs.python.org/3/library/sys.html#sys.getsizeof)
