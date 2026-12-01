---
title: "SSMS: expert"
lang: en
track: mssql
kind: library
doc: expert
slug: ssms
part: 1
tags: [mssql,ssms,administration,execution-plan]
versions: "SSMS 22"
status: draft
updated: 2026-12-01
---

# SSMS: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Gotchas

- SSMS session settings (for example `ARITHABORT`) differ from an application's, so they may have different cached plans: "fast in SSMS, slow in the application".
- An open transaction in a forgotten window holds locks.
- The table designer may re-create a table to make a change: check the generated script.
- Production changes are not made with a mouse.

## Trade-offs

| | SSMS | [sqlcmd](../sqlcmd/overview.en.md) | migrations |
|---|---|---|---|
| exploration | convenient | awkward | not for that |
| repeatability | through scripts | yes | yes |

## Interview questions

**1. What is SSMS for?**

<details><summary>Answer</summary>

Administering and developing SQL Server.

</details>

**2. How do you see the actual plan?**

<details><summary>Answer</summary>

Turn it on before executing.

</details>

**3. What does the Script button give?**

<details><summary>Answer</summary>

The T-SQL of the action.

</details>

**4. Trick: why fast in SSMS but not in the application?**

<details><summary>Answer</summary>

Different session settings, plans and parameter values.

</details>

**5. Why is the table designer risky?**

<details><summary>Answer</summary>

It may re-create the table.

</details>

**6. What is in a `.bacpac`?**

<details><summary>Answer</summary>

Schema and data.

</details>

**7. What is in a `.dacpac`?**

<details><summary>Answer</summary>

Schema.

</details>

**8. Where do you see active processes?**

<details><summary>Answer</summary>

Activity Monitor or DMVs.

</details>

**9. Does a `.bacpac` replace a backup?**

<details><summary>Answer</summary>

No: it is an export without a log chain.

</details>

**10. How do you change production?**

<details><summary>Answer</summary>

With tested, versioned scripts.

</details>

## Cheat sheet

- Script first.
- Close transactions.
- Changes through the repository.

## Sources

- [SSMS](https://learn.microsoft.com/ssms/sql-server-management-studio-ssms)
- [Slow in the application, fast in SSMS](https://learn.microsoft.com/troubleshoot/sql/database-engine/performance/troubleshoot-application-slow-ssms-fast)

## Related materials

- [Operations](../../modules/14-operations/overview.en.md)
