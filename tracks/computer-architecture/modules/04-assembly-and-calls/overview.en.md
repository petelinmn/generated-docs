---
title: "Assembly and function calls"
lang: en
track: computer-architecture
kind: module
doc: overview
slug: 04-assembly-and-calls
part: 1
levels: [1, 2, 3, 4]
tags: [computer-science, computer-architecture, assembly, call-stack, calling-convention, abi]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Assembly and function calls

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Assembly is machine instructions in readable form. Branches and loops become comparisons and jumps, and a function call becomes a convention about where arguments are, where to return and which registers must be preserved. The call stack holds function frames.

## Key ideas

- `if` and loops are conditional jumps.
- A call records the return address.
- A stack frame holds locals and saved registers.
- The calling convention is part of the ABI.
- The stack is limited: deep recursion overflows it.
- A stack buffer overflow is a classic vulnerability.

## Minimal example

```python
stack = []

def factorial(n, depth=0):
    stack.append(f"factorial(n={n})")           # a new frame is pushed
    if n == 1:
        print(*stack, sep=" -> ")
        result = 1
    else:
        result = n * factorial(n - 1, depth + 1)
    stack.pop()                                  # the frame is popped on return
    return result

print(factorial(3))
```

```text
factorial(n=3) -> factorial(n=2) -> factorial(n=1)
6
```

## When to use and when not

- ✅ Debugging crashes, reading disassembly and stack traces.
- ✅ Interoperability between languages via native calls.
- ❌ Writing application code in assembly is rarely needed.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | the call stack, frames, loops as jumps |
| [2. Advanced](advanced.en.md) | calling conventions and alignment |
| [3. Expert](expert.en.md) | platform ABIs, vulnerabilities, gotchas |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn computer-architecture 04-assembly-and-calls level 5` |
| 6. Tests | not generated yet — `/learn computer-architecture 04-assembly-and-calls level 6` |

## Related materials

- Prerequisites: [03 · CPU and instructions](../03-cpu-and-instructions/overview.en.md)
- Next: [05 · Memory hierarchy and caches](../05-memory-hierarchy/overview.en.md)
- Recursion: [algorithms](../../../algorithms/modules/04-recursion-and-binary-search/overview.en.md)
- In other tracks: [code generation](../../../compilers/modules/08-code-generation/overview.en.md) — instruction selection, registers and calling conventions in a compiler
