---
title: "Виртуальная память: продвинутая теория"
lang: ru
track: operating-systems
kind: module
doc: advanced
slug: 07-virtual-memory
part: 2
tags: [computer-science, operating-systems, virtual-memory, page-replacement, thrashing, copy-on-write, mmap]
versions: "Python 3.15"
status: draft
updated: 2026-12-28
---

# Виртуальная память: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Часы

Настоящий LRU слишком дорог. Аппаратура лишь ставит бит обращения; стрелка обходит страницы и даёт использованным второй шанс.

```python
def clock(refs, frames):
    pages, used, hand, faults = [None] * frames, [0] * frames, 0, 0
    for p in refs:
        if p in pages:
            used[pages.index(p)] = 1                 # hardware sets the accessed bit
            continue
        faults += 1
        while used[hand]:                            # second chance
            used[hand] = 0
            hand = (hand + 1) % frames
        pages[hand], used[hand] = p, 1
        hand = (hand + 1) % frames
    return faults

refs = [7, 0, 1, 2, 0, 3, 0, 4, 2, 3, 0, 3, 2, 1, 2, 0, 1, 7, 0, 1]
print(clock(refs, 3))
```

```text
14
```

## Рабочий набор

```python
def working_set_sizes(refs, window):
    return [len(set(refs[max(0, i - window + 1):i + 1])) for i in range(len(refs))]

print(working_set_sizes([1, 2, 1, 2, 1, 3, 4, 5, 3, 4], window=4))
```

```text
[1, 2, 2, 2, 2, 3, 4, 4, 3, 3]
```

## Thrashing

Одна лишняя страница в цикле — и промахивается каждое обращение.

Программа по кругу обходит набор страниц, 100 кругов, замещение LRU, 10 кадров:

| Страниц в наборе | Что происходит | Доля промахов |
|---|---|---|
| 10 | всё помещается, промахи только на первом круге | 0,01 |
| 11 | каждый раз вытесняется именно та страница, что понадобится следующей | 1,00 |

## Грязные страницы

```mermaid
flowchart LR
    V["кадр выбран для вытеснения"] --> D{"бит dirty установлен?"}
    D -->|да| W["записать на диск, затем переиспользовать"]
    D -->|нет| R["переиспользовать сразу"]
```

Если из трёх вытесняемых страниц изменена одна, на диск пишется только она.

## Лучшие практики

- Измерять major page faults и давление на память (PSI).
- Лучше ограничить число процессов, чем допускать thrashing.
- Задавать лимиты памяти службам.

## Частые ошибки

- ❌ Добавлять потоки при нехватке памяти → ✅ рабочий набор только растёт.
- ❌ Читать огромный файл целиком → ✅ потоково или через `mmap`.

## Сравнение с другими треками

СУБД часто управляют собственным буферным пулом и сами выбирают, что вытеснять.

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [Иерархия памяти](../../../computer-architecture/modules/05-memory-hierarchy/overview.ru.md)

## Источники

- [Linux kernel: PSI — Pressure Stall Information](https://docs.kernel.org/accounting/psi.html)
- [Linux kernel: Multi-Gen LRU](https://docs.kernel.org/admin-guide/mm/multigen_lru.html)
