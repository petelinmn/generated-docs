---
title: "JIT Compilation: Quiz"
lang: en
track: compilers
kind: module
doc: quiz
slug: 10-jit
part: 3
tags: [jit, tiered-compilation, speculative-optimization, deoptimization, inline-cache, on-stack-replacement, profile-guided-optimization, llvm]
versions: "Python 3.12+ (examples run on CPython 3.14.11); llvmlite 0.50 (LLVM 22.1)"
status: draft
updated: 2026-12-10
---

# JIT Compilation: Quiz

🌐 [Русский](quiz.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · **4. Quiz** · [exercises](exercises.en.md)

## Questions

### 1. 🟢 Why does a JIT not compile every function on its first call?

- A. It cannot
- B. Most functions are called rarely, and compiling them would not pay off
- C. The first call always runs in the OS kernel
- D. The garbage collector requires it

<details>
<summary>Answer</summary>

**B.** A JIT pays compilation time while the program runs, so it compiles hot code selected by counters. See the [basics](basics.en.md#counters-and-thresholds).

</details>

### 2. 🟢 A `TieredFunction` with threshold 3 was called 5 times. How many calls ran in the interpreter?

- A. 0
- B. 2
- C. 3
- D. 5

<details>
<summary>Answer</summary>

**C.** The function is compiled on the third call, but that call itself still runs in the interpreter; the compiled version is used from the fourth. See the [basics](basics.en.md#counters-and-thresholds).

</details>

### 3. 🟢 What is warm-up?

- A. Heating the CPU before a measurement
- B. The period when code still runs in a slow tier and gets compiled until it becomes fast
- C. Loading the program into memory
- D. Garbage collection at start-up

<details>
<summary>Answer</summary>

**B.** That is why benchmarks warm code up first and services are warmed up before taking traffic. See the [basics](basics.en.md#warm-up).

</details>

### 4. 🟢 What does the module's `compile_expr` compile an expression into?

- A. x86-64 machine code
- B. CPython bytecode, via Python source text and `compile`
- C. LLVM IR
- D. Nothing; it is an interpreter

<details>
<summary>Answer</summary>

**B.** It generates the source `def jitted(x): ...`, and the built-in `compile` turns it into bytecode. Machine code via LLVM appears in [advanced theory](advanced.en.md#real-machine-code). See the [basics](basics.en.md#compiling-at-run-time).

</details>

### 5. 🟢 Where does a JIT beat AOT? (multiple answers)

- A. Start-up time
- B. Knowledge of real types and frequencies at run time
- C. The ability to inline a virtual call with a single actual receiver
- D. Lower memory use

<details>
<summary>Answer</summary>

**B, C.** Start-up and memory are AOT's strengths: a JIT runtime keeps the compiler, profiles and code around. See the [basics](basics.en.md#why-compile-at-run-time).

</details>

### 6. 🟡 What happens when a guard in speculative code fails?

- A. The program crashes with an exception
- B. Deoptimization: execution continues in the general code with its state restored
- C. The result is computed incorrectly
- D. The JIT immediately recompiles the same version

<details>
<summary>Answer</summary>

**B.** Deoptimization is a normal mechanism. A JIT usually will not speculate on the same assumption again. See [advanced theory](advanced.en.md#speculation-and-deoptimization).

</details>

### 7. 🟡 A `shape.area()` call site has seen objects of five different classes. What state is it in under the module's model (limit 4)?

- A. Monomorphic
- B. Polymorphic
- C. Megamorphic
- D. Uninitialized

<details>
<summary>Answer</summary>

**C.** After four classes the cache goes megamorphic and does a general lookup. See [advanced theory](advanced.en.md#inline-caches).

</details>

### 8. 🟡 A `main` function is called once and runs a loop a billion times. Which mechanism lets it speed up?

- A. The call counter
- B. On-stack replacement (OSR)
- C. An inline cache
- D. Garbage collection

<details>
<summary>Answer</summary>

**B.** A counter on the loop's back edge triggers compilation, and execution moves into the compiled code in the middle of the loop. The call counter would not fire here. See [advanced theory](advanced.en.md#on-stack-replacement).

</details>

### 9. 🟡 What does `engine.finalize_object()` do in the llvmlite example?

- A. Frees the module
- B. Generates machine code and places it in executable memory
- C. Checks the IR for errors
- D. Saves an object file to disk

<details>
<summary>Answer</summary>

**B.** After that, `get_function_address` returns the address of real machine instructions, which are called through `ctypes`. See [advanced theory](advanced.en.md#real-machine-code).

</details>

### 10. 🟡 Why does a JIT keep deoptimization metadata next to optimized code?

- A. For the debugger
- B. To rebuild the interpreter frames when a guard fails: variables, the position, inlined calls
- C. For the garbage collector
- D. To rebuild the program after a restart

<details>
<summary>Answer</summary>

**B.** A guard can fail in the middle of a function, where values live in registers and calls are inlined. See [advanced theory](advanced.en.md#speculation-and-deoptimization).

</details>

### 11. 🔴 What does `dis.dis(add, adaptive=True)` show in CPython 3.14 after 100 calls of `add(1, 2)`?

- A. `BINARY_OP`, unchanged
- B. `BINARY_OP_ADD_INT`
- C. x86-64 machine code
- D. `CALL_INTRINSIC`

<details>
<summary>Answer</summary>

**B.** The specializing interpreter (PEP 659) replaced the generic instruction with one specialized for `int`. It does not generate machine code. See [expert theory](expert.en.md#specialization-in-cpython).

</details>

### 12. 🔴 Which HotSpot tier is the C2 optimizing compiler?

- A. 0
- B. 1
- C. 3
- D. 4

<details>
<summary>Answer</summary>

**D.** 0 is the interpreter, 1–3 are C1 with varying degrees of profiling, 4 is C2. The usual path of a hot method is 0 → 3 → 4. See [expert theory](expert.en.md#reference-compilation-tiers-in-runtimes).

</details>

### 13. 🔴 How does a tracing JIT differ from a method JIT?

- A. A tracing JIT compiles only functions without loops
- B. A tracing JIT compiles a path through a hot loop, including calls, and puts exits on other branches
- C. A tracing JIT does not use a profile
- D. No difference

<details>
<summary>Answer</summary>

**B.** LuaJIT and PyPy work this way. A method JIT (HotSpot, RyuJIT, TurboFan) compiles the whole function. See [expert theory](expert.en.md#reference-methods-and-traces).

</details>
