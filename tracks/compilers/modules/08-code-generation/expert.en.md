---
title: "Code Generation: Expert"
lang: en
track: compilers
kind: module
doc: expert
slug: 08-code-generation
part: 3
tags: [code-generation, instruction-selection, register-allocation, liveness-analysis, linear-scan, graph-coloring, calling-convention, llvm]
versions: "Python 3.12+ (examples run on 3.14); llvmlite 0.50 (LLVM 22.1)"
status: draft
updated: 2026-12-10
---

# Code Generation: Expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Setup

The examples on this page work with real LLVM through [llvmlite](https://llvmlite.readthedocs.io/), the Python wrapper that the Numba JIT compiler is built on. Install it: `pip install llvmlite` (version 0.50.0 here, with LLVM 22.1 bundled). No C compiler is needed.

## Reference: back-end tasks

| Task | Classic algorithms | Where you meet it |
|---|---|---|
| Instruction selection | macro expansion; tree covering with patterns (maximal munch); dynamic programming on trees (BURS); DAG covering | SelectionDAG and GlobalISel in LLVM, `.md` machine descriptions in GCC |
| Legalization | splitting unsupported types and operations: `i128` → two `i64`, `sdiv` → a library call | LLVM: `LegalizeTypes`, `LegalizeDAG`; GlobalISel `Legalizer` |
| Instruction scheduling | list scheduling over a dependency graph; software pipelining of loops | LLVM `MachineScheduler`, GCC `sched1`/`sched2` |
| Register allocation | see the next table | — |
| Prologue and epilogue | saving callee-saved registers, allocating the frame, aligning the stack | LLVM `PrologEpilogInserter` |
| Emission | assembly text, an object file, bytes in memory (for a JIT) | LLVM MC layer |

## Reference: register allocators

| Algorithm | Idea | Quality | Speed | Where used |
|---|---|---|---|---|
| Local (per block) | registers are handed out inside a basic block; everything is stored to memory at block boundaries | low | very high | LLVM `-regalloc=fast` (default at `-O0`) |
| Linear scan | live intervals in order of start; the longest one is spilled | medium | high | HotSpot C1, .NET RyuJIT (LSRA), V8 |
| Graph coloring (Chaitin–Briggs) | interference graph, simplification, optimistic coloring, copy coalescing | high | medium | classic AOT compilers, GCC (IRA) |
| Greedy | a priority queue of intervals, spilling and **splitting** of intervals | high | medium | LLVM `-regalloc=greedy` (default with optimizations) |
| PBQP | allocation as a partitioned boolean quadratic problem; handles irregular register files | high | low | LLVM `-regalloc=pbqp` |
| On SSA form | the interference graph of SSA is chordal: coloring is optimal in polynomial time | high | medium | libFirm and research compilers |
| Backtracking | intervals by priority; on conflict the cheaper one is spilled or split | high | high | IonMonkey in Firefox, Cranelift (regalloc2) |

**Live range splitting**: an interval is cut into parts, one living in a register and another in memory or in a different register. That way a value stays in a register inside a hot loop and goes to memory only around a rare call.

## Reference: x86-64 calling conventions

| | System V AMD64 (Linux, macOS, BSD) | Microsoft x64 (Windows) |
|---|---|---|
| Integer arguments | `rdi`, `rsi`, `rdx`, `rcx`, `r8`, `r9` | `rcx`, `rdx`, `r8`, `r9` |
| Floating-point arguments | `xmm0`–`xmm7` | `xmm0`–`xmm3` (position shared with integers) |
| Result | `rax` (plus `rdx` for 128 bits), `xmm0` | `rax`, `xmm0` |
| Callee-saved | `rbx`, `rbp`, `r12`–`r15` | `rbx`, `rbp`, `rdi`, `rsi`, `r12`–`r15`, `xmm6`–`xmm15` |
| Space from the caller | — | 32 bytes of "shadow space" for 4 arguments |
| Red zone | 128 bytes below `rsp` that a leaf function may use without moving `rsp` | none |
| Stack alignment | 16 bytes at the call site | 16 bytes at the call site |

On AArch64 (AAPCS64) arguments are passed in `x0`–`x7`, the result is returned in `x0`, and the callee-saved registers are `x19`–`x28`.

## Internals: the LLVM back end

```mermaid
flowchart LR
    IR[LLVM IR] --> ISel{instruction selection}
    ISel -->|"-O1 and above"| DAG[SelectionDAG: build, legalize, combine, select]
    ISel -->|"-O0"| Fast[FastISel]
    ISel -->|"GlobalISel"| GI[IRTranslator → Legalizer → RegBankSelect → InstructionSelect]
    DAG --> MI[MachineInstr in SSA]
    Fast --> MI
    GI --> MI
    MI --> Opt[machine optimizations and scheduling]
    Opt --> RA[register allocation]
    RA --> PE[prologue and epilogue]
    PE --> MC[MC: assembly or object file]
```

- **SelectionDAG** builds a dependency graph for every basic block. This is the main instruction selector: patterns are described in each architecture's TableGen `.td` files.
- **FastISel** selects instructions quickly and without optimizations; it is used at `-O0`.
- **GlobalISel** works on the whole function at once rather than per block. On AArch64 it is the default at `-O0`.
- Until register allocation, machine code stays in SSA with an unlimited number of **virtual registers**. The allocator maps them to physical ones and inserts spills.
- The prologue and epilogue are inserted at the end, once the frame size and the callee-saved registers used are known.

## LLVM from Python

Let's build the function `(a + b) * (a - 1)` with `llvmlite.ir` and ask LLVM to emit assembly for two platforms:

```python
import llvmlite.binding as llvm
from llvmlite import ir

llvm.initialize_all_targets()
llvm.initialize_all_asmprinters()

i64 = ir.IntType(64)
module = ir.Module(name="demo")
f = ir.Function(module, ir.FunctionType(i64, [i64, i64]), name="f")
a, b = f.args
a.name, b.name = "a", "b"
builder = ir.IRBuilder(f.append_basic_block("entry"))
t0 = builder.add(a, b, name="t0")
t1 = builder.sub(a, ir.Constant(i64, 1), name="t1")
builder.ret(builder.mul(t0, t1, name="x"))
print(module)


def assembly(text, triple, opt=2):
    target = llvm.Target.from_triple(triple)
    machine = target.create_target_machine(opt=opt)
    parsed = llvm.parse_assembly(text)
    parsed.triple = triple
    parsed.verify()
    return machine.emit_assembly(parsed)


for triple in ("x86_64-pc-linux-gnu", "x86_64-pc-windows-msvc"):
    print("=====", triple)
    asm = assembly(str(module), triple)
    print("\n".join(l for l in asm.splitlines() if l.startswith("\t") and not l.startswith("\t.")))
```

```text
; ModuleID = "demo"
target triple = "unknown-unknown-unknown"
target datalayout = ""

define i64 @"f"(i64 %"a", i64 %"b")
{
entry:
  %"t0" = add i64 %"a", %"b"
  %"t1" = sub i64 %"a", 1
  %"x" = mul i64 %"t0", %"t1"
  ret i64 %"x"
}

===== x86_64-pc-linux-gnu
	leaq	(%rsi,%rdi), %rax
	leaq	-1(%rdi), %rcx
	imulq	%rcx, %rax
	retq
===== x86_64-pc-windows-msvc
	leaq	(%rdx,%rcx), %rax
	decq	%rcx
	imulq	%rcx, %rax
	retq
```

- The IR is the same, but the argument registers differ: `rdi`/`rsi` on Linux, `rcx`/`rdx` on Windows. The calling convention is part of the target (target triple), not of the IR.
- The addition was selected as `lea` (load effective address). It computes the address `base + index*scale + disp` but works for arithmetic too. Unlike `add`, it writes the result to a third register and leaves the flags alone.
- On Windows `a` is no longer needed after the subtraction, so LLVM decremented it right in `rcx` (`decq`). On Linux `rdi` could be clobbered as well, but there a `lea` into the free `rcx` turned out more convenient.
- The assembly uses AT&T syntax: the destination is on the right, and the `q` suffix means 64 bits.

## Optimizations you can see in the assembly

```python
import llvmlite.binding as llvm

llvm.initialize_all_targets()
llvm.initialize_all_asmprinters()

LOOP = r"""
define i64 @sum_squares(i64 %n) {
entry:
  br label %loop
loop:
  %i = phi i64 [ 0, %entry ], [ %i.next, %body ]
  %s = phi i64 [ 0, %entry ], [ %s.next, %body ]
  %cond = icmp slt i64 %i, %n
  br i1 %cond, label %body, label %done
body:
  %sq = mul i64 %i, %i
  %s.next = add i64 %s, %sq
  %i.next = add i64 %i, 1
  br label %loop
done:
  ret i64 %s
}

define i64 @times8(i64 %x) {
  %r = mul i64 %x, 8
  ret i64 %r
}

define i64 @div7(i64 %x) {
  %r = sdiv i64 %x, 7
  ret i64 %r
}

define i64 @divy(i64 %x, i64 %y) {
  %r = sdiv i64 %x, %y
  ret i64 %r
}
"""

TRIPLE = "x86_64-pc-linux-gnu"


def optimize(text, level):
    target = llvm.Target.from_triple(TRIPLE)
    machine = target.create_target_machine(opt=level)
    module = llvm.parse_assembly(text)
    module.triple = TRIPLE
    options = llvm.create_pipeline_tuning_options(speed_level=level)
    builder = llvm.create_pass_builder(machine, options)
    builder.getModulePassManager().run(module, builder)
    return module, machine


def listing(asm):
    """Keep labels and instructions, drop assembler directives and comments."""
    keep = []
    for line in asm.splitlines():
        if line.startswith("\t") and not line.startswith("\t."):
            keep.append("    " + line.strip().replace("\t", " "))
        elif line.endswith(":") and not line.startswith((".Lfunc", ".Ltmp")):
            keep.append(line)
    return "\n".join(keep)


module, machine = optimize(LOOP, 2)
print(listing(machine.emit_assembly(module)))
```

```text
sum_squares:
    testq %rdi, %rdi
    jle .LBB0_1
    leaq -1(%rdi), %rax
    leaq -2(%rdi), %rcx
    mulq %rcx
    leaq -3(%rdi), %rcx
    imulq %rax, %rcx
    shrq %rcx
    movabsq $6148914691236517206, %rsi
    imulq %rcx, %rsi
    addq %rdi, %rsi
    shldq $63, %rax, %rdx
    leaq (%rdx,%rdx,2), %rax
    leaq -1(%rsi,%rax), %rax
    retq
.LBB0_1:
    xorl %eax, %eax
    retq
times8:
    leaq (,%rdi,8), %rax
    retq
div7:
    movq %rdi, %rax
    movabsq $5270498306774157605, %rcx
    imulq %rcx
    movq %rdx, %rax
    shrq $63, %rax
    sarq %rdx
    addq %rdx, %rax
    retq
divy:
    movq %rdi, %rax
    cqto
    idivq %rsi
    retq
```

- **`sum_squares`: the loop is gone.** Scalar evolution analysis recognized that the sum of `i*i` is a polynomial in `n` and replaced the loop with a formula. The `jle` branch handles `n <= 0`. This is the work of the IR optimizer ([module 07](../07-intermediate-representation/expert.en.md)), not the back end, but you can only see it in the assembly.
- **`times8`:** multiplication by 8 was selected as `lea` with scale 8, without `imul`.
- **`div7`:** division by a constant was replaced with multiplication by a "magic" number and shifts. `idiv` is slow: dozens of cycles versus a few for `imul`.
- **`divy`:** the divisor is unknown, so `idivq` stays. Before it, `cqto` sign-extends `rax` into `rdx`: `idiv` divides the 128-bit `rdx:rax`.

## Pitfalls

### Division on x86 takes two registers

`idiv r` divides `rdx:rax` by `r`, puts the quotient in `rax` and the remainder in `rdx`. So before a division the generator must free **both** of these registers, even if the program has no 128-bit numbers. It must also sign-extend (`cqto`) or zero `rdx` for unsigned division. Forget the extension and a negative dividend gives garbage; if the quotient does not fit in 64 bits, the processor raises a `#DE` exception. This is an example of **precolored registers**: the allocator has to account for instructions that work only with specific registers.

### Code at `-O0` keeps everything in memory, and that is not a bug

```python
target = llvm.Target.from_triple(TRIPLE)
machine = target.create_target_machine(opt=0)
module = llvm.parse_assembly(LOOP)
module.triple = TRIPLE
print(listing(machine.emit_assembly(module)).split("times8:")[0])
```

```text
sum_squares:
    movq %rdi, -24(%rsp)
    xorl %eax, %eax
    movq %rax, %rcx
    movq %rcx, -16(%rsp)
    movq %rax, -8(%rsp)
    jmp .LBB0_1
.LBB0_1:
    movq -24(%rsp), %rcx
    movq -16(%rsp), %rax
    movq -8(%rsp), %rdx
    movq %rdx, -40(%rsp)
    movq %rax, -32(%rsp)
    cmpq %rcx, %rax
    jge .LBB0_3
    movq -32(%rsp), %rcx
    movq -40(%rsp), %rax
    movq %rcx, %rdx
    imulq %rdx, %rdx
    addq %rdx, %rax
    addq $1, %rcx
    movq %rcx, -16(%rsp)
    movq %rax, -8(%rsp)
    jmp .LBB0_1
.LBB0_3:
    movq -40(%rsp), %rax
    retq
```

This is the fast local allocator (`-regalloc=fast`): inside a block values are in registers, and at block boundaries everything goes to the stack. It is the same "everything in memory" model as in the [basics](basics.en.md), only at block granularity. It makes it easier for a debugger to show variables. Notice that `rsp` is not adjusted, and data is written at negative offsets: that is the System V **red zone**. Windows has none, and such code would be a bug there: the area below `rsp` may be overwritten by the kernel or an exception handler.

### A benchmark that measures nothing

As shown above, the optimizer may replace a loop with a formula or delete it entirely if its result is unused. A "loop timing" then measures emptiness. A benchmark's result must be consumed: returned, printed or passed to `black_box`/`DoNotOptimize`. Check the assembly of hot code.

### Two-address instructions

Most x86 arithmetic instructions are two-address: `imulq %rcx, %rax` means `rax = rax * rcx`, and the old value of `rax` is lost. If it is still live, the generator inserts a `mov` before the instruction. That is why `lea`, which writes to a third register, is so popular. The teaching machine from the [basics](basics.en.md) is three-address, like RISC-V and AArch64, and does not have this problem.

### A foreign calling convention

A function compiled for Windows expects its arguments in `rcx`/`rdx`, while a Linux-style call puts them in `rdi`/`rsi`. There is no compile error: the function simply reads garbage. This happens in FFI, JIT stubs and inline assembly. In LLVM the convention is set by the target triple and the function's `cc` attribute (`ccc`, `fastcc`, `win64cc`, …).

## Trade-offs and alternatives

| Approach | Pros | Cons |
|---|---|---|
| Your own back end | full control, fast compilation | years of work per architecture |
| LLVM | dozens of architectures, strong optimizations, debug info | large, slow to compile, API changes between versions |
| Cranelift | fast compilation, good for JIT and WebAssembly (Wasmtime) | optimizes less than LLVM |
| GCC (libgccjit) | mature optimizations, many targets | awkward as a library |
| Translation to C | portability almost for free | slow builds, awkward debugging, C's UB |
| A virtual machine (.NET, JVM, WebAssembly) | the runtime does code generation and GC | dependence on the runtime, less control |

## Interview questions

1. **What problems does a compiler back end solve?** <details><summary>Answer</summary>Instruction selection, register allocation, instruction scheduling, and emission with function prologues and epilogues.</details>
2. **What is instruction selection, and why is it a covering problem?** <details><summary>Answer</summary>IR operations (a tree or DAG) have to be covered with machine-instruction patterns at minimal cost. One instruction can cover several operations: `lea` covers an addition and a multiplication by a scale.</details>
3. **What is variable liveness, and how is it computed?** <details><summary>Answer</summary>A variable is live at a point if its current value may be read later. The analysis is backward: `in = use ∪ (out − def)`, `out = ∪ in` of the successors; iterate to a fixed point.</details>
4. **How does linear scan differ from graph coloring?** <details><summary>Answer</summary>Linear scan works with coarse intervals in a single pass and is faster. Coloring uses the exact interference graph and can coalesce copies, so it produces better code but is slower. A JIT usually picks the former, AOT the latter or its successors.</details>
5. **What is a spill, and how is the victim chosen?** <details><summary>Answer</summary>Moving a value from a register to memory when registers run out. The victim is chosen by cost: number of uses and loop depth; in linear scan, the interval that ends last.</details>
6. **Why is register allocation NP-complete yet fast in practice?** <details><summary>Answer</summary>It reduces to coloring an arbitrary graph. In practice heuristics are used (Chaitin's simplification, greedy algorithms), and for SSA form the graph is chordal, so an optimal coloring is found in polynomial time.</details>
7. **What are caller-saved and callee-saved registers?** <details><summary>Answer</summary>A called function may clobber caller-saved registers, so the caller saves them. A function must return callee-saved registers unchanged: if it uses one, it saves it in the prologue and restores it in the epilogue.</details>
8. **Which registers carry the first arguments on x86-64 Linux and Windows?** <details><summary>Answer</summary>System V: `rdi`, `rsi`, `rdx`, `rcx`, `r8`, `r9`. Windows x64: `rcx`, `rdx`, `r8`, `r9` plus 32 bytes of shadow space on the stack.</details>
9. **Why does a compiler replace division by a constant with multiplication?** <details><summary>Answer</summary>`idiv` costs dozens of cycles, while multiplying by a precomputed "magic" number plus shifts costs a few. The result is the same for all inputs.</details>
10. **What is the red zone, and why is there none in the kernel or on Windows?** <details><summary>Answer</summary>128 bytes below `rsp` that, per the System V ABI, signal handlers do not clobber: a leaf function may use them without moving `rsp`. In the kernel, interrupts write to the current stack, so the Linux kernel is built with `-mno-red-zone`. The Windows ABI has no red zone.</details>
11. **What is the prologue for, and why is it inserted last?** <details><summary>Answer</summary>The prologue allocates the stack frame and saves callee-saved registers. Their list and the frame size are known only after register allocation and spilling.</details>
12. **What is live range splitting?** <details><summary>Answer</summary>A live interval is cut into parts that may live in different places: in a register inside a hot loop and in memory around a rare call. That is cheaper than spilling the value entirely.</details>
13. **Trick question: why does a benchmark of an empty loop show zero at `-O2`?** <details><summary>Answer</summary>The optimizer removed the loop whose result is unused or replaced it with a formula. Consume the result and look at the assembly.</details>
14. **Why do variables live on the stack at `-O0`?** <details><summary>Answer</summary>The fast local allocator is used: at block boundaries everything is stored to memory. Compilation is faster, and the debugger always finds a variable's value in its slot.</details>

## Cheat sheet

- Back end: instruction selection → scheduling → register allocation → prologue and epilogue → emission.
- Liveness: backward analysis, repeated to a fixed point; the maximum number simultaneously live is a lower bound on registers.
- Linear scan is fast (JIT); coloring or greedy is high-quality (AOT).
- x86-64: Linux `rdi rsi rdx rcx r8 r9`, Windows `rcx rdx r8 r9` + 32 bytes of shadow space.
- `idiv` occupies `rdx:rax`; division by a constant becomes multiplication.
- Look at the assembly: `llvmlite`, `clang -S`, `objdump -d`, Compiler Explorer.

## Related materials

- [Module overview](overview.en.md), [advanced theory](advanced.en.md)
- [Intermediate representation: expert theory](../07-intermediate-representation/expert.en.md)
- [JIT compilation](../10-jit/overview.en.md) — the same back end, but at run time
- [Computer architecture: assembly and function calls](../../../computer-architecture/modules/04-assembly-and-calls/overview.en.md)
- [C#: the .NET platform](../../../csharp/modules/01-dotnet-platform/overview.en.md) — RyuJIT and Native AOT

## Sources

- [LLVM: The LLVM Target-Independent Code Generator](https://llvm.org/docs/CodeGenerator.html)
- [LLVM: Global Instruction Selection](https://llvm.org/docs/GlobalISel/index.html)
- [llvmlite: User guide](https://llvmlite.readthedocs.io/en/latest/user-guide/index.html)
- [Microsoft: x64 calling convention](https://learn.microsoft.com/en-us/cpp/build/x64-calling-convention)
- [System V Application Binary Interface: AMD64 Architecture Processor Supplement](https://gitlab.com/x86-psABIs/x86-64-ABI)
- [Arm: Procedure Call Standard for the Arm 64-bit Architecture](https://github.com/ARM-software/abi-aa/blob/main/aapcs64/aapcs64.rst)
