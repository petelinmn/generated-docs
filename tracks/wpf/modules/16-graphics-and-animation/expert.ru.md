---
title: "Графика и анимация: экспертная теория"
lang: ru
track: wpf
kind: module
doc: expert
slug: 16-graphics-and-animation
part: 3
tags: [wpf, graphics, geometry, animation, storyboard]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Графика и анимация: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Как доходит до экрана

WPF держит дерево визуальных объектов со списками команд рисования. Отдельный **поток рендеринга** вместе с неуправляемым компонентом `milcore` превращает их в вызовы DirectX. UI-поток только обновляет дерево, поэтому часть работы идёт параллельно ему; но значения анимаций свойств вычисляются в UI-потоке, и заблокированный поток останавливает анимацию.

```mermaid
flowchart LR
    U["UI thread: layout, OnRender,<br>animation clocks"] --> T["visual tree + instructions"] --> R["render thread (milcore)"] --> D["DirectX"]
```

`RenderCapability.Tier >> 16` сообщает уровень аппаратного ускорения: 0 — нет, 2 — полный. `CompositionTarget.Rendering` вызывается перед каждым кадром — для собственных циклов, с обязательной отпиской.

## Справочник

| Тип | Назначение |
|---|---|
| `Shape` | element with layout and events |
| `Geometry`, `StreamGeometry` | outline; `StreamGeometry` is the light one |
| `Drawing`, `DrawingImage` | graphics without elements, icons |
| `DrawingVisual` | light visual with hit testing |
| `Brush`: solid, gradient, image, visual, drawing | filling |
| `RenderTransform` / `LayoutTransform` | after / before layout |
| `DoubleAnimation`, `ColorAnimation`, `…UsingKeyFrames` | animation by type |
| `EasingFunction` | `CubicEase`, `BounceEase`, `ElasticEase`, … |

## Подвохи

1. Анимация удерживает значение после конца.
2. Локальное присваивание не видно под анимацией.
3. `LayoutTransform` запускает компоновку, `RenderTransform` — нет.
4. Изменение массива или списка не перерисует элемент.
5. Замороженный объект нельзя анимировать: нужна копия (`Clone`).
6. `Effect` (тень, размытие) на больших областях дорог.

## Компромиссы

| Выбор | За | Против |
|---|---|---|
| `Shape` elements | simple, events | heavy in thousands |
| `OnRender` | one element | no events per object, full redraw |
| `DrawingVisual` | many objects cheaply | a host must be written |
| `WriteableBitmap` | pixel control | not vector |

## Чек-лист code review

- Ресурсы рисования заморожены и переиспользуются.
- Анимируются трансформации и прозрачность, а не размеры.
- Подписки на `CompositionTarget.Rendering` снимаются.
- Учтено удержание значения анимацией.
- Тысячи фигур не сделаны элементами.
- Картинка масштабируется при высоком DPI.

## Вопросы с собеседований

**1. Что такое retained mode?**

<details><summary>Ответ</summary>

Система хранит описание сцены и перерисовывает сама.

</details>

**2. `Shape` и `DrawingVisual`?**

<details><summary>Ответ</summary>

Элемент с компоновкой и событиями против лёгкого визуального объекта.

</details>

**3. Что делает `OnRender`?**

<details><summary>Ответ</summary>

Записывает команды рисования.

</details>

**4. Что такое `FillBehavior`?**

<details><summary>Ответ</summary>

Удерживать ли значение после анимации.

</details>

**5. Зачем easing?**

<details><summary>Ответ</summary>

Неравномерное, естественное движение.

</details>

**6. `RenderTransform` и `LayoutTransform`?**

<details><summary>Ответ</summary>

Второй участвует в компоновке.

</details>

**7. Что такое render tier?**

<details><summary>Ответ</summary>

Уровень аппаратного ускорения.

</details>

**8. Подвох: свойство не меняется после анимации.**

<details><summary>Ответ</summary>

Анимация удерживает значение; снять через `BeginAnimation(p, null)`.

</details>

**9. Как сохранить элемент в картинку?**

<details><summary>Ответ</summary>

`RenderTargetBitmap` и кодировщик.

</details>

**10. Подвох: идёт ли анимация при занятом UI-потоке?**

<details><summary>Ответ</summary>

Анимации свойств — нет: их значения считает UI-поток.

</details>

## Шпаргалка

```text
BeginAnimation(prop, anim) / (prop, null); FillBehavior.Stop
OnRender + AffectsRender; Freeze brushes and pens
```

## Связанные материалы

- [17 · Производительность: экспертная](../17-performance/expert.ru.md)

## Источники

- [WPF graphics rendering overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/graphics-multimedia/wpf-graphics-rendering-overview)
- [Graphics rendering tiers](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/graphics-rendering-tiers)
