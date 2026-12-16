---
title: "Интерфейс: базовая теория"
lang: ru
track: unity
kind: module
doc: basics
slug: 06-ui
part: 1
tags: [unity, ui, ugui, ui-toolkit, canvas]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Интерфейс: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Скрипты и жизненный цикл](../03-scripting-and-lifecycle/overview.ru.md) · **Время:** ~3 ч

Модуль о двух системах интерфейса, раскладке и обновлении. 

> ⚠️ Проверить: фрагменты с API Unity сверены с документацией, но в редакторе Unity не запускались. Модели на чистом C# (файлы `*.cs` с выводом) запущены на .NET SDK 11; они показывают принцип, а не код движка.

## uGUI

Элементы — это GameObject с `RectTransform` внутри `Canvas`.

```csharp
using UnityEngine.UI;
using TMPro;

public class Menu : MonoBehaviour
{
    [SerializeField] private Button playButton;
    [SerializeField] private TMP_Text title;

    void OnEnable() => playButton.onClick.AddListener(Play);
    void OnDisable() => playButton.onClick.RemoveListener(Play);

    void Play() => title.text = "Loading...";
}
```

Для текста используют TextMesh Pro.

## Якоря

```csharp
// A model of anchors: how a UI element's rectangle depends on the screen size.
foreach (var screen in new[] { (Width: 1280, Height: 720), (Width: 2560, Height: 1080) })
{
    Console.WriteLine($"screen {screen.Width}x{screen.Height}");
    // anchored to the top-right corner, fixed size 200x60, offset 20 from the edges
    Console.WriteLine($"  score  x={screen.Width - 20 - 200,4} width={200}");
    // stretched between 10% and 90% of the width
    var left = screen.Width * 10 / 100;
    var right = screen.Width * 90 / 100;
    Console.WriteLine($"  dialog x={left,4} width={right - left}");
    // anchored to the left edge with a position meant for 1280 wide (no anchoring to the right)
    Console.WriteLine($"  badly anchored x=1060 -> {(1060 + 200 <= screen.Width ? "visible" : "off screen")}, {screen.Width - 1260} px from the right edge");
}
```

```text
screen 1280x720
  score  x=1060 width=200
  dialog x= 128 width=1024
  badly anchored x=1060 -> visible, 20 px from the right edge
screen 2560x1080
  score  x=2340 width=200
  dialog x= 256 width=2048
  badly anchored x=1060 -> visible, 1300 px from the right edge
```

Элемент, прибитый не к тому краю, на другом разрешении оказывается не там, где задуман, а на узком экране может уехать за его край.

## Что запомнить

- Две системы UI
- Якоря решают вопрос разрешений
- Обновляют по изменению
- Изменения Canvas стоят денег
- Состояние отдельно от вида

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Unity: UI systems](https://docs.unity.com/en-us/engine/current/manual)
- [Unity: UI Toolkit](https://docs.unity.com/en-us/engine/current/manual)
