---
title: "Ресурсы, стили, триггеры: экспертная теория"
lang: ru
track: wpf
kind: module
doc: expert
slug: 09-resources-styles-triggers
part: 2
tags: [wpf, style, trigger, resource-dictionary, theme]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Ресурсы, стили, триггеры: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Поиск ресурса

```mermaid
flowchart TD
    A["element.Resources"] --> B["parents up the tree"] --> C["window"] --> D["Application.Resources"] --> E["theme dictionaries"] --> F["system resources"]
```

Поиск идёт до первого совпадения; в каждом словаре сначала его собственные записи, затем объединённые с конца. `TryFindResource` возвращает `null` вместо исключения. Неявный стиль — это ресурс с ключом `typeof(Button)`, а шаблон данных — с ключом `DataTemplateKey`.

## Справочник триггеров

| Триггер | Условие | Где можно |
|---|---|---|
| `Trigger` | dependency property | `Style`, `ControlTemplate` |
| `MultiTrigger` | several properties | `Style`, `ControlTemplate` |
| `DataTrigger` | binding value | `Style`, `ControlTemplate`, `DataTemplate` |
| `MultiDataTrigger` | several bindings | `Style`, `ControlTemplate`, `DataTemplate` |
| `EventTrigger` | routed event | actions such as `BeginStoryboard` |

`FrameworkElement.Triggers` (прямо на элементе) принимает только `EventTrigger`. `DataTrigger` сравнивает с точным значением: для «больше чем» нужен конвертер или свойство модели.

## Подвохи

1. Локальное значение отключает триггер.
2. Неявный стиль не действует на наследников типа.
3. Неявный стиль `TextBlock` в `Application.Resources` проникает в шаблоны всех элементов.
4. Стиль нельзя изменить после применения: он запечатывается.
5. `Value="True"` в `DataTrigger` сравнивается после преобразования строки к типу значения; для `null` пишут `{x:Null}`.
6. Элемент, объявленный в `Setter.Value`, будет один на все применения: это исключение при втором.

## Компромиссы

| Выбор | За | Против |
|---|---|---|
| `StaticResource` | fast, fails early | no theme switching |
| `DynamicResource` | follows changes | costlier, typos are silent |
| триггер | только разметка | сложные условия громоздки |
| свойство модели | тестируется | модель знает о состоянии вида |

## Чек-лист code review

- Ключевые стили объявлены с `BasedOn`, где нужно.
- Нет локальных значений, гасящих триггеры.
- Меняющееся с темой взято через `DynamicResource`.
- Цвета не захардкожены в шаблонах.
- Неявные стили объявлены в осознанной области.
- Использование экспериментального `ThemeMode` отмечено в проекте.

## Вопросы с собеседований

**1. Что такое неявный стиль?**

<details><summary>Ответ</summary>

Стиль без ключа; ключом служит тип.

</details>

**2. Зачем `BasedOn`?**

<details><summary>Ответ</summary>

Наследовать сеттеры и триггеры другого стиля.

</details>

**3. `Trigger` и `DataTrigger`?**

<details><summary>Ответ</summary>

Свойство элемента против значения привязки.

</details>

**4. Подвох: получит ли `ToggleButton` неявный стиль `Button`?**

<details><summary>Ответ</summary>

Нет.

</details>

**5. Как сменить тему во время работы?**

<details><summary>Ответ</summary>

Заменить словарь и ссылаться на ресурсы через `DynamicResource`.

</details>

**6. Где ищется ресурс?**

<details><summary>Ответ</summary>

Элемент, предки, приложение, тема, система.

</details>

**7. Кто победит при двух одинаковых ключах в объединённых словарях?**

<details><summary>Ответ</summary>

Подключённый позже.

</details>

**8. Можно ли двум стилям одновременно действовать на элемент?**

<details><summary>Ответ</summary>

Нет, только наследованием.

</details>

**9. Что такое `ThemeMode`?**

<details><summary>Ответ</summary>

Переключатель темы Fluent (с .NET 9), экспериментальный в коде.

</details>

**10. Подвох: почему триггер `IsMouseOver` не меняет фон кнопки?**

<details><summary>Ответ</summary>

Шаблон темы сам задаёт фон при наведении своим триггером; нужен свой шаблон.

</details>

## Шпаргалка

```text
local > style triggers > style setters
implicit style key = exact type; BasedOn="{StaticResource {x:Type Button}}"
merged dictionaries: last one wins
```

## Связанные материалы

- [07 · Свойства зависимости: экспертная](../07-dependency-properties/expert.ru.md)

## Источники

- [XAML resources overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/systems/xaml-resources-overview)
- [TriggerBase](https://learn.microsoft.com/en-us/dotnet/api/system.windows.triggerbase)
