---
title: "Deployment and interop: advanced"
lang: en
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

# Deployment and interop: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## The window handle and Win32

WPF draws the whole window itself, but it is still an ordinary Windows window with an `HWND` handle. Through it you call Win32 functions and receive messages.

For `LibraryImport` add `<AllowUnsafeBlocks>true</AllowUnsafeBlocks>` to the project.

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

In the constructor there is no handle yet; it appears by `SourceInitialized`. `AddHook` intercepts window messages — the way to handle what WPF has no event for.

## Windows Forms inside WPF

An existing WinForms control goes into a `WindowsFormsHost`. Enable both platforms in the project and remove the extra implicit `using`s: otherwise `Application` becomes ambiguous.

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

The embedded control has its own `HWND`, so it always lies above WPF content in its area (the "airspace" problem): no translucent panel can cover it and it cannot be rotated. The opposite direction is `ElementHost`.

## Best practices

- Keep interop in separate classes.
- Prefer `LibraryImport` over `DllImport`.
- Test on monitors with different scaling: Win32 coordinates are physical pixels, WPF uses [device-independent units](../03-layout/basics.en.md).

## Common mistakes

- ❌ Taking `Handle` in the constructor.
- ❌ Drawing over a `WindowsFormsHost`.
- ❌ An `x86` native library in an `x64` application.

## Comparison with other tracks

Server applications ship differently — as a container image ([Docker](../../../docker/overview.en.md)); a desktop application is delivered by an installer.

## Related materials

- [14 · Windows and dialogs](../14-windows-navigation-dialogs/expert.en.md)

## Sources

- [WPF and Win32 interoperation](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/wpf-and-win32-interoperation)
- [Hosting a Windows Forms control in WPF](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/walkthrough-hosting-a-windows-forms-control-in-wpf)
