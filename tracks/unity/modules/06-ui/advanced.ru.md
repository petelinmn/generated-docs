---
title: "Интерфейс: продвинутая теория"
lang: ru
track: unity
kind: module
doc: advanced
slug: 06-ui
part: 1
tags: [unity, ui, ugui, ui-toolkit, canvas]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Интерфейс: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## UI Toolkit

Структура — UXML, стили — USS, поведение — C#:

```xml
<ui:UXML xmlns:ui="UnityEngine.UIElements">
  <ui:Button name="play" text="Play" />
</ui:UXML>
```

```csharp
using UnityEngine.UIElements;

void OnEnable()
{
    var root = GetComponent<UIDocument>().rootVisualElement;
    root.Q<Button>("play").clicked += Play;
}
```

## Обновляйте по изменению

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

## Что выбрать

| | uGUI | UI Toolkit |
|---|---|---|
| модель | объекты сцены | дерево элементов |
| стили | на компонентах | USS |
| в мире сцены | привычно | поддержка развивается |
| инструменты редактора | нет | основной способ |

> ⚠️ Проверить: возможности UI Toolkit для интерфейса в мире меняются между версиями.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Unity: UI systems](https://docs.unity.com/en-us/engine/current/manual)
- [Unity: UI Toolkit](https://docs.unity.com/en-us/engine/current/manual)
