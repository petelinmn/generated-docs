---
title: "Exercises: incident response"
lang: en
track: infrastructure-security
kind: module
doc: exercises
slug: 12-incident-response
part: 3
tags: [incident-response, forensics, containment, eradication, postmortem, evidence, chain-of-custody, runbook, mttr]
status: draft
updated: 2026-12-15
---

# Exercises: incident response

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. Timeline

Add the event "user notified" at 11:10 and compute the interval from the alert.

<details><summary>Hint</summary>

`datetime`.

</details>

<details><summary>Solution</summary>

11:10 − 10:41 = 29 minutes.

</details>

## 2. Severity

Which level is a data leak without spread on a business-critical system?

<details><summary>Hint</summary>

`severity(True, False, True)`.

</details>

<details><summary>Solution</summary>

Score 2+0+1 = 3 → `SEV2`.

</details>

## 3. Chain

Make a check that reports which record was changed, and what to do when the last one is lost.

<details><summary>Hint</summary>

`verify`.

</details>

<details><summary>Solution</summary>

`verify` already returns the record number; for a lost tail keep an external anchor — the last record's hash separately.

</details>

## 4. Scenario

Describe the first five actions for an access key leaked to a public repository.

<details><summary>Hint</summary>

Revoke, log, replace.

</details>

<details><summary>Solution</summary>

1) revoke the key; 2) take the usage log; 3) find the attacker's actions; 4) issue a new one and update consumers; 5) review and a secret scanner.

</details>
