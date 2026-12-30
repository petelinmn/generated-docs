---
title: "Конвейер и объекты: базовая теория"
lang: ru
track: powershell
kind: module
doc: basics
slug: 02-pipeline-and-objects
part: 1
tags: [powershell, pipeline, objects, where-object, select-object]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Конвейер и объекты: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 01](../01-powershell-basics/overview.ru.md) · **Время:** ~3 ч

## О чём этот модуль

Нужно из списка заказов «Лавки чая» выбрать оплаченные, посчитать суммы и отсортировать. В текстовой оболочке пришлось бы резать строки по колонкам.

К концу модуля читатель строит такие конвейеры и понимает, что в них передаётся.

## Модель

Конвейерная лента с коробками, у каждой этикетки с полями: станции читают этикетки, а не фотографию коробки.

```mermaid
flowchart LR
  A["source: objects"] --> B["Where-Object: filter"] --> C["Select-Object: shape"] --> D["Sort-Object"] --> E["Format-Table: for eyes only"]
```

## Основные понятия

**Конвейер** (pipeline) — передача вывода одной команды на вход другой через `|`.

**Свойство** — поле объекта.

**`$_`** — текущий объект в блоке.

**Вычисляемое свойство** — `@{ Name = …; Expression = { … } }`.

**Блок сценария** — код в `{ }`.

## Подготовка

Нужен PowerShell 7 (`pwsh`). Примеры запускаются из файла: `pwsh -NoProfile -File ./имя.ps1`. Ключ `-NoProfile` отключает личные настройки, чтобы результат не зависел от машины. В выводах ниже папка примеров показана как `C:\shop`.

Данные о заказах «Лавки чая» — файл `data.ps1`:

```powershell
$orders = @(
    [pscustomobject]@{ Id = 1; Item = 'Sencha'; Qty = 2; Price = 4.5d; Status = 'Paid' }
    [pscustomobject]@{ Id = 2; Item = 'Assam'; Qty = 1; Price = 3.9d; Status = 'New' }
    [pscustomobject]@{ Id = 3; Item = 'Sencha'; Qty = 5; Price = 4.5d; Status = 'Paid' }
)
```

Суффикс `d` делает число типом `decimal`: деньги не хранят в `double`.

## Отбор, расчёт, сортировка, группы

```powershell
. ./data.ps1
$orders | Where-Object Status -eq 'Paid' |
    Select-Object Id, Item, @{ Name = 'Total'; Expression = { $_.Qty * $_.Price } } |
    Sort-Object Total -Descending | Format-Table -AutoSize
$orders | Group-Object Item | ForEach-Object { '{0}: {1} orders, {2} items' -f $_.Name, $_.Count, ($_.Group | Measure-Object Qty -Sum).Sum }
$orders[0] | Get-Member -MemberType NoteProperty | Select-Object -ExpandProperty Name
'--- Format-Table output is not data:'
($orders | Format-Table | Select-Object -First 1).GetType().Name
'--- streaming:'
1..3 | ForEach-Object { Write-Host "produce $_"; $_ } | ForEach-Object { Write-Host "consume $_" }
```

```text
Id Item   Total
-- ----   -----
 3 Sencha 22.50
 1 Sencha  9.00

Assam: 1 orders, 1 items
Sencha: 2 orders, 7 items
Id
Item
Price
Qty
Status
--- Format-Table output is not data:
FormatStartData
--- streaming:
produce 1
consume 1
produce 2
consume 2
produce 3
consume 3
```

Разбор:

- `Where-Object Status -eq 'Paid'` оставил два заказа.
- `Select-Object` создал новые объекты с вычисляемым `Total`.
- `Group-Object` вернул объекты-группы с `Name`, `Count` и `Group`; суммы считает `Measure-Object`.
- `Get-Member` перечисляет свойства объекта.
- После `Format-Table` по конвейеру идут служебные объекты форматирования (`FormatStartData`), а не заказы. Поэтому `Format-*` ставят последним и никогда перед `Export-Csv`.
- В последнем примере строки чередуются: каждый объект проходит весь конвейер до того, как появится следующий.

Не все команды потоковые: `Sort-Object` и `Group-Object` должны сначала получить всё.

## Когда использовать

| Приём | Когда |
|---|---|
| фильтр у самой команды (`-Filter`) | отсеять на источнике: быстрее |
| `Where-Object` | условие по свойствам |
| `.Where()` и `foreach` | большие коллекции в памяти |
| SQL или [LINQ](../../../csharp/overview.ru.md) | данные в базе или в приложении |

## Попробуйте сами

<details>
<summary>Добавьте <code>Select-Object -First 1</code> в конце отбора.</summary>

Останется заказ с наибольшей суммой — 22.50.

</details>

<details>
<summary>Замените <code>Sort-Object Total</code> на сортировку по <code>Item</code>.</summary>

Обе строки Sencha: порядок между ними не гарантирован.

</details>

<details>
<summary>Поставьте <code>Format-Table</code> перед <code>Where-Object</code>.</summary>

Результат пуст: у объектов форматирования нет свойства <code>Status</code>.

</details>

## Ошибки новичка

- ❌ `Format-*` в середине конвейера.
- ❌ Разбирать текст там, где есть свойства.
- ❌ Фильтровать после выгрузки всего, когда команда умеет сама.
- ❌ Считать, что один результат — всегда массив.

## Итоги

- Объекты, а не текст.
- Фильтруйте раньше, форматируйте позже.
- Часть команд накапливает всё.

**Дальше:** переменные, типы и коллекции — [модуль 03](../03-language/overview.ru.md).

## Связанные материалы

- [SQL](../../../sql/overview.ru.md)

## Источники

- [about_Pipelines](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_pipelines)
- [about_Calculated_Properties](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_calculated_properties)
- [about_Format.ps1xml](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_format.ps1xml)
