---
title: "Производительность и ресурсы: базовая теория"
lang: ru
track: winforms
kind: module
doc: basics
slug: 16-performance-and-resources
part: 3
tags: [winforms, performance, memory-leak, idisposable, gdi-objects]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Производительность и ресурсы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [02 · Элементы и события](../02-controls-and-events/basics.ru.md), [05 · Окна и диалоги](../05-forms-and-dialogs/basics.ru.md) · **Время:** ~45 мин

## О чём этот модуль

Операторы **OrderDesk** жалуются: к вечеру приложение тормозит. Карточки заказов открываются сотни раз за день, и каждая что-то после себя оставляет. После модуля можно найти и не допускать самые частые утечки WinForms.

## Подготовка

Проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка): `Program.cs` остаётся, меняется только `MainForm.cs`.

## Два вида ресурсов

Память управляемых объектов освобождает **сборщик мусора** — но только тех, на которые никто не ссылается. Окна, шрифты и картинки Windows — **неуправляемые ресурсы**: их освобождают вызовом `Dispose`.

```mermaid
flowchart LR
    S["static event"] -->|delegate| F["closed CardForm"]
    F --> C["its controls and data"]
```

Пока издатель жив и хранит делегат, закрытая форма остаётся в памяти — как подписка на газету, которую не отменили после переезда.

## Утечка через событие

`MainForm.cs`:

```csharp
using System.Runtime.CompilerServices;

namespace OrderDesk;

public static class Prices
{
    public static event EventHandler? Changed;
    public static void Raise() => Changed?.Invoke(null, EventArgs.Empty);
}

public sealed class CardForm : Form
{
    public static int Handled;

    public CardForm(bool unsubscribe)
    {
        ShowInTaskbar = false;
        Prices.Changed += OnPricesChanged;
        if (unsubscribe)
            FormClosed += (_, _) => Prices.Changed -= OnPricesChanged;
    }

    private void OnPricesChanged(object? sender, EventArgs e) => Handled++;
}

public class MainForm : Form
{
    // A separate method, so no local variable keeps the form alive.
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference OpenAndClose(bool unsubscribe)
    {
        var card = new CardForm(unsubscribe);
        card.Show();
        card.Close();
        return new WeakReference(card);
    }

    public MainForm()
    {
        Text = "Order desk";
        Shown += async (_, _) =>
        {
            var leaked = OpenAndClose(unsubscribe: false);
            var clean = OpenAndClose(unsubscribe: true);
            await Task.Delay(200);
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            Console.WriteLine($"not unsubscribed: alive={leaked.IsAlive}");
            Console.WriteLine($"unsubscribed: alive={clean.IsAlive}");
            Prices.Raise();
            Console.WriteLine($"handlers still running in closed forms: {CardForm.Handled}");
        };
    }
}
```

```text
not unsubscribed: alive=True
unsubscribed: alive=False
handlers still running in closed forms: 1
```

- Обе формы закрыты и освобождены. Но подписанная на статическое событие осталась в памяти.
- Отписка в `FormClosed` позволила сборщику удалить вторую форму.
- `Dispose` от этого не спасает: обработчик забытой формы продолжает выполняться при каждом событии.
- `WeakReference` и `GC.Collect` здесь нужны только для проверки; в приложении сборку вручную не вызывают.

## Когда использовать

| Подписка | Отписываться |
|---|---|
| на свой дочерний элемент | не нужно: умирают вместе |
| на статическое событие, службу-синглтон, `SystemEvents` | обязательно |
| дочернего окна на главную форму | при закрытии дочернего |
| таймер формы | остановить и освободить вместе с формой |

## Попробуйте сами

<details><summary>Вызвать <code>OpenAndClose(false)</code> десять раз и один раз <code>Raise</code>. Что напечатает счётчик?</summary>

Счётчик вырастет на 10: все забытые формы живы и обрабатывают событие.

</details>

<details><summary>Заменить статическое событие обычным событием главной формы. Что изменится, пока она открыта?</summary>

Ничего: главная форма живёт всё время работы, и дочерние так же удерживаются.

</details>

## Ошибки новичка

- ❌ Подписаться на `SystemEvents` и не отписаться → ✅ отписка в `FormClosed`.
- ❌ `Controls.Clear()` → ✅ освобождать убираемые элементы.
- ❌ `new Font` на каждое обновление → ✅ создать один раз.

## Итоги

- Издатель удерживает подписчика.
- `Dispose` освобождает окна, но не снимает подписки на чужие события.
- Отписываются там, где форма закрывается.

**Дальше:** где приложению хранить размер окна и настройки и как доставить его пользователю — [17 · Настройки и развёртывание](../17-settings-and-deployment/basics.ru.md).

## Связанные материалы

- [02 · Элементы и события](../02-controls-and-events/advanced.ru.md)
- [C#: память и сборщик мусора](../../../csharp/modules/12-memory-and-gc/basics.ru.md)

## Источники

- [Garbage collection fundamentals](https://learn.microsoft.com/en-us/dotnet/standard/garbage-collection/fundamentals)
- [SystemEvents](https://learn.microsoft.com/en-us/dotnet/api/microsoft.win32.systemevents)
