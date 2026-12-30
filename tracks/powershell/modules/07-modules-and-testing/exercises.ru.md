---
title: "Упражнения: Модули и тесты"
lang: ru
track: powershell
kind: module
doc: exercises
slug: 07-modules-and-testing
part: 2
tags: [powershell, modules, pester, psscriptanalyzer, testing]
versions: "PowerShell 7.7, Pester 6.3, PSScriptAnalyzer 1.25"
status: draft
updated: 2026-12-30
---

# Упражнения: Модули и тесты

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Ещё тест

**Задача:** проверить границу 100.

**Ожидаемый результат:** 90.

<details><summary>Подсказка</summary>

`It` и `Should -Be`.

</details>

<details><summary>Решение</summary>

```powershell
It 'discounts exactly 100' {
    Get-Discount -Total 100 | Should -Be 90
}
```

</details>

## 2. 🟡 Отрицательная сумма

**Задача:** запретить и проверить тестом.

**Ожидаемый результат:** тест на исключение проходит.

<details><summary>Подсказка</summary>

`ValidateScript` и `Should -Throw`.

</details>

<details><summary>Решение</summary>

```powershell
# in the module:
# param([Parameter(Mandatory)][ValidateScript({ $_ -ge 0 })][decimal] $Total)
It 'rejects a negative total' {
    { Get-Discount -Total -1 } | Should -Throw
}
```

</details>

## 3. 🔴 Чистый скрипт

**Задача:** убрать замечания из `lint.ps1`.

**Ожидаемый результат:** анализатор молчит.

<details><summary>Подсказка</summary>

Полные имена, без `Write-Host` и `Invoke-Expression`.

</details>

<details><summary>Решение</summary>

```powershell
function Get-DataName {
    Get-ChildItem | ForEach-Object { $_.Name }
}
```

</details>
