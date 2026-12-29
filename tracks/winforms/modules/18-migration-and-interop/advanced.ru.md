---
title: "Миграция и интероп: продвинутая теория"
lang: ru
track: winforms
kind: module
doc: advanced
slug: 18-migration-and-interop
part: 3
tags: [winforms, migration, pinvoke, wndproc, elementhost]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Миграция и интероп: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## WPF внутри WinForms

`ElementHost` — элемент WinForms, внутри которого живёт дерево WPF. В проект добавляют `<UseWPF>true</UseWPF>`. Обратное направление — `WindowsFormsHost` в WPF.

`MainForm.cs`:

```csharp
using System.Windows.Forms.Integration;
using Wpf = System.Windows.Controls;

namespace OrderDesk;

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        var slider = new Wpf.Slider { Minimum = 0, Maximum = 100 };
        var host = new ElementHost { Dock = DockStyle.Top, Height = 40, Child = slider };
        var label = new Label { Dock = DockStyle.Top };
        Controls.Add(label);
        Controls.Add(host);

        slider.ValueChanged += (_, e) => label.Text = $"Discount: {e.NewValue:0}%";

        Shown += (_, _) =>
        {
            slider.Value = 15;
            Console.WriteLine(label.Text);
            Console.WriteLine($"host is a WinForms control: {host is Control}");
        };
    }
}
```

```text
Discount: 15%
host is a WinForms control: True
```

- Событие WPF меняет элемент WinForms без переходов между потоками: оба живут в одном UI-потоке.
- Псевдоним `Wpf = System.Windows.Controls` разводит одноимённые `Button`, `Label` и другие типы.

## Переход с .NET Framework

1. Перевести проект на SDK-формат с `<UseWindowsForms>true</UseWindowsForms>`, пакеты — в `PackageReference`.
2. Сменить `TargetFramework` на `net10.0-windows`.
3. Заменить то, чего больше нет: часть старых элементов (`DataGrid`, `ContextMenu`, `MainMenu`, `ToolBar`, `StatusBar`), `BinaryFormatter`, AppDomain, Remoting.
4. Проверить внешние компоненты и ActiveX.
5. Открыть каждую форму в дизайнере и проверить масштабирование: шрифт по умолчанию стал другим.

## Буфер обмена без BinaryFormatter

`BinaryFormatter` выполнял произвольный код при чтении чужих данных, и в .NET 9 его удалили. Для своих типов в .NET 10 кладут JSON и читают типизированно.

`MainForm.cs`:

```csharp
using System.Text.Json;

namespace OrderDesk;

public class MainForm : Form
{
    private sealed record Order(int Id, string Customer);

    public MainForm()
    {
        Text = "Order desk";
        Shown += (_, _) =>
        {
            var data = new DataObject();
            data.SetDataAsJson("OrderDesk.Order", new Order(42, "Anna"));
            Console.WriteLine($"has format: {data.GetDataPresent("OrderDesk.Order")}");
            var found = data.TryGetData<Order>("OrderDesk.Order", out var order);
            Console.WriteLine($"read back: {found}, {order}");
        };
    }
}
```

```text
has format: True
read back: True, Order { Id = 42, Customer = Anna }
```

Пример работает с `DataObject` напрямую и не трогает буфер пользователя; `Clipboard.SetDataAsJson` и `Clipboard.TryGetData` делают то же с настоящим буфером.

## Лучшие практики

- Сначала переносить без переделки интерфейса, потом улучшать.
- Объявления P/Invoke держать в одном классе.
- Данные извне (буфер, сообщения) проверять.

## Частые ошибки

- ❌ Одновременно менять фреймворк, архитектуру и интерфейс.
- ❌ Сохранять дескриптор окна, не учитывая пересоздание (`RecreatingHandle`).
- ❌ Немодальное окно WPF из WinForms без настройки клавиатуры (`ElementHost.EnableModelessKeyboardInterop`).

## Сравнение с другими треками

Переписать на [WPF](../../../wpf/overview.ru.md) или на веб — отдельный проект. Гибрид через `ElementHost` позволяет переносить по одной панели.

## Связанные материалы

- [17 · Настройки и развёртывание](../17-settings-and-deployment/basics.ru.md)

## Источники

- [ElementHost](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.integration.elementhost)
- [Migrate from .NET Framework](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/migration/)
- [BinaryFormatter removal](https://learn.microsoft.com/en-us/dotnet/standard/serialization/binaryformatter-migration-guide/)
