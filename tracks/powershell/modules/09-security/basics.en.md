---
title: "Security: basics"
lang: en
track: powershell
kind: module
doc: basics
slug: 09-security
part: 3
tags: [powershell, security, secrets, injection, code-signing, logging]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Security: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 04](../04-scripts-and-functions/overview.en.md) · **Time:** ~3 h

## What this module is about

The Tea Shop export script contains a password and takes a report name from a form into a command.

By the end you can see these vulnerabilities and fix them.

## The model

Keys and forms: keys do not lie under the mat, and a form receives data, not orders.

```mermaid
flowchart LR
  I["user input"] -->|"as a parameter"| C["command: data stays data"]
  I -->|"glued into code"| X["Invoke-Expression: becomes code"]
```

## Key concepts

**Injection** is data turning into code.

**`SecureString`** is a string not shown by accident.

**`PSCredential`** is a name and a protected password.

**`ShouldProcess`** supports `-WhatIf` and `-Confirm`.

**Code signing** certifies a script's author with a certificate.

## Setup

PowerShell 7 is needed. Examples are run from a file: `pwsh -NoProfile -File ./name.ps1`; outputs show the examples folder as `C:\shop`.

## A secret, an injection, a preview

```powershell
$secure = ConvertTo-SecureString 'not-a-real-password' -AsPlainText -Force
"$secure"
$credential = [pscredential]::new('shop', $secure)
$credential.UserName
$credential.GetNetworkCredential().Password
'--- injection:'
$userInput = "x'; Write-Output INJECTED; '"
Invoke-Expression "Write-Output 'hello $userInput'"
'--- as data:'
Write-Output "hello $userInput"
'--- WhatIf:'
function Remove-Report {
    [CmdletBinding(SupportsShouldProcess)]
    param([Parameter(Mandatory)][string] $Path)
    if ($PSCmdlet.ShouldProcess($Path, 'Remove report')) { Remove-Item -LiteralPath $Path; "removed $Path" }
}
Set-Content report.txt 'data'
Remove-Report -Path report.txt -WhatIf
Test-Path report.txt
Remove-Report -Path report.txt
Test-Path report.txt
```

```text
System.Security.SecureString
shop
not-a-real-password
--- injection:
hello x
INJECTED

--- as data:
hello x'; Write-Output INJECTED; '
--- WhatIf:
What if: Performing the operation "Remove report" on target "report.txt".
True
removed report.txt
False
```

Reading it:

- Printing a `SecureString` gives the type name, not the text. But `GetNetworkCredential().Password` returns it openly: it guards against accidents, not against code.
- Input with a quote closed the string inside `Invoke-Expression` and ran its own command: `INJECTED` is printed.
- The same input passed as a parameter stayed text.
- `-WhatIf` described the action and deleted nothing (`True` — the file is there), the ordinary call deleted it (`False`).

The password in the example is fictitious. A real one is not written into a script: it comes from a secret store, a pipeline environment variable or a cloud managed identity.

## When to use it

| Task | Means |
|---|---|
| a secret | a store (`SecretManagement`, Key Vault) |
| user input | parameters, `ValidateSet`, no `Invoke-Expression` |
| a dangerous action | `ShouldProcess` and `-WhatIf` |
| trust in a script | signing and repository control |
| rights | a separate minimal account |

## Try it yourself

<details>
<summary>Print <code>$credential</code> as a whole.</summary>

The name is visible, the password shows as <code>System.Security.SecureString</code>.

</details>

<details>
<summary>Add <code>ValidateSet</code> for the report name.</summary>

Arbitrary input is rejected before execution.

</details>

<details>
<summary>Set <code>$WhatIfPreference = $true</code>.</summary>

All supporting commands only describe actions.

</details>

## Beginner mistakes

- ❌ A password in a script or repository.
- ❌ `Invoke-Expression` with external data.
- ❌ `irm https://… | iex`.
- ❌ Everything as administrator.

## Summary

- Secrets live outside code.
- Data is not glued to code.
- Dangerous actions support `-WhatIf`.

**Next:** this is the last module of the track; signing and logging are in [advanced theory](advanced.en.md).

## Related materials

- [Application security](../../../application-security/overview.en.md)

## Sources

- [Avoiding script injection](https://learn.microsoft.com/powershell/scripting/security/preventing-script-injection)
- [SecureString and credentials](https://learn.microsoft.com/powershell/module/microsoft.powershell.security/convertto-securestring)
- [about_Functions_CmdletBindingAttribute](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_functions_cmdletbindingattribute)
