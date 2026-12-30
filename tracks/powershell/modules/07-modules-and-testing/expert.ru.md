---
title: "Модули и тесты: экспертная теория"
lang: ru
track: powershell
kind: module
doc: expert
slug: 07-modules-and-testing
part: 2
tags: [powershell, modules, pester, psscriptanalyzer, testing]
versions: "PowerShell 7.7, Pester 6.3, PSScriptAnalyzer 1.25"
status: draft
updated: 2026-12-30
---

# Модули и тесты: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Две фазы Pester

Сначала Discovery собирает блоки, потом Run выполняет тесты. Поэтому код подготовки кладут в `BeforeAll`, а данные для `-ForEach` должны быть доступны при обнаружении.

## Структура модуля

`Public/` и `Private/`, `.psm1` подключает файлы; экспортируется только `Public`.

## CI

```powershell
$cfg = New-PesterConfiguration
$cfg.Run.Exit = $true
$cfg.TestResult.Enabled = $true
Invoke-Pester -Configuration $cfg
```

## Подвохи

- Переменные из Discovery не видны в Run.
- Синтаксис версий Pester различается; в Windows встроена старая 3.4.
- Мок действует в той области, где объявлен.
- Классы в модуле не обновляются по `-Force`.

## Компромиссы

Моки быстры, но проверяют предположения, а не систему.

## Code review

Плохо:

```powershell
Import-Module ./ShopTools
Describe 'x' { It 'works' { Get-Discount -Total 1 } }
```

Замечания: нет проверки результата, загрузка вне `BeforeAll`, имя теста ничего не говорит.

Лучше: `BeforeAll`, конкретное имя и `Should`.

## Чек-лист code review

- Явный ли экспорт?
- Есть ли проверки в каждом тесте?
- Изолированы ли тесты от системы?
- Проходит ли анализатор?

## Вопросы с собеседований

**1. `.psm1` против `.psd1`?**

<details><summary>Ответ</summary>

Код и манифест.

</details>

**2. Что делает `Export-ModuleMember`?**

<details><summary>Ответ</summary>

Задаёт публичное.

</details>

**3. `BeforeAll`?**

<details><summary>Ответ</summary>

Подготовка перед тестами блока.

</details>

**4. Что такое мок?**

<details><summary>Ответ</summary>

Подмена команды.

</details>

**5. Фазы Pester?**

<details><summary>Ответ</summary>

Discovery и Run.

</details>

**6. Что ловит анализатор?**

<details><summary>Ответ</summary>

Стиль и риски без запуска.

</details>

**7. Почему `-Force` при импорте?**

<details><summary>Ответ</summary>

Перезагрузить модуль.

</details>

**8. Как передать наборы данных тесту?**

<details><summary>Ответ</summary>

`-ForEach`.

</details>

**9. Как провалить сборку?**

<details><summary>Ответ</summary>

`Run.Exit`.

</details>

**10. Откуда берут модули?**

<details><summary>Ответ</summary>

PowerShell Gallery и свои репозитории.

</details>

## Шпаргалка

- `Describe` → `It` → `Should`; `Invoke-ScriptAnalyzer`.

## Связанные материалы

- [CI/CD](../../../cicd/overview.ru.md)

## Источники

- [Pester: Mocking](https://pester.dev/docs/usage/mocking)
- [New-ModuleManifest](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/new-modulemanifest)
