---
title: "Bytecode and a Virtual Machine: Advanced Theory"
lang: en
track: compilers
kind: module
doc: advanced
slug: 06-bytecode-and-vm
part: 2
tags: [bytecode, virtual-machine, stack-machine, register-machine, disassembler, jump, opcode, compiler]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# Bytecode and a Virtual Machine: Advanced Theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basic](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Stack and register machines

In a stack machine operands implicitly sit on the stack: instructions are short, but there are many of them and each works with the stack. In a **register** machine instructions name their sources and destination explicitly: `ADD r0, r1, r2`. There are fewer instructions, but each is longer.

The expression `a * b + c` in both models:

```python
def run_stack(code, env):
    stack, count = [], 0
    for op, arg in code:
        count += 1
        if op == "PUSH":
            stack.append(arg)
        elif op == "LOAD":
            stack.append(env[arg])
        else:
            right, left = stack.pop(), stack.pop()
            stack.append(left * right if op == "MUL" else left + right)
    return stack.pop(), count


def run_registers(code, env):
    """Three-address instructions: (op, destination, source1, source2); sources are names or numbers."""
    regs, count = dict(env), 0
    for op, dst, a, b in code:
        count += 1
        left, right = regs.get(a, a), regs.get(b, b)
        regs[dst] = left * right if op == "MUL" else left + right
    return regs["r0"], count


env = {"a": 2, "b": 3, "c": 4}
stack_code = [("LOAD", "a"), ("LOAD", "b"), ("MUL", None), ("LOAD", "c"), ("ADD", None)]
register_code = [("MUL", "r0", "a", "b"), ("ADD", "r0", "r0", "c")]
print("stack:    ", run_stack(stack_code, env))
print("registers:", run_registers(register_code, env))
```

```text
stack:     (10, 5)
registers: (10, 2)
```

The stack version executed 5 instructions, the register version 2. The result is the same. Register machines (Lua 5, Dalvik) do fewer dispatches, stack machines (JVM, CPython, .NET IL) are easier to compile for and give denser code.

| Criterion | Stack | Register |
|---|---|---|
| Instruction size | small | larger (operand addresses) |
| Number of instructions | more | fewer |
| Compiler | simpler | harder (register allocation) |
| Examples | JVM, CPython, CLR | Lua 5, Dalvik |

## Peephole optimization

**Peephole optimization** looks at a "window" of a few neighboring instructions and replaces known patterns with shorter ones: `PUSH 0; ADD` and `NEG; NEG` do nothing, and neither does `PUSH 1; MUL`. The pitfall is jump addresses: after instructions are removed, all absolute `JUMP` targets must be recomputed (an example is in the [expert theory](expert.en.md)).

## The dispatch loop

The heart of a VM is a `while` loop that picks a handler by opcode. In `run` from the [basics](basics.en.md) it is an `if`/`elif` chain. Ways to speed it up:

| Way | Idea |
|---|---|
| `switch` on a numeric opcode | the host compiler builds a jump table |
| A table of handlers | the opcode is an index into an array of functions |
| Threaded code | each handler jumps to the next one itself, without returning to the loop |
| Superinstructions | frequent pairs are replaced by one instruction |

> ⚠️ Check: the gain of each way depends on the implementation language and the processor; the material has no measurements.

## What surrounds the code

- **Constant pool**: numbers and strings are stored separately, and `PUSH` refers to an index.
- **Call frames**: for functions every call has its own stack and slots; a return restores `ip`.
- **Line table**: a mapping "instruction → source line" is needed for error messages and the debugger.
- **Bytecode as a format**: instructions are encoded into bytes (`.pyc`, `.class`) and verified before loading.

## Best practices

- Write a disassembler right away: reading bytecode by eye is essential.
- Check the stack balance: every instruction pushes and pops a known number of values.
- Do not postpone errors known at compile time (undeclared names) until run time.
- Limit the number of steps in a sandbox.

## Common mistakes

- ❌ Mixing up the order of popping operands → ✅ the right one is popped first.
- ❌ Leaving values on the stack after instructions → ✅ discard the unused ones.
- ❌ Optimizing without recomputing jumps → ✅ build an "old index → new index" table.

## Related materials

- [Basics](basics.en.md), [expert theory](expert.en.md)
- [Intermediate representation](../07-intermediate-representation/overview.en.md), [JIT](../10-jit/overview.en.md)

## Sources

- [Crafting Interpreters: A Virtual Machine](https://craftinginterpreters.com/a-virtual-machine.html)
- [The Implementation of Lua 5.0](https://www.lua.org/doc/jucs05.pdf)
- [Python: the dis module](https://docs.python.org/3/library/dis.html)
