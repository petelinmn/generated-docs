---
title: "Security: advanced"
lang: en
track: powershell
kind: module
doc: advanced
slug: 09-security
part: 3
tags: [powershell, security, secrets, injection, code-signing, logging]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Security: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## A secret store

```powershell
Install-Module Microsoft.PowerShell.SecretManagement, Microsoft.PowerShell.SecretStore
$token = Get-Secret -Name ShopToken -AsPlainText
```

## Signing

```powershell
Set-AuthenticodeSignature ./deploy.ps1 -Certificate $cert
Get-AuthenticodeSignature ./deploy.ps1
```

> ⚠️ Check: the store and signing were not run here.

## Encrypting a SecureString on disk

`Export-Clixml` protects it with the user's means only on Windows; on Linux and macOS there is no protection.

## Common mistakes

- ❌ A secret in process arguments: visible in the process list and logs.

## Related materials

- [Identity](../../../identity/overview.en.md)

## Sources

- [SecretManagement](https://learn.microsoft.com/powershell/utility-modules/secretmanagement/overview)
- [about_Signing](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_signing)
