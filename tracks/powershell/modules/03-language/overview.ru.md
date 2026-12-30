---
title: "Язык"
lang: ru
track: powershell
kind: module
doc: overview
slug: 03-language
part: 1
levels: [1, 2, 3, 4]
tags: [powershell, variables, types, collections, strings, operators]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Язык

🌐 **Русский** · [English](overview.en.md)

## Коротко

Язык динамически типизирован поверх .NET; неожиданности связаны с приведением типов и коллекциями.

## Ключевые идеи

- Двойные кавычки подставляют переменные, одинарные — нет.
- Тип левого операнда управляет операцией.
- Сравнения по умолчанию без учёта регистра.
- Массив из одного элемента разворачивается.

## Минимальный пример

```powershell
$stock = @{ Sencha = 12 }
"Sencha: $($stock['Sencha'])"
```

## Когда это нужно

- ✅ Скрипты автоматизации.
- ❌ Вычисления, где важна строгая типизация.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | переменные, строки, типы, коллекции, операторы, ветвления |
| [2. Продвинутая теория](advanced.ru.md) | приведение типов, StringBuilder, списки |
| [3. Экспертная теория](expert.ru.md) | развёртывание массивов, decimal, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn powershell 03-language level 5` |
| 6. Тесты | ещё не создан — `/learn powershell 03-language level 6` |

## Связанные материалы

- Раньше: [02](../02-pipeline-and-objects/overview.ru.md)
- Дальше: [04 · Скрипты и функции](../04-scripts-and-functions/overview.ru.md)
