---
title: "Assembly and function calls: advanced"
lang: en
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

# Assembly and function calls: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Call and return

On RISC architectures `call` puts the return address in a register. A function that calls another must first save it on the stack.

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

## What if it is not saved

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

## Who saves what

Registers are split into caller-saved and callee-saved. A function may freely clobber the former and must restore the latter.

## Stack alignment

Common ABIs require the stack pointer to be a multiple of 16 at a call.

```python
def frame_size(local_bytes, align=16):
    return (local_bytes + align - 1) // align * align

print([frame_size(n) for n in (1, 16, 17, 40)])
```

```text
[16, 16, 32, 48]
```

## Best practices

- Look at real compiler output (for example on Compiler Explorer) instead of guessing.
- Declare types and the convention precisely in native calls.
- Keep stack protection and bounds checks enabled.

## Common mistakes

- ❌ Thinking Windows and Linux conventions are the same → ✅ on x86-64 they differ.
- ❌ Allocating huge arrays on the stack → ✅ use the heap.

## Comparison with other tracks

CPython bytecode is also instructions with jumps, but an interpreter executes it.

## Related materials

- Next: [expert theory](expert.en.md)
- [Virtual machines](../../../compilers/overview.en.md)

## Sources

- [System V x86-64 psABI](https://gitlab.com/x86-psABIs/x86-64-ABI)
- [Microsoft: x64 calling convention](https://learn.microsoft.com/en-us/cpp/build/x64-calling-convention)
