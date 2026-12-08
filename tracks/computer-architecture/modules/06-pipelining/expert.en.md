---
title: "Pipelining and branch prediction: expert"
lang: en
track: computer-architecture
kind: module
doc: expert
slug: 06-pipelining
part: 2
tags: [computer-science, computer-architecture, pipeline, branch-prediction, out-of-order, speculation]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Pipelining and branch prediction: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Register renaming** removes the false WAR and WAW dependencies: the processor has far more physical registers than the program sees.

**Out-of-order execution:** instructions start when their operands are ready and retire strictly in program order through the reorder buffer.

```python
def schedule(program, width=2):
    done, cycle, pending, order = set(), 0, list(program), []
    while pending:
        ready = [i for i in pending if all(s in done for s in i[2])][:width]
        for instr in ready:
            pending.remove(instr)
        order.append([i[0] for i in ready])
        done.update(i[1] for i in ready)
        cycle += 1
    return order

program = [("a", "r1", []), ("b", "r2", ["r1"]), ("c", "r3", []), ("d", "r4", ["r3"])]
print(schedule(program))
```

```text
[['a', 'c'], ['b', 'd']]
```

**Speculation.** Instructions after a predicted branch execute early; on a miss their results are discarded, but traces remain in the cache — hence Spectre-class attacks.

## Reference

| Hazard | Example | Remedy |
|---|---|---|
| structural | two requests for one unit | duplicate units, stall |
| RAW | read after write | forwarding, stall |
| WAR, WAW | register reuse | renaming |
| control | a branch | prediction, speculation |

| Technique | Idea |
|---|---|
| superscalar | several instructions per cycle |
| deep pipeline | higher clock, costlier misses |
| out-of-order | do not wait for a slow instruction |
| SMT (Hyper-Threading) | two threads share core units |

## Gotchas

### A dependency chain

```python
def cycles(n, chains, latency=4):
    return (n // chains) * latency           # one result per latency in each independent chain

print(cycles(1000, 1), cycles(1000, 4))
```

```text
4000 1000
```

Summing into one accumulator waits for the previous add; several accumulators use parallel units.

### Float addition is not associative

```python
xs = [1e16, 1.0, -1e16, 1.0]
sequential = ((xs[0] + xs[1]) + xs[2]) + xs[3]
two_chains = (xs[0] + xs[2]) + (xs[1] + xs[3])
print(sequential, two_chains)
```

```text
1.0 2.0
```

So the compiler will not split such a chain without explicit permission.

### Two threads on one core are not two cores

SMT helps when threads wait for different things; competing for the same units it helps little.

### An interpreter branches too

In a bytecode interpreter the jump to an opcode handler is hard to predict — one cause of overhead and of tricks such as computed goto.

## Trade-offs and alternatives

- **Pipeline depth:** higher clock versus a bigger miss penalty.
- **Core complexity:** out-of-order logic costs area and power.
- **Speculation:** speed versus side-channel leakage risk.

## Interview questions

**1. What does a pipeline give?**

<details><summary>Answer</summary>

Throughput: up to one instruction per cycle per pipeline.

</details>

**2. How many cycles for n instructions and k stages?**

<details><summary>Answer</summary>

`k + n − 1` without stalls.

</details>

**3. What is forwarding?**

<details><summary>Answer</summary>

Passing a result from a stage directly to the next instruction.

</details>

**4. Why does a load still stall?**

<details><summary>Answer</summary>

The value appears only after the memory access.

</details>

**5. How does a two-bit predictor work?**

<details><summary>Answer</summary>

A saturating counter: from a strong state two misses are needed to flip the prediction.

</details>

**6. What is register renaming?**

<details><summary>Answer</summary>

Mapping logical registers to physical ones.

</details>

**7. Why retire in order?**

<details><summary>Answer</summary>

So exceptions and state match the sequential program.

</details>

**8. Why is a sorted array faster to process?**

<details><summary>Answer</summary>

The branch becomes predictable.

</details>

**9. What is IPC?**

<details><summary>Answer</summary>

Instructions per cycle.

</details>

**10. What remains after squashed speculation?**

<details><summary>Answer</summary>

Microarchitectural traces such as lines loaded into cache.

</details>

## Cheat sheet

| Symptom | Likely cause |
|---|---|
| low IPC, many cache misses | waiting for memory |
| many `branch-misses` | unpredictable conditions |
| low IPC without misses | long dependency chain |

## Related materials

- [Float representation](../01-data-representation/overview.en.md)
- [Side channels](../../../cryptography/modules/11-attacks-and-pitfalls/overview.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [perf wiki: Tutorial](https://perfwiki.github.io/main/tutorial/)
- [Linux kernel: Spectre side channels](https://docs.kernel.org/admin-guide/hw-vuln/spectre.html)
