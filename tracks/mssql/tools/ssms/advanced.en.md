---
title: "SSMS: advanced"
lang: en
track: mssql
kind: library
doc: advanced
slug: ssms
part: 1
tags: [mssql,ssms,administration,execution-plan]
versions: "SSMS 22"
status: draft
updated: 2026-12-01
---

# SSMS: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Plans and performance

Turn on the actual plan and read operators right to left; arrow thickness reflects row volume. See [plans](../../modules/09-performance-plans/overview.en.md).

## Administration

- **Activity Monitor**: active processes and waits.
- **Generate Scripts**: script objects so changes live in the repository.
- Export a database to `.bacpac` or a schema to `.dacpac`.
- Backup and restore dialogs: almost every dialog has a **Script** button.

## Good habits

Before pressing "OK" press **Script** and read the T-SQL: you see exactly what will happen and can repeat it as a script.

## Sources

- [SSMS release notes](https://learn.microsoft.com/ssms/release-notes-22)

## Related materials

- [Backups](../../modules/12-backups-and-recovery/overview.en.md)
