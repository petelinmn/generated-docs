---
title: "DPI и темы оформления: базовая теория"
lang: ru
track: winforms
kind: module
doc: basics
slug: 13-dpi-and-theming
part: 2
tags: [winforms, high-dpi, autoscale, dark-mode, theming]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# DPI и темы оформления: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [03 · Компоновка](../03-layout/basics.ru.md) · **Время:** ~45 мин

## О чём этот модуль

Операторы **OrderDesk** работают на ноутбуках с масштабом 125–150 %, а часть из них включает в Windows тёмную тему. В [модуле 03](../03-layout/basics.ru.md) форма уже растягивается; после этого модуля она ещё правильно выглядит при любом масштабе и в тёмной теме.

## Подготовка

Проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка): `Program.cs` остаётся, меняется только `MainForm.cs`, кроме примера с темой.

## Что такое DPI

**DPI** — число точек на дюйм. 96 DPI — это масштаб 100 %, 120 — 125 %, 144 — 150 %. Приложение, которое не умеет масштабироваться, Windows растягивает как картинку, и текст становится размытым. Приложение, объявившее о поддержке DPI, масштабирует себя само.

```mermaid
flowchart LR
    D["sizes for 96 DPI"] --> A["AutoScaleMode.Dpi"] --> R["pixels of the current screen"]
```

Как выкройка: размеры на ней одни, а ткань режут с учётом коэффициента.

## Масштабирование

`MainForm.cs`:

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    public MainForm()
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96, 96);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "Order desk";
        ClientSize = new Size(400, 200);
        var button = new Button { Text = "Save", Location = new Point(12, 12), Size = new Size(96, 32) };
        Controls.Add(button);
        ResumeLayout(false);

        Shown += (_, _) =>
        {
            var factor = DeviceDpi / 96.0;
            Console.WriteLine($"mode: {Application.HighDpiMode}");
            Console.WriteLine($"DPI: {DeviceDpi}, factor {factor.ToString(System.Globalization.CultureInfo.InvariantCulture)}");
            Console.WriteLine($"button: {button.Width}x{button.Height}");
            Console.WriteLine($"16 logical pixels: {LogicalToDeviceUnits(16)}");
        };
    }
}
```

Вывод получен на экране с масштабом 125 %; на другом масштабе числа будут другими.

```text
mode: SystemAware
DPI: 120, factor 1.25
button: 120x40
16 logical pixels: 20
```

- `AutoScaleDimensions = 96, 96` говорит: размеры в коде рассчитаны на 96 DPI. `ResumeLayout` пересчитывает их. Дизайнер пишет эти строки сам.
- Кнопка 96×32 стала 120×40.
- `LogicalToDeviceUnits` нужен там, где размер вычисляют после загрузки формы: в рисовании, при создании элементов.
- Режим `SystemAware` берёт DPI основного монитора при старте. Задаётся свойством `ApplicationHighDpiMode` в `.csproj`; значение `PerMonitorV2` следит за переносом окна между мониторами.

```xml
<PropertyGroup>
  <ApplicationHighDpiMode>PerMonitorV2</ApplicationHighDpiMode>
</PropertyGroup>
```

## Тёмная тема

`Application.SetColorMode` вызывают до создания форм. `Classic` — светлая, `Dark` — тёмная, `System` — как в Windows.

`Program.cs`:

```csharp
namespace OrderDesk;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.SetColorMode(SystemColorMode.Dark);
        Application.Run(new MainForm());
    }
}
```

`MainForm.cs`:

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        var box = new TextBox { Location = new Point(12, 12) };
        var custom = new Panel { Location = new Point(12, 46), BackColor = Color.White };
        Controls.AddRange(box, custom);

        Shown += (_, _) =>
        {
            Console.WriteLine($"color mode: {Application.ColorMode}, dark: {Application.IsDarkModeEnabled}");
            Console.WriteLine($"window brightness under 0.5: {SystemColors.Window.GetBrightness() < 0.5f}");
            Console.WriteLine($"text box follows the theme: {box.BackColor.GetBrightness() < 0.5f}");
            Console.WriteLine($"explicit White stays: {custom.BackColor.Name}");
        };
    }
}
```

```text
color mode: Dark, dark: True
window brightness under 0.5: True
text box follows the theme: True
explicit White stays: White
```

- Системные цвета и стандартные элементы стали тёмными без единой строки в форме.
- Явно заданный `Color.White` остался белым: жёсткие цвета ломают тему.
- Не все элементы и способы рисования полностью поддерживают тёмную тему — проверять глазами нужно каждую форму.

## Когда использовать

| Настройка | Подходит | Не подходит |
|---|---|---|
| `SystemAware` | один монитор или одинаковый масштаб | мониторы с разным масштабом |
| `PerMonitorV2` | разные мониторы | непроверенная вёрстка с фиксированными пикселями |
| `SystemColorMode.System` | уважать выбор пользователя | неприспособленные фирменные цвета |

## Попробуйте сами

<details><summary>Убрать две строки <code>AutoScale…</code>. Каким станет размер кнопки?</summary>

96×32: пересчёта нет, и на плотном экране кнопка мала относительно текста.

</details>

<details><summary>Задать панели <code>BackColor = SystemColors.Window</code>. Что напечатает тёмный режим?</summary>

Имя цвета будет <code>Window</code>, а сам он тёмным.

</details>

## Ошибки новичка

- ❌ Проверять форму только при 100 % → ✅ ещё при 150 %.
- ❌ `Color.White` и `Color.Black` → ✅ `SystemColors`.
- ❌ `SetColorMode` после создания окон → ✅ до `Application.Run`.

## Итоги

- Размеры задаются для 96 DPI и пересчитываются.
- Режим DPI настраивается в проекте.
- Тёмная тема включается одним вызовом.
- Системные цвета следуют теме, явные — нет.

**Дальше:** формы разрослись, и в них смешались интерфейс и правила. Как их разделить — [14 · Архитектура приложения](../14-application-architecture/basics.ru.md).

## Связанные материалы

- [12 · Рисование GDI+](../12-drawing/basics.ru.md)

## Источники

- [High DPI support](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/high-dpi-support-in-windows-forms)
- [Application.SetColorMode](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.application.setcolormode)
