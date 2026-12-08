---
title: "CPU and instruction sets: basics"
lang: en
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

# CPU and instruction sets: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [data representation](../01-data-representation/basics.en.md) · **Time:** ~1 h

## Why it matters

Every program ends up as simple commands: load, add, compare, jump. Understanding this explains much about how code behaves.

## A toy processor

Instructions are a list, `pc` points to the next one, a jump simply changes `pc`.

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

## Registers and memory

The ALU works on registers. In load/store architectures (ARM64, RISC-V) only load and store instructions touch memory; x86-64 allows a memory operand directly in arithmetic instructions.

## What machine you have

```python
import platform, sys, struct

print(platform.machine() != "", sys.byteorder, struct.calcsize("P") * 8)
```

```text
True little 64
```

## Beginner mistakes

- ❌ Taking one line of code for one instruction → ✅ it may be many.
- ❌ Thinking frequency determines speed → ✅ instruction count and cycles per instruction matter too.
- ❌ Expecting an x86-64 binary to run on ARM64 without emulation → ✅ it needs its own build.

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Assembly and calls](../../overview.en.md)

## Sources

- [RISC-V: Ratified specifications](https://riscv.org/specifications/ratified/)
- [Python: platform](https://docs.python.org/3/library/platform.html)
