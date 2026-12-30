---
title: "Упражнения: Основы PowerShell"
lang: ru
track: powershell
kind: module
doc: exercises
slug: 01-powershell-basics
part: 1
tags: [powershell, cmdlet, help, provider, execution-policy]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Упражнения: Основы PowerShell

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Поиск команды

**Задача:** найти команды для работы с процессами.

**Ожидаемый результат:** список с `Get-Process`.

<details><summary>Подсказка</summary>

`-Noun`.

</details>

<details><summary>Решение</summary>

```powershell
Get-Command -Noun Process
```

</details>

## 2. 🟡 Самые большие файлы

**Задача:** показать три самых больших файла папки.

**Ожидаемый результат:** имя и размер.

<details><summary>Подсказка</summary>

`Sort-Object Length`.

</details>

<details><summary>Решение</summary>

```powershell
Get-ChildItem -File | Sort-Object Length -Descending | Select-Object -First 3 Name, Length
```

</details>

## 3. 🔴 Переносимый вывод

**Задача:** записать UTF-8 одинаково в 5.1 и 7.

**Ожидаемый результат:** одинаковый текст.

<details><summary>Подсказка</summary>

`-Encoding`.

</details>

<details><summary>Решение</summary>

```powershell
'чай' | Set-Content tea.txt -Encoding utf8
```

В 5.1 `utf8` добавляет метку BOM, в 7 — нет; если метка мешает, в 5.1 пишут через `[IO.File]::WriteAllText`.

</details>
