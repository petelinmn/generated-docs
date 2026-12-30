---
title: "Упражнения: Язык"
lang: ru
track: powershell
kind: module
doc: exercises
slug: 03-language
part: 1
tags: [powershell, variables, types, collections, strings, operators]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Упражнения: Язык

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Подсчёт

**Задача:** посчитать буквы в слове хеш-таблицей.

**Ожидаемый результат:** для «assam»: a=2, s=2, m=1.

<details><summary>Подсказка</summary>

`ToCharArray()`.

</details>

<details><summary>Решение</summary>

```powershell
$count = [ordered]@{}
foreach ($c in 'assam'.ToCharArray()) { $count["$c"] = 1 + $count["$c"] }
$count
```

</details>

## 2. 🟡 Всегда массив

**Задача:** функция отбора, дающая `.Count` и при 0, и при 1.

**Ожидаемый результат:** 0 и 1.

<details><summary>Подсказка</summary>

`@( )`.

</details>

<details><summary>Решение</summary>

```powershell
$found = @('a', 'b' | Where-Object { $_ -eq 'a' })
$found.Count
```

</details>

## 3. 🔴 Формат

**Задача:** вывести «Sencha   12» с выравниванием.

**Ожидаемый результат:** строки равной ширины.

<details><summary>Подсказка</summary>

`-f`.

</details>

<details><summary>Решение</summary>

```powershell
$stock = [ordered]@{ Sencha = 12; Assam = 0 }
$stock.GetEnumerator() | ForEach-Object { '{0,-8}{1,3}' -f $_.Key, $_.Value }
```

</details>
