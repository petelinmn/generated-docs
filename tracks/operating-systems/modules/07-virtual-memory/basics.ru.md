---
title: "Виртуальная память: базовая теория"
lang: ru
track: operating-systems
kind: module
doc: basics
slug: 07-virtual-memory
part: 2
tags: [computer-science, operating-systems, virtual-memory, page-replacement, thrashing, copy-on-write, mmap]
versions: "Python 3.15"
status: draft
updated: 2026-12-24
---

# Виртуальная память: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [управление памятью](../06-memory-management/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

В [модуле 06](../06-memory-management/basics.ru.md) память выделялась сплошными блоками, а резидентная память отставала от выделенной. Модуль объясняет механизм, который это делает: виртуальную память. К концу модуля читатель умеет:

- объяснить страницу, кадр, таблицу страниц и страничную ошибку;
- сравнить политики замещения FIFO, LRU и оптимальную;
- оценить цену страничной ошибки, которая читает диск.

## Модель: адрес в книге вместо адреса на полке

**Виртуальная память** (virtual memory) даёт каждому процессу собственное адресное пространство: адреса, которые видит программа, не совпадают с адресами в оперативной памяти. Память делится на **страницы** (pages, обычно 4096 байт); страницам оперативной памяти соответствуют **кадры** (frames). Аналогия — книжный предметный указатель: «страница 12» в оглавлении не говорит, на какой полке лежит том; перевод делает **таблица страниц** (page table). Процессор ускоряет перевод кэшем **TLB**. Если страницы нет в памяти, возникает **страничная ошибка** (page fault): ядро находит свободный кадр, загружает данные (с диска или обнуляет) и повторяет команду. Когда кадров не хватает, **политика замещения** выбирает, какую страницу выселить.

```mermaid
flowchart LR
  V["virtual address = page + offset"] --> T["TLB / page table"]
  T -->|"present"| P["physical frame + offset"]
  T -->|"absent: page fault"| K["kernel loads the page, may evict another"]
  K --> P
```

## Подготовка

Сценарий читает счётчики ядра и запускается в контейнере Linux: `docker run --rm -v "$PWD:/w" -w /w python:3.13-slim python app.py`. Остальные примеры выполняются обычным Python.

## Зачем это нужно

Программы занимают больше виртуальной памяти, чем реально используют, а суммарно часто больше, чем есть ОЗУ.

## По требованию

```python
class Space:
    def __init__(self, size):
        self.size, self.resident, self.faults = size, {}, 0

    def read(self, page):
        if page >= self.size:
            raise MemoryError("segfault")
        if page not in self.resident:
            self.faults += 1
            self.resident[page] = 0           # zero-filled on first touch
        return self.resident[page]

s = Space(1_000_000)
for p in (0, 1, 1, 500):
    s.read(p)
print(s.size, len(s.resident), s.faults)
```

```text
1000000 3 3
```

## Политики замещения

FIFO выбрасывает самую старую, LRU — давно не используемую, оптимальная — нужную позже всех (она требует знать будущее и служит эталоном).

```python
def faults(refs, frames, policy):
    memory, count = [], 0
    for i, page in enumerate(refs):
        if page in memory:
            if policy == "lru":
                memory.remove(page)
                memory.append(page)
            continue
        count += 1
        if len(memory) == frames:
            if policy == "optimal":          # evict the page needed furthest in the future
                future = refs[i + 1:]
                victim = max(memory, key=lambda p: future.index(p) if p in future else len(future))
                memory.remove(victim)
            else:
                memory.pop(0)
        memory.append(page)
    return count

refs = [7, 0, 1, 2, 0, 3, 0, 4, 2, 3, 0, 3, 2, 1, 2, 0, 1, 7, 0, 1]
for policy in ("fifo", "lru", "optimal"):
    print(policy, faults(refs, 3, policy))
```

```text
fifo 15
lru 12
optimal 9
```

## Цена промаха

Даже редкие промахи с чтением диска доминируют в среднем времени (числа условны).

```python
def effective_ns(fault_rate, memory_ns=100, fault_ns=8_000_000):
    return (1 - fault_rate) * memory_ns + fault_rate * fault_ns

for p in (0, 0.000001, 0.001):
    print(p, round(effective_ns(p)))
```

```text
0 100
1e-06 108
0.001 8100
```

## Ошибки новичка

- ❌ Считать swap бесплатным расширением памяти → ✅ он на порядки медленнее.
- ❌ Путать виртуальный размер с занятой памятью → ✅ смотреть резидентный.
- ❌ Думать, что LRU оптимален → ✅ это лишь хорошее приближение.

## Сценарий: трансляция адреса, аномалия FIFO и настоящие страничные ошибки

Три опыта: модель трансляции виртуального адреса через таблицу страниц с кэшем TLB; последовательность обращений, на которой FIFO делает больше ошибок при большей памяти; подсчёт страничных ошибок процесса самим ядром (`ru_minflt`).

`app.py`:

```python
import mmap
import resource

PAGE = 4096

# 1. translating a virtual address: page number + offset, a page table and a small TLB cache
page_table = {0: 7, 1: 3, 2: 9}                  # virtual page -> physical frame
tlb, hits, misses = {}, 0, 0

def translate(address):
    global hits, misses
    page, offset = divmod(address, PAGE)
    if page in tlb:
        hits += 1
    else:
        misses += 1
        if page not in page_table:
            raise MemoryError(f"page fault on page {page}")
        tlb[page] = page_table[page]             # fill the cache after walking the table
    return tlb[page] * PAGE + offset

for address in (5000, 5100, 100, 8200, 5004):
    print(address, "->", translate(address))
print("TLB hits:", hits, "misses:", misses)

# 2. FIFO can get worse with more memory (Belady's anomaly)
def fifo_faults(refs, frames):
    memory, faults = [], 0
    for page in refs:
        if page not in memory:
            faults += 1
            if len(memory) == frames:
                memory.pop(0)
            memory.append(page)
    return faults

refs = [1, 2, 3, 4, 1, 2, 5, 1, 2, 3, 4, 5]
print("FIFO faults with 3 frames:", fifo_faults(refs, 3), "| with 4 frames:", fifo_faults(refs, 4))

# 3. real page faults counted by the kernel
region = mmap.mmap(-1, 4096 * 1000)
before = resource.getrusage(resource.RUSAGE_SELF).ru_minflt
for i in range(1000):
    region[i * PAGE] = 1
after = resource.getrusage(resource.RUSAGE_SELF).ru_minflt
print("page faults for 1000 touched pages:", after - before)
```

```text
5000 -> 13192
5100 -> 13292
100 -> 28772
8200 -> 36872
5004 -> 13196
TLB hits: 2 misses: 3
FIFO faults with 3 frames: 9 | with 4 frames: 10
page faults for 1000 touched pages: 1000
```

### Разбор

- Адрес делится на номер страницы и смещение в ней: `5000 = 1 × 4096 + 904`, страница 1 лежит в кадре 3, поэтому физический адрес `3 × 4096 + 904 = 13192`. Смещение переносится без изменений.
- Из пяти обращений два (`5100` и `5004`) попали на страницу 1, уже лежавшую в **TLB** — маленьком кэше трансляций процессора: таблицу страниц обходить не пришлось. Остальные три обращения дали промахи и заполнили кэш.
- На классической последовательности из 12 обращений FIFO с 3 кадрами делает 9 ошибок, а с 4 кадрами — 10: больше памяти ухудшило результат (аномалия Белади). У LRU такого эффекта нет, потому что он не зависит от порядка загрузки.
- Ядро насчитало 1000 малых страничных ошибок на 1000 тронутых страниц: по одной на страницу, как и в модели `Space` выше.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| процессам нужна изоляция | своё адресное пространство | общая физическая адресация |
| резервировать много, трогать мало | ленивое выделение страниц | сразу заполнять нулями |
| чтение большого файла без копирования | `mmap` | цикл `read` в буфер |
| не хватает оперативной памяти | добавить память или сократить рабочий набор | полагаться на подкачку (swap) |
| выбор страницы для выселения | LRU или его приближения (часы) | FIFO: возможна аномалия Белади |

Сравнение с аналогами: Виртуальная память вытеснила сегментацию и сплошные блоки из [модуля 06](../06-memory-management/basics.ru.md): фрагментация внешняя почти исчезла, цена — таблицы страниц и промахи TLB. Тот же приём «ленивого выделения» применяют контейнеры ([Docker](../../../docker/overview.ru.md)) с лимитами памяти (cgroups): процесс получает ошибку не при резервировании, а когда резидентная память превысит лимит. Кэш LRU из [структур данных](../../../algorithms/modules/03-stacks-queues-hash-tables/overview.ru.md) повторяет ту же идею выселения давно не использованного.

## Попробуйте сами

1. Какая физическая страница будет у адреса 8200 в модели сценария, если страница 2 лежит в кадре 9?
2. Почему при увеличении числа кадров FIFO иногда делает больше ошибок?
3. Почему редкие страничные ошибки с чтением диска всё равно сильно замедляют программу?

<details>
<summary>Ответы</summary>

1. Адрес `9 × 4096 + 8 = 36872`: страница 2, смещение 8 (сценарий).
2. FIFO выселяет самую старую страницу независимо от частоты использования: это аномалия Белади (сценарий).
3. Чтение диска в десятки тысяч раз медленнее обращения к памяти, и даже доля ошибки 0,001 даёт среднее время 8100 нс против 100 нс (раздел «Цена ошибки»).

</details>

## Итоги

- Виртуальная память даёт процессу собственное адресное пространство из страниц.
- Таблица страниц переводит страницу в кадр; TLB кэширует перевод.
- Страничная ошибка загружает страницу при первом обращении; выделение ленивое.
- FIFO, LRU и оптимальная политики выселяют по-разному; у FIFO бывает аномалия Белади.
- Подкачка на диск на порядки медленнее памяти: смотрите на резидентный размер.

**Дальше:** как ОС хранит данные на диске — файловые системы — в [модуле 08](../08-file-systems/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [LRU на списке и словаре](../../../algorithms/modules/03-stacks-queues-hash-tables/overview.ru.md)

## Источники

- [OSTEP: Beyond Physical Memory — Mechanisms](https://pages.cs.wisc.edu/~remzi/OSTEP/vm-beyondphys.pdf)
- [OSTEP: Beyond Physical Memory — Policies](https://pages.cs.wisc.edu/~remzi/OSTEP/vm-beyondphys-policy.pdf)
