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
updated: 2026-12-28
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

## Why it matters

Waiting for an instruction to finish leaves most circuitry idle. A pipeline keeps all of it busy.

## Five stages

The classic scheme: fetch (IF), decode (ID), execute (EX), memory access (MEM), write back (WB).

One pipeline step is a cycle. Three instructions pass through the five stages, shifted by one cycle each:

| Instruction | 1 | 2 | 3 | 4 | 5 | 6 | 7 |
|---|---|---|---|---|---|---|---|
| `i1` | IF | ID | EX | MEM | WB | | |
| `i2` | | IF | ID | EX | MEM | WB | |
| `i3` | | | IF | ID | EX | MEM | WB |

7 cycles in total instead of 15 when executed one at a time.

## Data hazards

If an instruction needs a result that is not ready, the pipeline waits. Forwarding passes it straight from the ALU without waiting for the register write.

The program: `load r1`, then `add r2 = r1 + r1`, then `add r3 = r2 + r1`. Stalls in cycles:

| Dependency | Without forwarding | With forwarding |
|---|---|---|
| `load r1` → `add r2` | 2 | 1 |
| `add r2` → `add r3` | 2 | 0 |
| total | 4 | 1 |

## Reordering instructions

The compiler can place independent work between a load and its use.

| Position | Original order | After reordering |
|---|---|---|
| 1 | `load r1` | `load r1` |
| 2 | `add r3 = r1 + r1` | `load r2` |
| 3 | `load r2` | `add r3 = r1 + r1` |
| 4 | `add r4 = r2 + r2` | `add r4 = r2 + r2` |
| stall cycles (with forwarding) | 2 | 0 |

## Beginner mistakes

- ❌ Thinking five stages speed up one instruction → ✅ more instructions finish per unit time.
- ❌ Assuming all instructions take equally long → ✅ division and memory loads are slower.
- ❌ Hand-reordering high-level code → ✅ the compiler and CPU do that.

## A scenario: the cost of a pipeline and of branch mispredictions

The cycles of a five-stage pipeline are counted: filling takes 4 cycles, then one instruction completes per cycle. A conditional branch forces the processor to guess where the program goes; a wrong guess costs 3 cycles of pipeline flush. Two predictors are compared: “the branch is never taken” and a 2-bit saturating counter. Two outcome streams are tested: a loop (99 times “taken”, then exit, repeated 10 times) and a data-dependent branch with no pattern (1000 outcomes of a fixed pseudo-random sequence).

Each iteration has 4 instructions, 4000 in total. In the table "noisy" is the branch with no pattern.

| Branch | Predictor | Mispredictions out of 1000 | Cycles | CPI |
|---|---|---|---|---|
| loop | always "not taken" | 990 | 6974 | 1.744 |
| loop | 2-bit counter | 12 | 4040 | 1.010 |
| noisy | always "not taken" | 494 | 5486 | 1.371 |
| noisy | 2-bit counter | 503 | 5513 | 1.378 |

CPI is cycles per instruction. For comparison: 1000 instructions take 5000 cycles without a pipeline and 1004 with a pipeline that never stalls.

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

1. Let the penalty be 15 cycles. How does the CPI of the loop with the “never” predictor change?
2. Let the loop branch be taken 9 times and not the tenth, with the loop run 100 times. How many mistakes will the 2-bit counter make?
3. Raise the number of stages to 20 with the same instructions. What happens to the fill time and why does a deep pipeline like predictable branches?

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
