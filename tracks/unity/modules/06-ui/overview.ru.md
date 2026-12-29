---
title: "Интерфейс"
lang: ru
track: unity
kind: module
doc: overview
slug: 06-ui
part: 1
levels: [1, 2, 3, 4]
tags: [unity, ui, ugui, ui-toolkit, canvas]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Интерфейс

🌐 **Русский** · [English](overview.en.md)

## Коротко

В Unity два основных способа делать UI: **uGUI** (объекты на `Canvas`) и **UI Toolkit** (дерево элементов с разметкой UXML и стилями USS).

## Ключевые идеи

- Две системы UI
- Якоря решают вопрос разрешений
- Обновляют по изменению
- Изменения Canvas стоят денег
- Состояние отдельно от вида

## Минимальный пример

```csharp
// Rewriting a label every frame rebuilds it every frame; updating on change does not.
var naive = new Label();
var onChange = new Label();
var shown = -1;
var score = 0;

for (var frame = 0; frame < 600; frame++)
{
    if (frame % 100 == 99) score += 10;           // the score changes rarely
    naive.Set($"Score: {score}");
    if (score != shown) { onChange.Set($"Score: {score}"); shown = score; }
}
Console.WriteLine($"every frame: {naive.Writes} writes");
Console.WriteLine($"on change:   {onChange.Writes} writes");

class Label
{
    public int Writes;
    public string Text = "";
    public void Set(string value) { Text = value; Writes++; }
}
```

```text
every frame: 600 writes
on change:   7 writes
```

## Когда это нужно

- **uGUI:** игровой интерфейс, объекты в мире.
- **UI Toolkit:** окна редактора и экранный интерфейс с переиспользуемыми стилями.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | uGUI и якоря |
| [2. Продвинутая](advanced.ru.md) | UI Toolkit, обновление по изменению |
| [3. Экспертная](expert.ru.md) | Canvas, масштаб, привязка |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Следующий модуль: данные и архитектура](../07-data-and-architecture/overview.ru.md)
- [Производительность](../13-performance/overview.ru.md)
- [React](../../../react/overview.ru.md)
- [WPF: XAML](../../../wpf/modules/02-xaml/overview.ru.md), [компоновка](../../../wpf/modules/03-layout/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
