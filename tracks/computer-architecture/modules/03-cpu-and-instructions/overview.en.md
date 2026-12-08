---
title: "CPU and instruction sets"
lang: en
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

# CPU and instruction sets

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A processor repeatedly fetches an instruction from memory, decodes and executes it. The set of instructions, registers and addressing modes is the instruction set architecture (ISA). It is the contract between compilers and hardware: x86-64, ARM64 and RISC-V are different contracts.

## Key ideas

- The cycle: fetch, decode, execute, write back.
- The program counter points to the next instruction.
- Registers are the fastest and smallest memory.
- The ISA is the contract, the microarchitecture the implementation.
- RISC and CISC differ in instruction complexity and encoding.
- Time = instructions × cycles per instruction / frequency.

## Minimal example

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

## When to use and when not

- ✅ Reading assembly, profiles and performance reports.
- ✅ Choosing a platform and build: x86-64 or ARM64.
- ❌ Do not tune for a specific CPU without measurements.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | the execution cycle, registers, a toy CPU |
| [2. Advanced](advanced.en.md) | instruction encoding, ISAs, performance |
| [3. Expert](expert.en.md) | architecture reference, gotchas, interviews |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn computer-architecture 03-cpu-and-instructions level 5` |
| 6. Tests | not generated yet — `/learn computer-architecture 03-cpu-and-instructions level 6` |

## Related materials

- Prerequisites: [02 · Digital logic](../02-digital-logic/overview.en.md)
- Next: [04 · Assembly and function calls](../04-assembly-and-calls/overview.en.md)
- Bytecode as a virtual ISA: [compilers](../../../compilers/overview.en.md)
