---
title: "Probabilistic structures and randomization: expert"
lang: en
track: algorithms
kind: module
doc: expert
slug: 15-probabilistic-structures
part: 3
tags: [computer-science, bloom-filter, hyperloglog, count-min-sketch, sampling]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Probabilistic structures and randomization: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Double hashing.** Instead of `k` independent functions use `h1 + i·h2` — in practice the error rate barely changes.

**MinHash.** The probability that the minimal hashes of two sets coincide equals their Jaccard similarity. Large sets are replaced with short signatures.

```python
from hashlib import blake2b

def signature(items, size=256):
    return [min(int.from_bytes(blake2b(x.encode(), digest_size=8, salt=i.to_bytes(16)).digest()) for x in items)
            for i in range(size)]

a = {f"w{i}" for i in range(0, 80)}
b = {f"w{i}" for i in range(40, 120)}
sa, sb = signature(a), signature(b)
estimate = sum(x == y for x, y in zip(sa, sb)) / len(sa)
print(round(len(a & b) / len(a | b), 3), abs(estimate - len(a & b) / len(a | b)) < 0.08)
```

```text
0.333 True
```

## Reference

| Structure | Question | Error | Merge | Delete |
|---|---|---|---|---|
| Bloom filter | is the item present | false "yes" | OR | no |
| counting Bloom | same | false "yes" | sum | yes |
| cuckoo filter | same | false "yes" | not simple | yes |
| Count-Min | how many times | overestimates | sum | by subtraction |
| HyperLogLog | how many distinct | relative ≈ `1.04/√m` | max | no |
| MinHash | set similarity | ≈ `1/√k` | min | no |
| reservoir | uniform sample | sampling error | weighted by volume | no |

## Gotchas

### `hash()` of strings changes between runs

```python
import os, subprocess, sys

def run(seed):
    env = dict(os.environ, PYTHONHASHSEED=str(seed))
    return subprocess.run([sys.executable, "-c", "print(hash('user-1'))"], capture_output=True, text=True, env=env).stdout

print(run(1) == run(1), run(1) == run(2))
```

```text
True False
```

A filter saved to disk using `hash()` becomes useless after restart.

### An overfilled filter

```python
from math import exp

def false_positive_rate(n, m=10_000, k=7):
    return (1 - exp(-k * n / m)) ** k

for n in (1000, 2000, 5000):
    print(n, round(false_positive_rate(n), 3))
```

```text
1000 0.008
2000 0.138
5000 0.807
```

### Naive deletion breaks other items

```python
bits = [0] * 8
positions = {"alice": [1, 4], "bob": [4, 6]}      # they share bit 4
for p in positions["alice"] + positions["bob"]:
    bits[p] = 1
for p in positions["alice"]:                       # naive delete
    bits[p] = 0
print(all(bits[p] for p in positions["bob"]))
```

```text
False
```

### Adversaries and hashes

If an attacker chooses inputs and the function is known, they can craft collisions. Use a keyed hash with a secret.

## Trade-offs and alternatives

- **Accuracy or memory:** halving the HyperLogLog error needs four times as many registers.
- **Bloom or hash set:** the filter does not store elements — they cannot be listed.
- **Approximation or exact batch counting:** for reports it is sometimes simpler to count exactly later.

## Interview questions

**1. Can a Bloom filter give false negatives?**

<details><summary>Answer</summary>

No, as long as nothing is deleted.

</details>

**2. Why does a database use a Bloom filter?**

<details><summary>Answer</summary>

To skip reading files that certainly lack the key.

</details>

**3. Why does Count-Min take the minimum?**

<details><summary>Answer</summary>

Every cell is at least the true value.

</details>

**4. How much memory does HyperLogLog need?**

<details><summary>Answer</summary>

Kilobytes; in Redis at most 12 KB with 0.81% standard error.

</details>

**5. How do you combine distinct counts of two days?**

<details><summary>Answer</summary>

Take the register-wise maximum, not the sum of estimates.

</details>

**6. Why is reservoir sampling uniform?**

<details><summary>Answer</summary>

By induction: after `i` items each is in the sample with probability `k/i`.

</details>

**7. How do you find frequent items in a stream?**

<details><summary>Answer</summary>

Misra–Gries or Count-Min with a heap.

</details>

**8. What is Jaccard similarity?**

<details><summary>Answer</summary>

Intersection size divided by union size.

</details>

**9. Can a Bloom filter be resized?**

<details><summary>Answer</summary>

Not without the source data; a new filter is added (scalable Bloom).

</details>

**10. When is approximation unacceptable?**

<details><summary>Answer</summary>

Billing, authorization, legally significant records.

</details>

## Cheat sheet

| Question | Structure |
|---|---|
| have we seen it | Bloom |
| how many times | Count-Min |
| how many distinct | HyperLogLog |
| how similar | MinHash |
| give a sample | reservoir |

## Related materials

- [Probability](../../../theory-of-computation/overview.en.md)
- [Range queries](../14-range-queries/overview.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [Redis: HyperLogLog](https://redis.io/docs/latest/develop/data-types/probabilistic/hyperloglogs/)
- [Python: PYTHONHASHSEED](https://docs.python.org/3/using/cmdline.html#envvar-PYTHONHASHSEED)
