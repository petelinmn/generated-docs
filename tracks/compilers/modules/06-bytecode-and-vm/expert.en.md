---
title: "Bytecode and a Virtual Machine: Expert Theory"
lang: en
track: compilers
kind: module
doc: expert
slug: 06-bytecode-and-vm
part: 3
tags: [bytecode, virtual-machine, stack-machine, register-machine, disassembler, jump, opcode, compiler]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# Bytecode and a Virtual Machine: Expert Theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basic](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Reference: instructions and their stack effect

| Instruction | Pops | Pushes | Note |
|---|---|---|---|
| `PUSH c` | 0 | 1 | the constant from the argument |
| `LOAD n` | 0 | 1 | the value of slot `n` |
| `STORE n` | 1 | 0 | a write to slot `n` |
| `ADD`, `SUB`, `MUL`, `DIV`, `MOD` | 2 | 1 | the right operand is popped first |
| `LT`, `GT`, `LE`, `GE`, `EQ`, `NE` | 2 | 1 | the result is a boolean |
| `NEG`, `NOT` | 1 | 1 | replace the top |
| `PRINT` | 1 | 0 | side effect: output |
| `JUMP a` | 0 | 0 | an unconditional jump |
| `JUMP_IF_FALSE a` | 1 | 0 | a conditional jump |
| `CALL (f, n)` | `n` | 1 | a built-in function |
| `POP` | 1 | 0 | discard the value of an expression statement |
| `HALT` | 0 | 0 | stop |

Stack balance is an invariant: after every **statement** the stack must return to its previous height.

## Reference: bytecode in real VMs

| VM | Model | Notes |
|---|---|---|
| CPython | stack | instructions in `code` objects, inspected through `dis`; the instruction set changes between versions |
| JVM | stack | `.class`, bytecode checked by a verifier, typed instructions |
| CLR (.NET) | stack | IL, compiled to machine code by a JIT |
| Lua 5 | register | fixed-width instructions |
| Dalvik, ART (Android) | register | the DEX format |

> ⚠️ Check: the information about models and formats comes from general knowledge and was not verified against documentation at the time of writing; the CPython instruction set depends on the version (`dis` in the sandbox runs on Python 3.10, while the target material is 3.12+).

## Internals

- **Postfix order**: the tree walk "left, right, node" gives exactly the sequence a stack machine needs; the maximum stack depth depends on the shape of the expression.
- **Back-patching**: when compiling `if`/`while` the address of a forward jump is unknown; the instruction is written with a placeholder, and after the body is compiled the placeholder is replaced with the real address.
- **Relative and absolute jumps**: absolute addresses break when instructions are inserted or deleted; relative offsets are more robust. The JVM uses offsets, the mini-language uses absolute addresses.
- **Slots and frames**: a slot is an index into the array of local variables of a frame; recursion needs a new frame for every call.
- **Verification**: the loader checks bytecode before running (valid jump addresses, stack balance) so that malicious code cannot break the VM.
- **The disassembler**: prints the address, the operation name and the argument; it shows the resulting structure.

## Gotchas

### A leak of values on the stack

An expression statement such as `1 + 2;` computes a value nobody needs. If it is not discarded, the stack grows with every such statement:

```python
def run(code):
    stack = []
    for op, arg in code:
        if op == "PUSH":
            stack.append(arg)
        elif op == "POP":
            stack.pop()
        elif op == "ADD":
            right, left = stack.pop(), stack.pop()
            stack.append(left + right)
    return stack


statement = [("PUSH", 1), ("PUSH", 2), ("ADD", None)]                 # the expression statement `1 + 2;`
print("without POP:", run(statement * 3))
print("with POP:   ", run((statement + [("POP", None)]) * 3))        # discard the unused value of each statement
```

```text
without POP: [3, 3, 3]
with POP:    []
```

After three statements without `POP` three extra values remain on the stack; in a loop this means unbounded growth. The rule: every compiled statement leaves the stack at the same height.

### Jump addresses after optimization

Removing instructions shifts everything after them, so absolute jump targets must be recomputed:

```python
def run(code):
    stack, output, ip = [], [], 0
    while code[ip][0] != "HALT":
        op, arg = code[ip]
        ip += 1
        if op == "PUSH":
            stack.append(arg)
        elif op == "ADD":
            right, left = stack.pop(), stack.pop()
            stack.append(left + right)
        elif op == "PRINT":
            output.append(stack.pop())
        elif op == "JUMP":
            ip = arg
    return output


def peephole(code, fix_jumps):
    """Delete `PUSH 0; ADD` pairs. Absolute jump targets must move with the instructions."""
    keep, new_index = [], {}
    i = 0
    while i < len(code):
        new_index[i] = len(keep)
        if code[i] == ("PUSH", 0) and i + 1 < len(code) and code[i + 1][0] == "ADD":
            new_index[i + 1] = len(keep)
            i += 2
            continue
        keep.append(code[i])
        i += 1
    new_index[len(code)] = len(keep)
    if fix_jumps:
        keep = [(op, new_index[arg]) if op == "JUMP" else (op, arg) for op, arg in keep]
    return keep


code = [("PUSH", 7), ("PUSH", 0), ("ADD", None), ("JUMP", 6), ("PUSH", "skipped"), ("PRINT", None),
        ("PRINT", None), ("PUSH", "tail"), ("PRINT", None), ("HALT", None)]
print("original:      ", run(code))
print("naive removal: ", run(peephole(code, fix_jumps=False)))
print("with new jumps:", run(peephole(code, fix_jumps=True)))
```

```text
original:       [7, 'tail']
naive removal:  [7]
with new jumps: [7, 'tail']
```

The naive removal of the pair `PUSH 0; ADD` left `JUMP 6` unchanged, and the program jumped to a different instruction: the output lost `'tail'`, and there is no error at all. The fixed version builds an "old index → new index" table and recomputes the targets.

### Operand order

`SUB` and `DIV` pop the right operand first: `5 - 3` compiles as `PUSH 5; PUSH 3; SUB`, and `SUB` pops `3`, then `5`. Swap the order and you get `-2` instead of `2`.

### Branches without `else`

For an `if` without `else` one jump is enough; if a second `JUMP` to an empty spot is always emitted, the code works, but the extra jump slows down every execution.

## Trade-offs and alternatives

| Criterion | Tree walk | Bytecode + VM | Machine code |
|---|---|---|---|
| Speed | low | medium | high |
| Simplicity | maximal | medium | low |
| Portability | high | high (a VM is needed) | lower |
| Debugging | by nodes | by instructions and a line table | by symbols and addresses |

## Interview questions

1. **What is bytecode?** <details><summary>Answer</summary>A compact linear form of a program made of simple instructions, meant to be executed by a virtual machine.</details>
2. **Why is a VM faster than a tree walk?** <details><summary>Answer</summary>No recursive calls per node and no dynamic choice of a handler, and instructions lie next to each other in memory.</details>
3. **How does a stack machine differ from a register machine?** <details><summary>Answer</summary>In a stack machine operands are implicitly on the stack, in a register machine they are named in the instruction; a register machine executes fewer instructions.</details>
4. **How is an expression compiled to stack code?** <details><summary>Answer</summary>By the walk "left, right, operation" (postfix order).</details>
5. **What is back-patching?** <details><summary>Answer</summary>Filling in a jump address after it has become known.</details>
6. **How is a `while` loop compiled?** <details><summary>Answer</summary>The condition check, `JUMP_IF_FALSE` to the exit, the body, `JUMP` to the start.</details>
7. **Why is a disassembler needed?** <details><summary>Answer</summary>To see the output of the compiler and debug it.</details>
8. **What is a constant pool?** <details><summary>Answer</summary>A separate table of constants that instructions refer to by index.</details>
9. **What is peephole optimization?** <details><summary>Answer</summary>Replacing short patterns of neighboring instructions with shorter or faster ones.</details>
10. **Why is an optimization that deletes instructions dangerous?** <details><summary>Answer</summary>Addresses shift: absolute jump targets must be recomputed.</details>
11. **What is threaded code?** <details><summary>Answer</summary>A dispatch technique where a handler jumps to the next one itself, without returning to the central loop.</details>
12. **Why verify bytecode?** <details><summary>Answer</summary>To check before running that jumps are valid and the stack is balanced, so that foreign code cannot break the VM.</details>
13. **What happens if the value of an expression statement is not discarded?** <details><summary>Answer</summary>The stack grows with every such statement.</details>

## Cheat sheet

- Postfix order: operands, then the operation; the right operand is popped first.
- Jumps: `JUMP`, `JUMP_IF_FALSE`; forward addresses are filled in by back-patching.
- A statement leaves the stack at the same height.
- Removed instructions — recompute jump targets.
- A disassembler and a step counter are needed from day one.

## Related materials

- [Basics](basics.en.md), [advanced theory](advanced.en.md), [quiz](quiz.en.md)
- [Semantic analysis: expert theory](../05-semantic-analysis-and-types/expert.en.md)

## Sources

- [Crafting Interpreters: A Virtual Machine](https://craftinginterpreters.com/a-virtual-machine.html)
- [Crafting Interpreters: Jumping Back and Forth](https://craftinginterpreters.com/jumping-back-and-forth.html)
- [Python: the dis module](https://docs.python.org/3/library/dis.html)
- [The Implementation of Lua 5.0](https://www.lua.org/doc/jucs05.pdf)
