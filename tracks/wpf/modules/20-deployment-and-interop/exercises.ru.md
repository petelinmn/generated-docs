---
title: "Упражнения: Развёртывание и интероп"
lang: ru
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

# Упражнения: Развёртывание и интероп

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами. Основа — проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка).

## 1. 🟢 Сравнить публикации

**Задача:** опубликуйте приложение тремя способами и сравните число файлов и размер.

**Ожидаемый результат:** порядок величин как в таблице базового уровня.

<details><summary>Подсказка</summary>

`--self-contained`, `PublishSingleFile`.

</details>

<details><summary>Решение</summary>

```powershell
dotnet publish -c Release --self-contained false -o fd
dotnet publish -c Release -r win-x64 --self-contained -o sc
dotnet publish -c Release -r win-x64 --self-contained -p:PublishSingleFile=true -o single
```

</details>

## 2. 🟡 Дескриптор окна

**Задача:** прочитайте заголовок окна через Win32.

**Ожидаемый результат:**

```text
Win32 sees title:  Order desk
```

<details><summary>Подсказка</summary>

`WindowInteropHelper`, `SourceInitialized`, `LibraryImport`.

</details>

<details><summary>Решение</summary>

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

## 3. 🔴 Элемент WinForms

**Задача:** покажите `MaskedTextBox` в окне WPF.

**Ожидаемый результат:**

```text
MaskedTextBox: 12-345, has handle=True
```

<details><summary>Подсказка</summary>

`WindowsFormsHost`, `Using Remove`.

</details>

<details><summary>Решение</summary>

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
