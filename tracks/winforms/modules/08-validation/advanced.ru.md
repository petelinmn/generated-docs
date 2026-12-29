---
title: "Проверка ввода: продвинутая теория"
lang: ru
track: winforms
kind: module
doc: advanced
slug: 08-validation
part: 2
tags: [winforms, validation, errorprovider, causesvalidation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Проверка ввода: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Как не запереть пользователя

При режиме по умолчанию неверное поле держит фокус и не даёт даже закрыть окно. Элементы, которые должны работать всегда (отмена, справка), получают `CausesValidation = false`.

`MainForm.cs`:

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        var name = new TextBox { Name = "name", Location = new Point(12, 12) };
        var help = new Button { Text = "Help", Location = new Point(12, 46) };
        var cancel = new Button { Text = "Cancel", Location = new Point(96, 46), CausesValidation = false };
        Controls.AddRange(name, help, cancel);

        name.Validating += (_, e) =>
        {
            e.Cancel = name.Text.Length == 0;
            Console.WriteLine($"  Validating, cancel={e.Cancel}");
        };
        name.Validated += (_, _) => Console.WriteLine("  Validated");

        Shown += (_, _) =>
        {
            name.Focus();
            Console.WriteLine("focus to Help:");
            Console.WriteLine($"  moved={help.Focus()}, active={ActiveControl!.Name}{ActiveControl!.Text}");
            Console.WriteLine("focus to Cancel:");
            cancel.Focus();
            Console.WriteLine($"  active={ActiveControl!.Text}");
            // An invalid field would not let the form close.
            name.Text = "Anna";
        };
    }
}
```

```text
focus to Help:
  Validating, cancel=True
  moved=False, active=name
focus to Cancel:
  active=Cancel
  Validating, cancel=False
  Validated
```

- На `Help` фокус не перешёл: `Focus()` вернул `False`.
- На `Cancel` перешёл без проверки.
- Последние две строки — проверка уже верного поля перед закрытием: с пустым полем форма не закрылась бы. Чтобы крестик работал всегда, в `FormClosing` ставят `e.Cancel = false`.

## Правила в модели

Если правило нужно нескольким формам или тестам, его держат в модели. `ErrorProvider` умеет читать ошибки из привязанного объекта, реализующего `IDataErrorInfo` или `INotifyDataErrorInfo`: достаточно задать `errors.DataSource = bindingSource`.

## Лучшие практики

- Сообщение говорит, что сделать: «Введите имя», а не «Ошибка».
- Кнопка «Сохранить» остаётся доступной и объясняет, что не так.
- Проверку между полями делают в момент сохранения.
- У `ErrorProvider` выключают мигание: `BlinkStyle = ErrorBlinkStyle.NeverBlink`.

## Частые ошибки

- ❌ Кнопка отмены, которую нельзя нажать из неверного поля.
- ❌ Правила, скопированные в несколько форм.
- ❌ `ValidateChildren` без учёта вложенных контейнеров и скрытых элементов.

## Сравнение с другими треками

В WPF ошибки задаются в модели и привязке, а вид — шаблоном. В WinForms проверка живёт в событиях формы, а вид даёт `ErrorProvider`.

## Связанные материалы

- [14 · Архитектура приложения](../14-application-architecture/basics.ru.md)

## Источники

- [Control.CausesValidation](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.control.causesvalidation)
- [ContainerControl.ValidateChildren](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.containercontrol.validatechildren)
