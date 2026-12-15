---
title: "Exercises: infrastructure security fundamentals"
lang: en
track: infrastructure-security
kind: module
doc: exercises
slug: 01-fundamentals
part: 1
tags: [infrastructure-security, attack-surface, defense-in-depth, least-privilege, shared-responsibility, threat-model, risk]
status: draft
updated: 2026-12-15
---

# Exercises: infrastructure security fundamentals

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. A risk register

Make a register of five threats to your system and sort by likelihood × impact.

<details><summary>Hint</summary>

A 1–5 scale.

</details>

<details><summary>Solution</summary>

See the code in the basics: sorting by `l * i`, the largest first.

</details>

## 2. The surface

Which of the entry points `ssh:22`, `postgres:5432`, `https:443`, `redis:6379` should be reachable from the internet for a public service?

<details><summary>Hint</summary>

What does the user need?

</details>

<details><summary>Solution</summary>

Only `https:443`; `ssh` — through a bastion or VPN, the DB and cache — only from the internal network.

</details>

## 3. A shared weakness

Explain why three 90% layers do not give 99.9% if they share an account.

<details><summary>Hint</summary>

Independence.

</details>

<details><summary>Solution</summary>

A stolen account bypasses all layers at once; the failure probability consists of a shared and an independent part (94.9% in the calculation).

</details>

## 4. The boundary of responsibility

Give one example each of the provider's and your responsibility in IaaS.

<details><summary>Hint</summary>

Hardware and configuration.

</details>

<details><summary>Solution</summary>

The provider: the data centre's physical security and the hypervisor; you: the VM's OS updates and network access rules.

</details>
