---
title: "Проектирование видеохостинга"
lang: ru
track: system-design
kind: recipe
doc: overview
slug: video-platform
part: 3
levels: [1, 2, 3, 4, 5, 6]
tags: [video,transcoding,adaptive-streaming,cdn,queue,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-01
---

# Проектирование видеохостинга

🌐 **Русский** · [English](overview.en.md)

## Коротко

Как принимать, обрабатывать и раздавать видео: очередь заданий, адаптивный битрейт, CDN и счётчики.

## Ключевые идеи

- Загрузка прямо в объектное хранилище.
- Обработка асинхронна и по сегментам.
- Раздачу делает CDN.
- Плеер выбирает качество сам.
- Счётчики пишутся пакетами.

## Минимальный пример

```csharp
var plan = new TranscodingPlan("v1", segments: 3, "360p", "1080p");
plan.Complete(new("v1", 0, "360p"));
```

## Когда применять, а когда нет

- ✅ Свой сервис видео с большой аудиторией.
- ❌ Пара роликов на сайте: готовый видеосервис.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | требования, оценки, конвейер |
| [2. Продвинутая теория](advanced.ru.md) | схема, битрейт, счётчики |
| [3. Экспертная теория](expert.ru.md) | стоимость, отказы, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | [code/Examples](code/Examples/Ex01_Pipeline.cs) |
| 6. Тесты | [code/Tests](code/Tests/VideoTests.cs): `dotnet test` в `code/` |

## Связанные материалы

- Пререквизиты: [сообщения](../../modules/08-messaging-and-events/overview.ru.md)
- Рядом: [файловое хранилище](../file-storage/overview.ru.md), [сервис такси](../ride-hailing/overview.ru.md), [подсказки](../search-autocomplete/overview.ru.md)
