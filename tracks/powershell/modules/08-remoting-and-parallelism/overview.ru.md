---
title: "Удалённое управление и параллельность"
lang: ru
track: powershell
kind: module
doc: overview
slug: 08-remoting-and-parallelism
part: 3
levels: [1, 2, 3, 4]
tags: [powershell, remoting, parallel, jobs, ssh]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Удалённое управление и параллельность

🌐 **Русский** · [English](overview.en.md)

## Коротко

`ForEach-Object -Parallel` и задания ускоряют ожидание; `Invoke-Command` выполняет код на других машинах.

## Ключевые идеи

- Параллельность выгодна при ожидании.
- Внешние переменные передают через `$using:`.
- Общее состояние — потокобезопасные коллекции.
- Удалённый результат — копия объекта.

## Минимальный пример

```powershell
$servers | ForEach-Object -Parallel { Test-Connection $_ -Count 1 } -ThrottleLimit 10
```

## Когда это нужно

- ✅ Опрос многих серверов, загрузки.
- ❌ Мелкие быстрые операции: накладные расходы дороже.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | Parallel, потоки, $using:, задания, splatting |
| [2. Продвинутая теория](advanced.ru.md) | сеансы и SSH |
| [3. Экспертная теория](expert.ru.md) | сериализация, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn powershell 08-remoting-and-parallelism level 5` |
| 6. Тесты | ещё не создан — `/learn powershell 08-remoting-and-parallelism level 6` |

## Связанные материалы

- Раньше: [04](../04-scripts-and-functions/overview.ru.md)
- Дальше: [09 · Безопасность](../09-security/overview.ru.md)
- [Linux](../../../linux/overview.ru.md)
