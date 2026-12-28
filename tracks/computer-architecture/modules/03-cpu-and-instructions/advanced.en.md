---
title: "CPU and instruction sets: advanced"
lang: en
track: computer-architecture
kind: module
doc: advanced
slug: 03-cpu-and-instructions
part: 1
tags: [computer-science, computer-architecture, cpu, instruction-set, risc-v, x86-64, arm64]
versions: "Python 3.15"
status: draft
updated: 2026-12-28
---

# CPU and instruction sets: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Instruction encoding

An instruction is a number too. In base RISC-V all instructions are 32 bits with fields in fixed places.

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

## Register and stack machines

A stack machine takes operands from a stack — this is how Python, JVM and .NET IL bytecode work.

Computing `(2 + 3) × 4`:

| Command | Stack after it |
|---|---|
| push 2 | 2 |
| push 3 | 2, 3 |
| add | 5 |
| push 4 | 5, 4 |
| mul | 20 |

## The performance equation

`time = instructions × CPI / frequency`:

| Instructions | CPI | Frequency | Time |
|---|---|---|---|
| 3·10⁹ | 1.0 | 3 GHz | 1.0 s |
| 3·10⁹ | 0.5 | 3 GHz | 0.5 s |
| 6·10⁹ | 0.4 | 3 GHz | 0.8 s: more instructions and still faster than the first row |

| Instruction type | Share | Cycles | Contribution to CPI |
|---|---|---|---|
| ALU | 0.5 | 1 | 0.5 |
| load | 0.3 | 4 | 1.2 |
| branch | 0.2 | 2 | 0.4 |
| **total** | 1.0 | | **2.1** |

## Amdahl's law

Speeding up part of a program is limited by the share of the rest.

`speedup = 1 / ((1 − p) + p / k)`. If 80% of the program is accelerated:

| How many times that part is faster | Speedup of the whole program |
|---|---|
| 4 | 2.5 |
| 1,000,000 | 5.0 (the limit `1 / 0.2`) |

## Best practices

- Measure on the target hardware.
- First find where the time goes, then speed it up.
- Do not rely on specific extensions without checking support.

## Common mistakes

- ❌ Comparing CPUs by gigahertz → ✅ by the time of your workloads.
- ❌ Optimizing a 5% part → ✅ the gain is at most those 5%.

## Comparison with other tracks

CPython bytecode can be inspected with the `dis` module; it depends on the Python version.

## Related materials

- Next: [expert theory](expert.en.md)
- [Complexity analysis](../../../algorithms/modules/01-complexity-analysis/overview.en.md)

## Sources

- [RISC-V: Ratified specifications](https://riscv.org/specifications/ratified/)
- [Python: dis](https://docs.python.org/3/library/dis.html)
