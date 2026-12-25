---
title: "Управление памятью: базовая теория"
lang: ru
track: operating-systems
kind: module
doc: basics
slug: 06-memory-management
part: 2
tags: [computer-science, operating-systems, memory-allocator, fragmentation, segmentation, memory-leak]
versions: "Python 3.15"
status: draft
updated: 2026-12-24
---

# Управление памятью: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [процессы и потоки](../02-processes-and-threads/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Процессы из [модуля 02](../02-processes-and-threads/basics.ru.md) постоянно создают и освобождают объекты. Модуль объясняет, как ОС и аллокаторы распоряжаются памятью. К концу модуля читатель умеет:

- сравнивать стратегии размещения блоков (первый подходящий, самый тесный, самый большой);
- объяснить внешнюю фрагментацию и слияние соседних свободных блоков;
- отличать зарезервированную память процесса от занятой в оперативной памяти.

## Модель: парковка с местами разной длины

Память — набор байтов; программы просят блоки разного размера и возвращают их в произвольном порядке. Аналогия — парковка вдоль улицы: машины приезжают и уезжают, и остаются свободные промежутки. **Свободные участки** (holes) хранятся списком; **стратегия размещения** решает, в какой из них поместить новый блок: *first fit* — первый подходящий, *best fit* — самый тесный, *worst fit* — самый большой. **Внешняя фрагментация** — состояние, когда свободной памяти достаточно, но она разбита на куски меньше нужного; **слияние** (coalescing) склеивает соседние свободные участки. Кроме учёта блоков, ОС различает **адресное пространство** (то, что процессу обещано) и **резидентную память** (то, что реально лежит в оперативной памяти).

```mermaid
flowchart LR
  R["request: 20 bytes"] --> S["strategy"]
  S -->|"first fit"| H1["hole at 0 (100)"]
  S -->|"best fit"| H2["hole at 200 (30)"]
  S -->|"worst fit"| H3["hole at 300 (500)"]
```

## Подготовка

Сценарий читает `/proc`, поэтому запускается в контейнере Linux: `docker run --rm -v "$PWD:/w" -w /w python:3.13-slim python app.py`. Примеры с `holes` выполняются обычным Python.

## Зачем это нужно

Объекты создаются и удаляются миллионы раз. Неудачное распределение даёт рост памяти даже без утечек.

## Стратегии выбора блока

Первый подходящий, самый тесный или самый большой свободный участок.

```python
def allocate(holes, size, strategy):
    fits = [(length, start) for start, length in holes.items() if length >= size]
    if not fits:
        return None
    if strategy == "first":
        start = min(s for _, s in fits)
    elif strategy == "best":
        start = min(fits)[1]
    else:                                    # worst
        start = max(fits)[1]
    length = holes.pop(start)
    if length > size:
        holes[start + size] = length - size
    return start

for strategy in ("first", "best", "worst"):
    print(strategy, allocate({0: 100, 200: 30, 300: 500}, 20, strategy))
```

```text
first 0
best 200
worst 300
```

## Фрагментация

```python
holes = {0: 30, 100: 30, 200: 30}
print(sum(holes.values()), "free, but largest block is", max(holes.values()))
```

```text
90 free, but largest block is 30
```

## Склейка

```python
def free(holes, start, size):
    holes[start] = size
    merged = {}
    for s in sorted(holes):
        last = max(merged, default=None)
        if last is not None and last + merged[last] == s:
            merged[last] += holes[s]            # glue adjacent free blocks
        else:
            merged[s] = holes[s]
    return merged

print(free({0: 10, 20: 10}, 10, 10))
```

```text
{0: 30}
```

## Ошибки новичка

- ❌ Считать суммарную свободную память достаточной → ✅ нужен непрерывный блок.
- ❌ Не склеивать соседей → ✅ дробление растёт.
- ❌ Ждать, что `free` сразу вернёт память ОС → ✅ аллокатор часто оставляет её себе.

## Сценарий: память выделена, но не занята

Программа просит у ядра 256 МиБ анонимной памяти через `mmap`, затем записывает по одному байту в каждую страницу первых 64 МиБ и освобождает область. Из `/proc/self/status` читаются размер адресного пространства (`VmSize`) и резидентная память (`VmRSS`) — страницы, которые реально лежат в оперативной памяти.

`app.py`:

```python
import mmap
import os

PAGE = os.sysconf("SC_PAGE_SIZE")

def rss_mib():
    with open("/proc/self/status") as f:
        for line in f:
            if line.startswith("VmRSS"):
                return int(line.split()[1]) / 1024        # kB -> MiB

def vsz_mib():
    with open("/proc/self/status") as f:
        for line in f:
            if line.startswith("VmSize"):
                return int(line.split()[1]) / 1024

print("page size:", PAGE)
base_rss, base_vsz = rss_mib(), vsz_mib()

region = mmap.mmap(-1, 256 * 1024 * 1024)                 # ask for 256 MiB of anonymous memory
print("after mmap:   address space +%d MiB, resident +%d MiB" % (round(vsz_mib() - base_vsz), round(rss_mib() - base_rss)))

for offset in range(0, 64 * 1024 * 1024, PAGE):           # touch the first 64 MiB, one byte per page
    region[offset] = 1
print("after touch:  address space +%d MiB, resident +%d MiB" % (round(vsz_mib() - base_vsz), round(rss_mib() - base_rss)))

region.close()
print("after close:  address space +%d MiB, resident +%d MiB" % (round(vsz_mib() - base_vsz), round(rss_mib() - base_rss)))
```

```text
page size: 4096
after mmap:   address space +256 MiB, resident +0 MiB
after touch:  address space +256 MiB, resident +64 MiB
after close:  address space +0 MiB, resident +0 MiB
```

### Разбор

- После `mmap` адресное пространство выросло на 256 МиБ, а резидентная память — почти нет: ядро только зарезервировало диапазон адресов и пообещало страницы. Выделение ленивое (demand paging).
- Запись по байту в каждую страницу первых 64 МиБ вызвала 16 384 страничных исключения (page fault: обращение к странице, которой ещё нет в памяти; подробно — в [модуле 07](../07-virtual-memory/basics.ru.md)), по одному на страницу в 4096 байт: ядро каждый раз выдавало реальную страницу, и резидентная память выросла примерно на 64 МиБ, а адресное пространство не изменилось.
- После `close` обе величины вернулись к исходным: область возвращена ядру. Обычные `malloc` и `free` часто оставляют память в процессе для повторного использования, поэтому `free` не всегда уменьшает `VmRSS`.
- Вывод: «сколько памяти занимает процесс» — вопрос о двух разных числах; нехватка оперативной памяти определяется резидентной, а не зарезервированной.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| быстрое выделение, допустимы потери | first fit | best fit: перебор всего списка |
| много мелких блоков одного размера | пул (slab) | общий аллокатор |
| избежать фрагментации | блоки фиксированного размера, страницы | сплошные блоки произвольного размера |
| освобождение памяти | слияние соседних участков | оставлять участки несклеенными |
| оценка нагрузки процесса | резидентная память | размер адресного пространства |

Сравнение с аналогами: Стратегии размещения в учебнике сравнивают по фрагментации: ни одна не выигрывает всегда. Современные ОС отказываются от сплошных блоков: [виртуальная память](../07-virtual-memory/basics.ru.md) делит память на страницы фиксированного размера, поэтому внешней фрагментации почти нет. Языки с автоматическим управлением ([C#](../../../csharp/overview.ru.md), [Go](../../../golang/overview.ru.md)) добавляют сборщик мусора поверх аллокатора, а в системных языках ([Rust](../../../rust/overview.ru.md)) выбор аллокатора остаётся программисту.

## Попробуйте сами

1. Какую стратегию выбрали бы `first`, `best` и `worst` для запроса 20 байт в сценарии со списком `{0: 100, 200: 30, 300: 500}`?
2. Почему после `mmap` на 256 МиБ резидентная память почти не выросла?
3. Что даёт слияние соседних свободных участков?

<details>
<summary>Ответы</summary>

1. `first` — участок 0, `best` — 200, `worst` — 300 (раздел «Стратегии размещения»).
2. Ядро выделяет страницы лениво, при первом обращении (сценарий).
3. Из двух мелких участков получается один крупный: уменьшается внешняя фрагментация (раздел «Слияние»).

</details>

## Итоги

- Стратегии first, best и worst fit различаются выбором свободного участка; ни одна не побеждает всегда.
- Внешняя фрагментация — свободно много, но нет достаточно большого куска.
- Слияние склеивает соседние свободные участки.
- Выделенная память не равна занятой: страницы выдаются при первом обращении.
- `free` не обязан возвращать память системе сразу.

**Дальше:** как ОС даёт каждой программе собственное адресное пространство и что такое страница — в [модуле 07](../07-virtual-memory/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Структуры данных](../../../algorithms/modules/02-arrays-and-linked-lists/overview.ru.md)

## Источники

- [OSTEP: Free-Space Management](https://pages.cs.wisc.edu/~remzi/OSTEP/vm-freespace.pdf)
