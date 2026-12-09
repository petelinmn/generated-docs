---
title: "Bytecode and a Virtual Machine"
lang: en
track: compilers
kind: module
doc: overview
slug: 06-bytecode-and-vm
part: 2
levels: [1, 2, 3, 4]
tags: [bytecode, virtual-machine, stack-machine, register-machine, disassembler, jump, opcode, compiler]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# Bytecode and a Virtual Machine

🌐 [Русский](overview.ru.md) · **English**

## In brief

**Bytecode** is a compact linear representation of a program: a flat list of simple instructions instead of a tree. A **virtual machine** (VM) executes these instructions in a loop: fetch an instruction, execute it, move to the next. Compared with a [tree-walking interpreter](../04-tree-walking-interpreter/overview.en.md) this is faster: there is no recursive walk and no dynamic choice of a handler for each node, and the instructions lie next to each other in memory. Most production languages (Python, Java, C#, Lua) execute bytecode: the compiler first turns the AST into instructions, and the VM runs them.

## Key ideas

- The compiler walks the AST and emits a flat list of instructions `(opcode, argument)`.
- **Stack machine**: operands live on a stack; an expression is written in postfix order ("operands first, then the operation").
- Variables are replaced by numbered **slots**, so no lookup by name is needed at run time.
- Conditions and loops become **jumps**: `JUMP` and `JUMP_IF_FALSE` with an instruction address.
- Addresses of forward jumps are unknown when generating code: they are filled in later (**back-patching**).
- The VM loop is "fetch, decode, execute"; the instruction pointer (ip) advances or jumps.
- A **disassembler** shows bytecode in readable form and is essential for debugging the compiler.

## Minimal example

A stack machine in a dozen lines. The expression `2 + 3 * 4` is written in postfix order: operands first, then the operation.

```python
def run(code):
    """A stack machine in a dozen lines: each instruction is (opcode, argument)."""
    stack = []
    for op, arg in code:
        if op == "PUSH":
            stack.append(arg)
        elif op == "ADD":
            right, left = stack.pop(), stack.pop()
            stack.append(left + right)
        elif op == "MUL":
            right, left = stack.pop(), stack.pop()
            stack.append(left * right)
        elif op == "PRINT":
            print(stack.pop())


# 2 + 3 * 4 in postfix order: operands first, operator after them
run([("PUSH", 2), ("PUSH", 3), ("PUSH", 4), ("MUL", None), ("ADD", None), ("PRINT", None)])
```

```text
14
```

`MUL` takes `3` and `4` from the top of the stack and pushes `12`, then `ADD` takes `2` and `12` and pushes `14`. A full compiler for the mini-language from the [parser](../03-parsing/overview.en.md), with variables, conditions, loops and a disassembler, is covered in the [basics](basics.en.md).

## When to use and when not to

- ✅ When you need more speed than a tree walk, with a simple implementation.
- ✅ Portability: one bytecode runs on any platform that has the VM.
- ✅ A base for later optimizations and [JIT compilation](../10-jit/overview.en.md).
- ❌ For small scripts a tree walk is simpler and sufficient.
- ❌ When maximum speed is needed, compile to machine code (see [code generation](../08-code-generation/overview.en.md)).

## Levels of the material

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | a compiler to stack bytecode, jumps, the VM, a disassembler |
| [2. Advanced theory](advanced.en.md) | stack and register machines, peephole optimization, dispatch |
| [3. Expert theory](expert.en.md) | instruction reference, gotchas, interview questions |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn compilers 06-bytecode-and-vm level 5` |
| 6. Tests | not generated yet — `/learn compilers 06-bytecode-and-vm level 6` |

## Related materials

- Prerequisites: [tree-walking interpreter](../04-tree-walking-interpreter/overview.en.md), [semantic analysis](../05-semantic-analysis-and-types/overview.en.md)
- Next: [intermediate representation](../07-intermediate-representation/overview.en.md), [JIT](../10-jit/overview.en.md)
- In other tracks: [stacks and queues](../../../algorithms/modules/03-stacks-queues-hash-tables/overview.en.md), [the .NET platform (IL)](../../../csharp/modules/01-dotnet-platform/overview.en.md)
