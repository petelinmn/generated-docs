---
title: "Exercises: high availability"
lang: en
track: mssql
kind: module
doc: exercises
slug: 11-high-availability
part: 3
tags: [mssql,high-availability,always-on,replication,log-shipping,failover]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Exercises: high availability

🌐 [Русский](exercises.ru.md) · **English**

> These are design exercises: write your answer, then compare.

## 1. 🟢 Choosing a technology

**Task:** an internal reporting service; 15 minutes of loss and 2 hours of downtime are acceptable.

<details><summary>Hint</summary>

The simplest thing that meets the requirements.

</details>

<details><summary>Solution</summary>

Log backups every 15 minutes, or log shipping with manual failover, are enough; verify that restoring fits within 2 hours.

</details>

## 2. 🟡 Zero loss

**Task:** payments, RPO = 0 on node failure.

<details><summary>Hint</summary>

Commit mode and failover type.

</details>

<details><summary>Solution</summary>

A synchronous AG with automatic failover and a cluster manager; retries in the application; idempotent operations; a separate plan for losing the site.

</details>

## 3. 🔴 A drill plan

<details><summary>Solution</summary>

Measure the queues beforehand, perform a planned failover, check the application connection, logins and jobs on the new primary, measure RTO, fail back and record deviations.

</details>
