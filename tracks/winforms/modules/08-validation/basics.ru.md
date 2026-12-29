---
title: "Проверка ввода: базовая теория"
lang: ru
track: winforms
kind: module
doc: basics
slug: 08-validation
part: 2
tags: [winforms, validation, errorprovider, causesvalidation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Проверка ввода: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [02 · Элементы и события](../02-controls-and-events/basics.ru.md), [05 · Окна и диалоги](../05-forms-and-dialogs/basics.ru.md) · **Время:** ~45 мин

## О чём этот модуль

Заказ без имени клиента или с адресом почты без `@` сохранять нельзя. Оператор **OrderDesk** должен увидеть, что именно не так, не получая окно с ошибкой на каждый чих. После модуля можно проверить поля по одному и всю форму целиком и не запереть пользователя в неверном поле.

## Подготовка

Проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка): `Program.cs` остаётся, меняется только `MainForm.cs`.

## Как устроена проверка

Когда фокус уходит из поля к элементу, у которого `CausesValidation = true`, поле получает `Validating`. Если обработчик ставит `e.Cancel = true`, значение считается неверным; иначе приходит `Validated`.

```mermaid
flowchart LR
    L["leaving the field"] --> V{"Validating: e.Cancel?"}
    V -->|true| S["invalid: ErrorProvider icon"]
    V -->|false| O["Validated"]
```

`ErrorProvider` ставит рядом с элементом мигающий значок с подсказкой. Как пометка карандашом на полях анкеты: заполнять дальше можно, но сдать нельзя.

## Форма с двумя полями

`MainForm.cs`:

```csharp
using System.ComponentModel;

namespace OrderDesk;

public class MainForm : Form
{
    private readonly ErrorProvider _errors = new();

    public MainForm()
    {
        Text = "Order desk";
        ClientSize = new Size(300, 130);
        AutoValidate = AutoValidate.EnableAllowFocusChange;

        var customer = new TextBox { Name = "customer", Location = new Point(12, 12), Width = 200 };
        var email = new TextBox { Name = "email", Location = new Point(12, 46), Width = 200 };
        var save = new Button { Text = "Save", Location = new Point(12, 84) };
        Controls.AddRange(customer, email, save);

        customer.Validating += (s, e) => Check((Control)s!, e, customer.Text.Trim().Length > 0, "Enter a name");
        email.Validating += (s, e) => Check((Control)s!, e, email.Text.Contains('@'), "Enter an e-mail");
        save.Click += (_, _) => Console.WriteLine(ValidateChildren() ? "saved" : "not saved");

        Shown += (_, _) =>
        {
            customer.Focus();
            save.PerformClick();
            customer.Text = "Anna";
            email.Text = "anna@example.com";
            save.PerformClick();
        };
    }

    private void Check(Control control, CancelEventArgs e, bool ok, string message)
    {
        _errors.SetError(control, ok ? "" : message);
        e.Cancel = !ok;
        Console.WriteLine($"  {control.Name}: {(ok ? "ok" : message)}");
    }
}
```

```text
  customer: Enter a name
  customer: Enter a name
  email: Enter an e-mail
not saved
  customer: ok
  customer: ok
  email: ok
saved
  customer: ok
```

- `AutoValidate.EnableAllowFocusChange` разрешает уйти из неверного поля. По умолчанию (`EnablePreventFocusChange`) фокус остаётся в нём.
- `ValidateChildren()` проверяет все дочерние элементы и возвращает `false`, если хотя бы один отменил проверку. `Save` полагается на него.
- Строка `customer` встречается перед `email` дважды: щелчок по кнопке сначала проверяет поле с фокусом, затем `ValidateChildren` — все поля.
- `SetError(control, "")` убирает значок.

## Когда использовать

| Приём | Подходит | Не подходит |
|---|---|---|
| ограничивающий элемент (`NumericUpDown`, `DateTimePicker`) | диапазоны и форматы | правила между полями |
| `Validating` + `ErrorProvider` | проверка на форме | правила, общие для многих форм |
| проверка в модели | общие правила, тесты | подсветка конкретного символа при вводе |
| `MessageBox` | ошибка всей операции | замечания по отдельным полям |

## Попробуйте сами

<details><summary>Убрать строку с <code>AutoValidate</code>. Что изменится при вводе?</summary>

Из пустого поля имени нельзя будет перейти в поле почты.

</details>

<details><summary>Заменить <code>ValidateChildren()</code> на <code>true</code>. Что напечатает первое нажатие?</summary>

«saved», хотя поля пустые: щелчок сам по себе не отменяется неверным полем в режиме <code>EnableAllowFocusChange</code>.

</details>

## Ошибки новичка

- ❌ `MessageBox` в `Validating` → ✅ `ErrorProvider`.
- ❌ Полагаться на то, что пользователь обошёл все поля → ✅ `ValidateChildren` перед сохранением.
- ❌ Проверять в `TextChanged` с отменой ввода → ✅ в `Validating`.

## Итоги

- `Validating` проверяет поле при уходе из него.
- `ErrorProvider` показывает сообщение у поля.
- `ValidateChildren` проверяет форму целиком.
- `AutoValidate` решает, можно ли уйти из неверного поля.

**Дальше:** действия «сохранить», «новый заказ» нужны не только кнопками, но и в меню и по клавишам — [09 · Меню и панели инструментов](../09-menus-and-toolbars/basics.ru.md).

## Связанные материалы

- [06 · Привязка данных](../06-data-binding/basics.ru.md)

## Источники

- [Control.Validating](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.control.validating)
- [ErrorProvider](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.errorprovider)
- [ContainerControl.AutoValidate](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.containercontrol.autovalidate)
