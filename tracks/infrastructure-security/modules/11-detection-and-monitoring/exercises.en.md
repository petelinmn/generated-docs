---
title: "Exercises: detection and monitoring"
lang: en
track: infrastructure-security
kind: module
doc: exercises
slug: 11-detection-and-monitoring
part: 3
tags: [detection, siem, falco, edr, log-analysis, alerting, sigma-rules, brute-force, audit-log, mttd]
status: draft
updated: 2026-12-15
---

# Exercises: detection and monitoring

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. Time window

Refine the guessing rule: ≥5 failures within 10 seconds.

<details><summary>Hint</summary>

Time parsing with `datetime.fromisoformat`.

</details>

<details><summary>Solution</summary>

Keep failure times per source; use a sliding window; fire if the window has ≥5.

</details>

## 2. Rule

Write a Sigma-like rule: `sudo` runs `/usr/bin/systemctl stop auditd`.

<details><summary>Hint</summary>

`cmd~`.

</details>

<details><summary>Solution</summary>

`{'id':'R3','title':'Audit stopped','all':{'kind':'sudo','cmd~':r'systemctl stop auditd'}}`.

</details>

## 3. Narrowing

How to narrow `R2` to raise precision?

<details><summary>Hint</summary>

Sign-in method and time.

</details>

<details><summary>Solution</summary>

Only root sign-in by password or outside the maintenance window; exclude known addresses.

</details>

## 4. Alert

Write a runbook for the "success after guessing" alert.

<details><summary>Hint</summary>

Isolation, checking, keys.

</details>

<details><summary>Solution</summary>

Isolate the host; terminate the session; review the user's actions; change credentials; move to incident response.

</details>
