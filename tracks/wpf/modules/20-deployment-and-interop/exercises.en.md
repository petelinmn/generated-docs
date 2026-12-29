---
title: "Exercises: Deployment and interop"
lang: en
track: wpf
kind: module
doc: exercises
slug: 20-deployment-and-interop
part: 3
tags: [wpf, deployment, publish, interop, win32, winforms]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Exercises: Deployment and interop

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers. The base is the `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation).

## 1. 🟢 Compare publishes

**Task:** publish the application three ways and compare file counts and size.

**Expected result:** the orders of magnitude from the basics table.

<details><summary>Hint</summary>

`--self-contained`, `PublishSingleFile`.

</details>

<details><summary>Solution</summary>

```powershell
dotnet publish -c Release --self-contained false -o fd
dotnet publish -c Release -r win-x64 --self-contained -o sc
dotnet publish -c Release -r win-x64 --self-contained -p:PublishSingleFile=true -o single
```

</details>

## 2. 🟡 The window handle

**Task:** read the window title through Win32.

**Expected result:**

```text
Win32 sees title:  Order desk
```

<details><summary>Hint</summary>

`WindowInteropHelper`, `SourceInitialized`, `LibraryImport`.

</details>

<details><summary>Solution</summary>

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

</details>

## 3. 🔴 A WinForms control

**Task:** show a `MaskedTextBox` in a WPF window.

**Expected result:**

```text
MaskedTextBox: 12-345, has handle=True
```

<details><summary>Hint</summary>

`WindowsFormsHost`, `Using Remove`.

</details>

<details><summary>Solution</summary>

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

</details>
