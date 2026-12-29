---
title: "Свои элементы управления: экспертная теория"
lang: ru
track: wpf
kind: module
doc: expert
slug: 15-custom-controls
part: 3
tags: [wpf, custom-control, user-control, generic-xaml, automation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Свои элементы управления: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Откуда берётся вид

Стиль по умолчанию ищется по `DefaultStyleKey` в словарях темы: сначала в файле текущей темы Windows (`Themes/Aero2.NormalColor.xaml` и т. п., если `ThemeInfo` это разрешает), затем в `Themes/Generic.xaml`. Обычный стиль приложения применяется **поверх**: что в нём не задано, берётся из стиля по умолчанию.

Ресурсы из `Generic.xaml` не видны обычным `StaticResource` из приложения; для этого есть `ComponentResourceKey`.

## Доступность

Экранные дикторы и тесты UI видят приложение через **UI Automation**: у каждого элемента есть `AutomationPeer`. Для своего элемента переопределяют `OnCreateAutomationPeer` и реализуют паттерны (для числа — `IRangeValueProvider`). По умолчанию `UserControl` виден как `Custom` (см. вывод в [базовой](basics.ru.md)), а `AutomationProperties.Name` даёт подпись любому элементу.

## Подвохи

1. Без `OverrideMetadata` стиль по умолчанию не найдётся.
2. `DataContext = this` ломает привязки снаружи.
3. Обработчики на частях без отписки дублируются при смене шаблона.
4. Значение, заданное `SetCurrentValue`, может потеряться при повторном принуждении.

Последний пункт наглядно: элемент держит `Value` в диапазоне, код задаёт 5 через `SetCurrentValue`, потом уменьшает и возвращает `Maximum`.

`QuantityBox.cs` — [advanced](advanced.ru.md).

`MainWindow.xaml.cs`:

```csharp
using System.Windows;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        ContentRendered += (_, _) =>
        {
            foreach (var (title, box) in new[] { ("local Value=2", Quantity), ("default value", Bare) })
            {
                box.Maximum = 100;
                box.SetCurrentValue(QuantityBox.ValueProperty, 5);
                Console.Write($"{title}: {box.Value}");
                box.Maximum = 3;
                Console.Write($" -> max 3: {box.Value}");
                box.Maximum = 100;
                Console.WriteLine($" -> max 100: {box.Value}");
            }
        };
    }
}
```

```text
local Value=2: 5 -> max 3: 3 -> max 100: 2
default value: 5 -> max 3: 3 -> max 100: 0
```

После возврата максимума значение стало не 5 и не 3, а **базовым**: тем, что задано в разметке (2) или по умолчанию (0). Значение от `SetCurrentValue` не хранится так же надёжно, как локальное. Если «желаемое значение» должно переживать смену границ, его задают привязкой к модели.

## Компромиссы

| Выбор | За | Против |
|---|---|---|
| `UserControl` | fast to write | the look is fixed |
| custom control | themeable | more code |
| attached behavior | no new type | hidden magic |

## Чек-лист code review

- Публичные свойства — свойства зависимости с обёртками без логики.
- `DataContext` элемента не переназначен.
- Подписки в `OnApplyTemplate` симметричны.
- Элемент не падает без частей шаблона.
- Значения изнутри задаются через `SetCurrentValue`.
- Есть подпись и peer для доступности.

## Вопросы с собеседований

**1. `UserControl` или custom control?**

<details><summary>Ответ</summary>

Композиция против заменяемого вида.

</details>

**2. Зачем `DefaultStyleKey`?**

<details><summary>Ответ</summary>

Ключ поиска стиля по умолчанию.

</details>

**3. Где лежит стиль по умолчанию?**

<details><summary>Ответ</summary>

`Themes/Generic.xaml`.

</details>

**4. Когда вызывается `OnApplyTemplate`?**

<details><summary>Ответ</summary>

При каждом применении шаблона.

</details>

**5. Что такое `TemplatePart`?**

<details><summary>Ответ</summary>

Объявление именованной части для авторов шаблонов и инструментов.

</details>

**6. Подвох: элемент не виден. Почему?**

<details><summary>Ответ</summary>

Не найден стиль по умолчанию: нет `ThemeInfo`, `OverrideMetadata` или путь не тот.

</details>

**7. Что такое `AutomationPeer`?**

<details><summary>Ответ</summary>

Представление элемента для UI Automation.

</details>

**8. Почему не стоит присваивать свойство внутри элемента напрямую?**

<details><summary>Ответ</summary>

Локальное значение уничтожит одностороннюю привязку.

</details>

**9. Как добавить поведение без наследования?**

<details><summary>Ответ</summary>

Attached property или behavior.

</details>

**10. Подвох: сохранится ли значение `SetCurrentValue` после повторного принуждения?**

<details><summary>Ответ</summary>

Не обязательно: может вернуться базовое.

</details>

## Шпаргалка

```text
DefaultStyleKeyProperty.OverrideMetadata + ThemeInfo + Themes/Generic.xaml
OnApplyTemplate: unsubscribe, GetTemplateChild, subscribe
```

## Связанные материалы

- [18 · Тестирование](../18-testing/advanced.ru.md)

## Источники

- [UI Automation of a WPF custom control](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/controls/ui-automation-of-a-wpf-custom-control)
- [ComponentResourceKey](https://learn.microsoft.com/en-us/dotnet/api/system.windows.componentresourcekey)
