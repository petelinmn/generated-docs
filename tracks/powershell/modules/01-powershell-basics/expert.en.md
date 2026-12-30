---
title: "PowerShell basics: expert"
lang: en
track: powershell
kind: module
doc: expert
slug: 01-powershell-basics
part: 1
tags: [powershell, cmdlet, help, provider, execution-policy]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# PowerShell basics: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## How a name resolves

With equal names the order is: alias → function → cmdlet → external program. So a function can shadow a command.

## Parsing modes

After a command name words are arguments; in expressions they are values and operators. Hence `Write-Output 2+2` prints `2+2` while `2+2` gives `4`.

## External programs

`&` calls by a path in a variable; `--%` stops parsing the rest of the line.

## Gotchas

- `echo`, `sort`, `where` are aliases, not programs.
- A script does not run without a path: `./` is needed.
- Line continuation with a backtick is fragile; prefer splatting.
- 5.1 reads a UTF-8 file without a mark as ANSI.

## Trade-offs

Interactive convenience against script clarity.

## Code review

Bad:

```powershell
gci | ? {$_.Length -gt 1mb} | % {del $_}
```

Comments: aliases and deletion without a check.

Better: full names and `Remove-Item -WhatIf` first. The fragment was not run.

## Code review checklist

- No aliases?
- Is the required version stated?
- Is the encoding explicit if 5.1 matters?

## Interview questions

**1. What is a cmdlet?**

<details><summary>Answer</summary>

A Verb-Noun command built on .NET or script.

</details>

**2. How to find a command?**

<details><summary>Answer</summary>

`Get-Command`.

</details>

**3. How to learn a result's properties?**

<details><summary>Answer</summary>

`Get-Member`.

</details>

**4. 5.1 versus 7?**

<details><summary>Answer</summary>

Different runtimes and products.

</details>

**5. What is a provider?**

<details><summary>Answer</summary>

A store presented as a drive.

</details>

**6. Does the execution policy protect?**

<details><summary>Answer</summary>

No, it is no boundary.

</details>

**7. Why `-NoProfile`?**

<details><summary>Answer</summary>

Reproducibility.

</details>

**8. Name resolution order?**

<details><summary>Answer</summary>

alias, function, cmdlet, program.

</details>

**9. Default encoding in 7?**

<details><summary>Answer</summary>

UTF-8 without BOM.

</details>

**10. How to call a program by a path in a variable?**

<details><summary>Answer</summary>

`& $path`.

</details>

## Cheat sheet

- `Get-Command`, `Get-Help`, `Get-Member`.

## Related materials

- [CI/CD](../../../cicd/overview.en.md)

## Sources

- [about_Execution_Policies](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_execution_policies)
- [about_Profiles](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_profiles)
