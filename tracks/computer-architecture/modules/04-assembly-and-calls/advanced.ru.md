---
title: "Ассемблер и вызовы функций: продвинутая теория"
lang: ru
track: computer-architecture
kind: module
doc: advanced
slug: 04-assembly-and-calls
part: 1
tags: [computer-science, computer-architecture, assembly, call-stack, calling-convention, abi]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Ассемблер и вызовы функций: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Вызов и возврат

В RISC-архитектурах `call` кладёт адрес возврата в регистр. Функция, вызывающая другую, обязана сначала сохранить его на стеке.

```python
def run(program, entry):
    memory, sp, pc = {}, 1000, entry
    regs = {"a0": 5, "ra": -1}
    while pc != -1:
        op, *args = program[pc]
        pc += 1
        if op == "push":
            sp -= 8
            memory[sp] = regs[args[0]]
        elif op == "pop":
            regs[args[0]] = memory[sp]
            sp += 8
        elif op == "call":
            regs["ra"], pc = pc, args[0]
        elif op == "ret":
            pc = regs["ra"]
        elif op == "double":
            regs["a0"] *= 2
        elif op == "addi":
            regs["a0"] += args[0]
    return regs["a0"], sp

program = [
    ("push", "ra"), ("call", 5), ("addi", 1), ("pop", "ra"), ("ret",),   # main
    ("double",), ("ret",),                                                # leaf
]
print(run(program, 0))
```

```text
(11, 1000)
```

## Что будет, если не сохранить

```python
def run(save_ra):
    program = [("save",) if save_ra else ("nop",), ("call", 5), ("nop",),
               ("restore",) if save_ra else ("nop",), ("ret",), ("ret",)]
    pc, ra, saved, steps = 0, -1, None, 0
    while pc != -1 and steps < 20:
        op, *args = program[pc]
        pc, steps = pc + 1, steps + 1
        if op == "save":
            saved = ra
        elif op == "restore":
            ra = saved
        elif op == "call":
            ra, pc = pc, args[0]
        elif op == "ret":
            pc = ra
    return "returned" if pc == -1 else "stuck in a loop"

print(run(True), "/", run(False))
```

```text
returned / stuck in a loop
```

## Кто что сохраняет

Регистры делятся на сохраняемые вызывающей стороной (caller-saved) и вызываемой (callee-saved). Первые функция может свободно портить, вторые обязана вернуть как были.

## Выравнивание стека

Распространённые ABI требуют, чтобы указатель стека в момент вызова был кратен 16.

```python
def frame_size(local_bytes, align=16):
    return (local_bytes + align - 1) // align * align

print([frame_size(n) for n in (1, 16, 17, 40)])
```

```text
[16, 16, 32, 48]
```

## Лучшие практики

- Смотреть реальный вывод компилятора (например, на Compiler Explorer), а не гадать.
- При нативных вызовах точно объявлять типы и соглашение.
- Включать защиту стека и проверки границ.

## Частые ошибки

- ❌ Думать, что соглашения одинаковы на Windows и Linux → ✅ на x86-64 они разные.
- ❌ Выделять огромные массивы на стеке → ✅ куча.

## Сравнение с другими треками

Байт-код CPython — тоже последовательность инструкций с переходами, но выполняет его интерпретатор.

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [Виртуальные машины](../../../compilers/overview.ru.md)

## Источники

- [System V x86-64 psABI](https://gitlab.com/x86-psABIs/x86-64-ABI)
- [Microsoft: x64 calling convention](https://learn.microsoft.com/en-us/cpp/build/x64-calling-convention)
