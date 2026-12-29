---
title: "Развёртывание и интероп: продвинутая теория"
lang: ru
track: wpf
kind: module
doc: advanced
slug: 20-deployment-and-interop
part: 3
tags: [wpf, deployment, publish, interop, win32, winforms]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Развёртывание и интероп: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Дескриптор окна и Win32

WPF рисует всё окно сам, но окно остаётся обычным окном Windows с дескриптором `HWND`. Через него вызывают функции Win32 и получают сообщения.

В проект для `LibraryImport` добавляют `<AllowUnsafeBlocks>true</AllowUnsafeBlocks>`.

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <TextBlock x:Name="Info" Text="interop" />
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Interop;

namespace OrderDesk;

public partial class MainWindow : Window
{
    [LibraryImport("user32.dll", EntryPoint = "GetWindowTextW", StringMarshalling = StringMarshalling.Utf16)]
    private static partial int GetWindowText(IntPtr window, [Out] char[] text, int count);

    public MainWindow()
    {
        InitializeComponent();
        var helper = new WindowInteropHelper(this);
        Console.WriteLine($"constructor:       handle created = {helper.Handle != IntPtr.Zero}");
        SourceInitialized += (_, _) =>
        {
            var buffer = new char[64];
            var length = GetWindowText(helper.Handle, buffer, buffer.Length);
            Console.WriteLine($"SourceInitialized: handle created = {helper.Handle != IntPtr.Zero}");
            Console.WriteLine($"Win32 sees title:  {new string(buffer, 0, length)}");
            HwndSource.FromHwnd(helper.Handle).AddHook(WndProc);
        };
        ContentRendered += (_, _) => Close();
    }

    private IntPtr WndProc(IntPtr window, int message, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        const int WmClose = 0x0010;
        if (message == WmClose)
            Console.WriteLine("hook: WM_CLOSE");
        return IntPtr.Zero;
    }
}
```

```text
constructor:       handle created = False
SourceInitialized: handle created = True
Win32 sees title:  Order desk
hook: WM_CLOSE
```

В конструкторе дескриптора ещё нет; он появляется к `SourceInitialized`. `AddHook` перехватывает сообщения окна — так обрабатывают то, для чего в WPF нет события.

## Windows Forms внутри WPF

Готовый элемент WinForms помещают в `WindowsFormsHost`. В проекте включают обе платформы и убирают лишние неявные `using`: иначе `Application` становится неоднозначным именем.

```xml
<PropertyGroup>
  <UseWPF>true</UseWPF>
  <UseWindowsForms>true</UseWindowsForms>
</PropertyGroup>
<ItemGroup>
  <Using Remove="System.Windows.Forms" />
  <Using Remove="System.Drawing" />
</ItemGroup>
```

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <StackPanel>
        <WindowsFormsHost x:Name="Host" Height="30" />
    </StackPanel>
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.Windows;
using Forms = System.Windows.Forms;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        var legacy = new Forms.MaskedTextBox("00-000") { Text = "12345" };
        Host.Child = legacy;
        ContentRendered += (_, _) =>
            Console.WriteLine($"{legacy.GetType().Name}: {legacy.Text}, has handle={legacy.IsHandleCreated}");
    }
}
```

```text
MaskedTextBox: 12-345, has handle=True
```

У встроенного элемента свой `HWND`, поэтому он всегда поверх содержимого WPF в своей области (проблема «airspace»): на него не наложить полупрозрачную панель и не повернуть его. В обратную сторону работает `ElementHost`.

## Лучшие практики

- Интероп держать в отдельных классах.
- Предпочитать `LibraryImport` вместо `DllImport`.
- Проверять на мониторах с разным масштабом: координаты Win32 — в физических пикселях, WPF — в [независимых единицах](../03-layout/basics.ru.md).

## Частые ошибки

- ❌ Взять `Handle` в конструкторе.
- ❌ Рисовать поверх `WindowsFormsHost`.
- ❌ Сборка `x86`-библиотеки в `x64`-приложении.

## Сравнение с другими треками

Распространение серверных приложений устроено иначе — образом контейнера ([Docker](../../../docker/overview.ru.md)); настольное приложение доставляют установщиком.

## Связанные материалы

- [14 · Окна и диалоги](../14-windows-navigation-dialogs/expert.ru.md)

## Источники

- [WPF and Win32 interoperation](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/wpf-and-win32-interoperation)
- [Hosting a Windows Forms control in WPF](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/walkthrough-hosting-a-windows-forms-control-in-wpf)
