---
title: "Безопасность"
lang: ru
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

# Безопасность

🌐 **Русский** · [English](overview.en.md)

## Коротко

Главные риски: секреты в коде, выполнение чужого текста и разрушительные действия без проверки.

## Ключевые идеи

- `SecureString` не хранилище секретов.
- `Invoke-Expression` с вводом — инъекция.
- `-WhatIf` показывает, не выполняя.
- Минимальные права и журналы.

## Минимальный пример

```powershell
Remove-Item old -Recurse -WhatIf
```

## Когда это нужно

- ✅ Скрипты с правами администратора и доступом к данным.
- ❌ Считать политику выполнения или `SecureString` защитой.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | SecureString, инъекции, WhatIf |
| [2. Продвинутая теория](advanced.ru.md) | SecretManagement, подпись, права |
| [3. Экспертная теория](expert.ru.md) | журналы, режимы языка, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn powershell 09-security level 5` |
| 6. Тесты | ещё не создан — `/learn powershell 09-security level 6` |

## Связанные материалы

- Раньше: [04](../04-scripts-and-functions/overview.ru.md), [08](../08-remoting-and-parallelism/overview.ru.md)
- [Безопасность приложений](../../../application-security/overview.ru.md), [инфраструктуры](../../../infrastructure-security/overview.ru.md)
