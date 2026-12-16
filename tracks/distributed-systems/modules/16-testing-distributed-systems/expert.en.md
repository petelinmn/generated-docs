---
title: "Testing distributed systems: expert theory"
lang: en
track: distributed-systems
kind: module
doc: expert
slug: 16-testing-distributed-systems
part: 3
tags: [testing, linearizability, jepsen, deterministic-simulation, fault-injection, model-checking, tla-plus, idempotency]
versions: "Python 3.14"
status: draft
updated: 2026-12-16
---

# Testing distributed systems: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Cost of checking linearizability.** In general the problem is NP-complete; practical checkers prune the search, split the history by independent keys and limit its length. ⚠️ From literature.

**Unknown outcome.** An operation that timed out may or may not have executed: in the history it has no end, and a checker must allow both. Recording it as "failed" yields false violations.

**Deterministic simulation in industry.** FoundationDB runs a whole cluster in one thread with substituted network, disk and time. The condition: the code has no uncontrolled sources of nondeterminism — threads, real time, unseeded `random`. ⚠️ From the paper.

**Error handling.** An OSDI 2014 study showed that most catastrophic failures in the systems studied came from mishandling explicitly reported errors and were reproducible by simple tests. ⚠️ From the paper.

**Limits of the methods.** A model checks the design, not the code; simulation checks the code but only with a substituted environment; Jepsen checks the assembled system but without completeness.

> ⚠️ Verify: Jepsen, TLA+, FoundationDB and fault injection tools are described from documentation and papers; the linearizability check, simulation, shrinking, state search and the review example were verified by running.

## Reference

| Method | What it checks | Finds | Limitation |
|---|---|---|---|
| Unit tests with a fake network | node code | error handling logic | only imagined scenarios |
| Property-based | invariants | unexpected inputs | needs a good generator |
| Deterministic simulation | cluster code | rare interleavings, reproducibly | the architecture must allow it |
| Model checking (TLA+) | the design | all states of a small model | does not check the implementation |
| Jepsen | a live system | consistency violations | weaker reproducibility |

## Gotchas

### Gotcha 1. A timeout is not a failure

In the simulation a `lost_reply` leaves the counter already incremented while the client retries: 531 of 1000 runs ended with extra increments.

### Gotcha 2. Uncontrolled randomness kills reproducibility

One seed gave identical traces; a second source of randomness would destroy that.

### Gotcha 3. Green runs are not a proof

A thousand runs find a bug of probability `10⁻⁵` with a chance of 0.010.

### Gotcha 4. An invariant can be written wrongly

The check "counter equals the number of sent requests" is wrong if a request was never confirmed.

### Gotcha 5. A model is not the code

The atomic variant passed the search, but the implementation may not be atomic.

## Code review checklist

- [ ] Invariants are written down and checked after every step.
- [ ] Time, randomness and network are substitutable; the seed is printed on failure.
- [ ] Tests use no `sleep` for synchronization.
- [ ] A lost reply, a duplicate, reordering and a restart mid-operation are covered.
- [ ] A timeout is treated as an unknown outcome.
- [ ] A found seed is added to the regression set together with its schedule.
- [ ] Error handlers are executed in tests.

## Code review example

A payment handler called from a queue with at-least-once delivery. The race is reproduced without threads or `sleep`: generators alternate round-robin, so the result is the same on every run.

```python
def handler(db, key, amount):
    if key in db["processed"]:               # check ...
        return
    yield                                    # ... another worker may run here (an await, a network call)
    db["balance"] += amount                  # ... then act
    db["processed"].add(key)

def race(make):
    db = {"balance": 0, "processed": set()}
    workers = [make(db, "pay-1", 50), make(db, "pay-1", 50)]   # the same message delivered twice
    while workers:
        for w in list(workers):              # deterministic round-robin instead of threads and sleep()
            if next(w, "done") == "done":
                workers.remove(w)
    return db["balance"]

print("balance:", race(handler))
```

```text
balance: 100
```

Reviewer comments:

1. The `key in processed` check and the write are separated by a switching point: both workers pass the check.
2. Deduplication must be atomic with the effect: a unique constraint on the key in the same transaction.
3. A test is needed for a concurrent redelivery specifically, not for two sequential ones.
4. A test based on `sleep` and real threads would be flaky: the test must control the schedule.

The fixed version:

```python
def handler_fixed(db, key, amount):
    yield
    # one atomic step: in a real database, a unique constraint on the key inside the same transaction
    if key not in db["processed"]:
        db["processed"].add(key)
        db["balance"] += amount

print("balance:", race(handler_fixed))
```

```text
balance: 50
```

## Interview questions

**1. Safety and liveness?**

<details><summary>Answer</summary>

The former: nothing bad ever happens; the latter: something good eventually happens.

</details>

**2. What does Jepsen check?**

<details><summary>Answer</summary>

That a live system matches its promised consistency model under faults, from the history of operations.

</details>

**3. What is deterministic simulation?**

<details><summary>Answer</summary>

Running a system with substituted network, time and randomness, reproducible by a seed.

</details>

**4. Why shrinking?**

<details><summary>Answer</summary>

To get a minimal failing scenario.

</details>

**5. (Trick) A thousand green runs — no bug?**

<details><summary>Answer</summary>

No: a rare bug easily goes unnoticed.

</details>

**6. How is a timed-out operation recorded in a history?**

<details><summary>Answer</summary>

As unfinished: it may have taken effect at any moment after the start, or never.

</details>

**7. What does TLA+ give?**

<details><summary>Answer</summary>

Checking a design by state exploration before writing code.

</details>

**8. (Trick) Why is a test with `sleep(1)` bad?**

<details><summary>Answer</summary>

It is flaky and slow; the test must control the schedule.

</details>

**9. Which fault is trickier than killing a process?**

<details><summary>Answer</summary>

A long pause: the node keeps acting on stale data.

</details>

**10. (Trick) Does a verified model prove the implementation correct?**

<details><summary>Answer</summary>

No: the code may differ from the model.

</details>

## Cheat sheet

```text
invariants + controlled faults + one seed
history → linearizability; shrink; model checking
timeout = unknown
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- Herlihy, Wing. Linearizability: A Correctness Condition for Concurrent Objects, ACM TOPLAS 1990
- Jepsen: consistency models and analyses (jepsen.io/consistency)
- Zhou et al. FoundationDB: A Distributed Unbundled Transactional Key Value Store, SIGMOD 2021
- Newcombe et al. How Amazon Web Services Uses Formal Methods, CACM 2015
- Yuan et al. Simple Testing Can Prevent Most Critical Failures, OSDI 2014
