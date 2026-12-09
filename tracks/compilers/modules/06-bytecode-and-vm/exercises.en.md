---
title: "Bytecode and a Virtual Machine: Exercises"
lang: en
track: compilers
kind: module
doc: exercises
slug: 06-bytecode-and-vm
part: 4
tags: [bytecode, virtual-machine, stack-machine, register-machine, disassembler, jump, opcode, compiler]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# Bytecode and a Virtual Machine: Exercises

🌐 [Русский](exercises.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basic](basics.en.md) · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [quiz](quiz.en.md) · **4. Exercises**

## Exercise 1 🟢. Compiling an expression

Compile an expression tree (`("num", n)`, `("var", name)`, `(operation, left, right)`) into postfix stack code and run it.

<details>
<summary>Hint</summary>

Recursively compile the left operand, then the right, then add the operation instruction. Leaves give `PUSH` or `LOAD`.

</details>

<details>
<summary>Solution</summary>

```python
def compile_expr(node, code):
    """Postfix code for a tuple tree: ("num", n), ("var", name), (op, left, right)."""
    if node[0] == "num":
        code.append(("PUSH", node[1]))
    elif node[0] == "var":
        code.append(("LOAD", node[1]))
    else:
        compile_expr(node[1], code)
        compile_expr(node[2], code)
        code.append(({"+": "ADD", "-": "SUB", "*": "MUL"}[node[0]], None))
    return code


def run(code, env):
    stack = []
    for op, arg in code:
        if op == "PUSH":
            stack.append(arg)
        elif op == "LOAD":
            stack.append(env[arg])
        else:
            right, left = stack.pop(), stack.pop()
            stack.append({"ADD": left + right, "SUB": left - right, "MUL": left * right}[op])
    return stack.pop()


tree = ("-", ("*", ("+", ("var", "a"), ("num", 2)), ("var", "b")), ("num", 1))
code = compile_expr(tree, [])
print(code)
print(run(code, {"a": 3, "b": 4}))
```

```text
[('LOAD', 'a'), ('PUSH', 2), ('ADD', None), ('LOAD', 'b'), ('MUL', None), ('PUSH', 1), ('SUB', None)]
19
```

</details>

## Exercise 2 🟡. Three-address code

Convert the same tree into register code: each operation writes its result to a new register.

<details>
<summary>Hint</summary>

The walk returns "where the result was put": for a leaf the value itself, for an operation the name of a new register.

</details>

<details>
<summary>Solution</summary>

```python
def to_registers(tree):
    """Compile a tuple tree to three-address code; every operation writes a fresh register."""
    code = []

    def walk(node):
        if node[0] in ("num", "var"):
            return node[1]                                   # leaves are used directly as operands
        left, right = walk(node[1]), walk(node[2])
        register = f"r{len(code)}"
        code.append((node[0], register, left, right))
        return register

    walk(tree)
    return code


tree = ("-", ("*", ("+", ("var", "a"), ("num", 2)), ("var", "b")), ("num", 1))
for instruction in to_registers(tree):
    print(instruction)
```

```text
('+', 'r0', 'a', 2)
('*', 'r1', 'r0', 'b')
('-', 'r2', 'r1', 1)
```

</details>

## Exercise 3 🟡. An assembler with labels

Writing jump addresses by hand is inconvenient. Write an assembler that accepts named labels (`("label", "start")`) and replaces them in `JUMP` and `JUMP_IF_FALSE` with numeric addresses in two passes.

<details>
<summary>Hint</summary>

The first pass remembers the address of every label (a label is not an instruction itself), the second replaces the names in jumps.

</details>

<details>
<summary>Solution</summary>

```python
def assemble(lines):
    """Two passes: first find label addresses, then replace label names in jumps by addresses."""
    labels, code = {}, []
    for line in lines:
        if line[0] == "label":
            labels[line[1]] = len(code)
        else:
            code.append(line)
    return [(op, labels[arg]) if op in ("JUMP", "JUMP_IF_FALSE") else (op, arg) for op, arg in code]


def run(code):
    stack, slots, output, ip = [], {}, [], 0
    while code[ip][0] != "HALT":
        op, arg = code[ip]
        ip += 1
        if op == "PUSH":
            stack.append(arg)
        elif op == "LOAD":
            stack.append(slots[arg])
        elif op == "STORE":
            slots[arg] = stack.pop()
        elif op == "ADD":
            right, left = stack.pop(), stack.pop()
            stack.append(left + right)
        elif op == "LT":
            right, left = stack.pop(), stack.pop()
            stack.append(left < right)
        elif op == "PRINT":
            output.append(stack.pop())
        elif op == "JUMP":
            ip = arg
        elif op == "JUMP_IF_FALSE":
            if not stack.pop():
                ip = arg
    return output


# i = 0; while i < 3 { print i; i = i + 1 }
program = [("PUSH", 0), ("STORE", "i"),
           ("label", "start"), ("LOAD", "i"), ("PUSH", 3), ("LT", None), ("JUMP_IF_FALSE", "end"),
           ("LOAD", "i"), ("PRINT", None),
           ("LOAD", "i"), ("PUSH", 1), ("ADD", None), ("STORE", "i"),
           ("JUMP", "start"),
           ("label", "end"), ("HALT", None)]
code = assemble(program)
print([instruction for instruction in code if instruction[0].startswith("JUMP")])
print(run(code))
```

```text
[('JUMP_IF_FALSE', 13), ('JUMP', 2)]
[0, 1, 2]
```

The second pass is needed because a forward jump (`end`) refers to a label that has not been seen yet: this is the same thing as back-patching in the compiler.

</details>

## Related materials

- [Basics](basics.en.md), [advanced theory](advanced.en.md), [quiz](quiz.en.md)
