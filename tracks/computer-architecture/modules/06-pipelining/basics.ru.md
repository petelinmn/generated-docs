---
title: "Конвейер и предсказание переходов: базовая теория"
lang: ru
track: computer-architecture
kind: module
doc: basics
slug: 06-pipelining
part: 2
tags: [computer-science, computer-architecture, pipeline, branch-prediction, out-of-order, speculation]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Конвейер и предсказание переходов: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [процессор и система команд](../03-cpu-and-instructions/basics.ru.md) · **Время:** ~1 ч

## Зачем это нужно

Если ждать полного окончания инструкции, большая часть схем простаивает. Конвейер загружает их все сразу.

## Пять стадий

Классическая схема: выборка (IF), декодирование (ID), выполнение (EX), доступ к памяти (MEM), запись результата (WB).

```python
STAGES = ["IF", "ID", "EX", "MEM", "WB"]

def diagram(names):
    for i, name in enumerate(names):
        print(f"{name:<4}", "    " * i + "".join(f"{s:<4}" for s in STAGES).rstrip())

diagram(["i1", "i2", "i3"])
print("cycles:", len(STAGES) + 3 - 1, "instead of", len(STAGES) * 3)
```

```text
i1   IF  ID  EX  MEM WB
i2       IF  ID  EX  MEM WB
i3           IF  ID  EX  MEM WB
cycles: 7 instead of 15
```

## Конфликты по данным

Если инструкции нужен ещё не готовый результат, конвейер ждёт. Пересылка передаёт его прямо из АЛУ, не дожидаясь записи в регистр.

```python
def stalls(program, forwarding):
    ready, cycle, total = {}, 0, 0                # register -> first cycle its value can be used
    for op, dest, *sources in program:
        start = max([cycle] + [ready.get(s, 0) for s in sources])
        total += start - cycle
        delay = (2 if op == "load" else 1) if forwarding else 3
        ready[dest] = start + delay
        cycle = start + 1
    return total

program = [("load", "r1"), ("add", "r2", "r1", "r1"), ("add", "r3", "r2", "r1")]
print(stalls(program, forwarding=False), stalls(program, forwarding=True))
```

```text
4 1
```

## Перестановка инструкций

Компилятор может поставить между загрузкой и использованием что-то независимое.

```python
def stalls(program):
    ready, cycle, total = {}, 0, 0
    for op, dest, *sources in program:
        start = max([cycle] + [ready.get(s, 0) for s in sources])
        total += start - cycle
        ready[dest] = start + (2 if op == "load" else 1)
        cycle = start + 1
    return total

naive = [("load", "r1"), ("add", "r3", "r1", "r1"), ("load", "r2"), ("add", "r4", "r2", "r2")]
scheduled = [naive[0], naive[2], naive[1], naive[3]]
print(stalls(naive), stalls(scheduled))
```

```text
2 0
```

## Ошибки новичка

- ❌ Думать, что 5 стадий ускоряют одну инструкцию → ✅ растёт число инструкций в единицу времени.
- ❌ Считать все инструкции одинаково долгими → ✅ деление и загрузка из памяти медленнее.
- ❌ Пытаться вручную переставлять код на высоком уровне → ✅ это делают компилятор и процессор.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Измерение производительности](../../overview.ru.md)

## Источники

- [RISC-V: Ratified specifications](https://riscv.org/specifications/ratified/)
