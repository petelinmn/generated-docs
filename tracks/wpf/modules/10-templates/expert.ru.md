---
title: "Шаблоны: экспертная теория"
lang: ru
track: wpf
kind: module
doc: expert
slug: 10-templates
part: 2
tags: [wpf, control-template, data-template, visual-state]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Шаблоны: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Когда применяется шаблон

Шаблон разворачивается в визуальное дерево не в конструкторе, а при первой компоновке (или по `ApplyTemplate()`). После этого вызывается `OnApplyTemplate` — место, где элемент берёт свои части через `GetTemplateChild`. До этого `FindName` вернёт `null`. Один объект шаблона используется многими элементами, но дерево у каждого своё.

```mermaid
flowchart LR
    A["element loaded"] --> B["measure"] --> C["ApplyTemplate"] --> D["OnApplyTemplate"] --> E["layout of the new tree"]
```

## Справочник

| Средство | Назначение |
|---|---|
| `TemplateBinding X` | one-way binding to the templated control, lightweight |
| `{Binding X, RelativeSource={RelativeSource TemplatedParent}}` | the same with modes and converters |
| `ContentPresenter` | shows `Content` / `ContentTemplate` |
| `ItemsPresenter` | items of an `ItemsControl` |
| `ItemsControl.ItemTemplate`, `ItemTemplateSelector` | rows |
| `HierarchicalDataTemplate` | trees (`TreeView`, menus) |
| `ItemsPanelTemplate` | the panel holding items |

`TemplateBinding` не поддерживает двустороннюю передачу и конвертацию так, как обычная привязка: для `TextBox.Text` внутри своего шаблона берут `RelativeSource TemplatedParent` с `Mode=TwoWay`.

## Подвохи

1. Свойство элемента без `TemplateBinding` в шаблоне ни на что не влияет.
2. Отсутствие `PART_` не даёт ошибки, элемент просто работает не полностью.
3. `FindName` до применения шаблона возвращает `null`.
4. Неявный `DataTemplate` действует по типу объекта, включая наследников, если для них нет своего.
5. Селектор не переоценивается при изменении свойств.
6. Триггер шаблона и локальное значение на части шаблона: локальное сильнее.

## Компромиссы

| Выбор | За | Против |
|---|---|---|
| триггеры в шаблоне | коротко | переходы без анимации |
| `VisualStateManager` | animations, tooling | verbose |
| свой шаблон | полный контроль | теряется обновление темы |

## Чек-лист code review

- Цвета и отступы берутся через `TemplateBinding`.
- Есть состояния наведения, нажатия, фокуса, отключения.
- Сохранены `PART_`-имена.
- Шаблон данных не содержит логики.
- Шаблоны строк лёгкие: мало уровней.
- Проверена работа с клавиатуры после замены шаблона.

## Вопросы с собеседований

**1. Что значит «lookless»?**

<details><summary>Ответ</summary>

Поведение отделено от вида, вид задаётся шаблоном.

</details>

**2. `ControlTemplate` и `DataTemplate`?**

<details><summary>Ответ</summary>

Вид элемента против вида данных.

</details>

**3. Что такое `TemplateBinding`?**

<details><summary>Ответ</summary>

Облегчённая привязка к свойству элемента, к которому применён шаблон.

</details>

**4. Зачем `ContentPresenter`?**

<details><summary>Ответ</summary>

Показать содержимое внутри шаблона.

</details>

**5. Подвох: заменили шаблон `TextBox`, текст пропал. Почему?**

<details><summary>Ответ</summary>

Нет `PART_ContentHost`.

</details>

**6. Как найти элемент внутри шаблона?**

<details><summary>Ответ</summary>

`Template.FindName` после применения, в своём элементе — `GetTemplateChild`.

</details>

**7. Когда `OnApplyTemplate`?**

<details><summary>Ответ</summary>

После развёртывания дерева, обычно при первой компоновке.

</details>

**8. Триггеры или визуальные состояния?**

<details><summary>Ответ</summary>

Триггеры для мгновенных изменений, состояния для анимированных переходов.

</details>

**9. Как разные виды для разных типов в одном списке?**

<details><summary>Ответ</summary>

Неявные `DataTemplate` с `DataType`.

</details>

**10. Подвох: сменится ли шаблон селектора при изменении суммы?**

<details><summary>Ответ</summary>

Нет.

</details>

## Шпаргалка

```text
ControlTemplate: TargetType + TemplateBinding + ContentPresenter + triggers/states + PART_
DataTemplate: DataType (implicit) | x:Key | selector
```

## Связанные материалы

- [15 · Свои элементы: экспертная](../15-custom-controls/expert.ru.md)

## Источники

- [FrameworkTemplate](https://learn.microsoft.com/en-us/dotnet/api/system.windows.frameworktemplate)
- [ControlTemplate](https://learn.microsoft.com/en-us/dotnet/api/system.windows.controls.controltemplate)
