---
title: "CPU and instruction sets: expert"
lang: en
track: computer-architecture
kind: module
doc: expert
slug: 03-cpu-and-instructions
part: 1
tags: [computer-science, computer-architecture, cpu, instruction-set, risc-v, x86-64, arm64]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# CPU and instruction sets: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Micro-operations.** Modern x86 processors split complex instructions into internal micro-ops and execute those — CISC outside, much RISC-like inside.

**Superscalar** execution can complete several instructions per cycle, so CPI can be below 1.

**Privilege.** The ISA defines user and kernel modes, exceptions and system calls — the [operating system](../../../operating-systems/overview.en.md) stands on these.

## Reference

| | x86-64 | ARM64 (AArch64) | RISC-V (RV64) |
|---|---|---|---|
| style | CISC | RISC | RISC |
| instruction length | 1–15 bytes | 4 bytes | 4 bytes, 2 with the C extension |
| general registers | 16 | 31 | 32, `x0` is always 0 |
| memory operands | yes | load/store only | load/store only |
| modularity | extensions (SSE, AVX) | extensions | base set plus extensions |
| found in | PCs, servers | phones, Macs, servers | embedded, research |

Intel APX extends the number of x86-64 general registers to 32 on processors that support it.

## Gotchas

### Sign extension of immediates

```python
def sign_extend(value, bits):
    sign = 1 << (bits - 1)
    return (value ^ sign) - sign

imm12 = 0xFFF                       # 12-bit immediate field
print(imm12, sign_extend(imm12, 12))
```

```text
4095 -1
```

### Alignment changes size

```python
import struct

print(struct.calcsize("=ci"), struct.calcsize("@ci"))      # packed vs naturally aligned
print(struct.calcsize("@ic"), struct.calcsize("@cic"))
```

```text
5 8
5 9
```

Field order affects the amount of padding.

### A register you cannot write

```python
registers = [0] * 32

def write(index, value):
    if index != 0:              # x0 is hard-wired to zero in RISC-V
        registers[index] = value

write(0, 42)
write(1, 42)
print(registers[0], registers[1])
```

```text
0 42
```

### Signed and unsigned branches

```python
MASK = (1 << 32) - 1
a, b = 0xFFFFFFFF, 1
print((a + b) & MASK, a < b, (a - (1 << 32)) < b)       # unsigned vs signed compare
```

```text
0 False True
```

Instruction sets have separate branches for signed and unsigned comparison.

## Trade-offs and alternatives

- **Fixed or variable length:** the first simplifies the decoder, the second gives dense code.
- **Compatibility or cleanliness:** x86 carries decades of legacy for old software.
- **Powerful or simple instructions:** complex ones save fetches, simple ones pipeline more easily.

## Interview questions

**1. What is an ISA?**

<details><summary>Answer</summary>

The program-visible contract: instructions, registers, addressing.

</details>

**2. How does microarchitecture differ?**

<details><summary>Answer</summary>

It is a specific implementation of the ISA: pipeline, caches.

</details>

**3. RISC vs CISC today?**

<details><summary>Answer</summary>

The line is blurred: x86 decodes into micro-ops.

</details>

**4. What does the program counter do?**

<details><summary>Answer</summary>

Holds the address of the next instruction.

</details>

**5. What is an addressing mode?**

<details><summary>Answer</summary>

A way to compute where the operand is.

</details>

**6. Can CPI be below 1?**

<details><summary>Answer</summary>

Yes, on superscalar processors.

</details>

**7. What does Amdahl's law say?**

<details><summary>Answer</summary>

The gain is limited by the part not sped up.

</details>

**8. How does a program call the OS?**

<details><summary>Answer</summary>

With a special system call instruction that switches to kernel mode.

</details>

**9. Why build one source for different ISAs?**

<details><summary>Answer</summary>

Machine code is not portable.

</details>

**10. Why a zero register in RISC-V?**

<details><summary>Answer</summary>

It expresses many operations without extra instructions: moves, comparisons with zero.

</details>

## Cheat sheet

| Concept | Meaning |
|---|---|
| PC | next instruction address |
| IR | current instruction |
| CPI / IPC | cycles per instruction / instructions per cycle |
| load/store | memory only via loads and stores |
| ABI | conventions on top of the ISA |

## Related materials

- [Interpreters and bytecode](../../../compilers/overview.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [Intel 64 and IA-32 Architectures Software Developer Manuals](https://www.intel.com/content/www/us/en/developer/articles/technical/intel-sdm.html)
- [RISC-V: Ratified specifications](https://riscv.org/specifications/ratified/)
- [Intel: Advanced Performance Extensions](https://www.intel.com/content/www/us/en/developer/articles/technical/advanced-performance-extensions-apx.html)
