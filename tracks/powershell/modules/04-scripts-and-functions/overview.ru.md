---
title: "Скрипты и функции"
lang: ru
track: powershell
kind: module
doc: overview
slug: 04-scripts-and-functions
part: 1
levels: [1, 2, 3, 4]
tags: [powershell, functions, parameters, validation, scope]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Скрипты и функции

🌐 **Русский** · [English](overview.en.md)

## Коротко

Функция с `param` и атрибутами ведёт себя как командлет: проверяет вход и принимает конвейер.

## Ключевые идеи

- Проверки объявляют атрибутами.
- `begin`/`process`/`end` обрабатывают конвейер.
- Всё незахваченное попадает в вывод.
- Присваивание в функции создаёт локальную переменную.

## Минимальный пример

```powershell
function Get-Total {
  param([Parameter(Mandatory)][int]$Qty)
  $Qty * 2
}
```

## Когда это нужно

- ✅ Повторно используемый код.
- ❌ Разовая строка в консоли.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | param, проверки, конвейерный ввод, вывод функции, области видимости |
| [2. Продвинутая теория](advanced.ru.md) | comment-based help, splatting |
| [3. Экспертная теория](expert.ru.md) | CmdletBinding, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn powershell 04-scripts-and-functions level 5` |
| 6. Тесты | ещё не создан — `/learn powershell 04-scripts-and-functions level 6` |

## Связанные материалы

- Раньше: [03](../03-language/overview.ru.md)
- Дальше: [05 · Ошибки](../05-errors-and-debugging/overview.ru.md)
