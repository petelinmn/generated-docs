---
title: "Security: expert"
lang: en
track: powershell
kind: module
doc: expert
slug: 09-security
part: 3
tags: [powershell, security, secrets, injection, code-signing, logging]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Security: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Logging

Script Block Logging, Module Logging and transcripts record what ran; a secret in script text lands there.

## Language modes

Constrained Language Mode together with application control (WDAC, AppLocker) limits available types. JEA gives a user a narrow set of commands.

> ⚠️ Check: logging, language modes and JEA were not configured here.

## Gotchas

- `SecureString` is not encrypted in memory outside Windows.
- `-ExecutionPolicy Bypass` skips the policy: it is no protection.
- Manual escaping is unreliable; there is `[System.Management.Automation.Language.CodeGeneration]`.
- `-WhatIf` works only where implemented.

## Trade-offs

Administrator convenience against least privilege.

## Code review

Bad:

```powershell
$password = 'P@ssw0rd'
Invoke-Expression "Get-Content reports\$($Request.name)"
```

Comments: a secret in code; the report name can run a command or leave the folder.

Better: the secret from a store; `Get-Content -LiteralPath` with the name checked against a list. The fragment was not run.

## Code review checklist

- No secrets in code and output?
- Is there `Invoke-Expression`?
- Do deletions support `-WhatIf`?
- Which rights are really needed?

## Interview questions

**1. What is injection?**

<details><summary>Answer</summary>

Data executed as code.

</details>

**2. Does `SecureString` protect?**

<details><summary>Answer</summary>

Only from accidental display.

</details>

**3. Why is `iex` dangerous?**

<details><summary>Answer</summary>

Executes any text.

</details>

**4. What does `-WhatIf` do?**

<details><summary>Answer</summary>

Describes without doing.

</details>

**5. How to add it to a function?**

<details><summary>Answer</summary>

`SupportsShouldProcess`.

</details>

**6. Where to keep secrets?**

<details><summary>Answer</summary>

In a store.

</details>

**7. Is the execution policy protection?**

<details><summary>Answer</summary>

No.

</details>

**8. What is JEA?**

<details><summary>Answer</summary>

A limited command set by role.

</details>

**9. Why sign?**

<details><summary>Answer</summary>

To verify author and integrity.

</details>

**10. What goes into logs?**

<details><summary>Answer</summary>

The text of executed code.

</details>

## Cheat sheet

- A secret from a store, input as a parameter, `-WhatIf`.

## Related materials

- [Identity](../../../identity/overview.en.md)

## Sources

- [SecretManagement](https://learn.microsoft.com/powershell/utility-modules/secretmanagement/overview)
- [about_Signing](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_signing)
