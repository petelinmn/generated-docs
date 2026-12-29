---
title: "Упражнения: MVVM и команды"
lang: ru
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

# Упражнения: MVVM и команды

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами. Основа — проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка).

## 1. 🟢 Команда добавления

**Задача:** кнопка «Add order» доступна только при непустом имени и очищает поле после добавления.

**Ожидаемый результат:**

```text
Empty box: button enabled = False
Typed name: button enabled = True
Added: ORD-1001: Anna
After adding: box "", button enabled = False
```

<details><summary>Подсказка</summary>

`RelayCommand` + `RaiseCanExecuteChanged`.

</details>

<details><summary>Решение</summary>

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

## 2. 🟡 Проверка без окна

**Задача:** проверьте модель представления консольной программой.

**Ожидаемый результат:**

```text
Can add with empty name: False
Orders: ORD-1001: Anna
Name cleared: True
```

<details><summary>Подсказка</summary>

`CanExecute`, `Execute`.

</details>

<details><summary>Решение</summary>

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

## 3. 🔴 Горячая клавиша

**Задача:** клавиша F5 выполняет команду `RefreshCommand` модели представления.

**Ожидаемый результат:**

```text
Refresh
```

<details><summary>Подсказка</summary>

`Window.InputBindings`.

</details>

<details><summary>Решение</summary>

```xml
<Window.InputBindings>
    <KeyBinding Key="F5" Command="{Binding RefreshCommand}" />
</Window.InputBindings>
```

</details>
