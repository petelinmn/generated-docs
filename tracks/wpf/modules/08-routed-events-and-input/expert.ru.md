---
title: "События и ввод: экспертная теория"
lang: ru
track: wpf
kind: module
doc: expert
slug: 08-routed-events-and-input
part: 2
tags: [wpf, routed-event, input, keyboard, focus]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# События и ввод: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Как строится маршрут

При `RaiseEvent` WPF заранее составляет список обработчиков: от источника вверх по визуальному дереву с переходами в логическое там, где визуального родителя нет. Для туннелирующего события тот же список проходится с конца. Изменение дерева во время обработки маршрут уже не меняет. Пара `PreviewX` и `X` поднимается с **одним объектом аргументов**, поэтому `Handled` в `Preview` гасит и основное событие.

| Поле аргументов | Смысл |
|---|---|
| `sender` | элемент с обработчиком |
| `Source` | источник с точки зрения логического дерева |
| `OriginalSource` | самый глубокий элемент, в том числе внутри шаблона |
| `RoutedEvent`, `Handled` | — |

## Справочник ввода

| Группа | События и типы |
|---|---|
| мышь | `MouseDown/Up/Move/Wheel`, `MouseEnter/Leave` (прямые), `MouseDoubleClick` (только `Control`) |
| клавиатура | `KeyDown/Up`, `TextInput`, `Keyboard.Modifiers` |
| фокус | `GotFocus`, `GotKeyboardFocus`, `IsKeyboardFocusWithin` |
| касание и перо | `TouchDown`, `ManipulationDelta`, `StylusDown` |
| перетаскивание | `DragDrop.DoDragDrop`, `AllowDrop`, `DragOver`, `Drop` |

Системная клавиша (с Alt) приходит как `e.Key == Key.System`, настоящая — в `e.SystemKey`. При работе метода ввода (IME) — `Key.ImeProcessed` и `e.ImeProcessedKey`.

## Подвохи

1. Кнопка поглощает `MouseLeftButtonDown`.
2. `Handled` в `Preview` гасит и парное событие.
3. Элемент без `Background` не получает щелчки по пустому месту: прозрачный фон `Transparent` их получает, а отсутствие фона (`null`) — нет.
4. `OriginalSource` может быть частью шаблона, а не тем, что описано в разметке.
5. Alt-сочетания не видны в `e.Key`.
6. Отключённый элемент не получает событий ввода.

## Компромиссы

| Выбор | За | Против |
|---|---|---|
| обработчик на родителе | одна подписка, работает для новых элементов | разбор источника |
| команда | тестируется, учитывает доступность | не для любых событий |
| классовый обработчик | действует на все экземпляры | глобальный и неотписываемый |

## Чек-лист code review

- `sender` не приводится к типу источника.
- `Handled` ставится осознанно.
- Нет логики приложения в обработчиках мыши там, где есть команды.
- Клавиатурное управление работает так же, как мышь.
- Захват мыши освобождается.
- Фильтр ввода не заменяет проверку.

## Вопросы с собеседований

**1. Три стратегии маршрутизации?**

<details><summary>Ответ</summary>

Туннелирование, всплытие, прямая.

</details>

**2. Что делает `Handled`?**

<details><summary>Ответ</summary>

Останавливает обычные обработчики дальше по маршруту.

</details>

**3. Как всё же получить обработанное событие?**

<details><summary>Ответ</summary>

`AddHandler(..., handledEventsToo: true)`.

</details>

**4. `Source` и `OriginalSource`?**

<details><summary>Ответ</summary>

Логический источник и самый глубокий элемент.

</details>

**5. Подвох: почему не срабатывает `MouseLeftButtonDown` на кнопке?**

<details><summary>Ответ</summary>

Кнопка помечает его обработанным.

</details>

**6. Как обработать `Click` всех кнопок панели?**

<details><summary>Ответ</summary>

`Button.Click="..."` / `AddHandler(ButtonBase.ClickEvent, ...)`.

</details>

**7. Что такое классовый обработчик?**

<details><summary>Ответ</summary>

Обработчик на тип, вызываемый до обработчиков экземпляра.

</details>

**8. Чем `KeyDown` отличается от `TextInput`?**

<details><summary>Ответ</summary>

Клавиша против введённого символа.

</details>

**9. Подвох: почему панель не реагирует на щелчок между элементами?**

<details><summary>Ответ</summary>

У неё нет фона; задать `Background="Transparent"`.

</details>

**10. Виды фокуса?**

<details><summary>Ответ</summary>

Клавиатурный и логический.

</details>

## Шпаргалка

```text
Preview (root -> source), then bubbling (source -> root), one args object
e.Handled stops normal handlers; handledEventsToo still receives
Alt keys: e.Key == Key.System, use e.SystemKey
```

## Связанные материалы

- [04 · Элементы: экспертная](../04-controls-and-content/expert.ru.md)

## Источники

- [Routed events overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/events/routed-events-overview)
- [UIElement.AddHandler](https://learn.microsoft.com/en-us/dotnet/api/system.windows.uielement.addhandler)
