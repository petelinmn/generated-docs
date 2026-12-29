---
title: "Миграция и интероп: базовая теория"
lang: ru
track: winforms
kind: module
doc: basics
slug: 18-migration-and-interop
part: 3
tags: [winforms, migration, pinvoke, wndproc, elementhost]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Миграция и интероп: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [01 · Первое приложение](../01-first-app/basics.ru.md), [10 · Потоки и асинхронность](../10-threading-and-async/basics.ru.md) · **Время:** ~45 мин

## О чём этот модуль

Сканер штрихкодов и соседняя складская программа общаются с **OrderDesk** сообщениями Windows. В WinForms такого события нет. После модуля можно вызвать функцию Windows из C# и принять своё сообщение в форме.

## Подготовка

Проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка). Для атрибута `LibraryImport` в `.csproj` добавляют `<AllowUnsafeBlocks>true</AllowUnsafeBlocks>`.

## Как устроен вызов

**P/Invoke** — объявление в C# функции из нативной DLL: .NET сам преобразует параметры. **Сообщение окна** — пара «номер и два числа», которую Windows кладёт в очередь окна; все сообщения проходят через метод `WndProc`.

```mermaid
flowchart LR
    O["another program"] -->|PostMessage| Q["message queue"] --> L["message loop"] --> W["MainForm.WndProc"]
```

Как почтовый ящик с номером квартиры: письмо опускают снаружи, читает хозяин, когда дойдут руки.

`MainForm.cs`:

```csharp
using System.Runtime.InteropServices;

namespace OrderDesk;

public partial class MainForm : Form
{
    [LibraryImport("user32.dll", EntryPoint = "RegisterWindowMessageW", StringMarshalling = StringMarshalling.Utf16)]
    private static partial uint RegisterWindowMessage(string name);

    [LibraryImport("user32.dll", EntryPoint = "PostMessageW")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool PostMessage(IntPtr window, uint message, IntPtr wParam, IntPtr lParam);

    [LibraryImport("user32.dll")]
    private static partial int GetWindowTextLengthW(IntPtr window);

    private readonly uint _newOrder = RegisterWindowMessage("OrderDesk.NewOrder");

    public MainForm()
    {
        Text = "Order desk";
        Shown += (_, _) =>
        {
            Console.WriteLine($"registered message id in range: {_newOrder is >= 0xC000 and <= 0xFFFF}");
            Console.WriteLine($"title length from Win32: {GetWindowTextLengthW(Handle)}");
            Console.WriteLine($"posted: {PostMessage(Handle, _newOrder, 42, 0)}");
            Console.WriteLine("after PostMessage");
        };
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == (int)_newOrder)
        {
            Console.WriteLine($"WndProc: new order {m.WParam}");
            return;
        }
        base.WndProc(ref m);
    }
}
```

```text
registered message id in range: True
title length from Win32: 10
posted: True
after PostMessage
WndProc: new order 42
```

- `LibraryImport` — генератор кода: преобразование параметров видно на этапе компиляции. Старый способ — `DllImport`.
- `RegisterWindowMessage` даёт номер из диапазона `0xC000–0xFFFF`, одинаковый у всех программ, назвавших ту же строку.
- `PostMessage` только ставит сообщение в очередь: строка «after PostMessage» напечатана раньше, чем сработал `WndProc`.
- Своё сообщение обработано без вызова `base`; все остальные обязательно передаются в `base.WndProc`.

## Когда использовать

| Задача | Сначала | Если не хватает |
|---|---|---|
| поведение окна | свойства `Form` | `CreateParams`, `WndProc` |
| сочетания клавиш | `ShortcutKeys`, `ProcessCmdKey` | глобальный `RegisterHotKey` |
| обмен между программами | файлы, именованные каналы, HTTP | сообщения окна |

## Попробуйте сами

<details><summary>Заменить <code>PostMessage</code> на <code>SendMessage</code>. Что изменится в порядке строк?</summary>

Строка из <code>WndProc</code> окажется раньше: <code>SendMessage</code> ждёт обработки.

</details>

<details><summary>Убрать вызов <code>base.WndProc</code>. Что станет с окном?</summary>

Оно перестанет рисоваться и реагировать: все системные сообщения теряются, окно может даже не создаться.

</details>

## Ошибки новичка

- ❌ Тяжёлая работа в `WndProc` → ✅ передать дальше и выйти.
- ❌ `int` вместо `IntPtr` для дескрипторов → ✅ `IntPtr`/`nint`.
- ❌ Номер сообщения «с потолка» → ✅ `RegisterWindowMessage`.

## Итоги

- P/Invoke открывает функции Windows.
- `WndProc` — место, где видны сообщения.
- Своё сообщение регистрируют по имени.
- Всё чужое передают в `base`.

**Дальше:** трек закончен. Полезные продолжения — [WPF](../../../wpf/overview.ru.md) и [проектирование ПО](../../../software-design/overview.ru.md).

## Связанные материалы

- [01 · Первое приложение](../01-first-app/expert.ru.md)

## Источники

- [P/Invoke source generation](https://learn.microsoft.com/en-us/dotnet/standard/native-interop/pinvoke-source-generation)
- [Control.WndProc](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.control.wndproc)
