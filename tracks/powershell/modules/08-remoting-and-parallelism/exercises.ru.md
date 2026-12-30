---
title: "Упражнения: Удалённое управление и параллельность"
lang: ru
track: powershell
kind: module
doc: exercises
slug: 08-remoting-and-parallelism
part: 3
tags: [powershell, remoting, parallel, jobs, ssh]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Упражнения: Удалённое управление и параллельность

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Квадраты

**Задача:** посчитать параллельно квадраты 1–10 и отсортировать.

**Ожидаемый результат:** 1 … 100.

<details><summary>Подсказка</summary>

`Sort-Object`.

</details>

<details><summary>Решение</summary>

```powershell
1..10 | ForEach-Object -Parallel { $_ * $_ } -ThrottleLimit 4 | Sort-Object
```

</details>

## 2. 🟡 Ошибки объектами

**Задача:** вернуть признак успеха по каждому элементу.

**Ожидаемый результат:** объекты `Item`, `Ok`.

<details><summary>Подсказка</summary>

`try` внутри блока.

</details>

<details><summary>Решение</summary>

```powershell
'a.txt', 'b.txt' | ForEach-Object -Parallel {
    $item = $_
    try { $null = Get-Item $item -ErrorAction Stop; $ok = $true } catch { $ok = $false }
    [pscustomobject]@{ Item = $item; Ok = $ok }
}
```

</details>

## 3. 🔴 Задание

**Задача:** посчитать файлы в фоне.

**Ожидаемый результат:** число.

<details><summary>Подсказка</summary>

`Start-ThreadJob`, `Receive-Job -Wait`.

</details>

<details><summary>Решение</summary>

```powershell
Start-ThreadJob { (Get-ChildItem -File).Count } | Receive-Job -Wait -AutoRemoveJob
```

</details>
