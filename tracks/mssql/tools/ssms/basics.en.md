---
title: "SSMS: basics"
lang: en
track: mssql
kind: library
doc: basics
slug: ssms
part: 1
tags: [mssql,ssms,administration,execution-plan]
versions: "SSMS 22"
status: draft
updated: 2026-12-01
---

# SSMS: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

SQL Server Management Studio is a graphical environment for SQL Server. The current major version is SSMS 22; it works with SQL Server 2014 and later.

> This material is based on documentation: actions in the graphical interface were not verified by running them.

## First connection

1. Install SSMS following the documentation.
2. Server name: `127.0.0.1,1433`; SQL Server authentication with the test bed's `sa` login.
3. For the learning container choose to trust the server certificate.

## The essentials

| What | Where |
|---|---|
| browsing objects | Object Explorer |
| queries | the query editor, `F5` executes |
| execution plan | the estimated and actual plan buttons |

## Sources

- [SSMS](https://learn.microsoft.com/ssms/sql-server-management-studio-ssms)
- [Install SSMS](https://learn.microsoft.com/ssms/install/install)

## Related materials

- [sqlcmd](../sqlcmd/overview.en.md)
