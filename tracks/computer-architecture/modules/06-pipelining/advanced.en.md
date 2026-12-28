---
title: "Pipelining and branch prediction: advanced"
lang: en
track: computer-architecture
kind: module
doc: advanced
slug: 06-pipelining
part: 2
tags: [computer-science, computer-architecture, pipeline, branch-prediction, out-of-order, speculation]
versions: "Python 3.15"
status: draft
updated: 2026-12-28
---

# Pipelining and branch prediction: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Branch prediction

To avoid waiting the processor guesses the direction. A two-bit counter does not change its mind over a single exception.

```mermaid
stateDiagram-v2
    state "00: strongly not taken" as s0
    state "01: weakly not taken" as s1
    state "10: weakly taken" as s2
    state "11: strongly taken" as s3
    s0 --> s1: taken
    s1 --> s2: taken
    s2 --> s3: taken
    s3 --> s2: not taken
    s2 --> s1: not taken
    s1 --> s0: not taken
```

A 10-iteration loop run 100 times:

| Predictor | Mispredictions per run of the loop | Accuracy |
|---|---|---|
| 1-bit | 2: at the exit and on the first iteration of the next run | 80% |
| 2-bit | 1: only at the exit | about 90% |

## Predictable and random data

The same code on sorted data hardly ever mispredicts.

The branch `x >= 128` over 20,000 random values from 0 to 255, a 2-bit counter:

| Data | What the outcomes look like | Accuracy |
|---|---|---|
| in random order | no pattern | below 60% |
| sorted | a long run of "no", then a long run of "yes" | above 99% |

## The cost of a miss

The penalty is on the order of 10–20 cycles on modern processors.

CPI = base CPI + share of branches × misprediction rate × penalty. With a base CPI of 1, 20% branches and a 15-cycle penalty:

| Misprediction rate | Calculation | CPI |
|---|---|---|
| 2% | 1 + 0.2 × 0.02 × 15 | 1.06 |
| 10% | 1 + 0.2 × 0.10 × 15 | 1.30 |
| 50% | 1 + 0.2 × 0.50 × 15 | 2.50 |

## Branchless code

A condition can be replaced with arithmetic or a conditional move; it pays off only when prediction is poor.

```python
data = [200, 10, 130, 90]

branchy = 0
for x in data:
    if x >= 128:
        branchy += x

branchless = sum(x * (x >= 128) for x in data)       # data dependency instead of a jump
print(branchy, branchless)
```

```text
330 330
```

## Best practices

- Check `branch-misses` before rewriting code to be branchless.
- Break long dependency chains in hot loops.
- Trust the compiler but inspect the result.

## Common mistakes

- ❌ Removing every `if` → ✅ a predictable branch is almost free.
- ❌ Benchmarking on sorted test data but running on random → ✅ realistic inputs.

## Comparison with other tracks

GPUs skip complex prediction and instead run many threads at once.

## Related materials

- Next: [expert theory](expert.en.md)
- [Sorting](../../../algorithms/modules/05-sorting/overview.en.md)

## Sources

- [perf wiki: Tutorial](https://perfwiki.github.io/main/tutorial/)
