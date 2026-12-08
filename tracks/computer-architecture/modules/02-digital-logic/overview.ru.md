---
title: "Цифровая логика"
lang: ru
track: computer-architecture
kind: module
doc: overview
slug: 02-digital-logic
part: 1
levels: [1, 2, 3, 4]
tags: [computer-science, computer-architecture, logic-gates, adder, flip-flop, finite-state-machine]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Цифровая логика

🌐 **Русский** · [English](overview.en.md)

## Коротко

Процессор построен из простых элементов — вентилей, реализующих логические функции. Из них собирают схемы, вычисляющие результат (сумматор, мультиплексор, АЛУ), и схемы, помнящие состояние (триггер, регистр). Тактовый сигнал заставляет всё это шагать согласованно.

## Ключевые идеи

- Любую логическую функцию можно собрать из одних NAND.
- Комбинационная схема: выход зависит только от входов.
- Последовательностная схема помнит состояние.
- Сумматор складывает биты с переносом.
- Регистр запоминает значение по фронту такта.
- Самый длинный путь задаёт максимальную частоту.

## Минимальный пример

```python
def NAND(a, b): return 1 - (a & b)
def NOT(a):     return NAND(a, a)
def AND(a, b):  return NOT(NAND(a, b))
def OR(a, b):   return NAND(NOT(a), NOT(b))
def XOR(a, b):  return AND(OR(a, b), NAND(a, b))

print("a b AND OR XOR")
for a in (0, 1):
    for b in (0, 1):
        print(a, b, AND(a, b), " ", OR(a, b), "", XOR(a, b))
```

```text
a b AND OR XOR
0 0 0   0  0
0 1 0   1  1
1 0 0   1  1
1 1 1   1  0
```

## Когда применять, а когда нет

- ✅ Понять, откуда берутся флаги переноса и переполнения.
- ✅ Основа для архитектуры процессора и FPGA.
- ❌ Для прикладного кода достаточно общего представления.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | вентили, таблицы истинности, сумматор |
| [2. Продвинутая теория](advanced.ru.md) | мультиплексор, АЛУ, триггеры, регистры |
| [3. Экспертная теория](expert.ru.md) | задержки, перенос, автоматы, подвохи |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn computer-architecture 02-digital-logic level 5` |
| 6. Тесты | ещё не создан — `/learn computer-architecture 02-digital-logic level 6` |

## Связанные материалы

- Пререквизиты: [01 · Представление данных](../01-data-representation/overview.ru.md)
- Дальше: [03 · Процессор и система команд](../03-cpu-and-instructions/overview.ru.md)
- Автоматы в теории: [теория вычислений](../../../theory-of-computation/overview.ru.md)
