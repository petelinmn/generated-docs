---
title: "Файлы, текст и данные: экспертная теория"
lang: ru
track: powershell
kind: module
doc: expert
slug: 06-files-text-and-data
part: 2
tags: [powershell, csv, json, regex, encoding, rest]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Файлы, текст и данные: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Пути

`-Path` понимает подстановочные знаки, `-LiteralPath` — нет: файл `a[1].txt` берут только вторым. Методы .NET считают относительные пути от каталога процесса, а не от `Get-Location`.

## ConvertFrom-Json

`-AsHashtable`, `-NoEnumerate`, `-Depth`; даты в строках ISO превращаются в `DateTime`.

## Подвохи

- `>` пишет в UTF-8, но в 5.1 — в UTF-16.
- `Get-Content` без `-Raw` даёт массив строк.
- Один элемент в JSON-массиве может потерять обёртку при сериализации через конвейер: `-AsArray`.
- Порядок ключей обычной хеш-таблицы не сохраняется: `[ordered]`.

## Компромиссы

Удобство командлетов против скорости .NET.

## Code review

Плохо:

```powershell
$json = "{ `"item`": `"$item`" }"
Invoke-RestMethod "$url?token=$token" -Body $json -Method Post
```

Замечания: кавычка в названии ломает JSON; токен попадёт в журналы.

Лучше: `ConvertTo-Json` и токен в заголовке. Фрагмент не запускался.

## Чек-лист code review

- Явны ли типы после чтения?
- Задана ли `-Depth`?
- Где секреты?
- Есть ли тайм-аут у запросов?

## Вопросы с собеседований

**1. Что теряет CSV?**

<details><summary>Ответ</summary>

Типы и вложенность.

</details>

**2. Глубина `ConvertTo-Json` по умолчанию?**

<details><summary>Ответ</summary>

2.

</details>

**3. `-Raw`?**

<details><summary>Ответ</summary>

Весь файл одной строкой.

</details>

**4. `-LiteralPath`?**

<details><summary>Ответ</summary>

Без подстановок.

</details>

**5. Где результат `-match`?**

<details><summary>Ответ</summary>

`$Matches`.

</details>

**6. Кодировка по умолчанию?**

<details><summary>Ответ</summary>

UTF-8 без BOM.

</details>

**7. Как передать токен?**

<details><summary>Ответ</summary>

Заголовком.

</details>

**8. Как читать большой файл?**

<details><summary>Ответ</summary>

Потоком.

</details>

**9. Что сохраняет типы объектов PowerShell?**

<details><summary>Ответ</summary>

CLIXML.

</details>

**10. Почему относительный путь в .NET сюрприз?**

<details><summary>Ответ</summary>

Считается от каталога процесса.

</details>

## Шпаргалка

- Типы, глубина, кодировка — явно.

## Связанные материалы

- [Data engineering](../../../data-engineering/overview.ru.md)

## Источники

- [Invoke-RestMethod](https://learn.microsoft.com/powershell/module/microsoft.powershell.utility/invoke-restmethod)
- [about_Regular_Expressions](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_regular_expressions)
