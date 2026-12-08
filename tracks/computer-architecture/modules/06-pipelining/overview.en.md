---
title: "Pipelining and branch prediction"
lang: en
track: computer-architecture
kind: module
doc: overview
slug: 06-pipelining
part: 2
levels: [1, 2, 3, 4]
tags: [computer-science, computer-architecture, pipeline, branch-prediction, out-of-order, speculation]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Pipelining and branch prediction

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A pipeline overlaps instructions: while one executes, the next is already being decoded. Data dependencies and branches get in the way. The processor fights them with forwarding, branch prediction, speculative and out-of-order execution — so code speed depends on how predictable it is.

## Key ideas

- A pipeline raises throughput; it does not shorten one instruction.
- Hazards: structural, data, control.
- Forwarding removes most data stalls.
- A mispredicted branch flushes the pipeline.
- Out-of-order execution finds independent instructions.
- A long dependency chain limits speed.

## Minimal example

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

## When to use and when not

- ✅ Explaining why sorting the data sped up a loop.
- ✅ Reading `branch-misses` and IPC counters.
- ❌ In interpreted code the effect is often hidden by overhead.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | stages, diagrams, data hazards |
| [2. Advanced](advanced.en.md) | branch prediction and its cost |
| [3. Expert](expert.en.md) | out-of-order, speculation, gotchas |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn computer-architecture 06-pipelining level 5` |
| 6. Tests | not generated yet — `/learn computer-architecture 06-pipelining level 6` |

## Related materials

- Prerequisites: [03 · CPU](../03-cpu-and-instructions/overview.en.md)
- Next: [07 · Virtual memory and I/O](../07-virtual-memory/overview.en.md)
- Nearby: [05 · Caches](../05-memory-hierarchy/overview.en.md)
