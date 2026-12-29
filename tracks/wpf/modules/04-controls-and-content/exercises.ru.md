---
title: "Упражнения: Элементы и содержимое"
lang: ru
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

# Упражнения: Элементы и содержимое

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами. Основа — проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка).

## 1. 🟢 Кнопка с индикатором

**Задача:** сделайте кнопку, внутри которой зелёный кружок и подпись «Ship».

**Ожидаемый результат:**

```text
PanelButton.Content: StackPanel
```

<details><summary>Подсказка</summary>

У кнопки одно содержимое — положите в него панель.

</details>

<details><summary>Решение</summary>

```xml
<Button x:Name="PanelButton">
    <StackPanel Orientation="Horizontal">
        <Ellipse Width="10" Height="10" Fill="Green" Margin="0,0,6,0" />
        <TextBlock Text="Ship" />
    </StackPanel>
</Button>
```

</details>

## 2. 🟡 Значение вместо надписи

**Задача:** список статусов показывает «New order» и «Paid order», а код получает и задаёт `new` и `paid`.

**Ожидаемый результат:**

```text
Status after: 1, paid
```

<details><summary>Подсказка</summary>

`SelectedValuePath`.

</details>

<details><summary>Решение</summary>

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

## 3. 🟡 Только свои вкладки

**Задача:** обработчик `SelectionChanged` у `TabControl` должен печатать сообщение только при смене вкладки, а не при выборе в списках внутри неё.

**Ожидаемый результат:**

```text
TabControl handler: source = TabControl, own = True
```

<details><summary>Подсказка</summary>

`e.OriginalSource`.

</details>

<details><summary>Решение</summary>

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
