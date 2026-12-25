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
updated: 2026-12-24
---

# Pipelining and branch prediction: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [CPU and instructions](../03-cpu-and-instructions/basics.en.md) · **Time:** ~1 h

## What this module is about

In [module 03](../03-cpu-and-instructions/basics.en.md) an instruction went through the whole “fetch, decode, execute” cycle, and [module 05](../05-memory-hierarchy/basics.en.md) showed that memory access can be long. This module explains how the processor avoids idling: it executes several instructions at the same time at different stages. By the end of the module the reader can:

- draw a pipeline diagram and count cycles;
- explain where delays come from: data hazards and branches;
- estimate the price of a branch misprediction and understand why code with unpredictable branches is slower.

## The model: an assembly line

A **pipeline** splits instruction execution into stages where each works on its own instruction at the same time as the others. The analogy is a laundry: while the first batch is drying, the second is already washing. The classic five-stage scheme: fetch (IF), decode (ID), execute (EX), memory access (MEM), write back (WB). One instruction still passes all five stages, but a new instruction completes every cycle. A **data hazard** is when an instruction needs the result of the previous one that is not ready yet: the pipeline waits (a stall) or the result is passed directly from the ALU (forwarding). A **conditional branch** creates uncertainty: until the condition is computed, it is unknown which instructions to fetch next; the processor guesses (**branch prediction**) and on a mistake discards the work it has started.

```mermaid
flowchart LR
  IF["IF<br/>fetch"] --> ID["ID<br/>decode"] --> EX["EX<br/>execute"] --> MEM["MEM<br/>memory"] --> WB["WB<br/>write back"]
```

## Preparation

Python 3.12 or newer is needed; the example runs with `python app.py` and needs no libraries. The penalty and the number of stages are parameters of the model; real processors differ.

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

## A scenario: the cost of a pipeline and of branch mispredictions

The model counts cycles of a five-stage pipeline: filling takes 4 cycles, then one instruction completes per cycle. A conditional branch forces the processor to guess where the program goes; a wrong guess costs 3 cycles of pipeline flush. Two predictors are compared: “the branch is never taken” and a 2-bit saturating counter. Two outcome streams are tested: a loop (99 times “taken”, then exit, repeated 10 times) and a data-dependent branch with no pattern (1000 outcomes of a fixed pseudo-random sequence).

`app.py`:

```python
STAGES = 5

def cycles(n, stall_cycles=0, flush_cycles=0):
    """Ideal pipeline: fill takes STAGES-1 cycles, then one instruction per cycle."""
    return STAGES - 1 + n + stall_cycles + flush_cycles

class TwoBit:
    """2-bit saturating counter: 0,1 predict not taken; 2,3 predict taken."""
    def __init__(self):
        self.state = 0
    def predict(self):
        return self.state >= 2
    def update(self, taken):
        self.state = min(3, self.state + 1) if taken else max(0, self.state - 1)

def mispredicts(outcomes, predictor=None):
    wrong = 0
    for taken in outcomes:
        guess = predictor.predict() if predictor else False
        wrong += guess != taken
        if predictor:
            predictor.update(taken)
    return wrong

# Loop branch: taken 99 times, then falls out; the loop runs 10 times
loop = ([True] * 99 + [False]) * 10
# Data-dependent branch with no pattern (fixed pseudo-random sequence)
x, noisy = 12345, []
for _ in range(1000):
    x = (x * 1103515245 + 12345) % 2**31
    noisy.append(bool(x >> 16 & 1))

PENALTY = 3  # cycles lost per misprediction
for name, outcomes in (("loop", loop), ("noisy", noisy)):
    for label, p in (("always not taken", None), ("2-bit counter", TwoBit())):
        w = mispredicts(outcomes, p)
        n = len(outcomes) * 4          # 4 instructions per iteration
        c = cycles(n, flush_cycles=w * PENALTY)
        print(f"{name:5} {label:16} wrong={w:4} cycles={c} CPI={c / n:.3f}")

print("no pipeline, 1000 instructions:", 5 * 1000, "cycles; pipeline:", cycles(1000))
```

```text
loop  always not taken wrong= 990 cycles=6974 CPI=1.744
loop  2-bit counter    wrong=  12 cycles=4040 CPI=1.010
noisy always not taken wrong= 494 cycles=5486 CPI=1.371
noisy 2-bit counter    wrong= 503 cycles=5513 CPI=1.378
no pipeline, 1000 instructions: 5000 cycles; pipeline: 1004
```

### Walkthrough

- Without a pipeline 1000 instructions take 5000 cycles, with a pipeline 1004: 4 cycles of filling plus one cycle per instruction. A pipeline does not speed up a single instruction, it raises throughput: CPI (cycles per instruction) approaches 1.
- The loop with the “never” predictor: 990 mistakes out of 1000 branches, CPI 1.744. Each mistake discards the work already started in the pipeline stages.
- The same loop with the 2-bit counter: 12 mistakes (the first steps while the counter “warms up” and one per loop exit), CPI 1.010. A 2-bit counter does not change its decision after a single deviation, so a loop exit does not spoil the prediction for the next entry.
- A branch without a pattern: 494 and 503 mistakes, CPI around 1.37–1.38 for both. If the outcome does not depend on the past, no predictor is better than random guessing; such a branch is expensive whatever the hardware.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a loop over an array | predictable branch, full pipeline | branching on random data in a hot loop |
| filtering with a condition | arithmetic instead of branching, pre-sorting | an `if` with an unpredictable outcome on every element |
| a chain of dependent computations | interleave independent chains | one long chain where each instruction waits for the previous |
| optimisation | leave instruction reordering to the compiler | manual reordering at the high level |

Comparison with analogues: The pipeline idea appears outside the processor too: a build pipeline in [CI/CD](../../../cicd/overview.en.md), stream processing through queues in [Kafka](../../../kafka/overview.en.md), chains of handlers in [RxJS](../../../rxjs/overview.en.md). The common law is the same: throughput grows, the latency of one item does not, and the slowest stage sets the speed of the whole line. Alternatives to the pipeline in processors are executing several instructions per cycle (superscalar execution) and several cores: they are covered in the [multicore module](../08-multicore-and-memory-models/basics.en.md). The compiler reorders instructions for the pipeline in the [compilers track](../../../compilers/overview.en.md).

## Try it yourself

1. Set `PENALTY = 15`. How does the CPI of the loop with the “never” predictor change?
2. Replace the loop with `[True] * 9 + [False]` repeated 100 times. How many mistakes will the 2-bit counter make?
3. Raise the number of stages `STAGES` to 20 with the same instructions. What happens to the fill time and why does a deep pipeline like predictable branches?

<details>
<summary>Answers</summary>

1. The penalty grows in proportion to the mistakes: 990 × 15 = 14850 flush cycles instead of 2970, and the CPI becomes about 4.7 instead of 1.744. The longer the pipeline, the more expensive each mistake.
2. The loop exit happens on every tenth branch: for the 2-bit counter each exit is a mistake, and after the exit the counter drops by one and enters “taken” without a mistake. A run gives 102 mistakes: one for each of the 100 exits and two while the counter warms up.
3. The fill grows to 19 cycles, but on long instruction streams this is almost invisible. The flush penalty, however, grows with depth: more stages mean more discarded work at every mistake, so deep pipelines need accurate predictors.

</details>

## Summary

- A pipeline splits an instruction into stages and executes different instructions at the same time: throughput grows, not the speed of a single instruction.
- The ideal CPI is 1; the real one is higher because of stalls and mispredictions.
- Data hazards are reduced by forwarding results and by the compiler reordering instructions.
- A conditional branch is a guess: a mistake flushes the pipeline and costs several cycles.
- Predictable branches are almost free, unpredictable ones are expensive on any hardware.

**Next:** how the processor and the program work with addresses that differ from physical ones is in [module 07](../07-virtual-memory/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Performance measurement](../../overview.en.md)

## Sources

- [RISC-V: Ratified specifications](https://riscv.org/specifications/ratified/)
