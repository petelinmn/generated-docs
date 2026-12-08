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
updated: 2026-12-08
---

# Pipelining and branch prediction: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Branch prediction

To avoid waiting the processor guesses the direction. A two-bit counter does not change its mind over a single exception.

```python
def accuracy(outcomes, bits):
    state, top, correct = 0, (1 << bits) - 1, 0
    for taken in outcomes:
        correct += (state > top // 2) == taken
        state = min(top, state + 1) if taken else max(0, state - 1)
    return round(correct / len(outcomes), 3)

loop = ([True] * 9 + [False]) * 100           # a 10-iteration loop run 100 times
print(accuracy(loop, 1), accuracy(loop, 2))
```

```text
0.8 0.898
```

## Predictable and random data

The same code on sorted data hardly ever mispredicts.

```python
import random

def accuracy(outcomes):
    state, correct = 0, 0
    for taken in outcomes:
        correct += (state >= 2) == taken
        state = min(3, state + 1) if taken else max(0, state - 1)
    return correct / len(outcomes)

rng = random.Random(1)
data = [rng.randrange(256) for _ in range(20_000)]
print(accuracy([x >= 128 for x in data]) < 0.6)
print(accuracy([x >= 128 for x in sorted(data)]) > 0.99)
```

```text
True
True
```

## The cost of a miss

The penalty is on the order of 10–20 cycles on modern processors.

```python
def cpi(base, branch_share, miss_rate, penalty):
    return base + branch_share * miss_rate * penalty

for miss in (0.02, 0.10, 0.50):
    print(miss, round(cpi(1.0, 0.2, miss, 15), 2))
```

```text
0.02 1.06
0.1 1.3
0.5 2.5
```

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
