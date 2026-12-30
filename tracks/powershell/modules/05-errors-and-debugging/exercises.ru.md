---
title: "Упражнения: Ошибки и отладка"
lang: ru
track: powershell
kind: module
doc: exercises
slug: 05-errors-and-debugging
part: 2
tags: [powershell, error-handling, try-catch, exit-code, debugging]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Упражнения: Ошибки и отладка

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Сообщить о файле

**Задача:** вывести своё сообщение, если файла нет.

**Ожидаемый результат:** «no file».

<details><summary>Подсказка</summary>

`-ErrorAction Stop`.

</details>

<details><summary>Решение</summary>

```powershell
try { Get-Item ./nope.txt -ErrorAction Stop }
catch { 'no file' }
```

</details>

## 2. 🟡 Проверка программы

**Задача:** бросать ошибку при ненулевом коде.

**Ожидаемый результат:** исключение с кодом.

<details><summary>Подсказка</summary>

`$LASTEXITCODE`.

</details>

<details><summary>Решение</summary>

```powershell
pwsh -NoProfile -Command 'exit 3'
if ($LASTEXITCODE -ne 0) { throw "failed with $LASTEXITCODE" }
```

</details>

## 3. 🔴 Три попытки

**Задача:** повторять блок до трёх раз.

**Ожидаемый результат:** после третьей — ошибка.

<details><summary>Подсказка</summary>

Цикл и `throw`.

</details>

<details><summary>Решение</summary>

```powershell
function Invoke-WithRetry([scriptblock] $Action, [int] $Times = 3) {
    foreach ($i in 1..$Times) {
        try { return & $Action }
        catch { if ($i -eq $Times) { throw } }
    }
}
```

</details>
