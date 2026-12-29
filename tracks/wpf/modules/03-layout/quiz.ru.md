---
title: "Квиз: компоновка"
lang: ru
track: wpf
kind: module
doc: quiz
slug: 03-layout
part: 1
tags: [wpf, layout, panels, grid, measure-arrange]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Квиз: компоновка

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что происходит на этапе Measure?

- A) Элементы рисуются
- B) Элементы сообщают желаемый размер
- C) Назначаются окончательные прямоугольники
- D) Загружается XAML

<details><summary>Ответ</summary>

**B.** C — это Arrange. → [Базовая](basics.ru.md)

</details>

## 2. 🟢 Ширина Grid 600, столбцы `100`, `Auto` (содержимое 80), `*`, `2*`. Ширина последнего?

- A) 200
- B) 280
- C) 300
- D) 420

<details><summary>Ответ</summary>

**B.** (600 − 100 − 80) × 2/3 = 280. → [Базовая](basics.ru.md)

</details>

## 3. 🟢 Где окажется кнопка `Width=\"100\" Height=\"30\"` без выравнивания в Grid 400×200?

- A) 0,0
- B) 150,85
- C) 300,170
- D) 200,100

<details><summary>Ответ</summary>

**B.** Явный размер при `Stretch` центрируется. → [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что напечатает код в конструкторе окна после InitializeComponent?

```csharp
Console.WriteLine(Stretch.ActualWidth);
```

<details><summary>Ответ</summary>

`0`: компоновка ещё не выполнялась. → [Базовая](basics.ru.md)

</details>

## 5. 🟢 Выберите все верные утверждения

- [ ] A) `DockPanel` зависит от порядка элементов
- [ ] B) `StackPanel` ограничивает высоту потомков в вертикальном режиме
- [ ] C) `Auto` берёт размер по содержимому
- [ ] D) `Margin` — отступ внутри элемента

<details><summary>Ответ</summary>

**A, C.** `StackPanel` не ограничивает, а `Margin` — наружный отступ.

</details>

## 6. 🟡 При каких действиях сосед снизу сдвинется?

- [ ] A) `Visibility.Hidden`
- [ ] B) `Visibility.Collapsed`
- [ ] C) `RenderTransform`
- [ ] D) `LayoutTransform`

<details><summary>Ответ</summary>

**B, D.** → [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Найди ошибку: текст не переносится

```xml
<StackPanel Orientation="Horizontal">
    <TextBlock TextWrapping="Wrap" Text="..." />
</StackPanel>
```

<details><summary>Ответ</summary>

Горизонтальная `StackPanel` даёт бесконечную ширину. Нужна ячейка `Grid` со `*`. → [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Список из 1000 строк в StackPanel. Что произойдёт?

- A) Появится прокрутка
- B) Создадутся все 1000 контейнеров и прокрутки не будет
- C) Исключение
- D) Покажется 10 строк с прокруткой

<details><summary>Ответ</summary>

**B.** → [Базовая](basics.ru.md)

</details>

## 9. 🟡 Как выровнять подписи в двух разных Grid?

<details><summary>Ответ</summary>

`SharedSizeGroup` + `Grid.IsSharedSizeScope="True"`. → [Продвинутая](advanced.ru.md)

</details>

## 10. 🔴 Что переопределяют в своей панели и что обязательно вызвать для потомков?

<details><summary>Ключевые пункты ответа</summary>

- `MeasureOverride` и `ArrangeOverride`;
- `child.Measure` и `child.Arrange` для каждого;
- не возвращать бесконечный размер.

</details>

## 11. 🔴 `Width=\"50\"`, `MinWidth=\"80\"`, `MaxWidth=\"60\"`. Какая ширина?

- A) 50
- B) 60
- C) 80

<details><summary>Ответ</summary>

**C.** `MinWidth` сильнее. → [Экспертная](expert.ru.md)

</details>

