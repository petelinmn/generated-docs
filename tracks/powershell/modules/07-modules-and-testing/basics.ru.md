---
title: "Модули и тесты: базовая теория"
lang: ru
track: powershell
kind: module
doc: basics
slug: 07-modules-and-testing
part: 2
tags: [powershell, modules, pester, psscriptanalyzer, testing]
versions: "PowerShell 7.7, Pester 6.3, PSScriptAnalyzer 1.25"
status: draft
updated: 2026-12-30
---

# Модули и тесты: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 04](../04-scripts-and-functions/overview.ru.md) · **Время:** ~4 ч

## О чём этот модуль

Функцию скидки «Лавки чая» поправили, и отчёты молча стали считать иначе.

К концу модуля читатель оформляет код модулем, пишет тесты и проверяет анализатором.

## Модель

Прибор с паспортом и проверкой: кнопки снаружи, внутренности скрыты, перед выпуском — испытания.

```mermaid
flowchart LR
  M["module"] --> T["Pester tests"]
  M --> A["analyzer"]
  T --> CI["CI"]
  A --> CI
```

## Основные понятия

**Модуль** — папка с `.psm1` и, обычно, манифестом `.psd1`.

**Экспорт** — `Export-ModuleMember`.

**Pester** — фреймворк тестов.

**PSScriptAnalyzer** — статический анализатор.

**Мок** — подмена команды в тесте.

## Подготовка

Нужен PowerShell 7. Примеры запускаются из файла: `pwsh -NoProfile -File ./имя.ps1`; в выводах папка примеров показана как `C:\shop`.

```powershell
Install-Module Pester, PSScriptAnalyzer -Scope CurrentUser
```

> ⚠️ Проверить: для примеров модули были скачаны командой `Save-Module` в отдельную папку, `Install-Module` не выполнялась.

## Модуль

Файл `ShopTools/ShopTools.psm1`:

```powershell
function Get-Discount {
    [CmdletBinding()]
    param([Parameter(Mandatory)][decimal] $Total)

    if ($Total -ge 100) { return [decimal]($Total * 0.9d) }
    $Total
}

Export-ModuleMember -Function Get-Discount
```

## Тесты

Файл `ShopTools.Tests.ps1`:

```powershell
BeforeAll {
    Import-Module "$PSScriptRoot/ShopTools/ShopTools.psm1" -Force
}

Describe 'Get-Discount' {
    It 'keeps a small total' {
        Get-Discount -Total 50 | Should -Be 50
    }

    It 'takes 10% off from <Total>' -ForEach @(
        @{ Total = 100; Expected = 90 }
        @{ Total = 200; Expected = 180 }
    ) {
        Get-Discount -Total $Total | Should -Be $Expected
    }
}
```

## Проблемный скрипт

Файл `lint.ps1`:

```powershell
function fetch_data($password) {
    $ErrorActionPreference = 'SilentlyContinue'
    gci | % { Write-Host $_.Name }
    Invoke-Expression "echo $password"
}
```

## Запуск

```powershell
Import-Module ./ShopTools
Get-Command -Module ShopTools | ForEach-Object Name
Get-Discount -Total 120
Invoke-Pester ./ShopTools.Tests.ps1 -Output Detailed
Invoke-ScriptAnalyzer ./lint.ps1 | Sort-Object Line, RuleName | ForEach-Object { '{0,-2} {1}' -f $_.Line, $_.RuleName }
```

```text
Get-Discount
108.0
Pester v6.3.0

Running tests from 1 files.

Running tests from 'C:\shop\ShopTools.Tests.ps1'
Describing Get-Discount
  [+] keeps a small total 267ms
  [+] takes 10% off from 100 99ms
  [+] takes 10% off from 200 16ms
Tests completed in 2.36s
Tests Passed: 3, Failed: 0, Skipped: 0, Inconclusive: 0, NotRun: 0
--- analyzer:
1  PSAvoidUsingPlainTextForPassword
3  PSAvoidUsingCmdletAliases
3  PSAvoidUsingCmdletAliases
3  PSAvoidUsingWriteHost
4  PSAvoidUsingInvokeExpression
```

Разбор:

- `BeforeAll` загружает модуль; `-Force` берёт свежую версию.
- `-ForEach` развернул один `It` в два теста, имена подставили `<Total>`.
- Анализатор без запуска нашёл пароль открытым параметром, псевдонимы, `Write-Host` и `Invoke-Expression`.

## Что поймал бы тест

Если в модуле написать `0.9` вместо `0.9d`:

```text
Get-Discount
108.00000000000000266453525910
Pester v6.3.0

Running tests from 1 files.

Running tests from 'C:\shop\ShopTools.Tests.ps1'
Describing Get-Discount
  [+] keeps a small total 267ms
  [-] takes 10% off from 100 176ms
   Expected 90, but got 90.00000000000000222044604925.
   at Get-Discount -Total $Total | Should -Be $Expected, C:\shop\ShopTools.Tests.ps1:14
  [-] takes 10% off from 200 21ms
   Expected 180, but got 180.00000000000000444089209850.
   at Get-Discount -Total $Total | Should -Be $Expected, C:\shop\ShopTools.Tests.ps1:14
Tests completed in 2.73s
Tests Passed: 1, Failed: 2, Skipped: 0, Inconclusive: 0, NotRun: 0
--- analyzer:
1  PSAvoidUsingPlainTextForPassword
3  PSAvoidUsingCmdletAliases
3  PSAvoidUsingCmdletAliases
3  PSAvoidUsingWriteHost
4  PSAvoidUsingInvokeExpression
```

Число `0.9` имеет тип `double`, и результат перестал быть точным.

## Когда использовать

| Проверка | Что ловит | Когда |
|---|---|---|
| анализатор | стиль и опасные приёмы | на каждый коммит |
| юнит-тест Pester | логику функций | на каждый коммит |
| интеграционный | работу с настоящей системой | в отдельной среде |

## Попробуйте сами

<details>
<summary>Уберите <code>Export-ModuleMember</code> и добавьте вторую функцию.</summary>

Обе станут видны: без явного экспорта функции модуля экспортируются.

</details>

<details>
<summary>Добавьте тест на <code>-Total 99</code> с ожиданием 99.</summary>

Пройдёт: скидка начинается со 100.

</details>

<details>
<summary>Ожидайте <code>Should -Be 100</code> для 100.</summary>

Тест упадёт: получено 90.0.

</details>

## Ошибки новичка

- ❌ Тестировать загруженную ранее старую версию.
- ❌ Код вне `BeforeAll` в файле тестов.
- ❌ Тесты, меняющие настоящую систему.
- ❌ Отключать все правила анализатора.

## Итоги

- Модуль задаёт интерфейс.
- Pester проверяет поведение.
- Анализатор — дешёвая первая проверка.

**Дальше:** как выполнять работу параллельно и на других машинах — [модуль 08](../08-remoting-and-parallelism/overview.ru.md).

## Связанные материалы

- [CI/CD](../../../cicd/overview.ru.md)

## Источники

- [Pester: Quick start](https://pester.dev/docs/quick-start)
- [about_Modules](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_modules)
- [PSScriptAnalyzer](https://learn.microsoft.com/powershell/utility-modules/psscriptanalyzer/overview)
