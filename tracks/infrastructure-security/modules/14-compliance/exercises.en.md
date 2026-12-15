---
title: "Exercises: compliance"
lang: en
track: infrastructure-security
kind: module
doc: exercises
slug: 14-compliance
part: 3
tags: [compliance, soc2, iso-27001, cis-benchmark, audit-evidence, controls, continuous-compliance, risk-register, policy]
status: draft
updated: 2026-12-15
---

# Exercises: compliance

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. Freshness

For the manual-check control `IR-1` the limit is 120 days. After how many days from 2 September will the evidence go stale?

<details><summary>Hint</summary>

Add 120 days.

</details>

<details><summary>Solution</summary>

Exactly 120 days later, on 31 December 2026, it is still fresh (the threshold is strictly more than 120); from 1 January 2027 — `stale`.

</details>

## 2. A new control

Add a control `BK-1` "backups are tested monthly" (manual) and map it to `soc2-like`.

<details><summary>Hint</summary>

Three places.

</details>

<details><summary>Solution</summary>

Add an entry to `CONTROLS`, to the `soc2-like` list and evidence to `EVIDENCE`.

</details>

## 3. Exception

What to do with an exception whose expiry has passed?

<details><summary>Hint</summary>

A violation.

</details>

<details><summary>Solution</summary>

Count the control as failed; either remove the cause or extend the exception with a new justification and the risk owner's decision.

</details>

## 4. Preparation

Make a list of five audit preparation items.

<details><summary>Hint</summary>

Scope, owners, evidence.

</details>

<details><summary>Solution</summary>

Scope and systems; control owners; fresh evidence; the exceptions register; incident reports and reviews.

</details>
