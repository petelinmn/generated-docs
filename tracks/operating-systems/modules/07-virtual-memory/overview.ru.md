---
title: "Виртуальная память"
lang: ru
track: operating-systems
kind: module
doc: overview
slug: 07-virtual-memory
part: 2
levels: [1, 2, 3, 4]
tags: [computer-science, operating-systems, virtual-memory, page-replacement, thrashing, copy-on-write, mmap]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Виртуальная память

🌐 **Русский** · [English](overview.en.md)

## Коротко

Аппаратура переводит адреса, а ОС решает, какие страницы держать в памяти. Страницы подгружаются по требованию, редко нужные вытесняются. Если рабочие наборы процессов не помещаются, система тратит время на подкачку вместо работы.

## Ключевые идеи

- Подкачка по требованию: страница появляется при первом обращении.
- Политика замещения определяет число промахов.
- LRU приближают алгоритмом «часы».
- Рабочий набор — то, что нужно процессу сейчас.
- Thrashing: нехватка памяти превращается в лавину промахов.
- `mmap` и copy-on-write разделяют страницы.

## Минимальный пример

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

## Когда применять, а когда нет

- ✅ Расследование замедлений при нехватке памяти.
- ✅ Выбор между чтением файла и отображением в память.
- ❌ Тонкая настройка swap без метрик бесполезна.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | подкачка по требованию и замещение |
| [2. Продвинутая теория](advanced.ru.md) | часы, рабочий набор, thrashing |
| [3. Экспертная теория](expert.ru.md) | mmap, Linux, OOM, подвохи |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn operating-systems 07-virtual-memory level 5` |
| 6. Тесты | ещё не создан — `/learn operating-systems 07-virtual-memory level 6` |

## Связанные материалы

- Пререквизиты: [06 · Управление памятью](../06-memory-management/overview.ru.md)
- Дальше: [08 · Файловые системы](../08-file-systems/overview.ru.md)
- Аппаратная часть: [виртуальная память и TLB](../../../computer-architecture/modules/07-virtual-memory/overview.ru.md)
- [07 · Аллокаторы (Rust systems)](../../../rust-systems/modules/07-allocators/overview.ru.md)
