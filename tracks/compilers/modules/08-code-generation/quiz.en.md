---
title: "Code Generation: Quiz"
lang: en
track: compilers
kind: module
doc: quiz
slug: 08-code-generation
part: 3
tags: [code-generation, instruction-selection, register-allocation, liveness-analysis, linear-scan, graph-coloring, calling-convention, llvm]
versions: "Python 3.12+ (examples run on 3.14); llvmlite 0.50 (LLVM 22.1)"
status: draft
updated: 2026-12-10
---

# Code Generation: Quiz

🌐 [Русский](quiz.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · **4. Quiz** · [exercises](exercises.en.md)

## Questions

### 1. 🟢 Which problems does a compiler back end solve? (multiple answers)

- A. Instruction selection
- B. Parsing
- C. Register allocation
- D. Instruction scheduling

<details>
<summary>Answer</summary>

**A, C, D.** Parsing belongs to the front end: by the time code is generated, the program is already in IR. See the [basics](basics.en.md#what-the-back-end-does).

</details>

### 2. 🟢 Why is the "everything in memory" generator slow even though its code is correct?

- A. It has more arithmetic instructions
- B. Every value is stored to memory and loaded back, and memory is much slower than registers
- C. It does not support loops
- D. It does not use immediate operands

<details>
<summary>Answer</summary>

**B.** The sum-of-squares loop makes 127 memory accesses out of 203 instructions. D is also true for `select_naive`, but fixing it saves only 10 instructions and no memory accesses. See the [basics](basics.en.md#a-loop).

</details>

### 3. 🟢 What is the best selection for `t = x + 1` on the module's machine?

- A. `li r1, 1` and `add r0, r0, r1`
- B. `addi r0, r0, 1`
- C. `ld r0, [1]`
- D. `mov r0, 1`

<details>
<summary>Answer</summary>

**B.** An immediate operand replaces two instructions with one. C reads a memory slot named "1", and D just overwrites the register. See the [basics](basics.en.md#patterns-for-constants).

</details>

### 4. 🟢 What does `run([("li", "r0", 6), ("muli", "r0", "r0", 7), ("out", "r0")])` print?

- A. `([42], {'instructions': 3, 'memory': 0})`
- B. `([42], {'instructions': 2, 'memory': 0})`
- C. `([13], {'instructions': 3, 'memory': 0})`
- D. An error: `muli` is unknown

<details>
<summary>Answer</summary>

**A.** `muli` is multiplication by a constant; the simulator recognizes it by the `i` suffix. Three instructions ran, and there were no memory accesses. See the [basics](basics.en.md#the-teaching-target-machine).

</details>

### 5. 🟢 Which instructions of the module's machine access memory?

- A. `li` and `mov`
- B. `ld` and `st`
- C. `addi`
- D. all instructions

<details>
<summary>Answer</summary>

**B.** It is a load/store machine like RISC-V: arithmetic works only on registers. `li` takes the constant from the instruction itself. See the [basics](basics.en.md#the-teaching-target-machine).

</details>

### 6. 🟡 In which direction is liveness computed, and why are iterations needed?

- A. Forward; iterations are needed for nested expressions
- B. Backward; iterations are needed because a loop carries liveness from the end of the body to its start
- C. Backward; no iterations are needed
- D. Forward; iterations are needed for labels

<details>
<summary>Answer</summary>

**B.** Liveness depends on future reads, so it is computed from the end to the start. Because of loop back edges a single pass does not see all reads, and the equations are repeated until a fixed point. See [advanced theory](advanced.en.md#liveness-analysis).

</details>

### 7. 🟡 At some program point 5 values are live at once, and there are 4 registers. What is true?

- A. 4 registers are enough if you color the graph instead of scanning
- B. At least one value has to be spilled at this point
- C. You need 5 scratch registers
- D. Liveness is irrelevant here

<details>
<summary>Answer</summary>

**B.** Five simultaneously live values do not fit in four registers under any algorithm: the maximum is a lower bound. The algorithm affects only the choice of victim. See [advanced theory](advanced.en.md#liveness-analysis).

</details>

### 8. 🟡 Which interval does Poletto–Sarkar linear scan spill when no register is free?

- A. The shortest one
- B. The one that started first
- C. The one that ends last (it may be the current one)
- D. A random one

<details>
<summary>Answer</summary>

**C.** It would occupy a register the longest. Freeing it serves more of the other intervals. See [advanced theory](advanced.en.md#linear-scan).

</details>

### 9. 🟡 Why did `t0` and `t1` in the sum-of-squares loop get the same register?

- A. Their names are similar
- B. Their live intervals do not overlap, and there is no edge between them in the interference graph
- C. Both are temporaries, and temporaries always get one register
- D. It is an allocator bug

<details>
<summary>Answer</summary>

**B.** `t0` lives at positions 3–4, and `t1` at 6–7. A temporary that overlapped another would get its own register. See [advanced theory](advanced.en.md#live-intervals).

</details>

### 10. 🟡 A value is live across a function call. Where is it better to put it?

- A. In a caller-saved register
- B. In a callee-saved register
- C. Always in memory
- D. In the result register

<details>
<summary>Answer</summary>

**B.** The callee must preserve a callee-saved register if it touches it. A caller-saved one would have to be saved around every call, and the call overwrites the result register. See [advanced theory](advanced.en.md#calling-conventions-and-the-stack-frame).

</details>

### 11. 🔴 The same function `f(a, b)` is compiled by LLVM for Linux and Windows x86-64. Where does `a` end up?

- A. In `rdi` on both
- B. In `rdi` on Linux and in `rcx` on Windows
- C. In `rcx` on both
- D. On the stack on both

<details>
<summary>Answer</summary>

**B.** The calling convention is set by the target, not the IR: System V uses `rdi, rsi, …`, Windows x64 uses `rcx, rdx, r8, r9`. See [expert theory](expert.en.md#llvm-from-python).

</details>

### 12. 🔴 What did LLVM `-O2` do with `sdiv i64 %x, 7` on x86-64?

- A. `idivq` with a constant
- B. Multiplication by a "magic" number and shifts
- C. A call to a library division function
- D. A subtraction loop

<details>
<summary>Answer</summary>

**B.** `idiv` is slow, and division by a known constant is expressed exactly through a high-half multiplication and shifts. `idivq` remains only for an unknown divisor. See [expert theory](expert.en.md#optimizations-you-can-see-in-the-assembly).

</details>

### 13. 🔴 Why does `-O0` code for x86-64 Linux write to `-24(%rsp)` without moving `rsp`?

- A. It is an LLVM bug
- B. It uses the System V red zone: 128 bytes below `rsp`
- C. The stack grows upward on x86-64
- D. All ABIs do this

<details>
<summary>Answer</summary>

**B.** A leaf function may use the red zone without a prologue. The Windows ABI has none, and the Linux kernel is built with `-mno-red-zone`. See [expert theory](expert.en.md#code-at--o0-keeps-everything-in-memory-and-that-is-not-a-bug).

</details>
