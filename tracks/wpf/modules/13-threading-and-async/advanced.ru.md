---
title: "Потоки и async: продвинутая теория"
lang: ru
track: wpf
kind: module
doc: advanced
slug: 13-threading-and-async
part: 2
tags: [wpf, dispatcher, async-await, cancellation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Потоки и async: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Приоритеты диспетчера

Задачи в очереди имеют приоритет. Блокировка UI-потока задерживает всю очередь, включая таймеры.

`MainWindow.xaml.cs`:

```csharp
using System.Diagnostics;
using System.Windows;
using System.Windows.Threading;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        ContentRendered += (_, _) =>
        {
            var ticks = 0;
            var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(50) };
            timer.Tick += (_, _) => ticks++;
            timer.Start();

            Thread.Sleep(400);
            Console.WriteLine($"after blocking the UI thread: ticks={ticks}");

            Dispatcher.BeginInvoke(() => Console.WriteLine("Background"), DispatcherPriority.Background);
            Dispatcher.BeginInvoke(() => Console.WriteLine("Normal"), DispatcherPriority.Normal);
            Dispatcher.BeginInvoke(() => Console.WriteLine("Send"), DispatcherPriority.Send);
            Console.WriteLine("handler finished");
        };
    }
}
```

```text
after blocking the UI thread: ticks=0
handler finished
Send
Normal
Background
```

За 400 мс блокировки таймер не тикнул ни разу. Поставленные действия выполнились после конца обработчика по убыванию приоритета. `Background` ниже приоритетов ввода и рендера, поэтому им разбивают долгую работу на порции, не теряя отзывчивости.

`DispatcherTimer` тикает в UI-потоке и может опаздывать, если очередь занята; `PeriodicTimer` и `System.Threading.Timer` — для фоновой работы.

## Взаимная блокировка

Синхронное ожидание асинхронного метода в UI-потоке блокирует поток, в который метод хочет вернуться.

`MainWindow.xaml.cs`:

```csharp
using System.Windows;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        ContentRendered += (_, _) =>
        {
            var work = FetchAsync();
            var finished = work.Wait(TimeSpan.FromSeconds(1));
            Console.WriteLine($"blocking wait finished: {finished}");
        };
    }

    private static async Task<int> FetchAsync()
    {
        await Task.Delay(100);
        return 42;
    }
}
```

```text
blocking wait finished: False
```

Задержка 100 мс, а за секунду метод не завершился. С `Wait()` без тайм-аута приложение повисло бы навсегда. Выход — `await` по всей цепочке.

## Лучшие практики

- `ConfigureAwait(false)` — в библиотечном коде, не в коде окна.
- Отменять предыдущий запрос при новом (поиск по мере ввода).
- Асинхронные команды из [CommunityToolkit.Mvvm](../19-application-architecture/basics.ru.md) вместо `async void`.

## Частые ошибки

- ❌ `Dispatcher.Invoke` из фона при ожидании фона в UI — блокировка.
- ❌ Тысячи `InvokeAsync` в секунду — очередь забита.
- ❌ Забытый `timer.Stop()` держит окно в памяти.

## Сравнение с другими треками

Диспетчер WPF похож на [event loop в JavaScript](../../../javascript/overview.ru.md): одна очередь и один поток для интерфейса; в отличие от браузера, у WPF есть приоритеты и доступные фоновые потоки с общей памятью.

## Связанные материалы

- [11 · Списки: фоновые коллекции](../11-items-and-collections/advanced.ru.md)

## Источники

- [DispatcherPriority](https://learn.microsoft.com/en-us/dotnet/api/system.windows.threading.dispatcherpriority)
- [DispatcherTimer](https://learn.microsoft.com/en-us/dotnet/api/system.windows.threading.dispatchertimer)
