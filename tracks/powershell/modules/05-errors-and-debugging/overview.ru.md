---
title: "Ошибки и отладка"
lang: ru
track: powershell
kind: module
doc: overview
slug: 05-errors-and-debugging
part: 2
levels: [1, 2, 3, 4]
tags: [powershell, error-handling, try-catch, exit-code, debugging]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Ошибки и отладка

🌐 **Русский** · [English](overview.en.md)

## Коротко

Многие ошибки командлетов не прерывают выполнение и не попадают в `catch`, пока не указано `-ErrorAction Stop`.

## Ключевые идеи

- Два вида ошибок.
- `-ErrorAction Stop` делает ошибку перехватываемой.
- Внешние программы сообщают кодом выхода.
- Запись об ошибке — объект.

## Минимальный пример

```powershell
try { Get-Item ./x -ErrorAction Stop }
catch { $_.Exception.Message }
```

## Когда это нужно

- ✅ Любой скрипт без присмотра.
- ❌ `SilentlyContinue`, чтобы «не шумело».

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | terminating и non-terminating, try/catch, коды выхода, ErrorVariable |
| [2. Продвинутая теория](advanced.ru.md) | ErrorActionPreference, отладка |
| [3. Экспертная теория](expert.ru.md) | ErrorRecord, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn powershell 05-errors-and-debugging level 5` |
| 6. Тесты | ещё не создан — `/learn powershell 05-errors-and-debugging level 6` |

## Связанные материалы

- Раньше: [04](../04-scripts-and-functions/overview.ru.md)
- Дальше: [06 · Файлы и данные](../06-files-text-and-data/overview.ru.md)
