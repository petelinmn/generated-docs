---
title: "Виртуальная память и ввод-вывод"
lang: ru
track: computer-architecture
kind: module
doc: overview
slug: 07-virtual-memory
part: 2
levels: [1, 2, 3, 4]
tags: [computer-science, computer-architecture, virtual-memory, page-table, tlb, interrupts, dma]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Виртуальная память и ввод-вывод

🌐 **Русский** · [English](overview.en.md)

## Коротко

Виртуальная память даёт каждому процессу собственное адресное пространство. Аппаратный блок MMU переводит виртуальные адреса в физические по таблицам страниц, а TLB кеширует переводы. Рядом — механизмы ввода-вывода: прерывания сообщают о событиях, DMA переносит данные без участия процессора.

## Ключевые идеи

- Память делится на страницы, обычно по 4 КиБ.
- Смещение внутри страницы не переводится.
- Таблицы страниц многоуровневые, чтобы не занимать много места.
- Промах TLB означает обход таблиц.
- Page fault — не обязательно ошибка.
- Прерывания и DMA освобождают процессор от ожидания.

## Минимальный пример

```python
PAGE = 4096
page_table = {0: 7, 1: 3, 5: 9}                     # virtual page -> physical frame

def translate(address):
    page, offset = divmod(address, PAGE)
    if page not in page_table:
        raise LookupError(f"page fault on page {page}")
    return page_table[page] * PAGE + offset

print(hex(translate(0x1234)))
try:
    translate(0x2000)
except LookupError as e:
    print(e)
```

```text
0x3234
page fault on page 2
```

## Когда применять, а когда нет

- ✅ Понимать расход памяти процессов, `mmap`, большие страницы.
- ✅ Отлаживать segfault и замедление из-за подкачки.
- ❌ Прикладному коду редко нужно управлять страницами напрямую.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | страницы, перевод адреса, page fault |
| [2. Продвинутая теория](advanced.ru.md) | многоуровневые таблицы, TLB, замещение |
| [3. Экспертная теория](expert.ru.md) | прерывания, DMA, copy-on-write, подвохи |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn computer-architecture 07-virtual-memory level 5` |
| 6. Тесты | ещё не создан — `/learn computer-architecture 07-virtual-memory level 6` |

## Связанные материалы

- Пререквизиты: [05 · Кеши](../05-memory-hierarchy/overview.ru.md)
- Дальше: [08 · Многоядерность и модели памяти](../08-multicore-and-memory-models/overview.ru.md)
- Со стороны ОС: [операционные системы](../../../operating-systems/overview.ru.md)
- политики ОС: замещение, thrashing, mmap: [Виртуальная память](../../../operating-systems/modules/07-virtual-memory/overview.ru.md)
