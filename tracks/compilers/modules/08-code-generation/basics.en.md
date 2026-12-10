---
title: "Code Generation: Basics"
lang: en
track: compilers
kind: module
doc: basics
slug: 08-code-generation
part: 3
tags: [code-generation, instruction-selection, register-allocation, liveness-analysis, linear-scan, graph-coloring, calling-convention, llvm]
versions: "Python 3.12+ (examples run on 3.14); llvmlite 0.50 (LLVM 22.1)"
status: draft
updated: 2026-12-10
---

# Code Generation: Basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [intermediate representation](../07-intermediate-representation/basics.en.md), [CPU and instructions](../../../computer-architecture/modules/03-cpu-and-instructions/overview.en.md) · **Time:** ~2 h

## What the back end does

After optimizations on the [IR](../07-intermediate-representation/basics.en.md), the program has to be expressed in processor instructions. The processor has its own instruction set, a limited number of registers and rules for calling functions; IR has none of these limits. The back end (code generator) solves several problems:

| Task | Question | Example |
|---|---|---|
| Instruction selection | which instructions express an IR operation | `t = x + 1` → `addi r1, r1, 1` |
| Register allocation | where each value lives: in a register or in memory | `x` → `r2`, `y` → stack |
| Instruction scheduling | in which order to issue instructions so the pipeline does not stall | issue memory loads early |
| Emission | assembly text or machine-code bytes, function prologue and epilogue | `push rbp` … `ret` |

In this module the input is three-address code from [module 07](../07-intermediate-representation/basics.en.md), and the output is instructions for a teaching register machine. The machine has a simulator, so the generated code can be run and its cost counted.

<details>
<summary>Setup: lowering a tree to IR (code from module 07)</summary>

```python
class Lowering:
    def __init__(self):
        self.code, self.temps, self.labels = [], 0, 0

    def temp(self):
        self.temps += 1
        return f"t{self.temps - 1}"

    def label(self, hint):
        self.labels += 1
        return f"{hint}{self.labels - 1}"

    def expression(self, node):
        if node[0] == "num":
            return node[1]
        if node[0] == "var":
            return node[1]
        left, right = self.expression(node[1]), self.expression(node[2])
        target = self.temp()
        self.code.append(("op", target, node[0], left, right))
        return target

    def statements(self, nodes):
        for node in nodes:
            self.statement(node)

    def statement(self, node):
        kind = node[0]
        if kind == "assign":
            value = self.expression(node[2])
            if self.code and self.code[-1][0] == "op" and self.code[-1][1] == value:
                self.code[-1] = ("op", node[1], *self.code[-1][2:])
                self.temps -= 1
            else:
                self.code.append(("copy", node[1], value))
        elif kind == "print":
            self.code.append(("print", self.expression(node[1])))
        elif kind == "if":
            condition = self.expression(node[1])
            then, otherwise, end = self.label("then"), self.label("else"), self.label("end")
            self.code += [("branch", condition, then, otherwise), ("label", then)]
            self.statements(node[2])
            self.code += [("jump", end), ("label", otherwise)]
            self.statements(node[3])
            self.code.append(("label", end))
        elif kind == "while":
            start, body, end = self.label("loop"), self.label("body"), self.label("end")
            self.code.append(("label", start))
            condition = self.expression(node[1])
            self.code += [("branch", condition, body, end), ("label", body)]
            self.statements(node[2])
            self.code += [("jump", start), ("label", end)]


def lower(program):
    lowering = Lowering()
    lowering.statements(program)
    return lowering.code
```

</details>

## The teaching target machine

The machine resembles a RISC processor (RISC-V, ARM): arithmetic works only on registers, and memory is reachable only through separate load and store instructions. Memory here is a set of named slots, which keeps listings readable.

| Instruction | Meaning |
|---|---|
| `li rd, k` | load a constant: `rd = k` |
| `mov rd, rs` | `rd = rs` |
| `ld rd, [x]` / `st rs, [x]` | load from slot `x` / store into it |
| `add`, `sub`, `mul`, `rem`, `slt`, `seq` `rd, ra, rb` | `rd = ra op rb`; `slt` is "less than", `seq` is "equal", the result is 1 or 0 |
| `addi`, `subi`, `muli`, `slti` `rd, ra, k` | the same with a constant inside the instruction (an immediate operand) |
| `out rs` | print the value |
| `j L` / `bnez rs, L` | jump / jump if `rs` is not zero |

```python
import operator

# Target machine: registers, a memory of named slots, three-address register instructions.
#   ("li", rd, imm)        rd = imm
#   ("mov", rd, rs)        rd = rs
#   ("ld", rd, name)       rd = memory[name]
#   ("st", rs, name)       memory[name] = rs
#   (alu, rd, ra, rb)      rd = ra <op> rb        alu: add sub mul rem slt seq
#   (alu + "i", rd, ra, k) rd = ra <op> k         addi subi muli slti
#   ("out", rs)            print rs
#   ("label", L) ("j", L) ("bnez", rs, L)
ALU = {"add": operator.add, "sub": operator.sub, "mul": operator.mul,
       "rem": operator.mod, "slt": lambda a, b: int(a < b), "seq": lambda a, b: int(a == b),
       "sll": lambda a, b: a << b}
MNEMONIC = {"+": "add", "-": "sub", "*": "mul", "%": "rem", "<": "slt", "==": "seq"}


def run(asm, memory=None):
    """Execute target code; return printed values and cost counters."""
    regs, mem = {}, dict(memory or {})
    labels = {ins[1]: i for i, ins in enumerate(asm) if ins[0] == "label"}
    out, pc = [], 0
    cost = {"instructions": 0, "memory": 0}
    while pc < len(asm):
        ins, pc = asm[pc], pc + 1
        op = ins[0]
        if op == "label":
            continue
        cost["instructions"] += 1
        if op == "li":
            regs[ins[1]] = ins[2]
        elif op == "mov":
            regs[ins[1]] = regs[ins[2]]
        elif op == "ld":
            regs[ins[1]] = mem[ins[2]]
            cost["memory"] += 1
        elif op == "st":
            mem[ins[2]] = regs[ins[1]]
            cost["memory"] += 1
        elif op in ALU:
            regs[ins[1]] = ALU[op](regs[ins[2]], regs[ins[3]])
        elif op[:-1] in ALU and op.endswith("i"):
            regs[ins[1]] = ALU[op[:-1]](regs[ins[2]], ins[3])
        elif op == "out":
            out.append(regs[ins[1]])
        elif op == "j":
            pc = labels[ins[1]]
        elif op == "bnez":
            if regs[ins[1]]:
                pc = labels[ins[2]]
        else:
            raise ValueError(f"unknown instruction {ins}")
    return out, cost


def show(asm):
    lines = []
    for ins in asm:
        if ins[0] == "label":
            lines.append(f"{ins[1]}:")
        elif ins[0] in ("ld", "st"):
            lines.append(f"    {ins[0]:5} {ins[1]}, [{ins[2]}]")
        else:
            lines.append(f"    {ins[0]:5} " + ", ".join(str(x) for x in ins[1:]))
    return "\n".join(lines)
```

The simulator counts executed instructions and memory accesses. On a real processor a load costs from a few cycles (L1 cache) to hundreds (main memory), see the [memory hierarchy](../../../computer-architecture/modules/05-memory-hierarchy/overview.en.md). So the number of memory accesses is the main code-quality metric in this module.

## The simplest instruction selection: everything in memory

The simplest generator keeps **every** variable in memory. For each IR instruction it loads the operands into scratch registers `r0` and `r1`, computes, and stores the result back. This approach is called **macro expansion**: each IR instruction is expanded into a template independently.

```python
def select_naive(ir):
    """Every variable lives in memory; r0 and r1 are scratch registers."""
    asm = []

    def load(operand, reg):
        asm.append(("li", reg, operand) if isinstance(operand, int) else ("ld", reg, operand))

    for ins in ir:
        kind = ins[0]
        if kind == "op":
            _, dst, op, a, b = ins
            load(a, "r0")
            load(b, "r1")
            asm += [(MNEMONIC[op], "r0", "r0", "r1"), ("st", "r0", dst)]
        elif kind == "copy":
            load(ins[2], "r0")
            asm.append(("st", "r0", ins[1]))
        elif kind == "print":
            load(ins[1], "r0")
            asm.append(("out", "r0"))
        elif kind == "branch":
            load(ins[1], "r0")
            asm += [("bnez", "r0", ins[2]), ("j", ins[3])]
        elif kind == "jump":
            asm.append(("j", ins[1]))
        else:
            asm.append(ins)                       # labels pass through
    return asm


ir = lower([("assign", "x", ("*", ("+", ("var", "a"), ("var", "b")), ("-", ("var", "a"), ("num", 1)))),
            ("print", ("var", "x"))])
asm = select_naive(ir)
print(show(asm))
print(run(asm, {"a": 5, "b": 3}))
```

```text
    ld    r0, [a]
    ld    r1, [b]
    add   r0, r0, r1
    st    r0, [t0]
    ld    r0, [a]
    li    r1, 1
    sub   r0, r0, r1
    st    r0, [t1]
    ld    r0, [t0]
    ld    r1, [t1]
    mul   r0, r0, r1
    st    r0, [x]
    ld    r0, [x]
    out   r0
([32], {'instructions': 14, 'memory': 9})
```

The code is correct: `(5 + 3) * (5 - 1) = 32`. But 9 of the 14 instructions touch memory: `t0` is stored only to be loaded again two instructions later, and `x` is stored and immediately read back. Every code generator starts with something like this and then removes these losses.

## Patterns for constants

Most processors have instructions with a constant inside (an immediate operand): `addi r0, r0, 1` instead of the pair `li r1, 1` and `add r0, r0, r1`. Instruction selection is a search for a pattern that covers an IR operation with **fewer instructions**. For commutative operations the constant can be moved to the right: `2 * x` is the same as `x * 2`.

```python
IMMEDIATE = {"+": "addi", "-": "subi", "*": "muli", "<": "slti"}
COMMUTATIVE = {"+", "*", "=="}


def select(ir):
    """Like select_naive, but a constant operand goes into the instruction itself."""
    asm = []

    def load(operand, reg):
        asm.append(("li", reg, operand) if isinstance(operand, int) else ("ld", reg, operand))

    for ins in ir:
        if ins[0] != "op":
            asm += select_naive([ins])
            continue
        _, dst, op, a, b = ins
        if isinstance(a, int) and not isinstance(b, int) and op in COMMUTATIVE:
            a, b = b, a                                    # 2 * x == x * 2
        load(a, "r0")
        if isinstance(b, int) and op in IMMEDIATE:
            asm.append((IMMEDIATE[op], "r0", "r0", b))     # one instruction instead of li + op
        else:
            load(b, "r1")
            asm.append((MNEMONIC[op], "r0", "r0", "r1"))
        asm.append(("st", "r0", dst))
    return asm


asm = select(ir)
print(show(asm))
print(run(asm, {"a": 5, "b": 3}))
```

```text
    ld    r0, [a]
    ld    r1, [b]
    add   r0, r0, r1
    st    r0, [t0]
    ld    r0, [a]
    subi  r0, r0, 1
    st    r0, [t1]
    ld    r0, [t0]
    ld    r1, [t1]
    mul   r0, r0, r1
    st    r0, [x]
    ld    r0, [x]
    out   r0
([32], {'instructions': 13, 'memory': 9})
```

`li` and `sub` merged into `subi`. Real generators keep hundreds of such patterns. On x86-64, addition is often selected as `lea`, multiplication by 8 as an address shift, and division by a constant as multiplication by a "magic" number. All of this is visible in [expert theory](expert.en.md).

## A loop

```python
loop = [("assign", "s", ("num", 0)), ("assign", "i", ("num", 0)),
        ("while", ("<", ("var", "i"), ("var", "n")),
         [("assign", "s", ("+", ("var", "s"), ("*", ("var", "i"), ("var", "i")))),
          ("assign", "i", ("+", ("var", "i"), ("num", 1)))]),
        ("print", ("var", "s"))]
ir = lower(loop)
for name, selector in (("naive", select_naive), ("immediates", select)):
    out, cost = run(selector(ir), {"n": 10})
    print(f"{name:10} output={out} {cost}")
print(show(select(ir)))
```

```text
naive      output=[285] {'instructions': 203, 'memory': 127}
immediates output=[285] {'instructions': 193, 'memory': 127}
    li    r0, 0
    st    r0, [s]
    li    r0, 0
    st    r0, [i]
loop0:
    ld    r0, [i]
    ld    r1, [n]
    slt   r0, r0, r1
    st    r0, [t0]
    ld    r0, [t0]
    bnez  r0, body1
    j     end2
body1:
    ld    r0, [i]
    ld    r1, [i]
    mul   r0, r0, r1
    st    r0, [t1]
    ld    r0, [s]
    ld    r1, [t1]
    add   r0, r0, r1
    st    r0, [s]
    ld    r0, [i]
    addi  r0, r0, 1
    st    r0, [i]
    j     loop0
end2:
    ld    r0, [s]
    out   r0
```

The sum of squares from 0 to 9 is 285. Constant patterns saved 10 instructions, but there are still 127 memory accesses: `i`, `s` and `n` are read from memory and written back on every iteration. The machine has enough registers to hold all of them. Deciding which variable goes into which register is register allocation from [advanced theory](advanced.en.md). It cuts 127 accesses down to one.

## Common beginner mistakes

- ❌ Assuming one IR operation maps to one instruction → ✅ one operation can become several instructions (`li` + `add`), and several operations can become one (`lea` adds and multiplies at once).
- ❌ Forgetting that scratch registers get overwritten → ✅ a value in `r0` lives only until the next IR instruction; everything long-lived is kept in memory.
- ❌ Judging code by its instruction count → ✅ a memory access costs more than arithmetic.
- ❌ Confusing an immediate operand with an address → ✅ `addi r0, r0, 1` adds the number 1, while `ld r0, [x]` reads slot `x`.

## Related materials

- [Module overview](overview.en.md), [advanced theory](advanced.en.md)
- [Intermediate representation](../07-intermediate-representation/basics.en.md), [bytecode and VMs: stack and register machines](../06-bytecode-and-vm/advanced.en.md)
- [Computer architecture: assembly and function calls](../../../computer-architecture/modules/04-assembly-and-calls/overview.en.md)

## Sources

- [LLVM: The LLVM Target-Independent Code Generator](https://llvm.org/docs/CodeGenerator.html)
- [Wikipedia: Instruction selection](https://en.wikipedia.org/wiki/Instruction_selection)
- [RISC-V: The RISC-V Instruction Set Manual](https://github.com/riscv/riscv-isa-manual)
