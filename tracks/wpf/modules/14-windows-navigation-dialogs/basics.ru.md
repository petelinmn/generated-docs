---
title: "Окна, навигация и диалоги: базовая теория"
lang: ru
track: wpf
kind: module
doc: basics
slug: 14-windows-navigation-dialogs
part: 2
tags: [wpf, window, dialog, navigation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Окна, навигация и диалоги: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [01 · Первое приложение](../01-first-app/basics.ru.md), [04 · Элементы и содержимое](../04-controls-and-content/basics.ru.md) · **Время:** ~40 мин

## О чём этот модуль

Новый заказ в **OrderDesk** вводят в отдельном окне, и пока оно открыто, главное недоступно. Нужно открыть окно, получить из него ответ «сохранить или отмена» и данные.

## Подготовка

Проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка); добавьте окно `OrderDialog` (`dotnet new wpf-window -n OrderDialog`).

## Модальное окно

`Show()` открывает окно и сразу возвращается. `ShowDialog()` открывает **модальное** окно: остальные окна приложения не принимают ввод, а метод возвращается после закрытия и отдаёт `DialogResult`.

```mermaid
sequenceDiagram
    participant M as MainWindow
    participant D as OrderDialog
    M->>D: ShowDialog()
    D-->>D: user fills the form
    D->>M: DialogResult = true, window closes
    M->>D: read CustomerName
```

`OrderDialog.xaml`:

```xml
<Window x:Class="OrderDesk.OrderDialog"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="Order" SizeToContent="WidthAndHeight" WindowStartupLocation="CenterOwner"
        ShowInTaskbar="False">
    <StackPanel Margin="12" MinWidth="200">
        <TextBox x:Name="Customer" />
        <StackPanel Orientation="Horizontal" HorizontalAlignment="Right" Margin="0,8,0,0">
            <Button x:Name="Ok" Content="OK" IsDefault="True" Click="Ok_Click" MinWidth="70" />
            <Button x:Name="Cancel" Content="Cancel" IsCancel="True" MinWidth="70" Margin="8,0,0,0" />
        </StackPanel>
    </StackPanel>
</Window>
```

`OrderDialog.xaml.cs`:

```csharp
using System.Windows;

namespace OrderDesk;

public partial class OrderDialog : Window
{
    public OrderDialog() => InitializeComponent();

    public string CustomerName => Customer.Text;

    private void Ok_Click(object sender, RoutedEventArgs e) => DialogResult = true;
}
```

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <Button x:Name="Open" Content="Open" />
</Window>
```

Вместо пользователя в примере поле заполняет и кнопку нажимает код через automation peer — объект, через который дикторы и тесты управляют элементом; в настоящем приложении этих строк нет.

`MainWindow.xaml.cs`:

```csharp
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Threading;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        ContentRendered += (_, _) =>
        {
            foreach (var press in new[] { "Ok", "Cancel" })
            {
                var dialog = new OrderDialog { Owner = this };
                // Stands in for the user: fills the box and clicks a button
                dialog.ContentRendered += (_, _) =>
                {
                    ((TextBox)dialog.FindName("Customer")).Text = "Anna";
                    var button = (Button)dialog.FindName(press);
                    var peer = new System.Windows.Automation.Peers.ButtonAutomationPeer(button);
                    ((System.Windows.Automation.Provider.IInvokeProvider)peer
                        .GetPattern(System.Windows.Automation.Peers.PatternInterface.Invoke)).Invoke();
                };
                var result = dialog.ShowDialog();
                Console.WriteLine($"{press}: ShowDialog={result}, name={dialog.CustomerName}");
            }
            Console.WriteLine($"owned windows left: {OwnedWindows.Count}");
        };
    }
}
```

```text
Ok: ShowDialog=True, name=Anna
Cancel: ShowDialog=False, name=Anna
owned windows left: 0
```

- `DialogResult = true` закрывает окно; отдельный `Close()` не нужен.
- `IsCancel="True"` делает кнопку реакцией на Esc и сам закрывает диалог с `false`.
- `IsDefault="True"` — реакция на Enter.
- Свойства закрытого окна читать можно: `CustomerName` доступен после `ShowDialog`, в том числе при отмене, поэтому данные берут только при `true`.
- `Owner` держит диалог поверх главного окна и центрирует по нему (`CenterOwner`).

## Сообщения

Короткий вопрос не требует своего окна:

```csharp
var answer = MessageBox.Show(this, "Delete the order?", "Order desk",
    MessageBoxButton.YesNo, MessageBoxImage.Question);
if (answer == MessageBoxResult.Yes) { /* delete */ }
```

## Когда использовать

| Задача | Средство |
|---|---|
| да/нет, уведомление | `MessageBox` |
| форма, которую нужно закончить прежде | `ShowDialog` |
| независимое окно | `Show` |
| выбор файла или папки | `OpenFileDialog`, `SaveFileDialog`, `OpenFolderDialog` |
| переходы внутри одного окна | смена содержимого или `Frame` с `Page` |

## Попробуйте сами

<details><summary>Вызвать <code>Show()</code> вместо <code>ShowDialog()</code> и нажать OK. Что произойдёт?</summary>

`InvalidOperationException`: `DialogResult` можно задавать только у окна, открытого через `ShowDialog`.

</details>

<details><summary>Почему открытый диалог нельзя открыть повторно тем же объектом?</summary>

Закрытое окно не открывается снова: создают новый экземпляр.

</details>

## Ошибки новичка

- ❌ Диалог без `Owner` → ✅ задавать `Owner`.
- ❌ Брать данные без проверки результата → ✅ только при `true`.
- ❌ Один экземпляр диалога в поле → ✅ новый на каждое открытие.

## Итоги

- `ShowDialog` ждёт закрытия и возвращает `DialogResult`.
- `IsDefault` и `IsCancel` дают Enter и Esc.
- Окно после закрытия повторно не открывается.

**Дальше:** готовые элементы кончились, нужен свой — [15 · Свои элементы](../15-custom-controls/basics.ru.md).

## Связанные материалы

- [Windows Forms: окна и диалоги](../../../winforms/modules/05-forms-and-dialogs/basics.ru.md)
- [06 · MVVM и команды](../06-mvvm-and-commands/basics.ru.md)

## Источники

- [Windows overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/windows/)
- [Window.ShowDialog](https://learn.microsoft.com/en-us/dotnet/api/system.windows.window.showdialog)
