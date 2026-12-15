---
title: "Exercises: zero Trust and authorization at scale"
lang: en
track: identity
kind: module
doc: exercises
slug: 14-zero-trust-and-authz-at-scale
part: 3
tags: [zero-trust, policy-engine, opa, cedar, zanzibar, rebac, pdp-pep, continuous-verification, authorization-at-scale]
status: draft
updated: 2026-12-15
---

# Exercises: zero Trust and authorization at scale

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. Running a policy

What decision does a write request by `ada` to a document owned by `bob` give at `risk=10`?

<details><summary>Hint</summary>

Is there a matching `permit`?

</details>

<details><summary>Solution</summary>

`DENY (no matching permit)`: `owner-write` does not fire.

</details>

## 2. A new rule

Add a rule: writing is forbidden outside working hours (context `hour`).

<details><summary>Hint</summary>

A `forbid` with a condition.

</details>

<details><summary>Solution</summary>

`Policy("forbid", lambda p,a,r,c: a == "write" and not (9 <= c["hour"] < 18), "after-hours-write")` — a deny beats any permit.

</details>

## 3. Cache freshness

Suggest two ways to limit staleness of the decision cache.

<details><summary>Hint</summary>

Lifetime and events.

</details>

<details><summary>Solution</summary>

A short lifetime of entries and invalidation on a rights-change event; for critical decisions — a fresh check.

</details>

## 4. PDP failure

The payment service cannot reach the PDP. What to choose and why?

<details><summary>Hint</summary>

The price of a mistake.

</details>

<details><summary>Solution</summary>

Close access (fail closed): the price of a wrong allow is higher than unavailability; provide notification and fast recovery.

</details>
