---
title: "Свои элементы управления: экспертная теория"
lang: ru
track: winforms
kind: module
doc: expert
slug: 11-custom-controls
part: 2
tags: [winforms, usercontrol, custom-control, designer, component]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Свои элементы управления: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Что лежит в основе

`Component` даёт `Site` и `Dispose`, `Control` добавляет окно и события, `ScrollableControl` — прокрутку, `ContainerControl` — управление фокусом и проверкой, а `UserControl` и `Form` наследуют его.

```mermaid
flowchart TD
    C["Component"] --> K["Control"] --> S["ScrollableControl"] --> CC["ContainerControl"]
    CC --> U["UserControl"]
    CC --> F["Form"]
```

## Справочник

| Член | Смысл |
|---|---|
| `SetStyle(ControlStyles, bool)` | как элемент рисуется и получает ввод |
| `CreateParams` | стили нативного окна |
| `DefaultSize` | начальный размер |
| `DesignMode`, `IsAncestorSiteInDesignMode` | работает ли элемент в дизайнере |
| `[DefaultEvent]`, `[DefaultProperty]` | поведение дизайнера |
| `IExtenderProvider` | добавить свойство другим элементам (как `ToolTip`) |

## Подвохи

1. `DesignMode` равен `False` в конструкторе и у вложенных элементов.
2. Без `base.OnXxx` событие пропадает.
3. Фильтр ввода не защищает значение.
4. Исключение в конструкторе или `OnPaint` ломает дизайнер формы.
5. Публичное свойство без настройки сериализации не компилируется (`WFO1000`).
6. Свойства вложенных элементов не видны снаружи, пока их не опубликуют.

## Компромиссы

| Выбор | За | Против |
|---|---|---|
| `UserControl` | дизайнер, быстро | лишние дескрипторы окон |
| свой `Control` с `OnPaint` | один дескриптор, любой вид | всё вручную, включая доступность |

## Чек-лист code review

- Вызывается `base.OnXxx`.
- Конструктор безопасен для дизайнера.
- У свойств настроена сериализация.
- Нет ссылок на конкретные формы.
- Созданные ресурсы освобождаются.

## Вопросы с собеседований

**1. Какие три вида своих элементов есть?**

<details><summary>Ответ</summary>

Составной, наследник готового, нарисованный самостоятельно.

</details>

**2. От чего наследует `UserControl`?**

<details><summary>Ответ</summary>

`ContainerControl`.

</details>

**3. Чем переопределение `OnClick` лучше подписки?**

<details><summary>Ответ</summary>

Порядок управляем, не зависит от других подписчиков.

</details>

**4. Что будет без `base.OnClick`?**

<details><summary>Ответ</summary>

Подписчики не получат событие.

</details>

**5. Подвох: `DesignMode` в конструкторе?**

<details><summary>Ответ</summary>

Всегда `False`: `Site` ещё не назначен.

</details>

**6. Что делает `DefaultValue`?**

<details><summary>Ответ</summary>

Управляет сериализацией и отображением в дизайнере; само значение не присваивает.

</details>

**7. Что такое `WFO1000`?**

<details><summary>Ответ</summary>

Не настроена сериализация свойства.

</details>

**8. Как добавить свойство всем элементам формы?**

<details><summary>Ответ</summary>

`IExtenderProvider`.

</details>

**9. Подвох: фильтр цифр есть, а в поле буквы. Как?**

<details><summary>Ответ</summary>

Вставка или присваивание `Text`.

</details>

**10. Почему элемент не появился в Toolbox?**

<details><summary>Ответ</summary>

Проект не собран или у класса нет публичного конструктора без параметров.

</details>

## Шпаргалка

```text
class X : UserControl { public event EventHandler? Changed; }
[Category, Description, DefaultValue] on public properties
override OnXxx(e) { ...; base.OnXxx(e); }
```

## Связанные материалы

- [02 · Элементы и события](../02-controls-and-events/expert.ru.md)

## Источники

- [UserControl](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.usercontrol)
- [ControlStyles](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.controlstyles)
