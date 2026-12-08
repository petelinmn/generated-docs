---
title: "Performance measurement and hardware vulnerabilities: expert"
lang: en
track: computer-architecture
kind: module
doc: expert
slug: 10-performance-and-security
part: 3
tags: [computer-science, computer-architecture, profiling, benchmarking, spectre, side-channel]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Performance measurement and hardware vulnerabilities: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Flush+Reload.** An attacker evicts shared lines, lets the victim run and times which line reads fast — that one was touched.

**Spectre v1.** The predictor is trained to treat a bounds check as true; then a foreign byte is read speculatively and encoded into the cache. Below is a simplified Python model, not a real attack.

```python
import random

SECRET = b"K3Y"
public = bytes(16)
memory = public + SECRET
cache = set()

def victim(index, speculate):
    if index < len(public):                    # the bounds check
        return
    if speculate:                              # the CPU guessed "in bounds" and ran ahead
        cache.add(memory[index])               # touches a line chosen by the secret byte

def attacker(index):
    cache.clear()                              # flush
    victim(index, speculate=True)
    return next(v for v in range(256) if v in cache)      # reload: which line is fast?

print(bytes(attacker(len(public) + i) for i in range(len(SECRET))))
```

```text
b'K3Y'
```

**Meltdown** exploited the fact that on vulnerable processors the permission check took effect after the speculative read, allowing kernel memory to be read. The defence is separating kernel and user page tables (KPTI).

## Reference

| Vulnerability | CVE | Essence | Main mitigations |
|---|---|---|---|
| Spectre v1 | CVE-2017-5753 | bounds check bypass | barriers, index masking |
| Spectre v2 | CVE-2017-5715 | indirect branch target injection | retpoline, IBRS, IBPB |
| Meltdown | CVE-2017-5754 | reading kernel memory | KPTI |
| Rowhammer | — | bit flips in adjacent DRAM rows | ECC, row refresh |

| Tool | Shows |
|---|---|
| `cProfile` | Python functions |
| `tracemalloc` | memory allocations |
| `perf stat` | hardware counters |
| `perf record` | stack samples |
| flame graph | time by call stacks |

## Gotchas

### The compiler removed the work

```python
import dis, io

buffer = io.StringIO()
dis.dis("2 * 3 * 7", file=buffer)
print("42" in buffer.getvalue(), "BINARY_OP" in buffer.getvalue())
```

```text
True False
```

The constant expression was computed ahead: the benchmark measures something else.

### Coordinated omission

```python
def measured(stall_at, stall_ms, interval=10, n=100):
    closed_loop = [stall_ms if i == stall_at else 1 for i in range(n)]     # waits, then sends the next
    open_loop = closed_loop[:]
    for k in range(1, stall_ms // interval):
        if stall_at + k < n:
            open_loop[stall_at + k] = stall_ms - k * interval              # requests that should have been sent
    return sum(x > 100 for x in closed_loop), sum(x > 100 for x in open_loop)

print(measured(50, 400))
```

```text
(1, 30)
```

A load generator that waits for a response before sending the next one sends nothing during a stall and flatters latency.

### Defence by masking

```python
def safe_index(index, size):
    mask = -(index < size)            # all ones or zero, with no branch to mispredict
    return index & mask

print(safe_index(3, 16), safe_index(19, 16))
```

```text
3 0
```

The idea: an out-of-range index is zeroed without a branch. Real code relies on compiler and kernel primitives.

### Mitigations cost performance

Disabling them for speed is acceptable only where all executed code is trusted; not on shared hosts.

## Trade-offs and alternatives

- **Instrumentation or sampling:** the first counts calls exactly and distorts time, the second is cheap and statistical.
- **Microbenchmark or load test:** the first isolates an effect, the second shows the system.
- **Security or speed:** isolation against speculation is not free.

## Interview questions

**1. Where does optimization start?**

<details><summary>Answer</summary>

With a measurement and a goal.

</details>

**2. Why does p99 matter more than the mean?**

<details><summary>Answer</summary>

It describes the slowest requests, which are numerous at high traffic.

</details>

**3. What is IPC and what does a low value suggest?**

<details><summary>Answer</summary>

Instructions per cycle; low suggests memory stalls or dependencies.

</details>

**4. What is a flame graph?**

<details><summary>Answer</summary>

A visualization of aggregated stacks where width is share of time.

</details>

**5. What is a side channel?**

<details><summary>Answer</summary>

Leakage through timing, cache or power rather than the interface.

</details>

**6. How do Spectre and Meltdown differ?**

<details><summary>Answer</summary>

Spectre makes the victim speculatively access its own data; Meltdown reads protected memory from the attacker's code.

</details>

**7. How do you compare secrets?**

<details><summary>Answer</summary>

With constant-time functions such as `hmac.compare_digest`.

</details>

**8. Why did browsers coarsen timers?**

<details><summary>Answer</summary>

To make cache timing from scripts harder.

</details>

**9. What is warm-up?**

<details><summary>Answer</summary>

The period of filling caches and JIT compilation before steady state.

</details>

**10. How do you detect a performance regression?**

<details><summary>Answer</summary>

Repeatable benchmarks in CI with thresholds and distribution comparison.

</details>

## Cheat sheet

| Question | Tool |
|---|---|
| which is faster | `timeit` |
| where is time | profiler |
| why is it slow | `perf stat` |
| where is memory | `tracemalloc` |
| behaviour under load | load test |

## Related materials

- [Common cryptographic attacks](../../../cryptography/modules/11-attacks-and-pitfalls/overview.en.md)
- [OS security](../../../operating-systems/overview.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [Linux kernel: Spectre side channels](https://docs.kernel.org/admin-guide/hw-vuln/spectre.html)
- [Meltdown and Spectre](https://meltdownattack.com/)
- [Python: hmac.compare_digest](https://docs.python.org/3/library/hmac.html#hmac.compare_digest)
