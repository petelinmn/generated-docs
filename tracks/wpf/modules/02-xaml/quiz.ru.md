---
title: "Квиз: XAML"
lang: ru
track: wpf
kind: module
doc: quiz
slug: 02-xaml
part: 1
tags: [wpf, xaml, markup-extension, type-converter, attached-property]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Квиз: XAML

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что соответствует элементу `<Button />`?

- A) `typeof(Button)`
- B) `new Button()`
- C) `Button.Instance`
- D) `Button.Create()`

<details><summary>Ответ</summary>

**B.** Загрузчик вызывает конструктор без параметров. → [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что значит `Margin="16,8"`?

- A) 16 сверху, 8 снизу
- B) 16 слева и справа, 8 сверху и снизу
- C) 16 со всех сторон
- D) 16 слева, 8 справа

<details><summary>Ответ</summary>

**B.** Два числа — горизонтальные и вертикальные отступы. → [Базовая](basics.ru.md)

</details>

## 3. 🟢 Кто объявляет и кто хранит `Grid.Row` на кнопке?

<details><summary>Ответ</summary>

Объявляет `Grid`, значение хранится на кнопке: это присоединённое свойство. → [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что покажет элемент при `Total = 99.9m` на Windows с русскими настройками?

```xml
<TextBlock Text="{Binding Total, StringFormat={}{0:F2} EUR}" />
```

<details><summary>Ответ</summary>

`99.90 EUR`. Привязка по умолчанию форматирует в культуре `en-US`. → [Базовая](basics.ru.md)

</details>

## 5. 🟢 Выберите все верные утверждения

- [ ] A) `x:Key` нужен ресурсам в словаре
- [ ] B) У `Window` может быть два дочерних элемента
- [ ] C) `{x:Null}` даёт `null`
- [ ] D) `{StaticResource}` каждый раз создаёт новую копию

<details><summary>Ответ</summary>

**A, C.** У окна одно содержимое; ресурс по умолчанию общий.

</details>

## 6. 🟡 Найди ошибку

```xml
<Slider Minimum="5" ValueChanged="OnChanged" />
<TextBlock x:Name="Caption" />
```

```csharp
private void OnChanged(object sender, RoutedPropertyChangedEventArgs<double> e) =>
    Caption.Text = $"{e.NewValue}%";
```

<details><summary>Ответ</summary>

`ValueChanged` срабатывает во время загрузки, когда `Caption` ещё `null`. Объявить `TextBlock` выше или проверить на `null`. → [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что произойдёт при загрузке?

```xml
<StackPanel>
    <Border Background="{StaticResource Accent}" />
    <StackPanel.Resources>
        <SolidColorBrush x:Key="Accent" Color="Red" />
    </StackPanel.Resources>
</StackPanel>
```

<details><summary>Ответ</summary>

`XamlParseException`: ссылка вперёд. `DynamicResource` сработал бы. → [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Какая ошибка обнаружится только при запуске?

- A) `<Button Colour="Red" />`
- B) `<Button Width="wide" />`
- C) `<Button/><Button/>` in `Window`
- D) `<Buton />`

<details><summary>Ответ</summary>

**B.** Значение преобразуется при загрузке. Остальное ловит сборка. → [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Когда у кнопки появляются визуальные потомки?

- A) `new Button()`
- B) `InitializeComponent`
- C) после применения шаблона, при компоновке
- D) после нажатия

<details><summary>Ответ</summary>

**C.** → [Продвинутая](advanced.ru.md)

</details>

## 10. 🔴 Что такое BAML и что он ускоряет?

<details><summary>Ответ</summary>

Двоичная форма разметки: при запуске не нужно разбирать XML. Значения всё равно преобразуются при загрузке. → [Экспертная](expert.ru.md)

</details>

## 11. 🔴 Почему загрузка чужого XAML опасна?

<details><summary>Ключевые пункты ответа</summary>

- разметка создаёт произвольные типы;
- `ObjectDataProvider` вызывает методы;
- это выполнение кода с правами приложения.

</details>

