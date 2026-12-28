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
updated: 2026-12-28
---

# Assembly and function calls: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Call and return

On RISC architectures `call` puts the return address in a register. A function that calls another must first save it on the stack.

```mermaid
sequenceDiagram
    participant M as main
    participant L as leaf (doubles a0)
    Note over M: a0 = 5, sp = 1000
    M->>M: push ra (sp = 992)
    M->>L: call: ra = address of the next instruction
    L-->>M: ret via ra, a0 = 10
    M->>M: addi 1: a0 = 11
    M->>M: pop ra (sp = 1000)
    M->>M: ret
```

## What if it is not saved

| Variant | `ra` after the nested call | How the outer `ret` ends |
|---|---|---|
| `ra` saved and restored | the caller's address | returns |
| `ra` not saved | an address inside the function itself | jumps back into itself: an endless loop |

## Who saves what

Registers are split into caller-saved and callee-saved. A function may freely clobber the former and must restore the latter.

## Stack alignment

Common ABIs require the stack pointer to be a multiple of 16 at a call.

| Bytes needed for locals | Frame size |
|---|---|
| 1 | 16 |
| 16 | 16 |
| 17 | 32 |
| 40 | 48 |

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
