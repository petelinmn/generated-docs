---
title: "Remoting and parallelism: advanced"
lang: en
track: powershell
kind: module
doc: advanced
slug: 08-remoting-and-parallelism
part: 3
tags: [powershell, remoting, parallel, jobs, ssh]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Remoting and parallelism: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Limits and timeouts

`-ThrottleLimit`, `-TimeoutSeconds`, `-AsJob` of `-Parallel`.

## Collecting results

Emit objects from the block and collect outside: then no shared state is needed.

## Remote variables

`Invoke-Command … { Get-Service $using:name }`.

## Errors in threads

Catch them inside the block and return an object with a success flag.

## Common mistakes

- ❌ Expecting session functions to be visible in a parallel block.

## Related materials

- [Observability](../../../observability/overview.en.md)

## Sources

- [about_Remote_Output](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_remote_output)
- [about_Scopes: using](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_remote_variables)
