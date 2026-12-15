---
title: "CAP and PACELC: expert"
lang: en
track: distributed-systems
kind: module
doc: expert
slug: 07-cap-and-pacelc
part: 2
tags: [cap-theorem, pacelc, partition-tolerance, availability, linearizability, latency-consistency-tradeoff, network-partition]
versions: "Python 3.14"
status: draft
updated: 2026-12-15
---

# CAP and PACELC: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**A proof sketch.** Two nodes G1 and G2, the network between them is cut. A client writes `v1` to G1 (the system answers — otherwise A is violated); then another client reads from G2. G2 has not received `v1`: it answers with the old value (C is violated) or does not answer (A is violated). ⚠️ From literature (Gilbert, Lynch, 2002).

**Definitions matter.** *C* is linearizability, not ACID "consistency". *A*: every request to a **non-crashed** node gets a response within finite time, **without** guarantees about the value. *P*: the network may lose any number of messages between groups. The theorem is not about latency but about infinite waiting; so "CAP is not about speed" is exactly PACELC. ⚠️ From literature.

**Partial and asymmetric partitions.** In reality the network does not split into two clean halves: A sees B, B sees C, but A does not see C; or one-way connectivity. Such cases are harder than the CAP models and cause split brain and unexpected elections ([module 08](../08-consensus-and-raft/expert.en.md)). ⚠️ From literature.

**Harvest and yield.** Brewer's refinement: instead of "answer or not" a system may answer **partially** (less complete data, harvest) or reject some requests (yield). It is a way to degrade gradually. ⚠️ From literature.

**What was verified.** On the model: CP accepts 50/50 on the majority side and 0/50 on the minority side; AP — 50/50 on both; after the merge in AP a write acknowledged to a client is absent from the final state; the write latency equals the `W`-th fastest answer (1, 40, 120 ms).

**Criticism of "CP/AP".** Many systems are strictly neither: linearizable stores have windows of minority unavailability on a partition, while "AP" systems give linearizability on individual operations (⚠️ from literature: Kleppmann, "Please stop calling databases CP or AP").

> ⚠️ Verify: the CAP proof sketch, exact definitions, harvest/yield, the PACELC classification and the criticism of CP/AP are described from literature; the CP and AP models with a partition and the quorum latency calculation were verified by running.

## Reference

| Mode | Majority | Minority | After restoration |
|---|---|---|---|
| CP | accepts (50/50) | rejects (0/50) | consistent |
| AP | accepts (50/50) | accepts (50/50) | a merge; a loss is possible |

| W | Write latency (replicas 1, 40, 120 ms) |
|---|---|
| 1 | 1 ms |
| 2 | 40 ms |
| 3 | 120 ms |

| Component | CAP | PACELC |
|---|---|---|
| condition | a network partition | no partition |
| choice | C or A | L or C |

## Gotchas

### Gotcha 1. "Two of three"

P cannot be chosen: the C/A choice arises only on a partition.

### Gotcha 2. CP refuses only the minority

The majority accepted 50 of 50 (verified).

### Gotcha 3. AP may lose an acknowledged write

`x1` was acknowledged, the final is `y1` (verified).

### Gotcha 4. A is not about low latency

In the theorem — any answer in finite time; speed is PACELC.

### Gotcha 5. Consistency costs latency without a partition

W=1 — 1 ms, W=2 — 40 ms, W=3 — 120 ms (verified).

### Gotcha 6. A product is not just CP or AP

It depends on the operation and settings. ⚠️ From literature.

## Code review checklist

- [ ] For each operation the behavior on a partition is defined: refusal or divergence.
- [ ] For AP the merge and what is lost are described.
- [ ] The price of consistency is measured in latency for the real geography.
- [ ] Behavior under partial and one-way partitions is verified by a test.
- [ ] Product claims (strong, CP, AP) are checked against documentation and histories.
- [ ] It is defined what the minority sees: an error, stale data or a partial result.

## Interview questions

**1. State the CAP theorem.**

<details><summary>Answer</summary>

During a network partition one cannot provide both linearizability and availability of every request.

</details>

**2. (Trick) (Trick) Can one "choose" CA?**

<details><summary>Answer</summary>

Not in a distributed system: partitions are unavoidable, what remains is the C/A choice on a partition.

</details>

**3. What does a CP system do to the minority on a partition?**

<details><summary>Answer</summary>

Rejects writes (0 of 50 in the model).

</details>

**4. What does an AP system do?**

<details><summary>Answer</summary>

Accepts writes on both sides; merges after restoration, a loss is possible.

</details>

**5. (Trick) (Trick) Does A in CAP mean "a fast answer"?**

<details><summary>Answer</summary>

No: any answer in finite time; speed is a PACELC topic.

</details>

**6. What does PACELC add?**

<details><summary>Answer</summary>

The choice between latency and consistency when there is no partition.

</details>

**7. What are PA/EL and PC/EC?**

<details><summary>Answer</summary>

PA/EL: availability on a partition, latency without; PC/EC: consistency in both cases. ⚠️ From literature.

</details>

**8. How can an AP system avoid losing writes on a merge?**

<details><summary>Answer</summary>

Keep conflicting versions or use convergent types (CRDTs).

</details>

**9. (Trick) (Trick) Why can't you just call a store "AP"?**

<details><summary>Answer</summary>

The behavior depends on the operation and the request's consistency level; one product may behave differently. ⚠️ From literature.

</details>

**10. What are harvest and yield?**

<details><summary>Answer</summary>

Harvest — the completeness of data in an answer, yield — the share of fulfilled requests; a way to degrade gradually. ⚠️ From literature.

</details>

**11. What is an asymmetric partition?**

<details><summary>Answer</summary>

Nodes see each other differently (A sees B, B sees C, A does not see C); harder than a clean split. ⚠️ From literature.

</details>

**12. What does a consistent write `W=2` cost in the model?**

<details><summary>Answer</summary>

40 ms against 1 ms for `W=1`.

</details>

## Cheat sheet

```text
CAP: on a partition — C (linearizability) or A (an answer to everyone); P is unavoidable
CP: the minority is rejected; AP: both sides accept, a merge may lose a write
PACELC: Partition → A/C; Else → Latency/Consistency; the W-th fastest replica defines latency
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md)

## Sources

- Gilbert, Lynch. Brewer's Conjecture and the Feasibility of Consistent, Available, Partition-Tolerant Web Services, SIGACT News 2002
- Brewer. CAP Twelve Years Later: How the "Rules" Have Changed, IEEE Computer 2012
- Abadi. Consistency Tradeoffs in Modern Distributed Database System Design, IEEE Computer 2012
- Kleppmann. Please stop calling databases CP or AP (martin.kleppmann.com, 2015)
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 9 (O'Reilly)
- Python: sorted
