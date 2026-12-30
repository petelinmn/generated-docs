---
title: "PowerShell basics: advanced"
lang: en
track: powershell
kind: module
doc: advanced
slug: 01-powershell-basics
part: 1
tags: [powershell, cmdlet, help, provider, execution-policy]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# PowerShell basics: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Execution policy

Decides which script files run on Windows: `Restricted`, `AllSigned`, `RemoteSigned`, `Unrestricted`, `Bypass`. It guards against accidental launch and is not a security boundary.

```powershell
Get-ExecutionPolicy -List
```

> ⚠️ Check: changing the policy was not done here.

## Profiles

`$PROFILE` is a script run at start. Automation turns it off with `-NoProfile`.

## Modules

`Find-Module`, `Install-Module`, `Save-Module`, `Import-Module`, `Get-Module -ListAvailable`.

## Best practices

- `#Requires -Version 7.0` at the top of a script.

## Common mistakes

- ❌ Installing modules from the gallery without checking the publisher.

## Related materials

- [CI/CD](../../../cicd/overview.en.md)

## Sources

- [about_Execution_Policies](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_execution_policies)
- [about_Profiles](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_profiles)
