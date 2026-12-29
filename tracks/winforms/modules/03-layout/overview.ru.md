---
title: "Компоновка"
lang: ru
track: winforms
kind: module
doc: overview
slug: 03-layout
part: 1
levels: [1, 2, 3, 4]
tags: [winforms, layout, anchor, dock, high-dpi]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Компоновка

🌐 **Русский** · [English](overview.en.md)

## Коротко

Чтобы форма не разъезжалась, элементы закрепляют якорями, стыкуют к краям или отдают панелям, которые сами считают положение.

## Ключевые идеи

- `Anchor` — расстояния до краёв.
- `Dock` — край или остаток.
- Порядок стыковки обратный.
- Таблица и поток.
- Масштаб по DPI.
- `SuspendLayout` при массовом заполнении.

## Минимальный пример

```csharp
Controls.Add(new ListBox { Dock = DockStyle.Fill });
Controls.Add(new Panel { Dock = DockStyle.Top, Height = 30 });
```

## Когда применять, а когда нет

- ✅ Любая форма, которую можно растянуть.
- ❌ Пересчёт координат руками в `Resize`.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `Anchor`, `Dock`, панели, масштаб экрана |
| [2. Продвинутая теория](advanced.ru.md) | порядок докинга, `SplitContainer`, `AutoScaleMode`, скорость компоновки |
| [3. Экспертная теория](expert.ru.md) | механизм компоновки, справочник, подвохи, вопросы |
| 4. Самопроверка | [квиз](quiz.ru.md), [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не созданы — `/learn winforms 03-layout level 5` |
| 6. Тесты | ещё не созданы — `/learn winforms 03-layout level 6` |

## Связанные материалы

- Пререквизиты: [02 · Элементы и события](../02-controls-and-events/overview.ru.md)
- [WPF: компоновка](../../../wpf/modules/03-layout/overview.ru.md)
