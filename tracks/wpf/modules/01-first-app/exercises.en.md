---
title: "Exercises: first application"
lang: en
track: wpf
kind: module
doc: exercises
slug: 01-first-app
part: 1
tags: [wpf, application-lifecycle, window, dispatcher, ui-thread]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Exercises: first application

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers. The base is the `OrderDesk` project from the [basics](basics.en.md#preparation).

## 1. 🟢 Ask on closing

**Task:** a button marks the order as changed; closing with changes shows a question, and answering "No" keeps the window open.

**Expected result:**

```text
Edit -> close -> No: window stays; close -> Yes: window closes
```

<details><summary>Hint</summary>

The `Closing` event and `e.Cancel`. `using System.ComponentModel` is needed.

</details>

<details><summary>Solution</summary>

```csharp
private void OnClosing(object? sender, CancelEventArgs e)
{
    if (!_hasUnsavedChanges)
    {
        return;
    }

    MessageBoxResult answer = MessageBox.Show(
        this, "Discard unsaved changes?", "Order desk", MessageBoxButton.YesNo, MessageBoxImage.Warning);
    e.Cancel = answer != MessageBoxResult.Yes;
}
```

`MessageBox.Show` runs a nested message loop and returns the answer synchronously, so `e.Cancel` is set before the handler ends.

</details>

## 2. 🟡 Import with a progress bar

**Task:** an import of five 100 ms steps must not freeze the window; `ProgressBar x:Name="Progress" Maximum="5"` shows the progress, the `ImportButton` button is disabled while working.

**Expected result:**

```text
Done, progress = 5
```

<details><summary>Hint</summary>

`Task.Run` and a `Progress<T>` created on the UI thread.

</details>

<details><summary>Solution</summary>

```csharp
private async void OnImportClick(object sender, RoutedEventArgs e)
{
    ImportButton.IsEnabled = false;
    var progress = new Progress<int>(done => Progress.Value = done); // captures the UI context
    await Task.Run(() => Import(progress));
    ImportButton.IsEnabled = true;
    Console.WriteLine($"Done, progress = {Progress.Value}");
}

private static void Import(IProgress<int> progress)
{
    for (int i = 1; i <= 5; i++)
    {
        Thread.Sleep(100); // stands for slow synchronous work
        progress.Report(i);
    }
}
```

`Progress<T>` captures the synchronization context on creation and calls the lambda on the UI thread.

</details>

## 3. 🔴 Single instance

**Task:** a second launch must report it and exit with code 1 without creating a window; the first command line argument is a customer filter. Remove `StartupUri` from `App.xaml`.

**Expected result:**

```text
first:  Started, customer filter: Anna
second: Already running, exiting
```

<details><summary>Hint</summary>

A named `Mutex` and its `createdNew` parameter. Keep the mutex reference in a field.

</details>

<details><summary>Solution</summary>

```csharp
private Mutex? _instanceLock;

protected override void OnStartup(StartupEventArgs e)
{
    _instanceLock = new Mutex(initiallyOwned: true, @"Local\OrderDesk.SingleInstance", out bool isFirst);
    if (!isFirst)
    {
        Console.WriteLine("Already running, exiting");
        Shutdown(1);
        return;
    }

    string customer = e.Args.Length > 0 ? e.Args[0] : "(any)";
    Console.WriteLine($"Started, customer filter: {customer}");
    base.OnStartup(e);
    new MainWindow().Show();
}
```

The mutex lives as long as the process; the window is created in code only in the first instance.

</details>

