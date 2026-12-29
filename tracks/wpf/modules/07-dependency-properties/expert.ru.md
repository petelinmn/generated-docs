---
title: "Свойства зависимости: экспертная теория"
lang: ru
track: wpf
kind: module
doc: expert
slug: 07-dependency-properties
part: 2
tags: [wpf, dependency-property, attached-property, value-precedence]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Свойства зависимости: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Порядок приоритетов

От сильного к слабому:

| № | Источник |
|---|---|
| 1 | приведение значения системой свойств (coercion) |
| 2 | активная анимация |
| 3 | локальное значение (атрибут, код, привязка, ресурс) |
| 4 | значения шаблона родителя (`TemplatedParent`): триггеры, затем сеттеры шаблона |
| 5 | неявный стиль (только для свойства `Style`) |
| 6 | триггеры стиля |
| 7 | триггеры шаблона |
| 8 | сеттеры стиля |
| 9 | стиль темы: триггеры, затем сеттеры |
| 10 | наследование |
| 11 | значение по умолчанию из метаданных |

Пункт 1 объясняет, почему `Maximum` пересчитывает `Value` поверх любого источника.

## Внутри

`DependencyProperty.Register` возвращает идентификатор, а значения хранятся в `DependencyObject` только для заданных свойств. Поэтому свойство, объявленное, но нигде не установленное, ничего не занимает в экземпляре. Метаданные можно переопределить в наследнике: `OverrideMetadata` (например, стиль по умолчанию — `DefaultStyleKeyProperty`), а `AddOwner` позволяет другому типу разделить то же свойство, как `TextElement.FontSize` и `Control.FontSize`.

## Справочник FrameworkPropertyMetadataOptions

| Флаг | Действие при изменении |
|---|---|
| `AffectsMeasure`, `AffectsArrange` | layout |
| `AffectsParentMeasure`, `AffectsParentArrange` | parent layout |
| `AffectsRender` | redraw |
| `Inherits` | наследование по дереву |
| `BindsTwoWayByDefault` | `TwoWay` |
| `NotDataBindable` | no binding |
| `Journal` | сохранять в истории навигации |

## Подвохи

1. Локальное значение отключает триггеры стиля для этого свойства.
2. Изменяемое значение по умолчанию общее для всех экземпляров.
3. Сеттер обёртки не вызывается из разметки и привязок.
4. `DependencyPropertyDescriptor.AddValueChanged` держит объект сильной ссылкой: нужен `RemoveValueChanged`.
5. Проверка (`ValidateValueCallback`) не видит экземпляр: она статическая по смыслу. Зависимости между свойствами решают приведением.
6. Анимация перекрывает локальное значение: присваивание после `HoldEnd` «не работает» ([модуль 16](../16-graphics-and-animation/advanced.ru.md)).

## Компромиссы

| Выбор | За | Против |
|---|---|---|
| свойство зависимости | стили, привязки, анимация | много кода |
| обычное свойство | просто | не цель привязки |
| присоединённое свойство | добавляет поведение любому элементу | неочевидно при чтении разметки |

## Чек-лист code review

- Обёртка содержит только `GetValue` и `SetValue`.
- Имена полей заканчиваются на `Property` и совпадают со свойством.
- Нет изменяемых объектов в значении по умолчанию.
- Зависимые свойства пересчитываются `CoerceValue`.
- Изнутри элемента используется `SetCurrentValue`.
- Подписки `AddValueChanged` снимаются.

## Вопросы с собеседований

**1. Зачем свойства зависимости?**

<details><summary>Ответ</summary>

Стили, привязки, анимация, наследование, значения по умолчанию без памяти на экземпляр.

</details>

**2. Как зарегистрировать?**

<details><summary>Ответ</summary>

`DependencyProperty.Register(name, type, ownerType, metadata)`.

</details>

**3. Что сильнее: стиль или локальное значение?**

<details><summary>Ответ</summary>

Локальное значение.

</details>

**4. Подвох: вызывается ли сеттер обёртки при `Value="3"` в XAML?**

<details><summary>Ответ</summary>

Нет, вызывается `SetValue`.

</details>

**5. Что такое приведение значения?**

<details><summary>Ответ</summary>

Поправка действующего значения с сохранением запрошенного.

</details>

**6. `SetValue` против `SetCurrentValue`?**

<details><summary>Ответ</summary>

Первый задаёт локальное значение, второй меняет значение, не меняя источник.

</details>

**7. Что такое присоединённое свойство?**

<details><summary>Ответ</summary>

Свойство, объявленное одним типом и хранимое на другом объекте.

</details>

**8. Подвох: что не так с `new PropertyMetadata(new List<string>())`?**

<details><summary>Ответ</summary>

Один список на все экземпляры.

</details>

**9. Как задать наследование свойства?**

<details><summary>Ответ</summary>

`FrameworkPropertyMetadataOptions.Inherits` (`RegisterAttached`).

</details>

**10. Как узнать, откуда взялось значение?**

<details><summary>Ответ</summary>

`DependencyPropertyHelper.GetValueSource`.

</details>

## Шпаргалка

```text
coercion > animation > local > templated parent > style triggers > template triggers > style setters > theme > inherited > default
ClearValue removes the local value; SetCurrentValue keeps the source
```

## Связанные материалы

- [09 · Стили: экспертная](../09-resources-styles-triggers/expert.ru.md)
- [17 · Производительность](../17-performance/expert.ru.md)

## Источники

- [Dependency property value precedence](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/properties/dependency-property-value-precedence)
- [Framework property metadata](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/properties/framework-property-metadata)
