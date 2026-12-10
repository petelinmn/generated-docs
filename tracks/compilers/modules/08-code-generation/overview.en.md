---
title: "Code Generation"
lang: en
track: compilers
kind: module
doc: overview
slug: 08-code-generation
part: 3
levels: [1, 2, 3, 4]
tags: [code-generation, instruction-selection, register-allocation, liveness-analysis, linear-scan, graph-coloring, calling-convention, llvm]
versions: "Python 3.12+ (examples run on 3.14); llvmlite 0.50 (LLVM 22.1)"
status: draft
updated: 2026-12-10
---

# Code Generation

🌐 [Русский](overview.ru.md) · **English**

## In short

**Code generation** is the last stage of a compiler: the [intermediate representation](../07-intermediate-representation/overview.en.md) becomes instructions for a specific processor. The back end solves three problems. **Instruction selection** picks machine instructions for IR operations. **Register allocation** decides which values live in the few fast registers and which are evicted to memory. **Instruction scheduling** reorders instructions to suit the processor pipeline. This module builds such a back end for a teaching register machine with a simulator and compares it with real LLVM producing x86-64.

## Key ideas

- IR has as many variables as you like, but a processor has few registers: 16 general-purpose ones on x86-64. The main job of a back end is fitting the former into the latter.
- Instruction selection is pattern matching: `x + 1` → `addi`, `x * 8` → a shift or `lea`, division by a constant → multiplication by a "magic" number.
- **Liveness analysis** tells which value will still be needed. Two values live at the same time cannot share a register.
- **Linear scan** hands out registers by live intervals quickly, which is why JIT compilers like it. **Graph coloring** is slower but produces better code.
- When registers run out, a value is **spilled** to memory: extra loads and stores.
- The **calling convention** fixes which registers hold arguments and the result and which registers a function must preserve. It differs between Linux and Windows.

## Minimal example

The function `(a + b) * (a - 1)` in LLVM IR and what LLVM 22 made of it for x86-64 Linux:

```llvm
define i64 @"f"(i64 %"a", i64 %"b")
{
entry:
  %"t0" = add i64 %"a", %"b"
  %"t1" = sub i64 %"a", 1
  %"x" = mul i64 %"t0", %"t1"
  ret i64 %"x"
}
```

```text
	leaq	(%rsi,%rdi), %rax
	leaq	-1(%rdi), %rcx
	imulq	%rcx, %rax
	retq
```

The arguments arrived in `rdi` and `rsi`, and the result left in `rax`, as the System V convention requires. The addition was selected as `lea`: the instruction computes an address but works for arithmetic too and does not clobber its operands. How to get such a listing from Python is shown in [expert theory](expert.en.md).

## When to use and when not

- ✅ You are writing a compiler to machine code or a JIT: instruction selection and register allocation are unavoidable.
- ✅ You are investigating why a hot loop is slow: spills and extra loads show up in the disassembly.
- ❌ For your own language it is easier to hand IR to LLVM, Cranelift or .NET/JVM: they already support dozens of processors.
- ❌ An interpreter is fine with [bytecode](../06-bytecode-and-vm/overview.en.md): no registers to allocate.

## Material levels

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | back-end tasks, a teaching register machine, instruction selection, everything in memory |
| [2. Advanced](advanced.en.md) | liveness, intervals, linear scan, spilling, graph coloring, calling conventions |
| [3. Expert](expert.en.md) | reference, the LLVM back end, x86-64 from Python, pitfalls, interview questions |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn compilers 08-code-generation level 5` |
| 6. Tests | not generated yet — `/learn compilers 08-code-generation level 6` |

## Related materials

- Prerequisites: [intermediate representation](../07-intermediate-representation/overview.en.md), [bytecode and VMs](../06-bytecode-and-vm/overview.en.md)
- Next: [runtime and garbage collection](../09-runtime-and-gc/overview.en.md), [JIT compilation](../10-jit/overview.en.md)
- In other tracks: [computer architecture: CPU and instructions](../../../computer-architecture/modules/03-cpu-and-instructions/overview.en.md), [assembly and function calls](../../../computer-architecture/modules/04-assembly-and-calls/overview.en.md), [processor pipeline](../../../computer-architecture/modules/06-pipelining/overview.en.md)
