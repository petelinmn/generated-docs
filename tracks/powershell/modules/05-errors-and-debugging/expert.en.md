---
title: "Errors and debugging: expert"
lang: en
track: powershell
kind: module
doc: expert
slug: 05-errors-and-debugging
part: 2
tags: [powershell, error-handling, try-catch, exit-code, debugging]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Errors and debugging: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Kinds of terminating

`throw` stops the whole script; `$PSCmdlet.ThrowTerminatingError()` the command. They propagate differently, so modules set `-ErrorAction Stop` explicitly.

## ErrorRecord

`Exception`, `CategoryInfo`, `FullyQualifiedErrorId`, `TargetObject`, `ScriptStackTrace`.

## Gotchas

- `$?` reflects only the last command.
- A module function does not inherit the caller script's `$ErrorActionPreference`.
- `return` in `finally` is forbidden.
- Output already emitted before an error stays.

## Trade-offs

Stop at the first against process everything and report.

## Code review

Bad:

```powershell
try { Copy-Item data backup } catch {}
Remove-Item old-backup -Recurse
```

Comments: a copy error is not caught and certainly does not stop the deletion.

Better: `Copy-Item … -ErrorAction Stop`, a `catch` with `throw`, deletion only after verifying the copy. The fragment was not run.

## Code review checklist

- Are non-terminating errors caught?
- Are exit codes checked?
- No empty `catch`?
- What is dangerous after an error?

## Interview questions

**1. Two kinds of errors?**

<details><summary>Answer</summary>

terminating and non-terminating.

</details>

**2. How to catch non-terminating?**

<details><summary>Answer</summary>

`-ErrorAction Stop`.

</details>

**3. What is `$_` in catch?**

<details><summary>Answer</summary>

An ErrorRecord.

</details>

**4. `$?`?**

<details><summary>Answer</summary>

Success of the last command.

</details>

**5. `$LASTEXITCODE`?**

<details><summary>Answer</summary>

An external program's code.

</details>

**6. What does `finally` do?**

<details><summary>Answer</summary>

Always runs.

</details>

**7. `throw` without arguments?**

<details><summary>Answer</summary>

Rethrows.

</details>

**8. StrictMode?**

<details><summary>Answer</summary>

Catches access to missing things.

</details>

**9. `-ErrorVariable`?**

<details><summary>Answer</summary>

Collects errors.

</details>

**10. Why is `exit` in a function bad?**

<details><summary>Answer</summary>

It closes the session.

</details>

## Cheat sheet

- `Stop` + `try` for cmdlets, `$LASTEXITCODE` for programs.

## Related materials

- [Observability](../../../observability/overview.en.md)

## Sources

- [Set-StrictMode](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/set-strictmode)
- [about_Debuggers](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_debuggers)
