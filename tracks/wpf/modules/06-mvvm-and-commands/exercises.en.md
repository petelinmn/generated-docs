---
title: "Exercises: MVVM and commands"
lang: en
track: wpf
kind: module
doc: exercises
slug: 06-mvvm-and-commands
part: 1
tags: [wpf, mvvm, icommand, view-model, command]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Exercises: MVVM and commands

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers. The base is the `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation).

## 1. 🟢 An add command

**Task:** the "Add order" button is available only with a non-empty name and clears the box after adding.

**Expected result:**

```text
Empty box: button enabled = False
Typed name: button enabled = True
Added: ORD-1001: Anna
After adding: box "", button enabled = False
```

<details><summary>Hint</summary>

`RelayCommand` + `RaiseCanExecuteChanged`.

</details>

<details><summary>Solution</summary>

```csharp
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace OrderDesk;

public class OrdersViewModel : INotifyPropertyChanged
{
    private string _newCustomer = "";
    private int _lastNumber = 1000;

    public OrdersViewModel() =>
        AddCommand = new RelayCommand(_ => Add(), _ => NewCustomer.Trim().Length > 0);

    public event PropertyChangedEventHandler? PropertyChanged;

    public ObservableCollection<string> Orders { get; } = [];

    public RelayCommand AddCommand { get; }

    public string NewCustomer
    {
        get => _newCustomer;
        set
        {
            _newCustomer = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(NewCustomer)));
            AddCommand.RaiseCanExecuteChanged();
        }
    }

    private void Add()
    {
        Orders.Add($"ORD-{++_lastNumber}: {NewCustomer.Trim()}");
        NewCustomer = "";
    }
}
```

</details>

## 2. 🟡 A check without a window

**Task:** check the view model with a console program.

**Expected result:**

```text
Can add with empty name: False
Orders: ORD-1001: Anna
Name cleared: True
```

<details><summary>Hint</summary>

`CanExecute`, `Execute`.

</details>

<details><summary>Solution</summary>

```csharp
using OrderDesk;

var model = new OrdersViewModel();
Console.WriteLine($"Can add with empty name: {model.AddCommand.CanExecute(null)}");

model.NewCustomer = "  Anna ";
model.AddCommand.Execute(null);

Console.WriteLine($"Orders: {string.Join("; ", model.Orders)}");
Console.WriteLine($"Name cleared: {model.NewCustomer.Length == 0}");
```

</details>

## 3. 🔴 A hotkey

**Task:** the F5 key runs the `RefreshCommand` of the view model.

**Expected result:**

```text
Refresh
```

<details><summary>Hint</summary>

`Window.InputBindings`.

</details>

<details><summary>Solution</summary>

```xml
<Window.InputBindings>
    <KeyBinding Key="F5" Command="{Binding RefreshCommand}" />
</Window.InputBindings>
```

</details>
