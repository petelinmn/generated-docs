---
title: "sqlcmd: expert"
lang: en
track: mssql
kind: library
doc: expert
slug: sqlcmd
part: 1
tags: [mssql,sqlcmd,cli,scripting]
versions: "sqlcmd (ODBC) 18.6, SQL Server 2022"
status: draft
updated: 2026-12-01
---

# sqlcmd: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Variants and gotchas

- The Go variant ignores `-I`: quoted identifiers are always on.
- Without `-I` in the ODBC variant, operations involving filtered indexes and computed columns may fail because of `QUOTED_IDENTIFIER OFF`.
- `GO` is a client command, not T-SQL.
- Without `-C` and a trusted certificate version 18 does not connect.
- Headers and separators do not make the output reliable CSV: values are not escaped.

## Trade-offs

| Tool | When |
|---|---|
| `sqlcmd` | scripts, containers, CI |
| [SSMS](../ssms/overview.en.md) | administration and plans |
| a migration tool | versioned changes |

## Interview questions

**1. What does `GO` do?**

<details><summary>Answer</summary>

Sends a batch; it is a client command.

</details>

**2. Why `-b`?**

<details><summary>Answer</summary>

Stop with a non-zero code on error.

</details>

**3. How do you pass a variable?**

<details><summary>Answer</summary>

`-v name=value` and `$(name)`.

</details>

**4. Is it safe for user input?**

<details><summary>Answer</summary>

No, it is text substitution.

</details>

**5. How do you keep the password out of the process list?**

<details><summary>Answer</summary>

The `SQLCMDPASSWORD` variable or a prompt.

</details>

**6. What is `-C`?**

<details><summary>Answer</summary>

Trusting the certificate without validation.

</details>

**7. What does `-I` give?**

<details><summary>Answer</summary>

`QUOTED_IDENTIFIER ON`.

</details>

**8. Trick: the exit code without `-b` after an error?**

<details><summary>Answer</summary>

It may be 0.

</details>

**9. How do you run a file?**

<details><summary>Answer</summary>

`-i`.

</details>

**10. Is the output usable as CSV?**

<details><summary>Answer</summary>

Only for simple values.

</details>

## Cheat sheet

- `-b` in automation.
- `-I` with the ODBC variant.
- Password through the environment.

## Sources

- [sqlcmd utility](https://learn.microsoft.com/sql/tools/sqlcmd/sqlcmd-utility)

## Related materials

- [Operations](../../modules/14-operations/overview.en.md)
