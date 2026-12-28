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
updated: 2026-12-28
---

# Exercises: testing distributed systems

🌐 [Русский](exercises.ru.md) · **English**

Design and analysis tasks; answers are under spoilers.

## 1. Lost replies alone

Suppose the network in the increment scenario never duplicates messages, it only loses them. Does the invariant still break without deduplication?

<details><summary>Hint</summary>

Trace what the client does when a reply is lost.

</details>

<details><summary>Solution</summary>

Yes: with a lost reply the server has already applied the increment and the retry applies it again. Network duplicates and client retries are two paths to one bug.

</details>

## 2. Liveness

What happens to the client of the scenario if the network loses every reply? How would you check it?

<details><summary>Hint</summary>

Limit the number of attempts.

</details>

<details><summary>Solution</summary>

The retries never end. Add an attempt limit and check that every request gets a reply within a finite number of steps, assuming the network eventually delivers.

</details>

## 3. Three processes

Extend the state search of the lock to three processes. What changes in the checked condition and in the number of states?

<details><summary>Hint</summary>

The state holds the step of every process.

</details>

<details><summary>Solution</summary>

From every state a step of any of the three processes is tried, and the violation is "two or more in `critical`". The atomic variant has 4 states instead of 3, the split one grows much faster because the processes independently stop between the check and the set: this is state space explosion.

</details>
