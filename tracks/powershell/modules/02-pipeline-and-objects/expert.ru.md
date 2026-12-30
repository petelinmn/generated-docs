---
title: "Конвейер и объекты: экспертная теория"
lang: ru
track: powershell
kind: module
doc: expert
slug: 02-pipeline-and-objects
part: 1
tags: [powershell, pipeline, objects, where-object, select-object]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Конвейер и объекты: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Перечисление

Конвейер разворачивает коллекцию на элементы. Но некоторые команды отдают массив одним объектом, например `Invoke-RestMethod` с JSON-массивом:

```powershell
$server = Start-ThreadJob {
    $listener = [System.Net.HttpListener]::new()
    $listener.Prefixes.Add('http://localhost:47125/')
    $listener.Start()
    foreach ($n in 1..2) {
        $context = $listener.GetContext()
        $bytes = [System.Text.Encoding]::UTF8.GetBytes('[{"id":1},{"id":2}]')
        $context.Response.ContentType = 'application/json'
        $context.Response.OutputStream.Write($bytes, 0, $bytes.Length)
        $context.Response.Close()
    }
    Start-Sleep 1
    $listener.Stop()
}
Start-Sleep -Milliseconds 800
"direct: $((Invoke-RestMethod 'http://localhost:47125/' | Measure-Object).Count)"
"in parentheses: $(((Invoke-RestMethod 'http://localhost:47125/') | Measure-Object).Count)"
$server | Wait-Job | Remove-Job
```

```text
direct: 1
in parentheses: 2
```

Скобки заставляют сначала получить результат, а потом развернуть.

## Подвохи

- `$_` в `catch` — ошибка, а не элемент конвейера.
- `return` внутри `ForEach-Object` завершает итерацию, а не функцию.
- `break` там же может остановить весь скрипт.
- `-eq` слева от массива фильтрует.

## Компромиссы

Читаемый конвейер против скорости цикла.

## Code review

Плохо:

```powershell
$orders | Format-Table | Export-Csv report.csv
```

Замечания: в файл уйдут служебные объекты форматирования.

Лучше: `$orders | Export-Csv report.csv`.

## Чек-лист code review

- Нет ли `Format-*` до конца конвейера?
- Фильтр на источнике?
- Обработаны ли 0 и 1 результат?

## Вопросы с собеседований

**1. Что передаётся по конвейеру?**

<details><summary>Ответ</summary>

Объекты .NET.

</details>

**2. `Where` против `Select`?**

<details><summary>Ответ</summary>

Отбор против формы.

</details>

**3. Что такое `$_`?**

<details><summary>Ответ</summary>

Текущий объект.

</details>

**4. Потоковый ли `Sort-Object`?**

<details><summary>Ответ</summary>

Нет.

</details>

**5. Почему не `Format-Table` перед экспортом?**

<details><summary>Ответ</summary>

Теряются данные.

</details>

**6. `-ExpandProperty`?**

<details><summary>Ответ</summary>

Значение вместо объекта.

</details>

**7. Как узнать тип объекта?**

<details><summary>Ответ</summary>

`Get-Member` или `.GetType()`.

</details>

**8. Что быстрее: `foreach` или `ForEach-Object`?**

<details><summary>Ответ</summary>

Обычно `foreach`.

</details>

**9. Почему `+=` медленный?**

<details><summary>Ответ</summary>

Новый массив на каждом шаге.

</details>

**10. Чем особен `Invoke-RestMethod`?**

<details><summary>Ответ</summary>

Массив одним объектом.

</details>

## Шпаргалка

- Фильтр → выбор → сортировка → формат.

## Связанные материалы

- [C#](../../../csharp/overview.ru.md)

## Источники

- [ForEach-Object](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/foreach-object)
- [Select-Object](https://learn.microsoft.com/powershell/module/microsoft.powershell.utility/select-object)
