---
title: "Файлы, текст и данные: базовая теория"
lang: ru
track: powershell
kind: module
doc: basics
slug: 06-files-text-and-data
part: 2
tags: [powershell, csv, json, regex, encoding, rest]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Файлы, текст и данные: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 02](../02-pipeline-and-objects/overview.ru.md) · **Время:** ~3 ч

## О чём этот модуль

Отчёт «Лавки чая» выгружается в CSV, настройки лежат в JSON, статусы отдаёт веб-API. После выгрузки и загрузки «2» + «1» дало «21».

К концу модуля читатель переносит данные между форматами без потерь.

## Модель

Посылка: при пересылке в коробке «текст» ярлыки типов отклеиваются, и на приёмке их клеят заново.

```mermaid
flowchart LR
  O["objects"] -->|Export-Csv| C["text"] -->|Import-Csv| S["objects with string fields"]
```

## Основные понятия

**Сериализация** — превращение объектов в текст.

**Глубина** (`-Depth`) — сколько уровней вложенности сохранять.

**Регулярное выражение** — шаблон поиска.

**Кодировка** — соответствие символов байтам.

**BOM** — метка в начале файла.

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

## CSV, JSON, regex, кодировка, REST

```powershell
. ./data.ps1
$orders | Export-Csv orders.csv
Get-Content orders.csv
$back = Import-Csv orders.csv
"Qty type after CSV: $($back[0].Qty.GetType().Name)"
"sum without cast: $($back[0].Qty + $back[1].Qty)"
"sum with cast: $([int]$back[0].Qty + [int]$back[1].Qty)"
'--- json:'
$order = [ordered]@{ id = 1; lines = @(@{ item = 'Sencha'; meta = @{ origin = @{ country = 'JP' } } }) }
$order | ConvertTo-Json -Depth 2 -Compress -WarningAction SilentlyContinue
$order | ConvertTo-Json -Depth 5 -Compress
'--- regex:'
if ('order #125 paid' -match '#(?<id>\d+)\s+(?<status>\w+)') { "$($Matches.id) / $($Matches.status)" }
'a1b22c333' -replace '\d+', '-'
'--- encoding:'
'чай' | Set-Content tea.txt
(Get-Content tea.txt -AsByteStream | ForEach-Object { $_.ToString('X2') }) -join ' '
'--- rest:'
$port = 47123
$server = Start-ThreadJob -ArgumentList $port {
    param($port)
    $listener = [System.Net.HttpListener]::new()
    $listener.Prefixes.Add("http://localhost:$port/")
    $listener.Start()
    'ready' | Write-Verbose
    $context = $listener.GetContext()
    $bytes = [System.Text.Encoding]::UTF8.GetBytes('[{"id":1,"status":"Paid"},{"id":2,"status":"New"}]')
    $context.Response.ContentType = 'application/json'
    $context.Response.OutputStream.Write($bytes, 0, $bytes.Length)
    $context.Response.Close()
    Start-Sleep -Seconds 1
    $listener.Stop()
}
Start-Sleep -Milliseconds 800
$url = "http://localhost:$port/"
$reply = Invoke-RestMethod $url
"items: $($reply.Count)"
$reply | Where-Object status -eq 'Paid' | ForEach-Object { "paid order $($_.id)" }
$server | Wait-Job | Remove-Job
```

```text
"Id","Item","Qty","Price","Status"
"1","Sencha","2","4.5","Paid"
"2","Assam","1","3.9","New"
"3","Sencha","5","4.5","Paid"
Qty type after CSV: String
sum without cast: 21
sum with cast: 3
--- json:
{"id":1,"lines":[{"item":"Sencha","meta":"System.Collections.Hashtable"}]}
{"id":1,"lines":[{"item":"Sencha","meta":{"origin":{"country":"JP"}}}]}
--- regex:
125 / paid
a-b-c-
--- encoding:
D1 87 D0 B0 D0 B9 0D 0A
--- rest:
items: 2
paid order 1
```

Разбор:

- В CSV все значения в кавычках, после чтения они строки: сложение склеило их. Приводите типы.
- JSON с глубиной 2 заменил вложенный объект на `System.Collections.Hashtable`. Здесь предупреждение подавлено ключом `-WarningAction`, поэтому потеря прошла бы незамеченной. Указывайте `-Depth`.
- `-match` заполнил `$Matches` именованными группами; `-replace` заменил все числа.
- Слово «чай» записано шестью байтами UTF-8 без метки и переводом строки.
- Веб-сервер поднимается в фоновом потоке только для примера. Ответ сначала кладётся в переменную, потом фильтруется.

## Когда использовать

| Формат | Когда | Ловушка |
|---|---|---|
| CSV | таблицы для людей и Excel | только строки, плоская структура |
| JSON | конфигурации и API | глубина |
| CLIXML (`Export-Clixml`) | вернуть объекты PowerShell | только для PowerShell |
| текст и regex | чужие журналы | хрупкость |

## Попробуйте сами

<details>
<summary>Отсортируйте <code>$back</code> по <code>Qty</code> без приведения, добавив заказ с количеством 10.</summary>

10 встанет раньше 2: сравниваются строки.

</details>

<details>
<summary>Уберите <code>-WarningAction</code> при <code>-Depth 2</code>.</summary>

Появится предупреждение об обрезанной глубине.

</details>

<details>
<summary>Замените <code>-replace '\d+'</code> на <code>'\d'</code>.</summary>

Каждая цифра станет отдельным «-»: <code>a-b--c---</code>.

</details>

## Ошибки новичка

- ❌ Считать после `Import-Csv` строки числами.
- ❌ `ConvertTo-Json` без `-Depth`.
- ❌ Собирать JSON конкатенацией.
- ❌ Токен в строке адреса и в журнале.

## Итоги

- Объекты → текст теряет сведения.
- Глубину и кодировку задают явно.
- Ответ API сначала в переменную.

**Дальше:** как оформить и проверить общий код — [модуль 07](../07-modules-and-testing/overview.ru.md).

## Связанные материалы

- [Веб-платформа](../../../web-platform/overview.ru.md)

## Источники

- [Import-Csv](https://learn.microsoft.com/powershell/module/microsoft.powershell.utility/import-csv)
- [ConvertTo-Json](https://learn.microsoft.com/powershell/module/microsoft.powershell.utility/convertto-json)
- [about_Character_Encoding](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_character_encoding)
