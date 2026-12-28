---
title: "Exercises: cAP and PACELC"
lang: en
track: distributed-systems
kind: module
doc: exercises
slug: 07-cap-and-pacelc
part: 2
tags: [cap-theorem, pacelc, partition-tolerance, availability, linearizability, latency-consistency-tradeoff, network-partition]
status: draft
updated: 2026-12-28
---

# Exercises: cAP and PACELC

🌐 [Русский](exercises.ru.md) · **English**

Design and analysis tasks; answers are under spoilers.

## 1. Your own partition

In the model from the basics the network splits into `{A,B}`, `{C}`, `{D,E}`. Which side accepts a write in CP?

<details><summary>Hint</summary>

A majority is 3 of 5.

</details>

<details><summary>Solution</summary>

None: no side has 3 nodes — the whole system is unavailable for writes but consistent.

</details>

## 2. Versions instead of LWW

Redesign the merge in AP mode: keep both versions (siblings) instead of choosing a winner.

<details><summary>Hint</summary>

A list of values instead of one.

</details>

<details><summary>Solution</summary>

The result is `[x1, y1]`: nothing is lost but the client must resolve the conflict; the price is logic complexity.

</details>

## 3. Reading on a partition

A read operation is added to CP mode: what does a minority node return?

<details><summary>Hint</summary>

A read must be confirmed by a majority.

</details>

<details><summary>Solution</summary>

An error (no majority): otherwise it would return a stale value and violate C.

</details>

## 4. The price of a quorum by geography

For replicas 5/30/80/150/200 ms find write latencies for `W = 1…5` and choose `W` for the requirement "≤ 100 ms with a consistent majority".

<details><summary>Hint</summary>

A majority `W` is 3.

</details>

<details><summary>Solution</summary>

`W=3` gives 80 ms (the third fastest) — fits; `W=4` — 150 ms — does not.

</details>
