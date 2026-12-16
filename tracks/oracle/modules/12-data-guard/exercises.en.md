---
title: "Exercises: data Guard"
lang: en
track: oracle
kind: module
doc: exercises
slug: 12-data-guard
part: 3
tags: [oracle, data-guard, standby, switchover, failover, protection-mode, replication]
status: draft
updated: 2026-12-16
---

# Exercises: data Guard

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. The role

Find the role and protection mode of the database.

<details><summary>Hint</summary>

`v$database`.

</details>

<details><summary>Solution</summary>

```sql
SELECT database_role, open_mode, protection_mode, switchover_status FROM v$database;
```

</details>

## 2. Readiness

Check archiving and forced logging.

<details><summary>Hint</summary>

`v$database`, `v$parameter`.

</details>

<details><summary>Solution</summary>

```sql
SELECT log_mode, force_logging FROM v$database;
SELECT name, value FROM v$parameter
WHERE name IN ('db_unique_name', 'log_archive_config', 'log_archive_dest_2', 'standby_file_management')
ORDER BY name;
```

</details>

## 3. Choosing a mode

A payment system must not lose transactions but has to work when the standby is lost. Which mode?

<details><summary>Hint</summary>

Compare the last column of the modes table.

</details>

<details><summary>Solution</summary>

Maximum Availability: synchronous while the standby is available, asynchronous when it is not.

</details>
