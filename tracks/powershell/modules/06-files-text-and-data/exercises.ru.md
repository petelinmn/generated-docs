---
title: "Упражнения: Файлы, текст и данные"
lang: ru
track: powershell
kind: module
doc: exercises
slug: 06-files-text-and-data
part: 2
tags: [powershell, csv, json, regex, encoding, rest]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Упражнения: Файлы, текст и данные

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 JSON туда и обратно

**Задача:** сохранить заказы и прочитать.

**Ожидаемый результат:** три объекта.

<details><summary>Подсказка</summary>

`-Raw`.

</details>

<details><summary>Решение</summary>

```powershell
$orders | ConvertTo-Json -Depth 3 | Set-Content orders.json
(Get-Content orders.json -Raw | ConvertFrom-Json).Count
```

</details>

## 2. 🟡 Разбор журнала

**Задача:** из строк `2026-12-30 ERROR text` получить объекты.

**Ожидаемый результат:** `Date`, `Level`, `Text`.

<details><summary>Подсказка</summary>

Именованные группы.

</details>

<details><summary>Решение</summary>

```powershell
'2026-12-30 ERROR disk full' | ForEach-Object {
    if ($_ -match '^(?<date>\S+)\s+(?<level>\w+)\s+(?<text>.+)$') {
        [pscustomobject]@{ Date = $Matches.date; Level = $Matches.level; Text = $Matches.text }
    }
}
```

</details>

## 3. 🔴 Типизированная загрузка

**Задача:** читать CSV с числами.

**Ожидаемый результат:** сумма количеств 8.

<details><summary>Подсказка</summary>

Вычисляемые свойства или `ForEach-Object`.

</details>

<details><summary>Решение</summary>

```powershell
$typed = Import-Csv orders.csv | ForEach-Object {
    [pscustomobject]@{ Id = [int]$_.Id; Item = $_.Item; Qty = [int]$_.Qty }
}
($typed | Measure-Object Qty -Sum).Sum
```

</details>
