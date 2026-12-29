---
title: "Архитектура приложения"
lang: ru
track: wpf
kind: module
doc: overview
slug: 19-application-architecture
part: 3
levels: [1, 2, 3, 4]
tags: [wpf, mvvm, dependency-injection, generic-host, messaging]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Архитектура приложения

🌐 **Русский** · [English](overview.en.md)

## Коротко

Большое приложение собирают из view model и сервисов: контейнер создаёт объекты, Toolkit пишет повторяющийся код, мессенджер связывает части.

## Ключевые идеи

- Корень композиции в `App`.
- Зависимости через конструктор.
- Атрибуты Toolkit.
- Мессенджер.
- Навигация по view model.
- Глобальные обработчики ошибок.

## Минимальный пример

```csharp
[ObservableProperty]
public partial string Text { get; set; }
```

## Когда применять, а когда нет

- ✅ Много экранов и сервисов.
- ❌ Утилита с одним окном.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | Generic Host, DI, CommunityToolkit.Mvvm |
| [2. Продвинутая теория](advanced.ru.md) | сообщения, навигация, логи, ошибки |
| [3. Экспертная теория](expert.ru.md) | композиция, справочник, подвохи, вопросы |
| 4. Самопроверка | [квиз](quiz.ru.md), [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не созданы — `/learn wpf 19-application-architecture level 5` |
| 6. Тесты | ещё не созданы — `/learn wpf 19-application-architecture level 6` |

## Связанные материалы

- Пререквизиты: [06 · MVVM и команды](../06-mvvm-and-commands/overview.ru.md)
- Дальше: [20 · Развёртывание и интероп](../20-deployment-and-interop/overview.ru.md)
