---
title: "Процессор и система команд"
lang: ru
track: computer-architecture
kind: module
doc: overview
slug: 03-cpu-and-instructions
part: 1
levels: [1, 2, 3, 4]
tags: [computer-science, computer-architecture, cpu, instruction-set, risc-v, x86-64, arm64]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Процессор и система команд

🌐 **Русский** · [English](overview.en.md)

## Коротко

Процессор раз за разом выбирает инструкцию из памяти, расшифровывает и выполняет. Набор доступных инструкций, регистров и режимов адресации называется архитектурой команд (ISA). Это контракт между компиляторами и железом: x86-64, ARM64 и RISC-V — разные контракты.

## Ключевые идеи

- Цикл: выборка, декодирование, выполнение, запись.
- Счётчик команд указывает на следующую инструкцию.
- Регистры — самая быстрая и маленькая память.
- ISA — контракт, микроархитектура — реализация.
- RISC и CISC различаются сложностью и кодированием команд.
- Время = инструкции × тактов на инструкцию / частота.

## Минимальный пример

```python
def run(program):
    registers = {"r0": 0, "r1": 0, "r2": 0}
    pc = steps = 0
    while pc < len(program):
        op, *args = program[pc]               # fetch and decode
        pc += 1
        steps += 1
        if op == "li":                        # execute
            registers[args[0]] = args[1]
        elif op == "add":
            registers[args[0]] = registers[args[1]] + registers[args[2]]
        elif op == "addi":
            registers[args[0]] = registers[args[1]] + args[2]
        elif op == "bne" and registers[args[0]] != registers[args[1]]:
            pc = args[2]
    return registers, steps

# sum 1..10
program = [("li", "r0", 0), ("li", "r1", 1), ("li", "r2", 11),
           ("add", "r0", "r0", "r1"), ("addi", "r1", "r1", 1), ("bne", "r1", "r2", 3)]
print(run(program))
```

```text
({'r0': 55, 'r1': 11, 'r2': 11}, 33)
```

## Когда применять, а когда нет

- ✅ Читать ассемблер, профили и отчёты о производительности.
- ✅ Выбирать платформу и сборку: x86-64 или ARM64.
- ❌ Не оптимизировать под конкретный процессор без измерений.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | цикл выполнения, регистры, учебный процессор |
| [2. Продвинутая теория](advanced.ru.md) | кодирование команд, ISA, производительность |
| [3. Экспертная теория](expert.ru.md) | справочник по архитектурам, подвохи, собеседования |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn computer-architecture 03-cpu-and-instructions level 5` |
| 6. Тесты | ещё не создан — `/learn computer-architecture 03-cpu-and-instructions level 6` |

## Связанные материалы

- Пререквизиты: [02 · Цифровая логика](../02-digital-logic/overview.ru.md)
- Дальше: [04 · Ассемблер и вызовы функций](../04-assembly-and-calls/overview.ru.md)
- Байт-код как виртуальная ISA: [компиляторы](../../../compilers/overview.ru.md)
