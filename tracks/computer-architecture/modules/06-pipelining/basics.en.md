---
title: "Pipelining and branch prediction: basics"
lang: en
track: computer-architecture
kind: module
doc: basics
slug: 06-pipelining
part: 2
tags: [computer-science, computer-architecture, pipeline, branch-prediction, out-of-order, speculation]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Pipelining and branch prediction: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [CPU and instructions](../03-cpu-and-instructions/basics.en.md) · **Time:** ~1 h

## Why it matters

Waiting for an instruction to finish leaves most circuitry idle. A pipeline keeps all of it busy.

## Five stages

The classic scheme: fetch (IF), decode (ID), execute (EX), memory access (MEM), write back (WB).

```python
STAGES = ["IF", "ID", "EX", "MEM", "WB"]

def diagram(names):
    for i, name in enumerate(names):
        print(f"{name:<4}", "    " * i + "".join(f"{s:<4}" for s in STAGES).rstrip())

diagram(["i1", "i2", "i3"])
print("cycles:", len(STAGES) + 3 - 1, "instead of", len(STAGES) * 3)
```

```text
i1   IF  ID  EX  MEM WB
i2       IF  ID  EX  MEM WB
i3           IF  ID  EX  MEM WB
cycles: 7 instead of 15
```

## Data hazards

If an instruction needs a result that is not ready, the pipeline waits. Forwarding passes it straight from the ALU without waiting for the register write.

```python
def stalls(program, forwarding):
    ready, cycle, total = {}, 0, 0                # register -> first cycle its value can be used
    for op, dest, *sources in program:
        start = max([cycle] + [ready.get(s, 0) for s in sources])
        total += start - cycle
        delay = (2 if op == "load" else 1) if forwarding else 3
        ready[dest] = start + delay
        cycle = start + 1
    return total

program = [("load", "r1"), ("add", "r2", "r1", "r1"), ("add", "r3", "r2", "r1")]
print(stalls(program, forwarding=False), stalls(program, forwarding=True))
```

```text
4 1
```

## Reordering instructions

The compiler can place independent work between a load and its use.

```python
def stalls(program):
    ready, cycle, total = {}, 0, 0
    for op, dest, *sources in program:
        start = max([cycle] + [ready.get(s, 0) for s in sources])
        total += start - cycle
        ready[dest] = start + (2 if op == "load" else 1)
        cycle = start + 1
    return total

naive = [("load", "r1"), ("add", "r3", "r1", "r1"), ("load", "r2"), ("add", "r4", "r2", "r2")]
scheduled = [naive[0], naive[2], naive[1], naive[3]]
print(stalls(naive), stalls(scheduled))
```

```text
2 0
```

## Beginner mistakes

- ❌ Thinking five stages speed up one instruction → ✅ more instructions finish per unit time.
- ❌ Assuming all instructions take equally long → ✅ division and memory loads are slower.
- ❌ Hand-reordering high-level code → ✅ the compiler and CPU do that.

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Performance measurement](../../overview.en.md)

## Sources

- [RISC-V: Ratified specifications](https://riscv.org/specifications/ratified/)
