---
title: "Процессор и система команд: базовая теория"
lang: ru
track: computer-architecture
kind: module
doc: basics
slug: 03-cpu-and-instructions
part: 1
tags: [computer-science, computer-architecture, cpu, instruction-set, risc-v, x86-64, arm64]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Процессор и система команд: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [представление данных](../01-data-representation/basics.ru.md) · **Время:** ~1 ч

## Зачем это нужно

Любая программа в итоге превращается в простые команды: загрузить, сложить, сравнить, перейти. Понимание этого объясняет многое в поведении кода.

## Учебный процессор

Инструкции лежат списком, `pc` указывает на следующую, переход просто меняет `pc`.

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

## Регистры и память

АЛУ работает с регистрами. В архитектурах load/store (ARM64, RISC-V) с памятью работают только команды загрузки и сохранения; x86-64 позволяет операнд в памяти прямо в арифметической команде.

## Что за машина у вас

```python
import platform, sys, struct

print(platform.machine() != "", sys.byteorder, struct.calcsize("P") * 8)
```

```text
True little 64
```

## Ошибки новичка

- ❌ Считать одну строку кода одной инструкцией → ✅ их может быть много.
- ❌ Думать, что частота определяет скорость → ✅ важны и инструкции, и такты на них.
- ❌ Ждать, что бинарник x86-64 запустится на ARM64 без эмуляции → ✅ нужна своя сборка.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Ассемблер и вызовы](../../overview.ru.md)

## Источники

- [RISC-V: Ratified specifications](https://riscv.org/specifications/ratified/)
- [Python: platform](https://docs.python.org/3/library/platform.html)
