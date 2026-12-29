---
title: "Архитектура приложения: базовая теория"
lang: ru
track: winforms
kind: module
doc: basics
slug: 14-application-architecture
part: 3
tags: [winforms, mvp, mvvm, dependency-injection, generic-host]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Архитектура приложения: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [06 · Привязка данных](../06-data-binding/basics.ru.md), [C#: интерфейсы](../../../csharp/modules/04-oop-basics/overview.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Форма заказа **OrderDesk** проверяет ввод, считает скидку и пишет в хранилище — всё в обработчике кнопки. Чтобы проверить правило «имя обязательно», приходится открывать окно и щёлкать. После модуля можно вынести правила в класс, который не знает о WinForms.

## Подготовка

Проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка): `Program.cs` остаётся, меняется только `MainForm.cs`.

## MVP

**MVP** (Model–View–Presenter): **View** — форма за интерфейсом, умеет показать и сообщить о действии; **Presenter** — решает, что делать; **Model** — данные и правила. Паттерны с примерами на других языках — в треке [проектирования ПО](../../../software-design/overview.ru.md).

```mermaid
flowchart LR
    V["MainForm : IOrderView"] -->|SaveRequested| P["OrderPresenter"]
    P -->|ShowError, ShowSaved| V
    P --> S["IOrderStore"]
```

Как актёр и суфлёр: форма играет, а что говорить, решает не она.

`MainForm.cs`:

```csharp
namespace OrderDesk;

public interface IOrderView
{
    string Customer { get; }
    event EventHandler? SaveRequested;
    void ShowError(string message);
    void ShowSaved(int count);
}

public interface IOrderStore
{
    int Count { get; }
    void Add(string customer);
}

public sealed class MemoryOrderStore : IOrderStore
{
    private readonly List<string> _orders = [];
    public int Count => _orders.Count;
    public void Add(string customer) => _orders.Add(customer);
}

public sealed class OrderPresenter
{
    public OrderPresenter(IOrderView view, IOrderStore store)
    {
        view.SaveRequested += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(view.Customer))
            {
                view.ShowError("Enter a name");
                return;
            }
            store.Add(view.Customer.Trim());
            view.ShowSaved(store.Count);
        };
    }
}

public class MainForm : Form, IOrderView
{
    private readonly TextBox _customer = new() { Location = new Point(12, 12), Width = 200 };
    private readonly Button _save = new() { Location = new Point(12, 44), Text = "Save" };
    private readonly Label _status = new() { Location = new Point(100, 49), AutoSize = true };

    public MainForm()
    {
        Text = "Order desk";
        Controls.AddRange(_customer, _save, _status);
        _save.Click += (_, _) => SaveRequested?.Invoke(this, EventArgs.Empty);
        _ = new OrderPresenter(this, new MemoryOrderStore());

        Shown += (_, _) =>
        {
            _save.PerformClick();
            Console.WriteLine(_status.Text);
            _customer.Text = "Anna";
            _save.PerformClick();
            Console.WriteLine(_status.Text);
        };
    }

    public string Customer => _customer.Text;
    public event EventHandler? SaveRequested;
    public void ShowError(string message) => _status.Text = message;
    public void ShowSaved(int count) => _status.Text = $"Saved, orders: {count}";
}
```

```text
Enter a name
Saved, orders: 1
```

- `OrderPresenter` не ссылается на WinForms: вместо формы ему можно дать поддельный объект.
- Форма не проверяет имя и не знает о хранилище, кроме строки, где всё соединяется.
- Презентер живёт, пока форма держит подписчика события, поэтому отдельное поле для него не нужно.

## Когда использовать

| Подход | Подходит | Не подходит |
|---|---|---|
| код в форме | утилита, прототип | логика, которую нужно тестировать |
| MVP | существующие приложения WinForms | много полей: интерфейс разрастается |
| MVVM | привязка и команды, общий код с WPF или MAUI | сложное управление элементами напрямую |

## Попробуйте сами

<details><summary>Добавить правило «имя не короче двух букв». Какие классы меняются?</summary>

Только <code>OrderPresenter</code>.

</details>

<details><summary>Заменить <code>MemoryOrderStore</code> на запись в файл. Что менять в презентере?</summary>

Ничего: он зависит от интерфейса.

</details>

## Ошибки новичка

- ❌ Презентер, получающий `TextBox` → ✅ получает строки через интерфейс.
- ❌ Интерфейс с `Button SaveButton` → ✅ событие `SaveRequested`.
- ❌ Разделять слои в утилите на 50 строк → ✅ соразмерять.

## Итоги

- Правила выносят из формы.
- В MVP презентер общается с формой через интерфейс.
- Зависимости передают в конструктор.

**Дальше:** презентер уже можно проверить без окна. Как писать такие тесты и что делать с самими элементами — [15 · Тестирование](../15-testing/basics.ru.md).

## Связанные материалы

- [Проектирование ПО](../../../software-design/overview.ru.md)
- [WPF: MVVM](../../../wpf/modules/06-mvvm-and-commands/basics.ru.md)

## Источники

- [Data binding overview](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/data/overview)
- [Dependency injection in .NET](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection)
