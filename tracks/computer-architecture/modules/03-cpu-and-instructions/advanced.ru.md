---
title: "Процессор и система команд: продвинутая теория"
lang: ru
track: computer-architecture
kind: module
doc: advanced
slug: 03-cpu-and-instructions
part: 1
tags: [computer-science, computer-architecture, cpu, instruction-set, risc-v, x86-64, arm64]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Процессор и система команд: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Кодирование команд

Инструкция — тоже число. В базовом RISC-V все команды по 32 бита, а поля стоят на постоянных местах.

```python
def encode_r(rd, rs1, rs2, funct3=0, funct7=0, opcode=0b0110011):
    return funct7 << 25 | rs2 << 20 | rs1 << 15 | funct3 << 12 | rd << 7 | opcode

word = encode_r(rd=5, rs1=6, rs2=7)            # RISC-V: add x5, x6, x7
print(f"{word:08x}", word.to_bytes(4, "little").hex(" "))
```

```text
007302b3 b3 02 73 00
```

```python
def decode(word):
    return {
        "opcode": word & 0x7F,
        "rd": word >> 7 & 0x1F,
        "funct3": word >> 12 & 0x7,
        "rs1": word >> 15 & 0x1F,
        "rs2": word >> 20 & 0x1F,
        "funct7": word >> 25,
    }

print(decode(0x007302B3))
print(decode(0x407302B3)["funct7"])           # 0x20 turns add into sub
```

```text
{'opcode': 51, 'rd': 5, 'funct3': 0, 'rs1': 6, 'rs2': 7, 'funct7': 0}
32
```

## Регистровая и стековая машины

Стековая машина берёт операнды из стека — так устроены байт-коды Python, JVM и .NET IL.

```python
def stack_machine(code):
    stack = []
    for op in code:
        if isinstance(op, int):
            stack.append(op)
        else:
            b, a = stack.pop(), stack.pop()
            stack.append(a + b if op == "add" else a * b)
    return stack[0]

print(stack_machine([2, 3, "add", 4, "mul"]))
```

```text
20
```

## Уравнение производительности

```python
def cpu_time(instructions, cpi, ghz):
    return instructions * cpi / (ghz * 1e9)

print(cpu_time(3e9, 1.0, 3.0))
print(cpu_time(3e9, 0.5, 3.0))
print(cpu_time(6e9, 0.4, 3.0))        # more instructions can still be faster
```

```text
1.0
0.5
0.8
```

```python
mix = {"alu": (0.5, 1), "load": (0.3, 4), "branch": (0.2, 2)}     # share, cycles
cpi = sum(share * cycles for share, cycles in mix.values())
print(round(cpi, 2))
```

```text
2.1
```

## Закон Амдала

Ускорение части программы ограничено долей остального.

```python
def speedup(fraction, factor):
    return 1 / ((1 - fraction) + fraction / factor)

print(round(speedup(0.8, 4), 2), round(speedup(0.8, 1_000_000), 2))
```

```text
2.5 5.0
```

## Лучшие практики

- Измерять на целевом железе.
- Сначала искать долю времени, а уже потом ускорять.
- Не полагаться на конкретные расширения без проверки поддержки.

## Частые ошибки

- ❌ Сравнивать процессоры по гигагерцам → ✅ по времени своих задач.
- ❌ Ускорять часть с долей 5% → ✅ выигрыш не больше этих 5%.

## Сравнение с другими треками

Байт-код CPython можно увидеть модулем `dis`; он зависит от версии Python.

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [Анализ сложности](../../../algorithms/modules/01-complexity-analysis/overview.ru.md)

## Источники

- [RISC-V: Ratified specifications](https://riscv.org/specifications/ratified/)
- [Python: dis](https://docs.python.org/3/library/dis.html)
