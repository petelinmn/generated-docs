---
title: "Errors and debugging: advanced"
lang: en
track: powershell
kind: module
doc: advanced
slug: 05-errors-and-debugging
part: 2
tags: [powershell, error-handling, try-catch, exit-code, debugging]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Errors and debugging: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Debugging

`Write-Verbose`, `Write-Debug`, `Set-PSBreakpoint`, `Wait-Debugger`, the VS Code debugger; `Set-PSDebug -Trace 1` prints lines as they run.

## Strict mode

Forbids unassigned variables and missing properties.

## Script exit codes

`exit 1` in a script is visible to the caller and CI; `pwsh -File` passes it on.

## Retries

```powershell
foreach ($try in 1..3) {
    try { Invoke-Operation; break }
    catch { if ($try -eq 3) { throw }; Start-Sleep -Seconds (2 * $try) }
}
```

## Common mistakes

- ❌ `throw $_.Exception.Message`: the original record is lost; write `throw`.

## Related materials

- [Observability](../../../observability/overview.en.md)

## Sources

- [Set-StrictMode](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/set-strictmode)
- [about_Debuggers](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_debuggers)
