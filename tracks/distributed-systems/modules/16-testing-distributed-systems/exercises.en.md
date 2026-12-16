---
title: "Exercises: testing distributed systems"
lang: en
track: distributed-systems
kind: module
doc: exercises
slug: 16-testing-distributed-systems
part: 3
tags: [testing, linearizability, jepsen, deterministic-simulation, fault-injection, model-checking, tla-plus, idempotency]
status: draft
updated: 2026-12-16
---

# Exercises: testing distributed systems

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. Lost replies alone

Remove duplicates from the simulation. Does the invariant still break without deduplication?

<details><summary>Hint</summary>

Set the weight of `duplicate` to 0.

</details>

<details><summary>Solution</summary>

Yes: `lost_reply` applies the increment and the retry applies it again. Network duplicates and client retries are two paths to one bug.

</details>

## 2. Liveness

What happens to `simulate` if the network loses every reply? How would you check it?

<details><summary>Hint</summary>

Limit the number of attempts.

</details>

<details><summary>Solution</summary>

The `while True` loop never ends. Add an attempt limit and check that every request gets a reply within a finite number of steps, assuming the network eventually delivers.

</details>

## 3. Three processes

Extend `explore` to three processes.

<details><summary>Hint</summary>

A `pcs` tuple and a loop over `range(n)`.

</details>

<details><summary>Solution</summary>

Replace `range(2)` with `range(n)` and the violation condition with "two or more in `critical`". The number of states grows fast: this is state space explosion.

</details>
