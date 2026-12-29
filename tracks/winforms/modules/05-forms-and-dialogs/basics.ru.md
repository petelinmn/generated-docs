---
title: "Окна и диалоги: базовая теория"
lang: ru
track: winforms
kind: module
doc: basics
slug: 05-forms-and-dialogs
part: 1
tags: [winforms, modal-dialog, dialogresult, owner, taskdialog]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Окна и диалоги: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [01 · Первое приложение](../01-first-app/basics.ru.md), [04 · Списки и ввод](../04-lists-and-input/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

В **OrderDesk** есть список заказов и поля ввода. Теперь новый заказ нужно вводить в отдельном окне: открыть, заполнить, нажать OK или передумать. После модуля можно открыть окно правильным способом, получить из него данные и не оставить за собой неосвобождённых форм.

## Подготовка

Проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка): `Program.cs` остаётся, меняется только `MainForm.cs`.

## Модальные и немодальные окна

**Модальное** окно не даёт работать с остальными, пока его не закроют, — как вопрос кассира «пакет нужен?». **Немодальное** живёт рядом с главным: окно поиска, палитра инструментов.

```mermaid
sequenceDiagram
    participant M as MainForm
    participant D as OrderDialog
    M->>D: ShowDialog(this)
    Note over M: the method waits
    D-->>M: DialogResult.OK or Cancel
    M->>D: read Customer
    M->>D: Dispose (using)
```

`ShowDialog` возвращает управление только после закрытия диалога, но окно приложения не зависает: внутри крутится вложенный [цикл сообщений](../01-first-app/basics.ru.md).

## Диалог ввода заказа

`MainForm.cs`:

```csharp
namespace OrderDesk;

public sealed class OrderDialog : Form
{
    private readonly TextBox _customer = new() { Location = new Point(12, 12), Width = 200 };

    public OrderDialog()
    {
        Text = "New order";
        ClientSize = new Size(224, 80);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;

        var ok = new Button { Text = "OK", Location = new Point(56, 45), DialogResult = DialogResult.OK };
        var cancel = new Button { Text = "Cancel", Location = new Point(137, 45), DialogResult = DialogResult.Cancel };
        Controls.AddRange(_customer, ok, cancel);
        AcceptButton = ok;
        CancelButton = cancel;
    }

    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public string Customer
    {
        get => _customer.Text;
        set => _customer.Text = value;
    }

    // Stands in for the user: fills the box and presses a button once the dialog is open.
    public void Simulate(string customer, bool accept) => Shown += (_, _) => BeginInvoke(() =>
    {
        Customer = customer;
        ((Button)(accept ? AcceptButton! : CancelButton!)).PerformClick();
    });
}

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";

        Shown += (_, _) =>
        {
            Ask("Anna", accept: true);
            Ask("Boris", accept: false);
        };
    }

    private void Ask(string typed, bool accept)
    {
        using var dialog = new OrderDialog();
        dialog.Simulate(typed, accept);
        Console.WriteLine("before ShowDialog");
        var result = dialog.ShowDialog(this);
        Console.WriteLine($"after ShowDialog: {result}, customer={dialog.Customer}, disposed={dialog.IsDisposed}");
    }
}
```

Метод `Simulate` заменяет пользователя: заполняет поле и нажимает кнопку, когда диалог открылся. В настоящем приложении его нет.

```text
before ShowDialog
after ShowDialog: OK, customer=Anna, disposed=False
before ShowDialog
after ShowDialog: Cancel, customer=Boris, disposed=False
```

- Между двумя строками программа стояла внутри `ShowDialog`.
- Кнопке задан `DialogResult`: щелчок записывает его в форму и закрывает диалог, обработчик не нужен.
- Данные читаются после закрытия: объект формы ещё жив, `disposed=False`. Освобождает его `using`.
- `AcceptButton` и `CancelButton` — это кнопки, которые «нажимают» Enter и Esc.
- Атрибут `DesignerSerializationVisibility` говорит дизайнеру, что свойство не нужно записывать в `Designer.cs`. Начиная с .NET 9 публичное свойство формы или элемента без такой настройки — ошибка компиляции `WFO1000`.

## Передача данных между окнами

Данные передают в диалог свойствами или параметрами конструктора, а забирают свойствами после `OK`. Диалог не должен сам искать главную форму и менять её элементы: тогда его нельзя использовать где-то ещё и трудно проверить.

## Когда использовать

| Способ | Подходит | Не подходит |
|---|---|---|
| `ShowDialog` | подтверждение, ввод перед действием | справочное окно, которое держат открытым |
| `Show` | поиск, инспектор, второй документ | вопрос, без ответа на который нельзя продолжать |
| панель или вкладка в той же форме | частое редактирование без смены окна | редкое самостоятельное действие |

## Попробуйте сами

<details><summary>Убрать <code>DialogResult</code> у кнопки OK. Что произойдёт при щелчке?</summary>

Диалог не закроется: нужен обработчик, присваивающий `DialogResult` форме.

</details>

<details><summary>Закрыть диалог крестиком. Что вернёт <code>ShowDialog</code>?</summary>

`DialogResult.Cancel`.

</details>

<details><summary>Убрать <code>using</code>. Что изменится для пользователя?</summary>

На вид ничего, но каждое открытие оставляет форму с ресурсами до сборки мусора.

</details>

## Ошибки новичка

- ❌ `new OrderDialog().ShowDialog()` без `using` → ✅ `using var dialog = …`.
- ❌ Читать данные, не проверив `DialogResult.OK` → ✅ сначала результат.
- ❌ `ShowDialog()` без владельца → ✅ `ShowDialog(this)`: диалог не потеряется за окном.

## Итоги

- `ShowDialog` ждёт ответа, `Show` — нет.
- Результат — `DialogResult`, данные — свойства формы.
- Модальную форму освобождают через `using`.
- Публичным свойствам форм задают `DesignerSerializationVisibility`.

**Дальше:** переносить значения между полями и объектом заказа вручную утомительно. Это делает [06 · Привязка данных](../06-data-binding/basics.ru.md).

## Связанные материалы

- [WPF: окна и диалоги](../../../wpf/modules/14-windows-navigation-dialogs/basics.ru.md)

## Источники

- [CommonDialog](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.commondialog)
- [Form.ShowDialog](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.form.showdialog)
- [WFO1000](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/compiler-messages/wfo1000)
