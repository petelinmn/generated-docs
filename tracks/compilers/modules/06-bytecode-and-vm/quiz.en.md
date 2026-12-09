---
title: "Bytecode and a Virtual Machine: Quiz"
lang: en
track: compilers
kind: module
doc: quiz
slug: 06-bytecode-and-vm
part: 4
tags: [bytecode, virtual-machine, stack-machine, register-machine, disassembler, jump, opcode, compiler]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# Bytecode and a Virtual Machine: Quiz

🌐 [Русский](quiz.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basic](basics.en.md) · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · **4. Quiz** · [exercises](exercises.en.md)

## Questions

### 1. 🟢 What is bytecode?

- A. The source text of a program
- B. A linear record of a program as simple instructions for a VM
- C. A parse tree
- D. Processor machine code

<details>
<summary>Answer</summary>

**B.** Source text is the lexer's input (A), a tree is the parser's output (C), machine code is the result of code generation (D). See the [overview](overview.en.md).

</details>

### 2. 🟢 What will the stack machine print? Think, then check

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

- A. `20`
- B. `14`
- C. `24`
- D. `9`

<details>
<summary>Answer</summary>

**B.**

```text
14
```

`3 * 4 = 12`, then `2 + 12 = 14`. The order "operands, then the operation" is postfix.

</details>

### 3. 🟢 What does `JUMP_IF_FALSE a` do?

- A. Always jumps to `a`
- B. Pops a value and jumps to `a` if it is false
- C. Pushes `false` onto the stack
- D. Stops the VM

<details>
<summary>Answer</summary>

**B.** This is the basis of conditions and loops: for a true value execution continues. See the [basics](basics.en.md).

</details>

### 4. 🟢 Why do variables get slots?

- A. To avoid looking up the name at run time
- B. To increase the code size
- C. To store strings
- D. They are not needed

<details>
<summary>Answer</summary>

**A.** The name becomes a number at compile time, and access becomes an index.

</details>

### 5. 🟡 What is back-patching?

- A. Rolling back a program
- B. Filling in a jump address after it has become known
- C. Removing dead code
- D. Copying the stack

<details>
<summary>Answer</summary>

**B.** The address of a forward jump is unknown when `JUMP_IF_FALSE` is generated; it is filled in after the body is compiled.

</details>

### 6. 🟡 How many instructions do the stack and register versions of `a * b + c` execute?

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

- A. 5 and 2
- B. 2 and 5
- C. 5 and 5
- D. 2 and 2

<details>
<summary>Answer</summary>

**A.**

```text
stack:     (10, 5)
registers: (10, 2)
```

The register version does fewer dispatches, but each instruction is longer. See the [advanced theory](advanced.en.md).

</details>

### 7. 🟡 What remains on the stack?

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

- A. `[3, 3, 3]` and `[]`
- B. `[]` and `[]`
- C. `[3]` and `[]`
- D. `[3, 3, 3]` and `[3, 3, 3]`

<details>
<summary>Answer</summary>

**A.**

```text
without POP: [3, 3, 3]
with POP:    []
```

Without `POP` the value of every expression statement stays on the stack.

</details>

### 8. 🟡 Which operand does `SUB` pop first?

- A. The left operand
- B. The right operand
- C. Either
- D. A constant

<details>
<summary>Answer</summary>

**B.** The right operand lies higher. Popping in the other order would make `5 - 3` give `-2`.

</details>

### 9. 🔴 What does the code print after instructions are deleted?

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

- A. Three identical outputs `[7, 'tail']`
- B. `[7, 'tail']`, `[7]` and `[7, 'tail']`
- C. An `IndexError`
- D. `[7]` in all three cases

<details>
<summary>Answer</summary>

**B.**

```text
original:       [7, 'tail']
naive removal:  [7]
with new jumps: [7, 'tail']
```

The naive removal did not recompute the target of `JUMP 6`, and the program silently changed behavior.

</details>

### 10. 🔴 Why is an optimization that deletes instructions dangerous?

- A. It slows the VM down
- B. It shifts addresses, so jump targets must be recomputed
- C. It changes the language of the program
- D. It is not dangerous

<details>
<summary>Answer</summary>

**B.** Absolute addresses break; relative offsets are more robust, but they also have to be adjusted when something is inserted between the source and the target. See the [expert theory](expert.en.md).

</details>

## Related materials

- [Basics](basics.en.md), [advanced theory](advanced.en.md), [expert theory](expert.en.md), [exercises](exercises.en.md)
