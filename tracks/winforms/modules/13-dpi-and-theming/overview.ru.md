---
title: "DPI и темы оформления"
lang: ru
track: winforms
kind: module
doc: overview
slug: 13-dpi-and-theming
part: 2
levels: [1, 2, 3, 4]
tags: [winforms, high-dpi, autoscale, dark-mode, theming]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# DPI и темы оформления

🌐 **Русский** · [English](overview.en.md)

## Коротко

Экраны различаются плотностью пикселей, а пользователи — выбранной темой. WinForms умеет масштабировать форму по DPI и, начиная с .NET 9, включать тёмную тему. Чтобы это работало, размеры и цвета не должны быть прибиты числами.

## Ключевые идеи

- Размеры задают для 96 DPI, `AutoScaleMode.Dpi` пересчитывает их.
- Режим DPI приложения задают до создания окон.
- `LogicalToDeviceUnits` переводит логические пиксели в физические.
- `Application.SetColorMode` включает тёмную тему.
- Цвета берут из `SystemColors`.

## Минимальный пример

```csharp
ApplicationConfiguration.Initialize();
Application.SetColorMode(SystemColorMode.System);
Application.Run(new MainForm());
```

## Когда применять, а когда нет

- ✅ Любое приложение, которое увидят на чужом мониторе.
- ❌ Тёмная тема без проверки своих цветов и картинок.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | масштаб экрана, `AutoScaleMode`, тёмная тема |
| [2. Продвинутая теория](advanced.ru.md) | режимы DPI, `DpiChanged`, свои цвета и рисование |
| [3. Экспертная теория](expert.ru.md) | справочник, подвохи, вопросы |
| 4. Самопроверка | [квиз](quiz.ru.md), [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не созданы — `/learn winforms 13-dpi-and-theming level 5` |
| 6. Тесты | ещё не созданы — `/learn winforms 13-dpi-and-theming level 6` |

## Связанные материалы

- Пререквизиты: [03 · Компоновка](../03-layout/overview.ru.md), [12 · Рисование GDI+](../12-drawing/overview.ru.md)
- Дальше: [14 · Архитектура приложения](../14-application-architecture/overview.ru.md)
