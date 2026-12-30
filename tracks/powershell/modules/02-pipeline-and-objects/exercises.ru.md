---
title: "Упражнения: Конвейер и объекты"
lang: ru
track: powershell
kind: module
doc: exercises
slug: 02-pipeline-and-objects
part: 1
tags: [powershell, pipeline, objects, where-object, select-object]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Упражнения: Конвейер и объекты

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Сумма оплаченных

**Задача:** посчитать общую сумму оплаченных заказов.

**Ожидаемый результат:** 31.5.

<details><summary>Подсказка</summary>

`ForEach-Object` и `Measure-Object`.

</details>

<details><summary>Решение</summary>

```powershell
($orders | Where-Object Status -eq 'Paid' |
    ForEach-Object { $_.Qty * $_.Price } |
    Measure-Object -Sum).Sum
```

</details>

## 2. 🟡 Только названия

**Задача:** получить уникальные названия строками.

**Ожидаемый результат:** Assam, Sencha.

<details><summary>Подсказка</summary>

`-ExpandProperty` и `-Unique`.

</details>

<details><summary>Решение</summary>

```powershell
$orders | Select-Object -ExpandProperty Item | Sort-Object -Unique
```

</details>

## 3. 🔴 Отчёт

**Задача:** по товарам: количество и сумма.

**Ожидаемый результат:** две строки объектов.

<details><summary>Подсказка</summary>

`Group-Object` и `[pscustomobject]`.

</details>

<details><summary>Решение</summary>

```powershell
$orders | Group-Object Item | ForEach-Object {
    [pscustomobject]@{
        Item  = $_.Name
        Qty   = ($_.Group | Measure-Object Qty -Sum).Sum
        Total = ($_.Group | ForEach-Object { $_.Qty * $_.Price } | Measure-Object -Sum).Sum
    }
}
```

</details>
