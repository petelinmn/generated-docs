---
title: "Упражнения: Скрипты и функции"
lang: ru
track: powershell
kind: module
doc: exercises
slug: 04-scripts-and-functions
part: 1
tags: [powershell, functions, parameters, validation, scope]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Упражнения: Скрипты и функции

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Скидка

**Задача:** функция с `-Percent` 0–50.

**Ожидаемый результат:** ошибка на 60.

<details><summary>Подсказка</summary>

`ValidateRange`.

</details>

<details><summary>Решение</summary>

```powershell
function Get-Discounted {
    param(
        [decimal] $Total,
        [ValidateRange(0, 50)][int] $Percent = 0
    )
    $Total * (100 - $Percent) / 100
}
```

</details>

## 2. 🟡 Фильтр

**Задача:** пропускать из конвейера только `Paid`.

**Ожидаемый результат:** два заказа.

<details><summary>Подсказка</summary>

`ValueFromPipeline`.

</details>

<details><summary>Решение</summary>

```powershell
function Select-Paid {
    param([Parameter(ValueFromPipeline)] $Order)
    process { if ($Order.Status -eq 'Paid') { $Order } }
}
$orders | Select-Paid
```

</details>

## 3. 🔴 Без утечки

**Задача:** исправить `Get-Leak`.

**Ожидаемый результат:** только `result`.

<details><summary>Подсказка</summary>

`[void]`.

</details>

<details><summary>Решение</summary>

```powershell
function Get-Leak {
    'result'
    $a = [System.Collections.ArrayList]::new()
    [void] $a.Add('x')
}
```

</details>
