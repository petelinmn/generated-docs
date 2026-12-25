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
updated: 2026-12-24
---

# CPU and instruction sets: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [data representation](../01-data-representation/basics.en.md) · **Time:** ~1 h

## What this module is about

In [module 02](../02-digital-logic/basics.en.md) an adder and memory were assembled from gates. Now a processor is composed of them: a device that reads instructions and executes them. By the end of the module the reader can:

- describe the “fetch, decode, execute” cycle and the role of the program counter;
- explain registers and the difference between load-store architectures and ones with memory operands;
- estimate execution time from the instruction count, CPI and frequency.

## The model: a reader following a recipe

A **processor** (CPU) repeats a cycle: **fetch** an instruction from memory at the address in the program counter (PC), **decode** it, that is determine the operation and operands, and **execute** it. The analogy is a cook following a recipe: a finger on the current line and a jump “go back to step 3” just moves the finger. **Registers** are a few cells inside the processor accessed instantly; the arithmetic-logic unit (ALU) works on them. A **machine instruction** is a number whose fields encode the operation and operands; an **assembler** is a text notation of these numbers. **Performance**: time = number of instructions × average cycles per instruction (CPI) ÷ frequency.

```mermaid
flowchart LR
  M["memory (program and data)"] -->|"fetch at PC"| D["decode"]
  D --> E["execute in ALU, registers"]
  E -->|"PC + 1, or jump"| M
  E <-->|"load / store"| M
```

## Preparation

Ordinary Python 3.12 or newer is needed; the example runs with `python app.py`.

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

## A scenario: from assembly to machine words and execution time

A toy processor with 16-bit instructions: an assembler turns text into machine words and the fetch-decode-execute loop adds five numbers from memory. Loads and stores cost three cycles and the other instructions one. From the results the average cycles per instruction (CPI) and the time at different frequencies are computed.

`app.py`:

```python
from collections import Counter

OPCODES = {"li": 0, "add": 1, "addi": 2, "load": 3, "store": 4, "bne": 5, "halt": 6}
NAMES = {v: k for k, v in OPCODES.items()}
CYCLES = {"load": 3, "store": 3}                 # memory is slower than registers; the rest takes 1 cycle

def assemble(program):
    """16-bit instruction: opcode (4 bits) | a (4 bits) | b (4 bits) | c (4 bits). Immediates are 0..15."""
    return [OPCODES[op] << 12 | a << 8 | b << 4 | c for op, a, b, c in program]

def run(words, memory):
    reg, pc, mix, cycles = [0] * 8, 0, Counter(), 0
    while True:
        word = words[pc]                                          # fetch
        op, a, b, c = NAMES[word >> 12], word >> 8 & 15, word >> 4 & 15, word & 15   # decode
        pc += 1
        mix[op] += 1
        cycles += CYCLES.get(op, 1)
        if op == "li":      reg[a] = b
        elif op == "add":   reg[a] = reg[b] + reg[c]
        elif op == "addi":  reg[a] = reg[b] + c
        elif op == "load":  reg[a] = memory[reg[b] + c]
        elif op == "store": memory[reg[b] + c] = reg[a]
        elif op == "bne":   pc = c if reg[a] != reg[b] else pc
        elif op == "halt":  return reg, mix, cycles

# sum of memory[0..4] into memory[5]
program = [("li", 0, 0, 0),        # r0 = 0     (sum)
           ("li", 1, 0, 0),        # r1 = 0     (index)
           ("li", 2, 5, 0),        # r2 = 5     (length)
           ("load", 3, 1, 0),      # r3 = memory[r1]
           ("add", 0, 0, 3),       # r0 += r3
           ("addi", 1, 1, 1),      # r1 += 1
           ("bne", 1, 2, 3),       # loop while r1 != r2
           ("li", 4, 5, 0),        # r4 = 5     (address of the result)
           ("store", 0, 4, 0),     # memory[5] = r0
           ("halt", 0, 0, 0)]
words = assemble(program)
print("machine code:", " ".join(f"{w:04x}" for w in words))

memory = [10, 20, 30, 40, 50, 0]
registers, mix, cycles = run(words, memory)
instructions = sum(mix.values())
print("result in memory:", memory[5])
print("instruction mix:", dict(mix))
print(f"instructions={instructions} cycles={cycles} CPI={cycles / instructions:.2f}")
for ghz in (1, 3):
    print(f"time at {ghz} GHz: {cycles / (ghz * 1e9) * 1e9:.1f} ns")
```

```text
machine code: 0000 0100 0250 3310 1003 2111 5123 0450 4040 6000
result in memory: 150
instruction mix: {'li': 4, 'load': 5, 'add': 5, 'addi': 5, 'bne': 5, 'store': 1, 'halt': 1}
instructions=26 cycles=38 CPI=1.46
time at 1 GHz: 38.0 ns
time at 3 GHz: 12.7 ns
```

### Walkthrough

- Each instruction takes 16 bits: 4 bits for the opcode and 4 each for three fields. `li r0, 0` becomes the word `0000` and `bne r1, r2, 3` becomes `5123`: machine code is just numbers and an “assembler” is a translation table.
- The program correctly wrote 150 into memory cell 5. The instruction mix shows: the loop (`load`, `add`, `addi`, `bne`) ran five times, `li` four times and `store` and `halt` once each; 26 instructions were executed from 10 lines of the program.
- Loads and stores cost more: 6 memory accesses at 3 cycles give 38 cycles for 26 instructions, a CPI of 1.46 instead of 1. That is why in the [next modules](../05-memory-hierarchy/basics.en.md) memory and caches matter more than frequency.
- Execution time = instructions × CPI ÷ frequency: at 1 GHz the program takes 38 ns and at 3 GHz 12.7 ns; three times faster only if the number of cycles is unchanged and in practice memory does not speed up together with the processor.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| understanding what code turns into | reading assembly and machine words | counting a line of code as one instruction |
| estimating speed | instructions × CPI ÷ frequency | comparing frequency only |
| choosing an instruction set | RISC (load-store, simple instructions) | not needed for application code |
| running a program on another architecture | a rebuild or emulation | running an x86-64 binary on ARM64 as is |
| optimisation | fewer memory accesses and branches | micro-optimising arithmetic |

Comparison with analogues: ARM64 and RISC-V are load-store architectures: arithmetic only over registers; x86-64 allows a memory operand but turns instructions into simple micro-operations inside. The toy processor model resembles language virtual machines: [Python](../../../python/overview.en.md) and [.NET](../../../csharp/overview.en.md) bytecode runs in a similar loop and [compilers](../../../compilers/overview.en.md) translate a program into such instructions. The next step is [assembly and calls](../04-assembly-and-calls/basics.en.md).

## Try it yourself

1. What does the jump instruction `bne` change when the condition holds?
2. Why is the CPI in the scenario above 1?
3. How many times will the time shrink if the frequency is tripled and memory is not changed?

<details>
<summary>Answers</summary>

1. The program counter PC: it gets the jump address (scenario).
2. Loads and stores take 3 cycles each and the other instructions one (scenario).
3. Less than three times: the share of cycles spent on memory accesses does not speed up (scenario).

</details>

## Summary

- A processor repeats the fetch, decode, execute cycle; a jump changes the program counter.
- Registers are fast memory inside the processor; the ALU works on them.
- An instruction is a number with fields; assembly is its text notation.
- Execution time = instructions × CPI ÷ frequency.
- Memory accesses cost more than arithmetic and decide real speed.

**Next:** how a person reads and writes such instructions and how function calls work with a stack is in [module 04](../04-assembly-and-calls/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Assembly and calls](../../overview.en.md)

## Sources

- [RISC-V: Ratified specifications](https://riscv.org/specifications/ratified/)
- [Python: platform](https://docs.python.org/3/library/platform.html)
