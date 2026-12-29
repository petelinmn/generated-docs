---
title: "DPI и темы оформления: продвинутая теория"
lang: ru
track: winforms
kind: module
doc: advanced
slug: 13-dpi-and-theming
part: 2
tags: [winforms, high-dpi, autoscale, dark-mode, theming]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# DPI и темы оформления: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Смена DPI на ходу

В режиме `PerMonitorV2` при переносе окна на монитор с другим масштабом форма получает `DpiChanged` с новым значением. Стандартные элементы WinForms масштабирует сам; кэшированные шрифты, значки и картинки пересоздают вручную.

```csharp
DpiChanged += (_, e) =>
{
    var icon = LogicalToDeviceUnits(new Size(16, 16));
    toolStrip.ImageScalingSize = icon;
    Invalidate(true);
};
```

## Свои цвета в двух темах

Фирменные и смысловые цвета (ошибка, предупреждение) выбирают в зависимости от `Application.IsDarkModeEnabled` и держат в одном месте.

```csharp
static class Theme
{
    public static Color Highlight =>
        Application.IsDarkModeEnabled ? Color.FromArgb(80, 70, 20) : Color.LightYellow;
}
```

## Лучшие практики

- `TableLayoutPanel` и `AutoSize` вместо координат.
- Значки нескольких размеров или векторные.
- Новые элементы после загрузки создавать с `LogicalToDeviceUnits`.
- Проверять 100, 150, 200 % и обе темы.

## Частые ошибки

- ❌ Разные `AutoScaleMode` у форм и пользовательских элементов.
- ❌ Позиции, посчитанные в пикселях при запуске и не обновляемые.
- ❌ Чёрные значки на тёмном фоне.

## Сравнение с другими треками

WPF измеряет всё в независимых от устройства единицах, и масштаб получается сам. В WinForms координаты — физические пиксели, которые пересчитывают.

## Связанные материалы

- [11 · Свои элементы управления](../11-custom-controls/basics.ru.md)

## Источники

- [Form.DpiChanged](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.form.dpichanged)
- [Control.LogicalToDeviceUnits](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.control.logicaltodeviceunits)
