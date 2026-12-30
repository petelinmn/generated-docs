---
title: "Упражнения: Безопасность"
lang: ru
track: powershell
kind: module
doc: exercises
slug: 09-security
part: 3
tags: [powershell, security, secrets, injection, code-signing, logging]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Упражнения: Безопасность

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Без iex

**Задача:** переписать вывод приветствия без `Invoke-Expression`.

**Ожидаемый результат:** ввод остаётся текстом.

<details><summary>Подсказка</summary>

Обычная интерполяция.

</details>

<details><summary>Решение</summary>

```powershell
Write-Output "hello $userInput"
```

</details>

## 2. 🟡 WhatIf для функции

**Задача:** функция очистки `*.tmp` с `-WhatIf`.

**Ожидаемый результат:** сообщения «What if».

<details><summary>Подсказка</summary>

`ShouldProcess`.

</details>

<details><summary>Решение</summary>

```powershell
function Clear-Temp {
    [CmdletBinding(SupportsShouldProcess)]
    param([string] $Path = '.')
    Get-ChildItem -LiteralPath $Path -Filter *.tmp -File | ForEach-Object {
        if ($PSCmdlet.ShouldProcess($_.FullName, 'Remove')) { Remove-Item -LiteralPath $_.FullName }
    }
}
```

</details>

## 3. 🔴 Только из списка

**Задача:** принимать только имена `sales`, `stock`.

**Ожидаемый результат:** ошибка на другом.

<details><summary>Подсказка</summary>

`ValidateSet`.

</details>

<details><summary>Решение</summary>

```powershell
function Get-Report {
    param([ValidateSet('sales', 'stock')][string] $Name)
    Get-Content -LiteralPath (Join-Path reports "$Name.txt")
}
```

</details>
