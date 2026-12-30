---
title: "Основы PowerShell"
lang: ru
track: powershell
kind: module
doc: overview
slug: 01-powershell-basics
part: 1
levels: [1, 2, 3, 4]
tags: [powershell, cmdlet, help, provider, execution-policy]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Основы PowerShell

🌐 **Русский** · [English](overview.en.md)

## Коротко

PowerShell — оболочка, команды которой называются по схеме «Глагол-Существительное» и возвращают объекты.

## Ключевые идеи

- Имя команды подсказывает действие.
- Справка и `Get-Command` — главные инструменты.
- `ls` и `cat` — лишь псевдонимы.
- Окружение и переменные видны как диски.

## Минимальный пример

```powershell
Get-ChildItem -Recurse -Filter *.log
```

## Когда это нужно

- ✅ Администрирование и автоматизация, особенно Windows, Azure и .NET.
- ❌ Большое приложение: лучше C#.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | командлеты, справка, псевдонимы, провайдеры, отличия 5.1 |
| [2. Продвинутая теория](advanced.ru.md) | профили, модули, политика выполнения |
| [3. Экспертная теория](expert.ru.md) | разбор команд, кодировки, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn powershell 01-powershell-basics level 5` |
| 6. Тесты | ещё не создан — `/learn powershell 01-powershell-basics level 6` |

## Связанные материалы

- Дальше: [02 · Конвейер и объекты](../02-pipeline-and-objects/overview.ru.md)
- [Linux](../../../linux/overview.ru.md)
