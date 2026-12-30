---
title: "Scripts and functions: expert"
lang: en
track: powershell
kind: module
doc: expert
slug: 04-scripts-and-functions
part: 1
tags: [powershell, functions, parameters, validation, scope]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Scripts and functions: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Parameter binding

Pipeline input binds by value (`ValueFromPipeline`) or by property name; type conversion happens at binding.

## Scopes

They are dynamic: a function sees the caller's variables. Dot-sourcing (`. ./file.ps1`) runs code in the current scope.

## Gotchas

- Without `[CmdletBinding()]` extra arguments silently go to `$args`.
- `return` emits and exits, but earlier output stays too.
- A default value is not checked by `Validate*` attributes.
- `[CmdletBinding()]` requires a `param` block.

## Trade-offs

Strict declarations against brevity.

## Code review

Bad:

```powershell
function Report($d) { $list = @(); foreach ($x in $d) { $list += $x }; Write-Host $list }
```

Comments: no types or validation, `+=` in a loop, the result cannot be passed on.

Better: declare parameters and emit objects one by one.

## Code review checklist

- Types and validation on parameters?
- No accidental output?
- Does it work with the pipeline?
- An approved verb?

## Interview questions

**1. What does `CmdletBinding` give?**

<details><summary>Answer</summary>

Common parameters and strict binding.

</details>

**2. `process`?**

<details><summary>Answer</summary>

Runs per object.

</details>

**3. What is output?**

<details><summary>Answer</summary>

Everything uncaptured.

</details>

**4. What does dot-sourcing do?**

<details><summary>Answer</summary>

Runs in the current scope.

</details>

**5. How to change an outer variable?**

<details><summary>Answer</summary>

`$script:` or return a value.

</details>

**6. `Write-Host` versus output?**

<details><summary>Answer</summary>

Screen only.

</details>

**7. How to make a parameter required?**

<details><summary>Answer</summary>

`Mandatory`.

</details>

**8. What is `[switch]`?**

<details><summary>Answer</summary>

A flag.

</details>

**9. Why is `f(1,2)` wrong?**

<details><summary>Answer</summary>

An array is passed.

</details>

**10. How to accept an object by properties?**

<details><summary>Answer</summary>

`ValueFromPipelineByPropertyName`.

</details>

## Cheat sheet

- `[CmdletBinding()] param(...) begin process end`.

## Related materials

- [CI/CD](../../../cicd/overview.en.md)

## Sources

- [about_Comment_Based_Help](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_comment_based_help)
- [about_Splatting](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_splatting)
