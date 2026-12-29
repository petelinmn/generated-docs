---
title: "Exercises: Controls and content"
lang: en
track: wpf
kind: module
doc: exercises
slug: 04-controls-and-content
part: 1
tags: [wpf, controls, content-model]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Exercises: Controls and content

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers. The base is the `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation).

## 1. 🟢 A button with an indicator

**Task:** make a button containing a green circle and the caption "Ship".

**Expected result:**

```text
PanelButton.Content: StackPanel
```

<details><summary>Hint</summary>

A button has one content — put a panel there.

</details>

<details><summary>Solution</summary>

```xml
<Button x:Name="PanelButton">
    <StackPanel Orientation="Horizontal">
        <Ellipse Width="10" Height="10" Fill="Green" Margin="0,0,6,0" />
        <TextBlock Text="Ship" />
    </StackPanel>
</Button>
```

</details>

## 2. 🟡 A value instead of a caption

**Task:** a status list shows "New order" and "Paid order" while code gets and sets `new` and `paid`.

**Expected result:**

```text
Status after: 1, paid
```

<details><summary>Hint</summary>

`SelectedValuePath`.

</details>

<details><summary>Solution</summary>

```xml
<ComboBox x:Name="StatusBox" SelectedValuePath="Tag">
    <ComboBoxItem Content="New order" Tag="new" />
    <ComboBoxItem Content="Paid order" Tag="paid" />
</ComboBox>
```

```csharp
StatusBox.SelectedValue = "paid";
Console.WriteLine($"Status after: {StatusBox.SelectedIndex}, {StatusBox.SelectedValue}");
```

</details>

## 3. 🟡 Only your own tabs

**Task:** the `SelectionChanged` handler of a `TabControl` must print only on a tab change, not on a choice in lists inside it.

**Expected result:**

```text
TabControl handler: source = TabControl, own = True
```

<details><summary>Hint</summary>

`e.OriginalSource`.

</details>

<details><summary>Solution</summary>

```csharp
private void OnTabChanged(object sender, SelectionChangedEventArgs e)
{
    if (e.OriginalSource != Tabs)
    {
        return;
    }

    Console.WriteLine("TabControl handler: source = TabControl, own = True");
}
```

</details>
