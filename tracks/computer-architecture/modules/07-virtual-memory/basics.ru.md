---
title: "Виртуальная память и ввод-вывод: базовая теория"
lang: ru
track: computer-architecture
kind: module
doc: basics
slug: 07-virtual-memory
part: 2
tags: [computer-science, computer-architecture, virtual-memory, page-table, tlb, interrupts, dma]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Виртуальная память и ввод-вывод: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [иерархия памяти](../05-memory-hierarchy/basics.ru.md) · **Время:** ~1 ч

## Зачем это нужно

Без виртуальной памяти программы мешали бы друг другу и должны были бы знать, где они загружены. Виртуальные адреса дают изоляцию, защиту и гибкое размещение.

## Перевод адреса

Номер страницы заменяется номером физического фрейма, смещение остаётся.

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

## Page fault

Если страницы нет в памяти, процессор передаёт управление ОС: та загружает страницу и повторяет инструкцию — или завершает процесс, если доступ недопустим.

## Файл как память

```python
import mmap, os, tempfile

fd, path = tempfile.mkstemp()
os.write(fd, b"hello virtual memory")
with mmap.mmap(fd, 0) as view:               # the file appears as memory
    print(view[:5])
    view[0:5] = b"HELLO"
os.close(fd)
print(open(path, "rb").read())
os.remove(path)
print(mmap.PAGESIZE in (4096, 16384, 65536))
```

```text
b'hello'
b'HELLO virtual memory'
True
```

## Ошибки новичка

- ❌ Считать адрес указателя физическим → ✅ он виртуальный.
- ❌ Путать выделенную и реально занятую память → ✅ страницы выделяются при первом касании.
- ❌ Считать любой page fault ошибкой → ✅ это обычный механизм.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Процессор и режимы](../03-cpu-and-instructions/overview.ru.md)

## Источники

- [Linux kernel: Memory management concepts](https://docs.kernel.org/admin-guide/mm/concepts.html)
- [Python: mmap](https://docs.python.org/3/library/mmap.html)
