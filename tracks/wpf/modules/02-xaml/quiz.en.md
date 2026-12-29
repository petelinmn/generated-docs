---
title: "Quiz: XAML"
lang: en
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

# Quiz: XAML

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What corresponds to the element `<Button />`?

- A) `typeof(Button)`
- B) `new Button()`
- C) `Button.Instance`
- D) `Button.Create()`

<details><summary>Answer</summary>

**B.** The loader calls the parameterless constructor. → [Basics](basics.en.md)

</details>

## 2. 🟢 What does `Margin="16,8"` mean?

- A) 16 top, 8 bottom
- B) 16 left and right, 8 top and bottom
- C) 16 on all sides
- D) 16 left, 8 right

<details><summary>Answer</summary>

**B.** Two numbers are the horizontal and vertical margins. → [Basics](basics.en.md)

</details>

## 3. 🟢 Who declares and who stores `Grid.Row` on a button?

<details><summary>Answer</summary>

`Grid` declares it, the value is stored on the button: an attached property. → [Basics](basics.en.md)

</details>

## 4. 🟢 What does the element show for `Total = 99.9m` on Windows with Russian regional settings?

```xml
<TextBlock Text="{Binding Total, StringFormat={}{0:F2} EUR}" />
```

<details><summary>Answer</summary>

`99.90 EUR`. A binding formats in the `en-US` culture by default. → [Basics](basics.en.md)

</details>

## 5. 🟢 Select all correct statements

- [ ] A) Resources in a dictionary need `x:Key`
- [ ] B) A `Window` can have two child elements
- [ ] C) `{x:Null}` gives `null`
- [ ] D) `{StaticResource}` creates a new copy each time

<details><summary>Answer</summary>

**A, C.** A window has one content; a resource is shared by default.

</details>

## 6. 🟡 Find the bug

```xml
<Slider Minimum="5" ValueChanged="OnChanged" />
<TextBlock x:Name="Caption" />
```

```csharp
private void OnChanged(object sender, RoutedPropertyChangedEventArgs<double> e) =>
    Caption.Text = $"{e.NewValue}%";
```

<details><summary>Answer</summary>

`ValueChanged` fires during loading while `Caption` is still `null`. Declare the `TextBlock` above or check for `null`. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 What happens on load?

```xml
<StackPanel>
    <Border Background="{StaticResource Accent}" />
    <StackPanel.Resources>
        <SolidColorBrush x:Key="Accent" Color="Red" />
    </StackPanel.Resources>
</StackPanel>
```

<details><summary>Answer</summary>

`XamlParseException`: a forward reference. `DynamicResource` would work. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 Which mistake shows only at run time?

- A) `<Button Colour="Red" />`
- B) `<Button Width="wide" />`
- C) `<Button/><Button/>` in `Window`
- D) `<Buton />`

<details><summary>Answer</summary>

**B.** The value is converted at load time. The build catches the rest. → [Advanced](advanced.en.md)

</details>

## 9. 🟡 When does a button get visual children?

- A) `new Button()`
- B) `InitializeComponent`
- C) after the template is applied, during layout
- D) after a click

<details><summary>Answer</summary>

**C.** → [Advanced](advanced.en.md)

</details>

## 10. 🔴 What is BAML and what does it speed up?

<details><summary>Answer</summary>

The binary form of markup: no XML parsing at start. Values are still converted at load. → [Expert](expert.en.md)

</details>

## 11. 🔴 Why is loading someone else’s XAML dangerous?

<details><summary>Key points of a good answer</summary>

- markup creates arbitrary types;
- `ObjectDataProvider` calls methods;
- that is code execution with the application’s rights.

</details>

