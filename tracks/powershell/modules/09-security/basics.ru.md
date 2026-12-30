---
title: "Безопасность: базовая теория"
lang: ru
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

# Безопасность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 04](../04-scripts-and-functions/overview.ru.md) · **Время:** ~3 ч

## О чём этот модуль

Скрипт выгрузки «Лавки чая» содержит пароль, а имя отчёта берёт из формы и подставляет в команду.

К концу модуля читатель видит эти уязвимости и исправляет их.

## Модель

Ключи и бланки: ключи не лежат под ковриком, а в бланк пишут данные, не приказы.

```mermaid
flowchart LR
  I["user input"] -->|"as a parameter"| C["command: data stays data"]
  I -->|"glued into code"| X["Invoke-Expression: becomes code"]
```

## Основные понятия

**Инъекция** — данные превращаются в код.

**`SecureString`** — строка, не показываемая случайно.

**`PSCredential`** — имя и защищённый пароль.

**`ShouldProcess`** — поддержка `-WhatIf` и `-Confirm`.

**Подпись кода** — удостоверение автора скрипта сертификатом.

## Подготовка

Нужен PowerShell 7. Примеры запускаются из файла: `pwsh -NoProfile -File ./имя.ps1`; в выводах папка примеров показана как `C:\shop`.

## Секрет, инъекция, предварительный показ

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

Разбор:

- Вывод `SecureString` даёт имя типа, а не текст. Но `GetNetworkCredential().Password` возвращает его открыто: это защита от случайности, а не от кода.
- Ввод с кавычкой закрыл строку внутри `Invoke-Expression` и выполнил свою команду: напечатано `INJECTED`.
- Тот же ввод, переданный параметром, остался текстом.
- `-WhatIf` описал действие и ничего не удалил (`True` — файл на месте), обычный вызов удалил (`False`).

Пароль в примере вымышленный. Настоящий не пишут в скрипт: его берут из хранилища секретов, переменной окружения конвейера или управляемой идентичности облака.

## Когда использовать

| Задача | Средство |
|---|---|
| секрет | хранилище (`SecretManagement`, Key Vault) |
| ввод пользователя | параметры, `ValidateSet`, никакого `Invoke-Expression` |
| опасное действие | `ShouldProcess` и `-WhatIf` |
| доверие к скрипту | подпись и контроль репозитория |
| права | отдельная учётная запись с минимумом |

## Попробуйте сами

<details>
<summary>Выведите <code>$credential</code> целиком.</summary>

Имя видно, пароль показан как <code>System.Security.SecureString</code>.

</details>

<details>
<summary>Добавьте <code>ValidateSet</code> для имени отчёта.</summary>

Произвольный ввод будет отклонён до выполнения.

</details>

<details>
<summary>Установите <code>$WhatIfPreference = $true</code>.</summary>

Все поддерживающие команды будут только описывать действия.

</details>

## Ошибки новичка

- ❌ Пароль в скрипте или репозитории.
- ❌ `Invoke-Expression` с внешними данными.
- ❌ `irm https://… | iex`.
- ❌ Всё от администратора.

## Итоги

- Секреты — вне кода.
- Данные не склеивают с кодом.
- Опасное поддерживает `-WhatIf`.

**Дальше:** это последний модуль трека; подпись и журналы — в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- [Безопасность приложений](../../../application-security/overview.ru.md)

## Источники

- [Avoiding script injection](https://learn.microsoft.com/powershell/scripting/security/preventing-script-injection)
- [SecureString and credentials](https://learn.microsoft.com/powershell/module/microsoft.powershell.security/convertto-securestring)
- [about_Functions_CmdletBindingAttribute](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_functions_cmdletbindingattribute)
