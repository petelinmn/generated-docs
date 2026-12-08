---
title: "Quiz: operations and security"
lang: en
track: clickhouse
kind: module
doc: quiz
slug: 12-operations-and-security
part: 3
tags: [clickhouse, rbac, row-level-security, quotas, backup-restore, monitoring, upgrades]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Quiz: operations and security

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Whom should rights be granted to?

a) напрямую каждому пользователю / to every user directly
b) ролям / to roles
c) пользователю `default` / to the `default` user

<details><summary>Answer</summary>

**b.** Roles are reusable and auditable; per-person rights sprawl.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 A role has `SELECT(id, region)`. What does `SELECT *` do?

a) вернёт две колонки / returns two columns
b) вернёт ошибку доступа / fails with an access error
c) вернёт все колонки / returns all columns

<details><summary>Answer</summary>

**b.** `*` includes the hidden columns.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does a quota limit?

a) один запрос / a single query
b) суммарное потребление за интервал / total consumption over an interval
c) размер таблицы / the table size

<details><summary>Answer</summary>

**b.** A single query is limited by profile settings.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What protects against an accidental `DROP TABLE` on all replicas?

a) вторая реплика / a second replica
b) резервная копия / a backup
c) Keeper

<details><summary>Answer</summary>

**b.** Replicas follow the deletion and Keeper holds only metadata.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What is needed to restore an incremental backup?

a) только она / only itself
b) она и вся цепочка до полной / it and the whole chain down to the full one
c) только полная / only the full one

<details><summary>Answer</summary>

**b.** Without the base some files are missing.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 A BI tool using a `readonly = 1` user fails. Why?

a) ему нужно право `INSERT` / it needs `INSERT`
b) он меняет настройки сессии / it changes session settings
c) `readonly` запрещает `SELECT` / `readonly` forbids `SELECT`

<details><summary>Answer</summary>

**b.** Give it `readonly = 2`.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Find the problem: `BACKUP … TO File(…)` runs daily on the same server and has never been tested.

<details><summary>Answer</summary>

The backup dies with the server and nobody knows whether it restores. Use external storage, regular restore drills and backup status monitoring.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Which signs deserve an alert? (several)

a) `ReadonlyReplica > 0`
b) растущее число частей / a growing part count
c) мало свободного места / low free space
d) идёт слияние / a merge is running

<details><summary>Answer</summary>

**a, b, c.** Merges are normal work.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 How do you safely upgrade a cluster by two LTS versions?

<details><summary>Answer</summary>

Read the changelogs, test on a copy of data and queries, upgrade in stages (never keeping versions over a year apart in one cluster), one replica at a time, with a backup beforehand and `compatibility` if needed.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question: a loading service, customer dashboards (each sees its own data) and analysts connect to a cluster. Describe access and protection.

<details><summary>Key points of a good answer</summary>

- Roles `loader` (`INSERT` into the needed tables only), `dashboard`, `analyst`; TLS and address restrictions.
- For customers, row policies or filtering in a trusted backend; no direct server access for customers.
- Profiles with strict time and memory limits for dashboards and analysts; quotas.
- Hide sensitive columns with grants or views.
- Backups to external storage, query logging, alerts.

→ [Expert](expert.en.md)

</details>
