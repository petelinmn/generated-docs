---
title: "Упражнения: первое приложение"
lang: ru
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

# Упражнения: первое приложение

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами. Основа — проект `OrderDesk` из [базовой теории](basics.ru.md#подготовка).

## 1. 🟢 Вопрос при закрытии

**Задача:** кнопка помечает заказ изменённым; при закрытии с изменениями показывается вопрос, и ответ «Нет» оставляет окно открытым.

**Ожидаемый результат:**

```text
Edit -> close -> No: window stays; close -> Yes: window closes
```

<details><summary>Подсказка</summary>

Событие `Closing` и `e.Cancel`. Нужен `using System.ComponentModel`.

</details>

<details><summary>Решение</summary>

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

`MessageBox.Show` запускает вложенный цикл сообщений и возвращает ответ синхронно, поэтому `e.Cancel` устанавливается до конца обработчика.

</details>

## 2. 🟡 Импорт с индикатором

**Задача:** импорт из пяти шагов по 100 мс не должен замораживать окно; `ProgressBar x:Name="Progress" Maximum="5"` показывает ход, кнопка `ImportButton` отключена на время работы.

**Ожидаемый результат:**

```text
Done, progress = 5
```

<details><summary>Подсказка</summary>

`Task.Run` и `Progress<T>`, созданный в потоке интерфейса.

</details>

<details><summary>Решение</summary>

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

`Progress<T>` запоминает контекст синхронизации при создании и вызывает лямбду в потоке интерфейса.

</details>

## 3. 🔴 Один экземпляр

**Задача:** второй запуск должен сообщить об этом и выйти с кодом 1, не создавая окна; первый аргумент командной строки — фильтр по клиенту. Уберите `StartupUri` из `App.xaml`.

**Ожидаемый результат:**

```text
first:  Started, customer filter: Anna
second: Already running, exiting
```

<details><summary>Подсказка</summary>

Именованный `Mutex` и его параметр `createdNew`. Ссылку на мьютекс нужно хранить в поле.

</details>

<details><summary>Решение</summary>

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

Мьютекс живёт вместе с процессом; окно создаётся кодом только в первом экземпляре.

</details>

