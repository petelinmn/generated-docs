---
title: "Графика и анимация"
lang: ru
track: wpf
kind: module
doc: overview
slug: 16-graphics-and-animation
part: 3
levels: [1, 2, 3, 4]
tags: [wpf, graphics, geometry, animation, storyboard]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Графика и анимация

🌐 **Русский** · [English](overview.en.md)

## Коротко

WPF рисует векторную графику фигурами или командами в `OnRender`, а анимации меняют свойства зависимости во времени.

## Ключевые идеи

- Фигуры — элементы.
- Геометрия задаёт контур.
- Анимация перекрывает значение.
- Трансформации дешевле компоновки.
- `OnRender` для массовой графики.
- Замораживание удешевляет.

## Минимальный пример

```csharp
Box.BeginAnimation(WidthProperty, new DoubleAnimation(200, TimeSpan.FromMilliseconds(200)));
```

## Когда применять, а когда нет

- ✅ Значки, графики, переходы.
- ❌ Сложные диаграммы с нуля — взять библиотеку.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | фигуры, геометрия, анимации |
| [2. Продвинутая теория](advanced.ru.md) | OnRender, растр, easing, трансформации |
| [3. Экспертная теория](expert.ru.md) | конвейер рендеринга, справочник, подвохи, вопросы |
| 4. Самопроверка | [квиз](quiz.ru.md), [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не созданы — `/learn wpf 16-graphics-and-animation level 5` |
| 6. Тесты | ещё не созданы — `/learn wpf 16-graphics-and-animation level 6` |

## Связанные материалы

- Пререквизиты: [03 · Компоновка](../03-layout/overview.ru.md)
- Дальше: [17 · Производительность](../17-performance/overview.ru.md)
