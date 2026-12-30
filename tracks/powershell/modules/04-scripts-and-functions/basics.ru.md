---
title: "Скрипты и функции: базовая теория"
lang: ru
track: powershell
kind: module
doc: basics
slug: 04-scripts-and-functions
part: 1
tags: [powershell, functions, parameters, validation, scope]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Скрипты и функции: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 03](../03-language/overview.ru.md) · **Время:** ~4 ч

## О чём этот модуль

Расчёт суммы заказа копируют из скрипта в скрипт, и где-то количество 0 проходит молча.

К концу модуля читатель пишет функцию с проверками, работающую в конвейере.

## Модель

Станок на конвейере: подготовка один раз, обработка каждой детали, итог в конце.

```mermaid
flowchart LR
  B["begin: once"] --> P["process: per object"] --> E["end: once"]
```

## Основные понятия

**`param`** — объявление параметров.

**Атрибут** — пометка `[Parameter()]`, `[ValidateRange()]`.

**`CmdletBinding`** — делает функцию «продвинутой»: `-Verbose`, `-ErrorAction`.

**Область видимости** (scope) — где видна переменная.

## Подготовка

Нужен PowerShell 7. Примеры запускаются из файла: `pwsh -NoProfile -File ./имя.ps1`; в выводах папка примеров показана как `C:\shop`.

Данные о заказах — файл `data.ps1`:

```powershell
$orders = @(
    [pscustomobject]@{ Id = 1; Item = 'Sencha'; Qty = 2; Price = 4.5d; Status = 'Paid' }
    [pscustomobject]@{ Id = 2; Item = 'Assam'; Qty = 1; Price = 3.9d; Status = 'New' }
    [pscustomobject]@{ Id = 3; Item = 'Sencha'; Qty = 5; Price = 4.5d; Status = 'Paid' }
)
```

## Функция с проверками

```powershell
function Get-OrderTotal {
    [CmdletBinding()]
    param(
        [Parameter(Mandatory, ValueFromPipelineByPropertyName)]
        [ValidateRange(1, 100)]
        [int] $Qty,

        [Parameter(Mandatory, ValueFromPipelineByPropertyName)]
        [decimal] $Price,

        [ValidateSet('EUR', 'USD')]
        [string] $Currency = 'EUR'
    )
    begin { $sum = 0 }
    process {
        Write-Verbose "line $Qty x $Price"
        $sum += $Qty * $Price
    }
    end { "$sum $Currency" }
}

. ./data.ps1
$orders | Get-OrderTotal
$orders | Get-OrderTotal -Currency USD -Verbose
try { Get-OrderTotal -Qty 0 -Price 1 } catch { $_.Exception.Message }
try { Get-OrderTotal -Qty 1 -Price 1 -Currency GBP } catch { $_.Exception.Message }

function Get-Leak { 'result'; [System.Collections.Generic.List[int]]::new().Add(1); $a = [System.Collections.ArrayList]::new(); $a.Add('x') }
'--- everything not captured is output:'
Get-Leak

$count = 1
function Set-Count { $count = 2; "inside: $count" }
Set-Count
"outside: $count"
```

```text
35.4 EUR
VERBOSE: line 2 x 4.5
VERBOSE: line 1 x 3.9
VERBOSE: line 5 x 4.5
35.4 USD
Cannot validate argument on parameter 'Qty'. The 0 argument is less than the minimum allowed range of 1. Supply an argument that is greater than or equal to 1 and then try the command again.
Cannot validate argument on parameter 'Currency'. The argument "GBP" does not belong to the set "EUR,USD" specified by the ValidateSet attribute. Supply an argument that is in the set and then try the command again.
--- everything not captured is output:
result
0
inside: 2
outside: 1
```

Разбор:

- Объекты из конвейера дали параметрам значения по именам свойств: `Qty` и `Price`.
- `process` выполнился трижды, `end` — один раз; сумма 35.4.
- `-Verbose` включил сообщения `Write-Verbose`; без ключа их нет.
- `ValidateRange` и `ValidateSet` отклонили вызовы до выполнения тела.

## Вывод функции

`Get-Leak` вернула не только `result`, но и `0` — индекс, который возвращает `ArrayList.Add`. Всё, что не присвоено и не отброшено, становится выводом. Лишнее гасят: `$null = $a.Add('x')` или `[void]`. `List<T>.Add` ничего не возвращает.

## Области

Внутри `Set-Count` переменная стала 2, снаружи осталась 1: присваивание создало локальную копию.

## Когда использовать

| Форма | Когда |
|---|---|
| скрипт `.ps1` с `param` | самостоятельная задача |
| функция | часть скрипта |
| [модуль](../07-modules-and-testing/overview.ru.md) | общий код нескольких скриптов |
| командлет на C# | нужна скорость и тонкий контроль |

## Попробуйте сами

<details>
<summary>Уберите блок <code>process</code>, оставив код в теле.</summary>

Обработается только последний объект конвейера.

</details>

<details>
<summary>Вызовите без <code>-Price</code>.</summary>

PowerShell спросит значение, а в неинтерактивном режиме выдаст ошибку.

</details>

<details>
<summary>Напишите в <code>Set-Count</code> <code>$script:count = 2</code>.</summary>

Снаружи станет 2.

</details>

## Ошибки новичка

- ❌ Ждать, что `return` — единственный вывод.
- ❌ `Write-Host` вместо вывода объектов.
- ❌ Вызывать `Get-Total(1, 2)`: это один аргумент-массив.
- ❌ Менять глобальные переменные.

## Итоги

- Параметры с типами и проверками.
- Конвейер — через `process`.
- Следите за незахваченным выводом.

**Дальше:** что делать, когда что-то пошло не так, — [модуль 05](../05-errors-and-debugging/overview.ru.md).

## Связанные материалы

- [Python](../../../python/overview.ru.md)

## Источники

- [about_Functions_Advanced](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_functions_advanced)
- [about_Functions_Advanced_Parameters](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_functions_advanced_parameters)
- [about_Scopes](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_scopes)
