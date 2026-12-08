---
title: "Exercises: CPU and instruction sets"
lang: en
track: computer-architecture
kind: module
doc: exercises
slug: 03-cpu-and-instructions
part: 1
tags: [computer-science, computer-architecture, cpu, instruction-set, risc-v, x86-64, arm64]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Exercises: CPU and instruction sets

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Accumulator machine

**Task:** execute a program with a counter loop.

**Expected result:**

```text
15
```

<details><summary>Hint</summary>

A jump changes `pc`.

</details>

<details><summary>Solution</summary>

```python
def run(program):
    acc, pc = 0, 0
    counter = 0
    while True:
        op, arg = program[pc]
        pc += 1
        if op == "set":
            counter = arg
        elif op == "add":
            acc += arg
        elif op == "loop":
            counter -= 1
            if counter:
                pc = arg
        elif op == "halt":
            return acc

print(run([("set", 5), ("add", 3), ("loop", 1), ("halt", 0)]))
```

```text
15
```

A loop is just a conditional backward jump.

</details>

## 2. 🟡 Mini assembler

**Task:** turn RISC-V `add` and `sub` into machine words.

**Expected result:**

```text
003100b3 403100b3
```

<details><summary>Hint</summary>

They differ only in `funct7`.

</details>

<details><summary>Solution</summary>

```python
def assemble(line):
    op, rest = line.split(maxsplit=1)
    rd, rs1, rs2 = (int(r.strip().lstrip("x")) for r in rest.split(","))
    funct7 = {"add": 0, "sub": 0x20}[op]
    return funct7 << 25 | rs2 << 20 | rs1 << 15 | rd << 7 | 0x33

print(f"{assemble('add x1, x2, x3'):08x}", f"{assemble('sub x1, x2, x3'):08x}")
```

```text
003100b3 403100b3
```

Fixed fields make an assembler almost trivial.

</details>

## 3. 🔴 Which is faster

**Task:** compare two machines with the performance equation.

**Expected result:**

```text
('B', 1.25)
```

<details><summary>Hint</summary>

Compare time, not frequency.

</details>

<details><summary>Solution</summary>

```python
def faster(a, b):
    time = lambda m: m["instructions"] * m["cpi"] / m["ghz"]
    return ("A" if time(a) < time(b) else "B", round(max(time(a), time(b)) / min(time(a), time(b)), 2))

print(faster({"instructions": 1.0, "cpi": 1.2, "ghz": 3.0}, {"instructions": 1.4, "cpi": 0.8, "ghz": 3.5}))
```

```text
('B', 1.25)
```

A higher instruction count is offset by lower CPI and higher frequency.

</details>
