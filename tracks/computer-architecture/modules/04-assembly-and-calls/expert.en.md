---
title: "Assembly and function calls: expert"
lang: en
track: computer-architecture
kind: module
doc: expert
slug: 04-assembly-and-calls
part: 1
tags: [computer-science, computer-architecture, assembly, call-stack, calling-convention, abi]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Assembly and function calls: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Prologue and epilogue.** At the start a function reserves its frame and saves registers, at the end it restores them. The optimizer may drop the frame pointer or inline the function entirely.

**Red zone:** in System V x86-64 a leaf function may use 128 bytes below the stack pointer without reserving them. Windows x64 has none; instead the caller allocates 32 bytes of "shadow space".

## Reference

| ABI | Integer arguments | Return | Callee-saved |
|---|---|---|---|
| System V x86-64 | `rdi rsi rdx rcx r8 r9` | `rax` | `rbx rbp r12–r15` |
| Windows x64 | `rcx rdx r8 r9` | `rax` | `rbx rbp rdi rsi r12–r15`, `xmm6–xmm15` |
| AArch64 (AAPCS64) | `x0–x7` | `x0` | `x19–x28`, `x29` |
| RISC-V | `a0–a7` | `a0`, `a1` | `s0–s11` |

Remaining arguments go on the stack. The stack pointer is preserved in all cases.

| Construct | Compiles into |
|---|---|
| `if/else` | compare and conditional jump |
| loop | a backward jump |
| `switch` | a compare chain or a jump table |
| virtual call | load an address from a table and call indirectly |

## Gotchas

### A buffer overflow overwrites the return address

```python
memory = bytearray(16)
memory[8:16] = (0x401000).to_bytes(8, "little")       # saved return address

def unsafe_copy(data):
    memory[0:len(data)] = data                         # no length check: buffer is only 8 bytes

unsafe_copy(b"A" * 8 + (0xDEADBEEF).to_bytes(8, "little"))
print(hex(int.from_bytes(memory[8:16], "little")))
```

```text
0xdeadbeef
```

This is a model on a `bytearray`. Real systems use stack canaries, non-executable data, ASLR and shadow stacks.

### Tail recursion is not free everywhere

```python
import sys

def total(n, acc=0):
    return acc if n == 0 else total(n - 1, acc + n)       # tail call

try:
    total(sys.getrecursionlimit() * 10)
except RecursionError:
    print("CPython does not eliminate tail calls into loops")
```

```text
CPython does not eliminate tail calls into loops
```

### A table instead of a chain

```python
def classify(n):
    return {0: "zero", 1: "one", 2: "two", 3: "three"}.get(n, "many")      # a lookup instead of a chain

print(classify(2), classify(9))
```

```text
two many
```

Compilers do the same for dense `switch` statements.

### Debug and release builds

Inlining and reordering in optimized builds change the trace: some functions may be missing.

## Trade-offs and alternatives

- **Inlining or calling:** inlining removes overhead but bloats code.
- **Registers or stack for arguments:** registers are faster but few.
- **Protection or speed:** stack checks are cheap and almost always worth it.

## Interview questions

**1. What is in a stack frame?**

<details><summary>Answer</summary>

Return address, saved registers, locals, extra arguments.

</details>

**2. What is an ABI?**

<details><summary>Answer</summary>

A binary contract: calling conventions, type sizes and alignment, file formats.

</details>

**3. Caller-saved vs callee-saved?**

<details><summary>Answer</summary>

The caller saves the former if needed; the callee saves the latter if it uses them.

</details>

**4. Why does a stack overflow?**

<details><summary>Answer</summary>

Too deep recursion or huge local arrays.

</details>

**5. What is a stack canary?**

<details><summary>Answer</summary>

A value before the return address, checked before returning.

</details>

**6. What is a tail call?**

<details><summary>Answer</summary>

A call as the last action, allowing the frame to be reused.

</details>

**7. Where is the return address on x86-64 and ARM64?**

<details><summary>Answer</summary>

x86-64 pushes it on the stack, ARM64 puts it in register `x30`.

</details>

**8. How is a `for` compiled?**

<details><summary>Answer</summary>

Initialization, test, body, step and jump.

</details>

**9. Why can a wrong FFI signature crash?**

<details><summary>Answer</summary>

Arguments end up where they are not expected.

</details>

**10. What is a frame pointer?**

<details><summary>Answer</summary>

A register pointing to the current frame; helps profilers.

</details>

## Cheat sheet

| Action | Meaning |
|---|---|
| call | remember return, jump |
| prologue | allocate frame, save registers |
| epilogue | restore and release |
| ret | jump to return address |

## Related materials

- [Threads and their stacks](../../../operating-systems/overview.en.md)
- [Common cryptographic attacks](../../../cryptography/modules/11-attacks-and-pitfalls/overview.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [System V x86-64 psABI](https://gitlab.com/x86-psABIs/x86-64-ABI)
- [Arm: AAPCS64](https://github.com/ARM-software/abi-aa/blob/main/aapcs64/aapcs64.rst)
- [RISC-V ELF psABI](https://github.com/riscv-non-isa/riscv-elf-psabi-doc)
- [Microsoft: x64 stack usage](https://learn.microsoft.com/en-us/cpp/build/stack-usage)
