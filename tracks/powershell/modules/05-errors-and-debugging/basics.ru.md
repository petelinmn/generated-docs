---
title: "Ошибки и отладка: базовая теория"
lang: ru
track: powershell
kind: module
doc: basics
slug: 05-errors-and-debugging
part: 2
tags: [powershell, error-handling, try-catch, exit-code, debugging]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Ошибки и отладка: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 04](../04-scripts-and-functions/overview.ru.md) · **Время:** ~3 ч

## О чём этот модуль

Ночной скрипт резервной копии «Лавки чая» не нашёл файл, напечатал красный текст и пошёл дальше: удалил старую копию.

К концу модуля читатель останавливает скрипт там, где продолжать нельзя.

## Модель

Жёлтая и красная карточки: после жёлтой игра идёт, после красной — остановка.

```mermaid
flowchart TB
  E["error"] --> K{"terminating?"}
  K -->|no| R["record, message, next line"]
  K -->|yes| C["jump to catch or stop"]
  R -. "-ErrorAction Stop" .-> C
```

## Основные понятия

**Non-terminating** — ошибка, после которой команда продолжает.

**Terminating** — прерывает выполнение и попадает в `catch`.

**ErrorRecord** — объект об ошибке: `$_` в `catch`.

**Код выхода** — число от внешней программы в `$LASTEXITCODE`.

## Подготовка

Нужен PowerShell 7. Примеры запускаются из файла: `pwsh -NoProfile -File ./имя.ps1`; в выводах папка примеров показана как `C:\shop`.

## Пять случаев

```powershell
'--- non-terminating:'
try { Get-Item ./nope.txt; 'continued after Get-Item' } catch { 'caught' }
'--- with -ErrorAction Stop:'
try { Get-Item ./nope.txt -ErrorAction Stop; 'continued' }
catch [System.Management.Automation.ItemNotFoundException] { "caught: $($_.Exception.GetType().Name)" }
finally { 'finally' }
'--- native command:'
& pwsh -NoProfile -Command 'exit 3'
"exit code $LASTEXITCODE, success: $?"
$PSNativeCommandUseErrorActionPreference
'--- own error:'
function Test-Stock($qty) { if ($qty -lt 0) { throw "negative stock: $qty" } "ok $qty" }
try { Test-Stock -1 } catch { $_.Exception.Message; $_.FullyQualifiedErrorId; $_.InvocationInfo.ScriptLineNumber }
'--- error records:'
$Error.Clear()
Get-Item ./a, ./b -ErrorVariable problems -ErrorAction SilentlyContinue
"collected: $($problems.Count)"
```

```text
--- non-terminating:
Get-Item: C:\shop\e05.ps1:2
Line |
   2 |  try { Get-Item ./nope.txt; 'continued after Get-Item' } catch { 'caug :
     |        ~~~~~~~~~~~~~~~~~~~
     | Cannot find path 'C:\shop\nope.txt' because it
     | does not exist.
continued after Get-Item
--- with -ErrorAction Stop:
caught: ItemNotFoundException
finally
--- native command:
exit code 3, success: False
False
--- own error:
negative stock: -1
negative stock: -1
12
--- error records:
collected: 2
```

Разбор:

1. Без `-ErrorAction Stop` ошибка напечатана, но `catch` не сработал, и выполнилась следующая команда.
2. Со `Stop` управление перешло в `catch` по типу исключения, `finally` выполнился.
3. Внешняя программа вернула 3: `$?` стал `False`, но исключения не было. Переменная `$PSNativeCommandUseErrorActionPreference` равна `False`, поэтому код проверяют вручную.
4. `throw` прерывает; у записи есть сообщение, идентификатор и номер строки.
5. `-ErrorVariable` собрал две ошибки без вывода на экран.

Обычное начало надёжного скрипта:

```powershell
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
```

## Когда использовать

| Средство | Когда |
|---|---|
| `-ErrorAction Stop` + `try` | конкретная операция может не получиться |
| `$ErrorActionPreference = 'Stop'` | весь скрипт должен падать сразу |
| `-ErrorVariable` | пройти все элементы и отчитаться |
| проверка `$LASTEXITCODE` | внешние программы |

## Попробуйте сами

<details>
<summary>Добавьте в начало <code>$ErrorActionPreference = 'Stop'</code>.</summary>

Первый случай попадёт в <code>catch</code>.

</details>

<details>
<summary>Установите <code>$PSNativeCommandUseErrorActionPreference = $true</code> вместе со <code>Stop</code>.</summary>

Ненулевой код внешней программы станет ошибкой.

</details>

<details>
<summary>Поймайте ошибку без указания типа.</summary>

Сработает для любого исключения.

</details>

## Ошибки новичка

- ❌ `try` вокруг non-terminating без `Stop`.
- ❌ Пустой `catch`.
- ❌ Не проверять `$LASTEXITCODE`.
- ❌ `exit` внутри функции модуля: закроет весь сеанс.

## Итоги

- `catch` ловит только terminating.
- Внешние программы — по коду выхода.
- Не глушите ошибки молча.

**Дальше:** чтение и запись данных — [модуль 06](../06-files-text-and-data/overview.ru.md).

## Связанные материалы

- [CI/CD](../../../cicd/overview.ru.md)

## Источники

- [about_Try_Catch_Finally](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_try_catch_finally)
- [about_Preference_Variables](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_preference_variables)
- [about_Error_Handling](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_error_handling)
