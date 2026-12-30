---
title: "Безопасность: продвинутая теория"
lang: ru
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

# Безопасность: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Хранилище секретов

```powershell
Install-Module Microsoft.PowerShell.SecretManagement, Microsoft.PowerShell.SecretStore
$token = Get-Secret -Name ShopToken -AsPlainText
```

## Подпись

```powershell
Set-AuthenticodeSignature ./deploy.ps1 -Certificate $cert
Get-AuthenticodeSignature ./deploy.ps1
```

> ⚠️ Проверить: хранилище и подпись здесь не запускались.

## Шифрование SecureString на диске

`Export-Clixml` защищает его средствами пользователя только в Windows; на Linux и macOS защиты нет.

## Частые ошибки

- ❌ Секрет в аргументах процесса: виден в списке процессов и журналах.

## Связанные материалы

- [Identity](../../../identity/overview.ru.md)

## Источники

- [SecretManagement](https://learn.microsoft.com/powershell/utility-modules/secretmanagement/overview)
- [about_Signing](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_signing)
