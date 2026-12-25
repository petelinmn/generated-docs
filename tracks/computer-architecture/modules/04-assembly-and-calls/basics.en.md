---
title: "Assembly and function calls: basics"
lang: en
track: computer-architecture
kind: module
doc: basics
slug: 04-assembly-and-calls
part: 1
tags: [computer-science, computer-architecture, assembly, call-stack, calling-convention, abi]
versions: "Python 3.15"
status: draft
updated: 2026-12-24
---

# Assembly and function calls: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [CPU and instructions](../03-cpu-and-instructions/basics.en.md) · **Time:** ~1 h

## What this module is about

In [module 03](../03-cpu-and-instructions/basics.en.md) the processor ran a linear list of instructions. The module shows how instructions make functions: the calling convention and the stack. By the end of the module the reader can:

- read a small fragment of assembly and match it with C code;
- explain what is pushed on the stack on a call and popped on return;
- understand a stack trace and a stack overflow.

## The model: a pile of plates for calls

**Assembly** is a text notation of machine instructions: `add eax, [rdi+rcx*4]` means “add to `eax` the value from memory at the address”. Functions in machine code are just addresses. The **call stack** is a memory area that holds the **frames** (stack frames): the return address, saved registers and local variables of each call. The analogy is a pile of plates: put one on top at a call, take one from the top on return; the last put comes back first. The `call` instruction pushes the address of the next instruction and jumps to the function, `ret` pops it and returns. A **calling convention** agrees in which registers arguments and the result are passed: in System V x86-64 arguments go in `rdi`, `rsi`, … and the result in `rax`.

```mermaid
flowchart TB
  F3["frame: factorial(n=1)"] --- F2["frame: factorial(n=2)"]
  F2 --- F1["frame: factorial(n=3)"]
  F1 --- M["frame: main"]
```

## Preparation

Ordinary Python 3.12 or newer is needed; the example runs with `python app.py`. The C and assembly fragment is shown for reading and is not compiled.

## Why it matters

A stack trace, a "stack overflow", a crash in a native library — all concern how functions call each other at machine level.

## A loop in C and assembly

```c
int sum(const int *a, long n) {
    int total = 0;
    for (long i = 0; i < n; i++)
        total += a[i];
    return total;
}
```

```asm
; x86-64, System V, Intel syntax (hand-written illustration)
sum:
    xor   eax, eax          ; total = 0
    xor   ecx, ecx          ; i = 0
    jmp   .check
.body:
    add   eax, [rdi+rcx*4]  ; total += a[i]
    inc   rcx
.check:
    cmp   rcx, rsi
    jl    .body             ; while i < n
    ret
```

The same order of actions in Python, with labels in place of jumps:

```python
def sum_like_asm(a):
    eax, rcx, label = 0, 0, "check"
    while True:
        if label == "check":
            label = "body" if rcx < len(a) else "ret"
        elif label == "body":
            eax += a[rcx]
            rcx += 1
            label = "check"
        else:
            return eax

print(sum_like_asm([1, 2, 3, 4]))
```

```text
10
```

## The call stack

Each call pushes a frame, each return pops it. The last called returns first.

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

## Stack trace

```python
import traceback

def inner():
    return [f.name for f in traceback.extract_stack()[-3:]]

def middle():
    return inner()

def outer():
    return middle()

print(outer())
```

```text
['outer', 'middle', 'inner']
```

```python
def down(n):
    return down(n + 1)

try:
    down(0)
except RecursionError:
    print("RecursionError: the interpreter stops before the real stack overflows")
```

```text
RecursionError: the interpreter stops before the real stack overflows
```

## Beginner mistakes

- ❌ Recursion with no base case → ✅ always a stop condition.
- ❌ Reading a trace top-down as "where it failed" → ✅ in Python the failing line is at the bottom.
- ❌ Returning a pointer to a local in C → ✅ the frame is invalid after return.

## A scenario: a function call on a toy processor with a stack

A stack and the instructions `call`, `ret`, `push`, `pop` are added to the processor model of [module 03](../03-cpu-and-instructions/basics.en.md). A recursive factorial is written in assembly: before the recursive call `n` is saved on the stack and the return address is pushed by the `call` instruction itself. The stack is limited and a big argument overflows it.

`app.py`:

```python
PROGRAM = [
    ("li", "r0", 5),            # 0  argument
    ("call", "fact"),           # 1
    ("halt",),                  # 2
    ("fact:",),                 # 3  r0 = n; returns n! in r0
    ("li", "r1", 1),            # 4
    ("beq", "r0", "r1", "base"),# 5
    ("push", "r0"),             # 6  save n (it will be needed after the call)
    ("addi", "r0", "r0", -1),   # 7
    ("call", "fact"),           # 8
    ("pop", "r1"),              # 9  restore n
    ("mul", "r0", "r0", "r1"),  # 10
    ("ret",),                   # 11
    ("base:",),                 # 12
    ("ret",),                   # 13 r0 is already 1
]

def run(program, n, stack_limit):
    labels, code = {}, []
    for ins in program:                                 # resolve labels
        if ins[0].endswith(":"):
            labels[ins[0][:-1]] = len(code)
        else:
            code.append(ins)
    reg, stack, pc, deepest, snapshot = {"r0": n, "r1": 0}, [], 0, 0, None
    code[0] = ("li", "r0", n)
    while True:
        op, *a = code[pc]
        pc += 1
        if op == "li":     reg[a[0]] = a[1]
        elif op == "addi": reg[a[0]] = reg[a[1]] + a[2]
        elif op == "mul":  reg[a[0]] = reg[a[1]] * reg[a[2]]
        elif op == "beq" and reg[a[0]] == reg[a[1]]: pc = labels[a[2]]
        elif op == "push": stack.append(reg[a[0]])
        elif op == "pop":  reg[a[0]] = stack.pop()
        elif op == "call": stack.append(("ret", pc)); pc = labels[a[0]]    # the return address goes on the stack
        elif op == "ret":  pc = stack.pop()[1]
        elif op == "halt": return reg["r0"], deepest, snapshot
        if len(stack) > stack_limit:
            raise RuntimeError(f"stack overflow at depth {len(stack)}")
        if len(stack) > deepest:
            deepest, snapshot = len(stack), list(stack)

result, deepest, snapshot = run(PROGRAM, 4, stack_limit=64)
print("4! =", result, "| deepest stack:", deepest)
print("stack at the deepest point (top is last):", snapshot)
try:
    run(PROGRAM, 40, stack_limit=64)
except RuntimeError as error:
    print("40!:", error)
print("20! =", run(PROGRAM, 20, stack_limit=64)[0])
```

```text
4! = 24 | deepest stack: 7
stack at the deepest point (top is last): [('ret', 2), 4, ('ret', 8), 3, ('ret', 8), 2, ('ret', 8)]
40!: stack overflow at depth 65
20! = 2432902008176640000
```

### Walkthrough

- `call` pushes the address of the next instruction and jumps to the function, `ret` pops the address and returns: this is how a function knows where to return however many times it is called.
- The snapshot of the stack at the deepest point for `4!` shows the alternation: return addresses (`('ret', 2)` into `main`, `('ret', 8)` into `fact`) and saved values of `n` (`4`, `3`, `2`); 7 words in all. Every `fact` call leaves a frame on the stack: a return address and a saved register.
- `fact` pushes and pops values symmetrically: so `ret` finds exactly its address. If a `push` had no `pop` pair, `ret` would return to a random number: this is what stack corruption looks like.
- For `40!` 79 words would be needed and at the 65th the limit of 64 words was exceeded and instead of a result a stack overflow error occurred: unbounded or too deep recursion burns the stack memory. In a real processor the stack is limited to a few megabytes and exhaustion ends in an abnormal termination.
- `20!` is computed at a depth of 39 words, the limit is not exceeded.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| analysing a crash in machine code | a stack trace and a disassembler | guessing from a message |
| deep recursion | a loop or an explicit stack | recursion with no depth bound |
| optimising a bottleneck | reading the compiler's assembly | blind micro-optimisation |
| calling a native library | following the calling convention (FFI) | arbitrary argument passing |
| debugging | stack frames in a debugger | printing to the console in every function |

Comparison with analogues: Languages hide the stack: [Python](../../../python/overview.en.md) limits recursion depth with the `RecursionError` exception and in [Go](../../../golang/overview.en.md) goroutine stacks grow dynamically. Machine instructions are produced from source code by [compilers](../../../compilers/overview.en.md): the code generation module shows how such frames are built. Stack buffer overflow attacks are covered in [application security](../../../application-security/overview.en.md).

> ⚠️ Verify: the assembly fragment was written by hand for illustration and was not checked by an assembler.

## Try it yourself

1. What does the `call` instruction do with the address of the next instruction?
2. Why did a stack overflow happen for `40!` in the scenario?
3. What ends up on the stack if a `push` in a function has no matching `pop`?

<details>
<summary>Answers</summary>

1. It pushes it on the stack and then jumps to the function; `ret` pops the address and returns (scenario).
2. The recursion needed 79 words of stack with a limit of 64 (scenario).
3. `ret` will pop the wrong address and return “to a random number”: the stack is corrupted (scenario).

</details>

## Summary

- Assembly is a text notation of machine instructions, its match with C code is direct.
- `call` pushes the return address on the stack, `ret` pops it.
- The call stack is a pile of frames: the last called returns first.
- A calling convention sets registers for arguments and the result.
- The stack is limited: infinite or too deep recursion leads to an overflow.

**Next:** how memory is organised into levels that make access sometimes fast and sometimes slow is in [module 05](../05-memory-hierarchy/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- [The stack data structure](../../../algorithms/modules/03-stacks-queues-hash-tables/overview.en.md)

## Sources

- [Python: traceback](https://docs.python.org/3/library/traceback.html)
- [Python: sys.setrecursionlimit](https://docs.python.org/3/library/sys.html#sys.setrecursionlimit)
