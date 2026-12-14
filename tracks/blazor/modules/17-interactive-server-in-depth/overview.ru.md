---
title: "Blazor: Interactive Server подробно"
lang: ru
track: blazor
kind: module
doc: overview
slug: 17-interactive-server-in-depth
part: 3
levels: [1, 2, 3, 4, 5]
tags: [blazor, interactive-server, circuit, signalr, scaling, persistent-state]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: Interactive Server подробно

🌐 **Русский** · [English](overview.en.md)

## Коротко

В Interactive Server каждая открытая вкладка — это circuit: объекты компонентов и сервисы в памяти сервера плюс соединение SignalR. Поэтому важно понимать, когда circuit создаётся, что происходит при обрыве связи и сколько памяти он занимает.

## Ключевые идеи

- Один пользователь с тремя вкладками — три circuit-а.
- При обрыве связи circuit ждёт клиента (по умолчанию 3 минуты).
- Пауза освобождает сервер, а `[PersistentState]` сохраняет выбранное состояние.
- Singleton-сервисы общие для всех; обновление чужого компонента идёт через `InvokeAsync`.
- Несколько серверов требуют привязки сессии (sticky sessions).

## Минимальный пример

```csharp
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents(options =>
    {
        options.DisconnectedCircuitRetentionPeriod = TimeSpan.FromMinutes(5);
    });
```

## Когда применять, а когда нет

- ✅ Внутренние приложения и админки с предсказуемым числом пользователей.
- ✅ Прямой доступ к данным и секретам на сервере.
- ❌ Миллионы анонимных посетителей на публичных страницах.
- ❌ Клиенты с большой задержкой сети и частыми событиями.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | circuit, переподключение, состояние |
| [2. Продвинутая теория](advanced.ru.md) | общие данные, `CircuitHandler`, масштабирование |
| [3. Экспертная теория](expert.ru.md) | настройки, пауза, подвохи |
| [4. Квиз](quiz.ru.md) и [упражнения](exercises.ru.md) | 10 вопросов и 3 задачи |
| [5. Запускаемые примеры](code/Examples/) | компоненты, обработчики и [решения](code/Solutions/) |
| 6. Тесты | `/learn blazor 17 level 6` |

## Связанные материалы

- Пререквизиты: [08 · Режимы рендеринга](../08-render-modes/overview.ru.md), [09 · DI и состояние](../09-dependency-injection-and-state/overview.ru.md)
- Дальше: [18 · Безопасность](../18-security/overview.ru.md)
- [C#: многопоточность](../../../csharp/modules/18-concurrency/overview.ru.md)
- [19 · Развёртывание Blazor](../19-deployment/overview.ru.md)
- [Рецепт: панель реального времени](../../recipes/realtime-dashboard/overview.ru.md)
