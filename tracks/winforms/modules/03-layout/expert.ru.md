---
title: "Компоновка: экспертная теория"
lang: ru
track: winforms
kind: module
doc: expert
slug: 03-layout
part: 1
tags: [winforms, layout, anchor, dock, high-dpi]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Компоновка: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Как считается компоновка

Изменение размера, добавление элемента или свойства вроде `Dock` вызывают `PerformLayout` контейнера. Тот поднимает `Layout`, а движок компоновки (`LayoutEngine`) расставляет детей: по умолчанию применяет `Dock` и `Anchor`, у панелей-таблиц и потоков — свой. Предпочтительный размер элемента отдаёт `GetPreferredSize`.

```mermaid
flowchart LR
    C["change"] --> P["PerformLayout"] --> E["LayoutEngine"] --> S["SetBounds of children"] --> N["nested containers"]
```

## Справочник

| Свойство | Действие |
|---|---|
| `Anchor` | расстояния до краёв |
| `Dock` | `Top`, `Bottom`, `Left`, `Right`, `Fill`, `None` |
| `Margin` | поле вокруг элемента в потоковой и табличной панелях |
| `Padding` | поле внутри контейнера |
| `AutoSize`, `AutoSizeMode` | размер по содержимому: `GrowOnly` или `GrowAndShrink` |
| `MinimumSize`, `MaximumSize` | ограничения |
| `TableLayoutPanel.SetColumnSpan` | ячейка на несколько колонок |
| `FlowLayoutPanel.FlowDirection`, `WrapContents` | направление и перенос |

## Подвохи

1. Порядок стыковки обратен порядку в `Controls`.
2. `Margin` не действует при `Anchor` и `Dock` в обычном контейнере.
3. Без `SuspendLayout` вокруг `AutoScaleDimensions` формы из кода не масштабируются.
4. `AutoScaleMode.Font` зависит от шрифта формы: смена `Font` меняет размеры.
5. `Anchor` внутри элемента, чей размер ещё не настроен, запоминает неверные расстояния.
6. Процентные строки в `AutoSize`-таблице не имеют «остатка», который можно делить.

## Компромиссы

| Выбор | За | Против |
|---|---|---|
| координаты + `Anchor` | точно и дёшево | ломается от длинных подписей |
| `TableLayoutPanel` | подстраивается под содержимое | медленнее, многословнее |
| `PerMonitorV2` | чётко везде | своё рисование нужно проверять |

## Чек-лист code review

- Форма растягивается без ручного пересчёта.
- Задан `MinimumSize`.
- Нет фиксированных размеров под конкретный текст.
- Массовое добавление идёт между `SuspendLayout` и `ResumeLayout`.
- Заданы `AutoScaleMode` и `AutoScaleDimensions`.
- Проверено при масштабе 150%.

## Вопросы с собеседований

**1. `Anchor` и `Dock`?**

<details><summary>Ответ</summary>

Расстояния до краёв против прижатия к краю.

</details>

**2. В каком порядке стыкуются элементы?**

<details><summary>Ответ</summary>

С конца коллекции `Controls`.

</details>

**3. Зачем `SuspendLayout`?**

<details><summary>Ответ</summary>

Чтобы не пересчитывать после каждого изменения.

</details>

**4. Что такое DPI и 100%?**

<details><summary>Ответ</summary>

Плотность экрана; 96 DPI.

</details>

**5. `AutoScaleMode.Font` или `Dpi`?**

<details><summary>Ответ</summary>

Коэффициент по шрифту или по плотности.

</details>

**6. Режим DPI по умолчанию?**

<details><summary>Ответ</summary>

`SystemAware`.

</details>

**7. Что делает `FixedPanel`?**

<details><summary>Ответ</summary>

Не растягивает выбранную половину `SplitContainer`.

</details>

**8. Подвох: `Fill` занял всю форму, панель не видно. Почему?**

<details><summary>Ответ</summary>

Он добавлен после панели.

</details>

**9. Как растянуть ячейку на две колонки?**

<details><summary>Ответ</summary>

`SetColumnSpan`.

</details>

**10. Подвох: форма из кода не масштабируется при 125%. Почему?**

<details><summary>Ответ</summary>

Не заданы `AutoScaleDimensions` и режим внутри `SuspendLayout`/`ResumeLayout`.

</details>

## Шпаргалка

```text
Fill first; bars after
SuspendLayout → AutoScaleDimensions=(96,96) + AutoScaleMode.Dpi → controls → ResumeLayout(false)
```

## Связанные материалы

- [WPF: компоновка, экспертная](../../../wpf/modules/03-layout/expert.ru.md)

## Источники

- [Control.PerformLayout](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.control.performlayout)
- [ContainerControl.AutoScaleMode](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.containercontrol.autoscalemode)
