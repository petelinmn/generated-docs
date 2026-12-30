---
title: "Security"
lang: en
track: powershell
kind: module
doc: overview
slug: 09-security
part: 3
levels: [1, 2, 3, 4]
tags: [powershell, security, secrets, injection, code-signing, logging]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Security

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

The main risks: secrets in code, executing foreign text and destructive actions without a check.

## Key ideas

- `SecureString` is not a secret store.
- `Invoke-Expression` with input is injection.
- `-WhatIf` shows without doing.
- Least privilege and logging.

## Minimal example

```powershell
Remove-Item old -Recurse -WhatIf
```

## When you need it

- ✅ Scripts with admin rights and data access.
- ❌ Treating the execution policy or `SecureString` as protection.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | SecureString, injection, WhatIf |
| [2. Advanced](advanced.en.md) | SecretManagement, signing, rights |
| [3. Expert](expert.en.md) | logging, language modes, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn powershell 09-security level 5` |
| 6. Tests | not generated yet — `/learn powershell 09-security level 6` |

## Related materials

- Before: [04](../04-scripts-and-functions/overview.en.md), [08](../08-remoting-and-parallelism/overview.en.md)
- [Application security](../../../application-security/overview.en.md), [infrastructure security](../../../infrastructure-security/overview.en.md)
