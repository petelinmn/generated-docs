---
title: "Первое приложение"
lang: ru
track: wpf
kind: module
doc: overview
slug: 01-first-app
part: 1
levels: [1, 2, 3, 4]
tags: [wpf, application-lifecycle, window, dispatcher, ui-thread]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Первое приложение

🌐 **Русский** · [English](overview.en.md)

## Коротко

Приложение WPF — это объект `Application`, одно или несколько окон `Window` и очередь заданий `Dispatcher`, которую разбирает один поток интерфейса. Окно описывается разметкой XAML и кодом C#. Модуль показывает, как приложение запускается, реагирует на действия и завершается и почему долгую работу уносят из потока интерфейса.

## Ключевые идеи

- Метод `Main` генерируется из `App.xaml`: он создаёт `Application` и вызывает `Run`.
- Окно — это XAML и code-behind одного `partial`-класса.
- События идут в порядке `Startup`, `Loaded`, `ContentRendered`, `Closing`, `Closed`, `Exit`.
- `ShutdownMode` по умолчанию завершает приложение после закрытия последнего окна, в том числе созданного, но не показанного.
- Элементы меняет только поток, который их создал; из фонового потока — через `await` или `Dispatcher`.
- `.Result` и `.Wait()` в потоке интерфейса приводят к взаимной блокировке.

## Минимальный пример

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="Order desk" Width="400" Height="250">
    <TextBlock Text="No orders yet" Margin="16" />
</Window>
```

## Когда применять, а когда нет

- ✅ Настольные приложения только под Windows со сложными формами и таблицами.
- ❌ Нужны macOS, Linux, мобильные устройства или браузер.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | проект, окно, жизненный цикл, события, поток интерфейса, сравнение с аналогами |
| [2. Продвинутая теория](advanced.ru.md) | необработанные исключения, отмена закрытия, приоритеты, взаимные блокировки, один экземпляр |
| [3. Экспертная теория](expert.ru.md) | сгенерированный код, потоки, подвохи, code review, вопросы с собеседований |
| 4. Самопроверка | [квиз](quiz.ru.md) и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не созданы — `/learn wpf 01-first-app level 5` |
| 6. Тесты | ещё не созданы — `/learn wpf 01-first-app level 6` |

## Связанные материалы

- Пререквизиты: [ООП в C#](../../../csharp/modules/04-oop-basics/overview.ru.md), [события и лямбды](../../../csharp/modules/09-delegates-events-lambdas/overview.ru.md)
- Дальше: [02 · XAML](../02-xaml/overview.ru.md)
- То же в других треках: [async/await в C#](../../../csharp/modules/10-async-await/overview.ru.md)
