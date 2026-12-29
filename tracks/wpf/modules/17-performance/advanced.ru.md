---
title: "Производительность: продвинутая теория"
lang: ru
track: wpf
kind: module
doc: advanced
slug: 17-performance
part: 3
tags: [wpf, performance, memory-leak, virtualization, freezable]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Производительность: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Заморозка

Объекты [`Freezable`](../07-dependency-properties/advanced.ru.md) (кисти, перья, геометрии, изображения) после `Freeze()` неизменяемы: WPF не следит за их изменениями, и ими можно пользоваться из любого потока.

`MainWindow.xaml.cs`:

```csharp
using System.Windows;
using System.Windows.Media;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        ContentRendered += async (_, _) =>
        {
            var plain = new SolidColorBrush(Colors.Red);
            var frozen = new SolidColorBrush(Colors.Red);
            frozen.Freeze();

            foreach (var (name, brush) in new[] { ("plain", plain), ("frozen", frozen) })
            {
                var result = await Task.Run(() =>
                {
                    try { return brush.Color.ToString(); }
                    catch (InvalidOperationException e) { return e.GetType().Name; }
                });
                Console.WriteLine($"{name,-6} read from another thread: {result}");
            }

            Console.WriteLine($"render tier: {RenderCapability.Tier >> 16}");
        };
    }
}
```

```text
plain  read from another thread: InvalidOperationException
frozen read from another thread: #FFFF0000
render tier: 2
```

Незамороженная кисть принадлежит потоку, где создана. `render tier: 2` — полное аппаратное ускорение на машине, где запускался пример.

## Компоновка и визуальное дерево

- Каждый лишний уровень — это лишние `Measure` и `Arrange`; в шаблонах строк это умножается на число строк.
- `Canvas` дешевле `Grid`, но сам ничего не считает.
- `Visibility.Collapsed` исключает из компоновки, `Hidden` — нет.
- Изменения `RenderTransform` и `Opacity` не запускают компоновку.
- `UpdateLayout()` в цикле заставляет считать компоновку каждый раз.

## Как измерять

Профилировщик производительности Visual Studio (CPU, память, дерево объектов), `dotnet-counters` и `dotnet-gcdump` для памяти работающего процесса, XAML-инструменты отладчика (Live Visual Tree). Утечку ищут так: открыть и закрыть окно несколько раз, снять два дампа и смотреть, кто держит лишние экземпляры.

> ⚠️ Проверить: названия инструментов и пунктов меню профилировщика зависят от установленной версии Visual Studio; здесь они не запускались.

## Запуск приложения

Ускоряют отложенной загрузкой: показать окно, а данные получить после. `ReadyToRun` при публикации сокращает время компиляции на лету ([развёртывание](../20-deployment-and-interop/basics.ru.md)).

## Лучшие практики

- Замораживать ресурсы, созданные в коде.
- Подписки снимать симметрично.
- Проверять утечки тестом со `WeakReference`.

## Частые ошибки

- ❌ Отключать виртуализацию ради `ScrollViewer`.
- ❌ Загружать фото 4000 px для миниатюры.
- ❌ Отписка только в `Unloaded`, хотя элемент загружается повторно — подписывать тогда в `Loaded`.

## Сравнение с другими треками

Те же утечки через события разобраны в [C#](../../../csharp/overview.ru.md): WPF добавляет к ним дескрипторы и привязки.

## Связанные материалы

- [16 · Графика и анимация](../16-graphics-and-animation/advanced.ru.md)

## Источники

- [Optimizing WPF application performance](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/optimizing-wpf-application-performance)
- [Freezable objects overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/freezable-objects-overview)
